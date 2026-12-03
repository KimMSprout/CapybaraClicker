using System.Collections.Generic;
using Lean.Pool;
using UnityEngine;

// 파티클 이펙트를 LeanPool에서 꺼내 처음부터 재생하고, 재생 시간이 지나면 풀에 돌려주는 팩토리.
public static class EffectFactory
{
    // 프리팹마다 한 번 계산한 재생 시간을 기억해 둔다
    private static readonly Dictionary<ParticleSystem, float> Lifetimes = new Dictionary<ParticleSystem, float>();

    public static ParticleSystem Create(ParticleSystem prefab, Vector3 position, Quaternion rotation)
    {
        // 풀에서 꺼내거나 없으면 새로 만든다. 카피바라 연출에 끌려가지 않도록 부모는 두지 않는다
        ParticleSystem effect = LeanPool.Spawn(prefab, position, rotation);

        // 풀에 든 오브젝트를 Unity가 스스로 지우거나 끄지 않게 모든 파티클의 정지 동작을 없앤다
        foreach (ParticleSystem system in effect.GetComponentsInChildren<ParticleSystem>(true))
        {
            ParticleSystem.MainModule main = system.main;
            main.stopAction = ParticleSystemStopAction.None;
        }

        // 이전에 남은 입자를 지우고 자식까지 처음부터 재생한다
        effect.Clear(true);
        effect.Play(true);

        // 재생 시간이 지나면 풀에 돌려준다
        LeanPool.Despawn(effect, GetLifetime(prefab));
        return effect;
    }

    // 프리팹과 자식 파티클 중 가장 늦게 끝나는 시간을 구한다.
    private static float GetLifetime(ParticleSystem prefab)
    {
        // 이미 계산한 프리팹이면 기억해 둔 값을 쓴다
        if (Lifetimes.TryGetValue(prefab, out float cached))
        {
            return cached;
        }

        // 시작 지연 + 재생 시간 + 입자 수명이 가장 긴 값을 찾는다
        float lifetime = 0f;
        foreach (ParticleSystem system in prefab.GetComponentsInChildren<ParticleSystem>(true))
        {
            ParticleSystem.MainModule main = system.main;
            float end = main.startDelay.constantMax + main.duration + main.startLifetime.constantMax;
            lifetime = Mathf.Max(lifetime, end);
        }

        // 다음에 다시 쓰도록 기억한다
        Lifetimes[prefab] = lifetime;
        return lifetime;
    }
}
