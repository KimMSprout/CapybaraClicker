using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;

// 퀴즈 종류. 챔피언 전신 그림, 챔피언 스킨 그림, 아이템 아이콘 중 무엇을 보고 이름을 맞출지 정한다
public enum LoLQuizMode
{
    Champion,
    Skin,
    Item,
}

// 롤 이름 맞추기 퀴즈. 문제 수 입력 → 제한 시간 고르기 → 그림을 보고 이름 입력 → 결과 순서로 진행한다.
// 챔피언 이름 맞추기, 스킨 보고 챔피언 맞추기, 아이템 이름 맞추기 화면이 같이 쓰고, _mode로 구분한다.
public class UI_LoLQuiz : MonoBehaviour
{
    // 시간 버튼의 순서와 같은 제한 시간(초)
    private static readonly int[] TimeLimits = { 3, 5, 7, 10 };

    // 정답·오답 비네팅이 사라지는 데 걸리는 시간(초)
    private const float VignetteDuration = 0.8f;

    // 스킨 그림을 받지 못했을 때 다른 스킨으로 다시 시도하는 최대 횟수
    private const int MaxSkinTries = 3;

    [SerializeField] private string _version = "16.24.1";

    // 무엇을 보고 이름을 맞출지
    [SerializeField] private LoLQuizMode _mode;

    [Header("1. 문제 수")]
    [SerializeField] private GameObject _countPanel;
    [SerializeField] private TMP_InputField _countInput;
    [SerializeField] private TextMeshProUGUI _countRangeText;
    [SerializeField] private Button _countNextButton;

    [Header("2. 제한 시간")]
    [SerializeField] private GameObject _timePanel;

    // 3초, 5초, 7초, 10초 순서
    [SerializeField] private Button[] _timeButtons;

    [Header("3. 문제")]
    [SerializeField] private GameObject _playPanel;
    [FormerlySerializedAs("_championImage")]
    [SerializeField] private RawImage _questionImage;
    [SerializeField] private AspectRatioFitter _imageFitter;
    [SerializeField] private TextMeshProUGUI _loadingText;
    [SerializeField] private TMP_InputField _answerInput;
    [SerializeField] private TextMeshProUGUI _scoreText;

    // 지금 몇 번째 문제인지. 정답 수 아래에 적는다
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private TextMeshProUGUI _timerText;

    [Header("4. 결과")]
    [SerializeField] private GameObject _resultPanel;
    [SerializeField] private TextMeshProUGUI _resultScoreText;
    [SerializeField] private TextMeshProUGUI _resultRateText;
    [SerializeField] private TextMeshProUGUI _wrongListText;
    [SerializeField] private Button _retryButton;

    [Header("정답·오답 연출")]
    [SerializeField] private Image _vignette;
    [SerializeField] private TextMeshProUGUI _feedbackText;
    [SerializeField] private Color _correctColor = new Color(0.2f, 0.9f, 0.3f);
    [SerializeField] private Color _wrongColor = new Color(0.95f, 0.15f, 0.15f);

    // 문제로 낼 수 있는 챔피언이나 아이템 전체. 받기 전에는 null이다
    private List<QuizQuestion> _pool;
    private bool _isLoadingPool;

    // 이번 퀴즈의 문제와 진행 상황
    private readonly List<QuizQuestion> _questions = new List<QuizQuestion>();
    private readonly List<string> _wrongNames = new List<string>();

    // 스킨 모드에서 문제마다 고른 스킨 이름. 그림을 받을 때 채운다
    private readonly List<string> _skinNames = new List<string>();
    private int _questionIndex;
    private int _correctCount;
    private int _timeLimit;

    // 퀴즈를 새로 시작하거나 화면을 닫을 때마다 늘린다. 기다리던 그림이 도착했을 때 값이 다르면 버린다
    private int _playCount;

    // 지금 보여 주는 그림과, 미리 받고 있는 다음 문제의 그림
    private Texture2D _currentTexture;
    private Task<Texture2D> _nextTextureTask;

    private Coroutine _timerRoutine;
    private Coroutine _vignetteRoutine;

    // 지금 조합 중인 한글. 마지막 글자를 조합하는 채로 엔터를 누르면 그 글자가 답에 빠지므로 채점할 때 붙인다
    private string _composition = string.Empty;

    private void Awake()
    {
        // 문제 수는 입력을 마치면 1 ~ 낼 수 있는 문제 수로 맞추고, 다음 버튼으로 시간 고르기로 넘어간다
        _countInput.onEndEdit.AddListener(_ => ClampCount());
        _countNextButton.onClick.AddListener(() =>
        {
            ClampCount();
            ShowPanel(_timePanel);
        });

        // 시간 버튼을 누르면 그 시간으로 퀴즈를 시작한다
        for (int i = 0; i < _timeButtons.Length && i < TimeLimits.Length; i++)
        {
            int timeLimit = TimeLimits[i];
            _timeButtons[i].onClick.AddListener(() => StartQuiz(timeLimit));
        }

        // 엔터를 누르면 답을 낸다. 다시 하기는 문제 수 입력부터 시작한다
        _answerInput.onSubmit.AddListener(SubmitAnswer);
        _retryButton.onClick.AddListener(ShowCountStep);
    }

    private void OnEnable()
    {
        // 조합 중인 글자를 알림으로 받는다
        if (Keyboard.current != null)
        {
            Keyboard.current.onIMECompositionChange += OnIMECompositionChange;
        }

        // 화면을 열 때마다 문제 수 입력부터 시작하고, 문제 목록이 없으면 받는다
        ShowCountStep();
        if (_pool == null && !_isLoadingPool)
        {
            LoadPool();
        }
    }

    private void OnDisable()
    {
        // 알림 연결을 끊는다
        if (Keyboard.current != null)
        {
            Keyboard.current.onIMECompositionChange -= OnIMECompositionChange;
        }

        // 진행 중이던 퀴즈를 버리고 그림을 정리한다. 코루틴은 꺼질 때 Unity가 멈춘다
        _playCount++;
        _timerRoutine = null;
        _vignetteRoutine = null;
        SetVignetteAlpha(0f);
        DiscardNextTexture();
        ReleaseCurrentTexture();
    }

    // 퀴즈 종류에 맞춰 champion.json이나 item.json을 받아 문제 목록을 만들고, 문제 수 입력 범위를 알려 준다
    private async void LoadPool()
    {
        // 요청하고 응답을 기다린다
        _isLoadingPool = true;
        string fileName = _mode == LoLQuizMode.Item ? "item" : "champion";
        using UnityWebRequest request = UnityWebRequest.Get($"https://ddragon.leagueoflegends.com/cdn/{_version}/data/ko_KR/{fileName}.json");
        await request.SendWebRequest();
        _isLoadingPool = false;

        // 기다리는 사이 화면이 없어졌으면 멈춘다
        if (this == null)
        {
            return;
        }

        // 받지 못했으면 이유를 남기고, 다시 열 때 또 받는다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"{fileName}.json을 받지 못했습니다. : {request.result}, {request.error}");
            _countRangeText.text = "문제를 받지 못했습니다";
            return;
        }

        // 챔피언은 모두 문제로 쓴다. 그림 주소는 기본 모습의 전신 그림이다
        _pool = new List<QuizQuestion>();
        if (_mode != LoLQuizMode.Item)
        {
            foreach (LoLChampionData champion in LoLDataJsonParser.ParseData<LoLChampionData>(request.downloadHandler.text).Values)
            {
                _pool.Add(new QuizQuestion(champion.id, champion.name, $"https://ddragon.leagueoflegends.com/cdn/img/champion/loading/{champion.id}_0.jpg"));
            }

            RefreshCountRange();
            return;
        }

        // 아이템은 소환사의 협곡 상점에서 살 수 있는 것만 쓴다. 맵 키 "11"은 JsonUtility가 읽을 수 있는 이름으로 바꿔 읽는다
        string itemJson = request.downloadHandler.text.Replace("\"11\":", $"\"{LoLItemData.SummonersRiftKey}\":");
        Dictionary<string, LoLItemData> itemsById = LoLDataJsonParser.ParseData<LoLItemData>(itemJson);

        // 모드별로 이름이 같은 아이템이 여러 ID로 있으므로, ID가 가장 작은 것 하나만 남긴다
        List<string> ids = new List<string>(itemsById.Keys);
        ids.Sort((a, b) => int.Parse(a).CompareTo(int.Parse(b)));
        HashSet<string> addedNames = new HashSet<string>();
        foreach (string id in ids)
        {
            LoLItemData item = itemsById[id];
            bool isShopItem = item.maps.summonersRift && item.gold.purchasable && item.inStore && !item.hideFromAll && string.IsNullOrEmpty(item.requiredChampion);
            if (isShopItem && addedNames.Add(item.name))
            {
                _pool.Add(new QuizQuestion(id, item.name, $"https://ddragon.leagueoflegends.com/cdn/{_version}/img/item/{item.image.full}"));
            }
        }

        RefreshCountRange();
    }

    // 1단계: 문제 수 입력 화면을 보여 준다
    private void ShowCountStep()
    {
        // 진행 중이던 퀴즈를 버린다
        _playCount++;
        StopTimer();
        DiscardNextTexture();
        ReleaseCurrentTexture();

        // 문제 수 입력 화면만 켜고 입력 범위를 적는다
        ShowPanel(_countPanel);
        RefreshCountRange();
    }

    // 문제 수의 입력 범위를 적고, 목록을 받기 전이면 다음 버튼을 막는다
    private void RefreshCountRange()
    {
        // 목록을 받기 전이면 기다리라고 적는다
        bool isLoaded = _pool != null;
        _countNextButton.interactable = isLoaded;
        if (!isLoaded)
        {
            _countRangeText.text = "문제를 불러오는 중...";
            return;
        }

        // 입력 범위를 적고, 비어 있으면 10문제를 기본값으로 넣는다
        _countRangeText.text = $"1 ~ {_pool.Count} 사이로 입력하세요";
        if (string.IsNullOrEmpty(_countInput.text))
        {
            _countInput.SetTextWithoutNotify(Mathf.Min(10, _pool.Count).ToString());
        }

        ClampCount();
    }

    // 입력한 문제 수를 1 ~ 낼 수 있는 문제 수로 맞춘다. 숫자가 아니면 1로 둔다
    private void ClampCount()
    {
        if (_pool == null)
        {
            return;
        }

        if (!int.TryParse(_countInput.text, out int count))
        {
            count = 1;
        }

        _countInput.SetTextWithoutNotify(Mathf.Clamp(count, 1, _pool.Count).ToString());
    }

    // 3단계: 문제 목록을 섞어 문제를 만들고 첫 문제를 낸다
    private void StartQuiz(int timeLimit)
    {
        // 이전 퀴즈를 버리고 제한 시간을 정한다
        _playCount++;
        DiscardNextTexture();
        _timeLimit = timeLimit;

        // 문제 목록을 섞어 앞에서부터 문제 수만큼 문제로 쓴다
        List<QuizQuestion> shuffled = new List<QuizQuestion>(_pool);
        for (int i = shuffled.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }

        _questions.Clear();
        _questions.AddRange(shuffled.GetRange(0, int.Parse(_countInput.text)));
        _skinNames.Clear();
        _skinNames.AddRange(new string[_questions.Count]);

        // 점수를 비우고 문제 화면을 연다
        _wrongNames.Clear();
        _questionIndex = 0;
        _correctCount = 0;
        ShowPanel(_playPanel);

        // 첫 문제의 그림을 받기 시작하고 문제를 낸다
        _nextTextureTask = DownloadQuestionImage(0);
        ShowQuestion();
    }

    // 지금 차례의 문제를 낸다. 그림이 도착하면 입력을 받고 시간을 잰다
    private async void ShowQuestion()
    {
        // 점수, 문제 번호, 시간을 적고, 그림이 올 때까지 입력을 막는다
        int playCount = _playCount;
        _scoreText.text = $"정답 {_correctCount} / {_questions.Count}";
        _progressText.text = $"문제 {_questionIndex + 1} / {_questions.Count}";
        _timerText.text = _timeLimit.ToString();
        _answerInput.text = string.Empty;
        _answerInput.interactable = false;
        _composition = string.Empty;
        _questionImage.enabled = false;
        _loadingText.text = "불러오는 중...";
        _loadingText.gameObject.SetActive(true);

        // 미리 받던 그림을 기다린다. 그 사이 퀴즈가 바뀌었으면 멈춘다. 그 그림은 퀴즈를 바꾼 쪽이 DiscardNextTexture로 지운다
        Texture2D texture = await _nextTextureTask;
        if (this == null || playCount != _playCount)
        {
            return;
        }

        // 다음 문제의 그림을 미리 받기 시작한다
        _nextTextureTask = _questionIndex + 1 < _questions.Count ? DownloadQuestionImage(_questionIndex + 1) : null;

        // 그림을 바꿔 그린다. 받지 못했으면 이름만으로는 풀 수 없으니 알려 준다
        ReleaseCurrentTexture();
        _currentTexture = texture;
        if (texture != null)
        {
            _questionImage.texture = texture;
            _imageFitter.aspectRatio = (float)texture.width / texture.height;
            _questionImage.enabled = true;
            _loadingText.gameObject.SetActive(false);
        }
        else
        {
            _loadingText.text = "그림을 불러오지 못했습니다";
        }

        // 입력 칸을 열고 시간을 재기 시작한다
        _answerInput.interactable = true;
        _answerInput.ActivateInputField();
        _timerRoutine = StartCoroutine(CountDown());
    }

    // 엔터로 낸 답을 채점한다. 띄어쓰기, 마침표 같은 기호, 영문 대소문자는 무시한다
    private void SubmitAnswer(string answer)
    {
        // 그림을 기다리는 중이면 무시한다
        if (!_answerInput.interactable)
        {
            return;
        }

        // 빈 칸으로 엔터를 누르면 답으로 치지 않고 다시 입력받는다
        if (string.IsNullOrWhiteSpace(answer + _composition))
        {
            _answerInput.ActivateInputField();
            return;
        }

        // 조합 중이던 마지막 글자를 붙여 정답과 비교한다
        string submitted = LettersOnly(answer + _composition);
        string expected = LettersOnly(_questions[_questionIndex].Answer);
        _composition = string.Empty;
        FinishQuestion(string.Equals(submitted, expected, System.StringComparison.OrdinalIgnoreCase));
    }

    // 조합 중인 글자를 기억한다. 글자가 확정되면 빈 문자열로 온다
    private void OnIMECompositionChange(IMECompositionString composition)
    {
        _composition = _answerInput.isFocused ? composition.ToString() : string.Empty;
    }

    // 문제당 제한 시간을 센다. 다 되면 오답으로 넘어간다
    private IEnumerator CountDown()
    {
        // 남은 초가 바뀔 때만 숫자를 다시 적는다
        float remaining = _timeLimit;
        int shownSeconds = _timeLimit;
        while (remaining > 0f)
        {
            yield return null;
            remaining -= Time.deltaTime;
            int seconds = Mathf.CeilToInt(remaining);
            if (seconds != shownSeconds && seconds > 0)
            {
                shownSeconds = seconds;
                _timerText.text = seconds.ToString();
            }
        }

        // 시간이 다 되면 오답으로 처리한다
        _timerRoutine = null;
        FinishQuestion(false);
    }

    // 한 문제를 끝낸다. 정답·오답을 띄우고 다음 문제나 결과로 넘어간다
    private void FinishQuestion(bool isCorrect)
    {
        // 시간과 입력을 멈춘다
        StopTimer();
        _answerInput.interactable = false;

        // 점수를 매기고, 틀린 문제의 정답은 결과에 보여 주려고 모은다
        QuizQuestion question = _questions[_questionIndex];
        if (isCorrect)
        {
            _correctCount++;
        }
        else
        {
            _wrongNames.Add(question.Answer);
        }

        // 녹색이나 빨간색 비네팅을 띄운다. 틀렸으면 정답을 함께 보여 준다
        if (_vignetteRoutine != null)
        {
            StopCoroutine(_vignetteRoutine);
        }

        string message = isCorrect ? "정답!" : $"정답은 {question.Answer}";
        string skinName = _skinNames[_questionIndex];
        if (skinName != null)
        {
            // 스킨 모드면 어떤 스킨이었는지 아래에 작게 적는다
            message += $"\n<size=60%>{skinName}</size>";
        }

        _vignetteRoutine = StartCoroutine(PlayVignette(isCorrect ? _correctColor : _wrongColor, message));

        // 다음 문제가 있으면 내고, 없으면 결과를 보여 준다
        _questionIndex++;
        if (_questionIndex < _questions.Count)
        {
            ShowQuestion();
        }
        else
        {
            ShowResult();
        }
    }

    // 4단계: 맞힌 개수, 정답률, 틀린 문제의 정답을 보여 준다
    private void ShowResult()
    {
        // 결과 화면만 켜고 그림을 정리한다
        ShowPanel(_resultPanel);
        ReleaseCurrentTexture();

        // 맞힌 개수와 정답률을 적는다
        _resultScoreText.text = $"{_correctCount} / {_questions.Count}";
        _resultRateText.text = $"정답률 {Mathf.RoundToInt(_correctCount * 100f / _questions.Count)}%";

        // 틀린 문제의 정답을 나열한다
        string target = _mode == LoLQuizMode.Item ? "아이템" : "챔피언";
        _wrongListText.text = _wrongNames.Count == 0
            ? "모두 맞혔습니다!"
            : $"틀린 {target} ({_wrongNames.Count})\n<color=#E8B04B>{string.Join(", ", _wrongNames)}</color>";
    }

    // 비네팅과 문구를 color로 띄운 뒤 서서히 지운다
    private IEnumerator PlayVignette(Color color, string message)
    {
        // 색과 문구를 정한다
        _vignette.color = color;
        _feedbackText.text = message;

        // 정해진 시간 동안 투명하게 만든다
        for (float elapsed = 0f; elapsed < VignetteDuration; elapsed += Time.deltaTime)
        {
            SetVignetteAlpha(1f - elapsed / VignetteDuration);
            yield return null;
        }

        SetVignetteAlpha(0f);
        _vignetteRoutine = null;
    }

    // 비네팅과 문구의 투명도를 함께 바꾼다
    private void SetVignetteAlpha(float alpha)
    {
        Color vignetteColor = _vignette.color;
        vignetteColor.a = alpha;
        _vignette.color = vignetteColor;
        _feedbackText.alpha = alpha;
    }

    // 문제 화면 4개 중 panel만 켠다
    private void ShowPanel(GameObject panel)
    {
        _countPanel.SetActive(panel == _countPanel);
        _timePanel.SetActive(panel == _timePanel);
        _playPanel.SetActive(panel == _playPanel);
        _resultPanel.SetActive(panel == _resultPanel);
    }

    // 문제의 그림을 받는다. 스킨 모드면 무작위 스킨 그림을 받는다
    private Task<Texture2D> DownloadQuestionImage(int index)
    {
        if (_mode == LoLQuizMode.Skin)
        {
            return DownloadSkinImage(index);
        }

        return LoLTextureDownloader.DownloadAsync(_questions[index].ImageUrl);
    }

    // 챔피언 상세 JSON에서 스킨을 무작위로 골라 그 로딩 화면 그림을 받는다. 고른 스킨 이름은 _skinNames에 적는다
    private async Task<Texture2D> DownloadSkinImage(int index)
    {
        // 상세 JSON을 받는다
        int playCount = _playCount;
        string championId = _questions[index].Id;
        using UnityWebRequest request = UnityWebRequest.Get($"https://ddragon.leagueoflegends.com/cdn/{_version}/data/ko_KR/champion/{championId}.json");
        await request.SendWebRequest();
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"{championId} 상세 정보를 받지 못했습니다. : {request.error}");
            return null;
        }

        // 기본 스킨과, 다른 스킨의 단계별 모습(parentSkin이 있는 것)은 그림이 없어서 뺀다
        LoLChampionDetailData detail = LoLDataJsonParser.ParseData<LoLChampionDetailData>(request.downloadHandler.text)[championId];
        List<LoLChampionSkin> skins = detail.skins.FindAll(skin => skin.num != 0 && skin.parentSkin == 0);

        // 스킨을 섞고 앞에서부터 그림을 받아 본다. 그림이 없는 스킨이면 다음 스킨으로 넘어간다
        for (int i = skins.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (skins[i], skins[j]) = (skins[j], skins[i]);
        }

        for (int i = 0; i < skins.Count && i < MaxSkinTries; i++)
        {
            Texture2D texture = await LoLTextureDownloader.DownloadAsync($"https://ddragon.leagueoflegends.com/cdn/img/champion/loading/{championId}_{skins[i].num}.jpg");
            if (texture == null)
            {
                continue;
            }

            // 받는 사이 퀴즈가 바뀌지 않았을 때만 스킨 이름을 적는다
            if (playCount == _playCount)
            {
                _skinNames[index] = skins[i].name;
            }

            return texture;
        }

        return null;
    }

    private void StopTimer()
    {
        if (_timerRoutine != null)
        {
            StopCoroutine(_timerRoutine);
            _timerRoutine = null;
        }
    }

    private void ReleaseCurrentTexture()
    {
        _questionImage.texture = null;
        _questionImage.enabled = false;
        if (_currentTexture != null)
        {
            Destroy(_currentTexture);
            _currentTexture = null;
        }
    }

    // 미리 받던 그림을 더 쓰지 않으므로, 도착하면 지운다
    private async void DiscardNextTexture()
    {
        Task<Texture2D> task = _nextTextureTask;
        _nextTextureTask = null;
        if (task == null)
        {
            return;
        }

        Texture2D texture = await task;
        if (texture != null)
        {
            Destroy(texture);
        }
    }

    // 글자와 숫자만 남긴다. 띄어쓰기와 "B.F. 대검"의 마침표 같은 기호를 빼고 비교하려고 쓴다
    private static string LettersOnly(string text)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder(text.Length);
        foreach (char character in text)
        {
            if (char.IsLetterOrDigit(character))
            {
                builder.Append(character);
            }
        }

        return builder.ToString();
    }

    // 문제 하나. 챔피언이면 Id가 챔피언 ID, 아이템이면 아이템 ID다
    private readonly struct QuizQuestion
    {
        public QuizQuestion(string id, string answer, string imageUrl)
        {
            Id = id;
            Answer = answer;
            ImageUrl = imageUrl;
        }

        public string Id { get; }

        public string Answer { get; }

        public string ImageUrl { get; }
    }
}
