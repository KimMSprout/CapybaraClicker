using UnityEngine;
using Pointer = UnityEngine.InputSystem.Pointer;
using System.Threading.Tasks;
using UnityEngine.Android;

public class TaskTest2 : MonoBehaviour
{
    public Transform Cube;

    private void Start()
    {
    }

    private async void Update()
    {
        Cube.Rotate(0, 0, 90f * Time.deltaTime);

        if (Pointer.current.press.wasReleasedThisFrame)
        {
            // Task : "현재 해야 할 작업(함수)"를 나타내는 클래스
            // Task : 반환값이 없는 작업
            // Task<T> : T를 반환하는 작업

            // Task<long> task1 = new Task<long>(MakeCoffe);
            // task1.Start(); // 실행을 비동기로 한다. -> 미래에 완료될 내용
            //
            // task1.ContinueWith((Task<long> t) =>
            // {
            //     Debug.Log(t.Result);
            // });

            long result = await Task.Run(MakeCoffe);

            // 테스크의 장점은 비동기 함수를 동기 함수처럼 쓸 수 있다.

            Debug.Log("3.완료!");
            Debug.Log(result);

            // Task의 장점
            // - 비동기를 동기처럼 실행할 수 있다.
            // - 결과값을 반환받을 수 있다.

            // 단점
            //- Task 실행 내부에서 MonoBehaviour를 건들면 안된다.
            // - 이유 : MonoBehaviour는 유니티의 메인 쓰레드에서 실행되는 생명주기 안에서
            // - 이벤트 루프 내에서만 안전하게 조작되도록 설계되었기 때문이다.
        }
    }

    private long MakeCoffe()
    {
        long sum = 0;

        for (long i = 0; i < 10000000000; i++)
        {
            sum += i;

        }

        Debug.Log("2.커피가 완성됐습니다!!");

        Cube.gameObject.SetActive(false);

        return sum;
    }
}
