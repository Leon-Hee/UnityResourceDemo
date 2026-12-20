using UnityEngine;

public class PoolObject : MonoBehaviour
{
    public ObjectPool Owner { get; set; }  // 这个对象属于哪个池
    public bool InPool { get; set; }       // 当前是否在池内（待命状态）

    // 使用方只管调用 Release()，不需要知道池在哪
    public void Release()
    {
        if (Owner != null) Owner.Release(this);
        else Destroy(gameObject); // 不属于任何池，退化为普通销毁
    }
}
