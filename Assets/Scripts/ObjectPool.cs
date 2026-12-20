using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    private readonly GameObject _prefab;
    private readonly Transform _root;
    private readonly Stack<PoolObject> _inactive = new();

    public int CreatedCount { get; private set; }  // 真正 Instantiate 的次数
    public int ReuseCount { get; private set; }    // 从池中复用的次数
    public int ActiveCount { get; private set; }   // 正在使用中的数量
    public int InPoolCount => _inactive.Count;     // 池内待命数量

    public ObjectPool(GameObject prefab)
    {
        _prefab = prefab;
        _root = new GameObject($"Pool_{prefab.name}").transform; // 所有待命对象收纳在这个节点下
    }

    public PoolObject Get(Vector3 position)
    {
        PoolObject obj;
        if (_inactive.Count > 0)
        {
            obj = _inactive.Pop();   // 池里有：直接复用，没有实例化开销
            ReuseCount++;
        }
        else
        {
            var go = Object.Instantiate(_prefab, _root); // 池空：才真正创建
            obj = go.GetComponent<PoolObject>();
            if (obj == null) obj = go.AddComponent<PoolObject>();
            obj.Owner = this;
            CreatedCount++;
        }

        obj.InPool = false;
        obj.transform.position = position;   // 复用对象必须重置状态
        obj.transform.rotation = Quaternion.identity;
        obj.gameObject.SetActive(true);
        ActiveCount++;
        return obj;
    }

    public void Release(PoolObject obj)
    {
        if (obj.InPool) return;              // 防重复回收
        obj.InPool = true;
        obj.gameObject.SetActive(false);     // 隐藏而不是销毁
        obj.transform.SetParent(_root);
        _inactive.Push(obj);
        ActiveCount--;
    }

    // 只销毁池内待命对象，使用中的对象不动
    public void Clear()
    {
        foreach (var obj in _inactive)
            if (obj != null) Object.Destroy(obj.gameObject);
        _inactive.Clear();
    }
}