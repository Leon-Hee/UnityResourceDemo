using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DemoController : MonoBehaviour
{
    public Text statsText;

    private const string Path = "Prefabs/Cube";
    private GameObject _prefab;
    private ObjectPool _pool;
    private readonly List<PoolObject> _pooled = new();     // 池方式生成的
    private readonly List<GameObject> _classic = new();    // 传统方式生成的
    private int _classicCreated;                           // 传统方式累计 Instantiate 次数

    // 按钮 Load
    public void OnLoad()
    {
        ResourceManager.Instance.LoadPrefabAsync(Path, p =>
        {
            _prefab = p;
            if (_pool == null) _pool = new ObjectPool(p);
        });
    }

    // 按钮 Spawn 100
    public void OnSpawn()
    {
        if (_pool == null) { Debug.LogWarning("先点 Load"); return; }
        for (int i = 0; i < 100; i++)
            _pooled.Add(_pool.Get(Random.insideUnitSphere * 5f));
    }

    // 按钮 Release：同时回收两种方式的对象
    public void OnRelease()
    {
        foreach (var o in _pooled) o.Release();
        _pooled.Clear();
        foreach (var g in _classic) Destroy(g);
        _classic.Clear();
    }

    // 按钮 Clear Pool
    public void OnClearPool() => _pool?.Clear();

    // 按钮 Instantiate 100（对照组）
    public void OnClassicSpawn()
    {
        if (_prefab == null) { Debug.LogWarning("先点 Load"); return; }
        for (int i = 0; i < 100; i++)
        {
            _classic.Add(Instantiate(_prefab, Random.insideUnitSphere * 5f, Quaternion.identity));
            _classicCreated++;
        }
    }

    void Update()
    {
        var rm = ResourceManager.Instance;
        string poolInfo = _pool == null ? "池未创建"
            : $"池 创建={_pool.CreatedCount} 复用={_pool.ReuseCount} 活跃={_pool.ActiveCount} 池内={_pool.InPoolCount}";
        statsText.text =
            $"资源 加载={rm.LoadRequestCount} 缓存命中={rm.CacheHitCount}\n" +
            $"{poolInfo}\n" +
            $"传统方式 累计Instantiate={_classicCreated}";
    }
}