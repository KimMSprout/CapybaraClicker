using Lean.Pool;

// 대미지 숫자를 LeanPool에서 꺼내 띄우고, 다 쓰면 풀에 돌려주는 팩토리.
public static class DamageFloaterFactory
{
    public static DamageFloater Create(DamageFloater prefab, ClickInfo clickInfo)
    {
        // 풀에서 꺼내거나 없으면 새로 만든다. 카피바라 연출에 끌려가지 않도록 부모는 두지 않는다
        DamageFloater floater = LeanPool.Spawn(prefab);

        // 맞은 정보로 숫자를 띄운다
        floater.Show(clickInfo);
        return floater;
    }

    public static void Release(DamageFloater floater)
    {
        // 다 쓴 숫자를 풀에 돌려준다
        LeanPool.Despawn(floater);
    }
}
