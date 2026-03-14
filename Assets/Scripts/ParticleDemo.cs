using UnityEngine;

/// <summary>
/// 演示粒子系统Particle System
/// </summary>
public class ParticleDemo : MonoBehaviour
{
    private ParticleSystem ps;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();

        // 播放控制
        ps.Play();
        ps.Stop();
        ps.Pause();
        ps.Clear();

        // 粒子碰撞
        var collision = ps.collision;
        collision.enabled = true;
        collision.type = ParticleSystemCollisionType.World;
    }

    void Update()
    {
        // 动态修改粒子属性
        if (Input.GetMouseButtonDown(0))
        {
            var emission = ps.emission;
            emission.rateOverTime = 100f;
        }
    }

    // 从代码创建粒子系统
    public static ParticleSystem CreateParticle(GameObject parent)
    {
        GameObject go = new GameObject("Particle");
        go.transform.SetParent(parent.transform);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.startLifetime = 2f;
        main.startSpeed = 5f;
        main.startSize = 0.5f;

        var emission = ps.emission;
        emission.rateOverTime = 20f;

        return ps;
    }
}
