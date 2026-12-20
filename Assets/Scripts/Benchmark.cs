using System;
using System.Collections;
using System.Diagnostics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using Debug = UnityEngine.Debug;

public class Benchmark : MonoBehaviour
{
    public DemoController demo;          // 拖 Managers 上的 DemoController

    const string Path = "Prefabs/Cube";
    const int Frames = 200;              // 每种方式跑 200 帧
    const int PerFrame = 100;            // 每帧生成 100 个

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B)) StartCoroutine(RunAll());
    }

    IEnumerator RunAll()
    {
        demo.enabled = false;            // 关掉统计面板刷新，避免污染 GC 数据
        GameObject prefab = null;
        ResourceManager.Instance.LoadPrefabAsync(Path, p => prefab = p);
        while (prefab == null) yield return null;

        // ---- 传统方式 ----
        var classic = new GameObject[PerFrame];
        yield return Measure("Classic", () =>
        {
            for (int i = 0; i < PerFrame; i++)
            {
                if (classic[i] != null) Destroy(classic[i]);
                classic[i] = Instantiate(prefab, UnityEngine.Random.insideUnitSphere * 5f, Quaternion.identity);
            }
        });
        foreach (var g in classic) if (g != null) Destroy(g);

        GC.Collect();                    // 两组之间清一次，避免上一组的垃圾影响下一组
        yield return new WaitForSeconds(1f);

        // ---- 对象池方式 ----
        var pool = new ObjectPool(prefab);
        var pooled = new PoolObject[PerFrame];
        yield return Measure("Pool", () =>
        {
            for (int i = 0; i < PerFrame; i++)
            {
                if (pooled[i] != null) pooled[i].Release();
                pooled[i] = pool.Get(UnityEngine.Random.insideUnitSphere * 5f);
            }
        });
        Debug.Log($"[Pool 统计] 创建={pool.CreatedCount} 复用={pool.ReuseCount}");
        demo.enabled = true;
    }

    IEnumerator Measure(string label, Action oneFrame)
    {
        using var gcRec = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        double totalMs = 0, maxMs = 0; long totalGc = 0; int n = 0;

        for (int f = 0; f < Frames; f++)
        {
            long gc0 = gcRec.CurrentValue;
            Profiler.BeginSample(label);     // 在 Profiler 时间线上打标记
            var sw = Stopwatch.StartNew();
            oneFrame();
            sw.Stop();
            Profiler.EndSample();
            long gc1 = gcRec.CurrentValue;

            if (f > 0)                       // 跳过第 0 帧：JIT 编译和首次分配的噪声
            {
                double ms = sw.Elapsed.TotalMilliseconds;
                totalMs += ms; maxMs = Math.Max(maxMs, ms);
                totalGc += gc1 - gc0; n++;
            }
            yield return null;               // 每帧一轮，模拟真实游戏的持续生成
        }
        Debug.Log($"[{label}] 平均={totalMs / n:F3}ms 最大={maxMs:F3}ms 平均GC={totalGc / n}B/帧");
    }
}