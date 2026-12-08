using System;
using System.Drawing;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Clicker : MonoBehaviour
{
    private void Update()
    {


        // 누른 스크린 좌표로 클릭 처리
        Click();
    }

    // 스크린 좌표에 있는 카피바라를 때립니다
    public void Click()
    {
        Pointer pointer = Pointer.current;
        Vector2 screenPosition = pointer.position.ReadValue();

        // 이번 프레임에 누르지 않았으면 무시
        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }

        // 스크린 좌표계를 월드 좌표계로
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 월드 좌표에 겹친 콜라이더 찾기
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);

        // 맞은 콜라이더가 없으면 무시
        if (hitCollider == null)
        {
            return;
        }

        // 카피바라 확인 및 때리기. 피버 중에는 클릭 대미지에 피버 배율을 곱한다
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            double damage = UpgradeManager.Instance.ClickPower * FeverManager.Instance.DamageMultiplier;
            capybara.Hit(damage, worldPosition, ClickType.Manual);

            // 직접 클릭 하나를 피버 게이지에 센다
            FeverManager.Instance.AddClick();
        }
    }
}