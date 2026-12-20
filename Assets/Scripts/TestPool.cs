using System.Collections.Generic;
using UnityEngine;

public class TestPool : MonoBehaviour
{
    void Start()
    {
        ResourceManager.Instance.LoadPrefabAsync("Prefabs/Cube", prefab =>
        {
            var pool = new ObjectPool(prefab);
            var list = new List<PoolObject>();

            // 第一轮：池是空的，应全部新建
            for (int i = 0; i < 100; i++)
                list.Add(pool.Get(Random.insideUnitSphere * 5f));
            Debug.Log($"[第一轮] 创建={pool.CreatedCount}, 复用={pool.ReuseCount}, 活跃={pool.ActiveCount}, 池内={pool.InPoolCount}");

            // 全部回收
            foreach (var o in list) o.Release();
            list[0].Release(); // 故意重复回收，验证防护
            Debug.Log($"[回收后] 活跃={pool.ActiveCount}, 池内={pool.InPoolCount}");

            // 第二轮：应全部复用
            list.Clear();
            for (int i = 0; i < 100; i++)
                list.Add(pool.Get(Random.insideUnitSphere * 5f));
            Debug.Log($"[第二轮] 创建={pool.CreatedCount}, 复用={pool.ReuseCount}, 活跃={pool.ActiveCount}, 池内={pool.InPoolCount}");
        });
    }
}