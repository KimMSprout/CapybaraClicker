using System.Collections.Generic;
using UnityEngine;

// 업그레이드 기획 값 목록을 담는 에셋. Create 메뉴로 만들어 07_Data에 둔다.
[CreateAssetMenu(fileName = "UpgradeSpecTable", menuName = "CapybaraClicker/Upgrade Spec Table")]
public class UpgradeSpecTableSO : ScriptableObject
{
    [SerializeField] private List<UpgradeSpec> _specs = new List<UpgradeSpec>();

    public IReadOnlyList<UpgradeSpec> Specs => _specs;
}
