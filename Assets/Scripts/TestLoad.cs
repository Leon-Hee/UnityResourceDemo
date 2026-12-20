using UnityEngine;

public class TestLoad : MonoBehaviour
{
    void Start()
    {
        // 连续请求 3 次同一个资源，模拟并发加载
        for (int i = 0; i < 3; i++)
            ResourceManager.Instance.LoadPrefabAsync("Prefabs/Cube",
                p => Debug.Log($"加载回调: {p.name}"));

        // 延迟一秒再请求一次，此时应该命中缓存
        Invoke(nameof(Again), 1f);
    }

    void Again()
    {
        ResourceManager.Instance.LoadPrefabAsync("Prefabs/Cube", p => { });
        var rm = ResourceManager.Instance;
        Debug.Log($"实际加载次数={rm.LoadRequestCount}, 缓存命中={rm.CacheHitCount}");
    }
}