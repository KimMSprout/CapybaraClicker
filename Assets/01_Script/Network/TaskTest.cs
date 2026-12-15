using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using Pointer = UnityEngine.InputSystem.Pointer;

public class TaskTest : MonoBehaviour
{
    public Transform Cube;

    private void Start()
    {
        // Debug.Log("1.주문 받기");
        // MakeCoffe();
        // Debug.Log("3.다음 손님 받기");

        Debug.Log("1.Welcome");
    }

    private void Update()
    {
        transform.Rotate(0, 0, 90f * Time.deltaTime);

        if (Pointer.current.press.wasPressedThisFrame)
        {
            StartCoroutine(MakeCoffeCoroutine());

            Debug.Log("3.완료!!");
        }

    }

    private void MakeCoffe()
    {
        long sum = 0;

        for (long i = 0; i < 10000000000; i++)
        {
            sum += i;

        }

        Debug.Log("2.커피가 완성됐습니다!!");
    }

    private IEnumerator MakeCoffeCoroutine()
    {
        long sum = 0;

        for (long i = 0; i < 1000; i++)
        {
            sum += i;
        }

        yield return new WaitForSeconds(2f);

        Debug.Log("2.커피가 완성됐습니다!!");

    }
}
