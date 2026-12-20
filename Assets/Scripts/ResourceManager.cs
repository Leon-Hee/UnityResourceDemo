using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    // 已加载完成的资源缓存：path -> prefab
    private readonly Dictionary<string, GameObject> _cache = new();
    // 正在加载中的请求：path -> 等待这个资源的回调列表
    private readonly Dictionary<string, List<Action<GameObject>>> _pending = new();

    // 统计数据，后面面板要显示
    public int LoadRequestCount { get; private set; } // 真正发起的磁盘加载次数
    public int CacheHitCount { get; private set; }    // 命中缓存次数

    void Awake() => Instance = this;

    public void LoadPrefabAsync(string path, Action<GameObject> onLoaded)
    {
        // 1) 已缓存：直接回调，不再加载
        if (_cache.TryGetValue(path, out var cached))
        {
            CacheHitCount++;
            onLoaded?.Invoke(cached);
            return;
        }

        // 2) 正在加载：只登记回调，不重复发起加载
        if (_pending.TryGetValue(path, out var waiters))
        {
            waiters.Add(onLoaded);
            return;
        }

        // 3) 全新请求：登记回调并开始加载
        _pending[path] = new List<Action<GameObject>> { onLoaded };
        LoadRequestCount++;
        StartCoroutine(LoadRoutine(path));
    }

    private IEnumerator LoadRoutine(string path)
    {
        var request = Resources.LoadAsync<GameObject>(path);
        yield return request; // 每帧让出控制权，直到加载完成

        var prefab = request.asset as GameObject;
        if (prefab != null) _cache[path] = prefab;
        else Debug.LogError($"Load failed: {path}");

        var waiters = _pending[path];
        _pending.Remove(path);
        foreach (var cb in waiters) cb?.Invoke(prefab);
    }

    public void Unload(string path)
    {
        if (_cache.Remove(path))
            Resources.UnloadUnusedAssets(); // 缓存引用移除后，才可能真正释放
    }
}