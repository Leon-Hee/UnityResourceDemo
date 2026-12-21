# Unity 资源异步加载与对象池管理系统

一个用于演示 Unity 资源加载与对象复用的小型工程，并通过 Profiler 对比对象池优化前后的 GC 表现。

- Unity 版本：6000.4.6f1
- 渲染管线：Built-in
- 语言：C#

## 功能

- **ResourceManager**：基于 `Resources.LoadAsync` 的异步加载，Dictionary 缓存，并合并并发的重复请求
- **ObjectPool**：基于 Stack 的通用对象池，支持复用、回收、防重复回收、清空
- **PoolObject**：对象自带所属池引用，使用方只需调用 `Release()`
- **DemoController**：UI 面板，实时显示加载次数、缓存命中、池的创建/复用/活跃/待命数量
- **Benchmark**：按 B 键运行对照实验

## 工程结构

```
Assets/
├── Scripts/
│   ├── ResourceManager.cs
│   ├── ObjectPool.cs
│   ├── PoolObject.cs
│   ├── DemoController.cs
│   └── Benchmark.cs
├── Resources/Prefabs/Cube.prefab
└── Scenes/MainScene.unity
```

## 设计要点

1. **缓存 + 请求合并**：`_cache` 保存已加载资源，`_pending` 保存加载中的请求。加载未完成时再来相同请求，只登记回调，不重复加载。
2. **对象池**：回收时 `SetActive(false)` 而不是 `Destroy`，取出时重置状态后复用。
3. **防重复回收**：`PoolObject.InPool` 标记，避免同一对象被回收两次后被取出两次。

## 性能对比

测试方法：每帧生成 100 个 Cube，持续 200 帧，传统方式（Instantiate/Destroy）对比对象池。环境：Unity Editor，[Mac Pro M5]，Deep Profile 关闭。

| 指标 | Instantiate/Destroy | 对象池 |
|---|---|---|
| 平均 GC Alloc | 4045 B/帧 | 49 B/帧 |
| 平均耗时（Stopwatch） | 0.705 ms | 0.887 ms |
| 最大耗时（Stopwatch） | 0.828 ms | 1.220 ms |

Profiler 单帧验证：

![Classic](docs/profiler_classic.png)
![Pool](docs/profiler_pool.png)

## 结论与局限

- **GC 分配下降约 99%**，Profiler 单帧数据（3.9KB vs 40B）与代码统计一致。
- **CPU 耗时没有优势**，对象池组略慢。原因：
  1. `Stopwatch` 测不到 `Destroy`（延迟到帧末执行），传统组的耗时被低估
  2. 池对象每次要 `SetActive` 和调整层级，有额外开销
  3. 测试对象是简单 Cube，实例化本身很便宜，收益不明显
- 测试在 Editor 中进行，数值偏悲观，未做真机 / Development Build 复测
- 资源加载使用 `Resources`，生产环境应换成 Addressables

## 后续改进

- 换成 Addressables，支持引用计数与卸载
- 池支持预热和最大容量
- 用带脚本、粒子的复杂 Prefab 重测，验证对象池在重对象下的收益
- 增加 `OnSpawn / OnDespawn` 接口统一重置状态
