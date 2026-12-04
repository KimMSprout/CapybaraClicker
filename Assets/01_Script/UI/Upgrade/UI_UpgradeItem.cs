using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 한 칸. 레벨·이름·설명·비용을 그리고, 버튼을 누르면 재화를 써서 레벨을 올린다.
public class UI_UpgradeItem : MonoBehaviour
{
    private const string MaxLevelText = "MAX";

    [SerializeField] private UpgradeType _upgradeType;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUpgradeUseCase;

    private void Start()
    {
        _purchaseUpgradeUseCase = new PurchaseUpgradeUseCase();

        // 구매 버튼을 연결한다
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 레벨이 바뀌거나 재화가 바뀌면 다시 그린다
        UpgradeManager.Instance.OnUpgradeChanged += Refresh;
        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;

        // 시작 값을 한 번 그린다
        Refresh(UpgradeManager.Instance.Get(_upgradeType));
    }

    private void OnDestroy()
    {
        // 구매 버튼 연결을 끊는다
        _buyButton.onClick.RemoveListener(OnBuyButtonClicked);

        // 매니저가 남아 있을 때만 구독을 해제한다
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= Refresh;
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= OnCurrencyChanged;
        }
    }

    private void OnBuyButtonClicked()
    {
        // 최대 레벨이면 사지 않는다
        IReadOnlyUpgrade upgrade = UpgradeManager.Instance.Get(_upgradeType);
        if (upgrade.IsMaxLevel)
        {
            return;
        }

        // 비용을 낼 수 있을 때만 레벨을 올린다
        if (CurrencyManager.Instance.TrySpend(upgrade.Cost))
        {
            UpgradeManager.Instance.TryLevelUp(_upgradeType);
        }
    }

    private void OnCurrencyChanged()
    {
        // 잔액이 바뀌면 살 수 있는지가 달라지므로 다시 그린다
        Refresh(UpgradeManager.Instance.Get(_upgradeType));
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        // 다른 종류의 업그레이드가 바뀐 것이면 무시한다
        if (upgrade.Type != _upgradeType)
        {
            return;
        }

        // 레벨, 이름, 레벨당 효과를 적는다
        _levelText.text = $"Lv. {upgrade.Level}";
        _nameText.text = upgrade.Spec.Name;
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Spec.EffectPerLevel.ToFormattedString());

        // 최대 레벨이면 비용 대신 MAX를 적고 버튼을 막는다
        if (upgrade.IsMaxLevel)
        {
            _costText.text = MaxLevelText;
            _buyButton.interactable = false;
            return;
        }

        // 다음 레벨 비용을 적고, 잔액이 충분할 때만 버튼을 켠다
        Currency cost = upgrade.Cost;
        _costText.text = cost.ToFormattedString();
        _buyButton.interactable = _purchaseUpgradeUseCase.CanExcute(upgrade.Type);
    }

    private void OnBuyButtonClick()
    {
        Debug.Log("구매버튼 클릭");

        _purchaseUpgradeUseCase.Excute(_upgradeType);
        Currency cost = UpgradeManager.Instance.Get(_upgradeType).Cost;

        if (!CurrencyManager.Instance.TrySpend(cost))
        {
            Debug.Log("구매할 수 없다.. 돈이 부족하다..");
        }

        if (UpgradeManager.Instance.TryLevelUp(_upgradeType))
        {
            Debug.Log("업그레이드 완료!!");
        }
    }
}
