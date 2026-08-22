# 《守望灯塔》AI 接手入口

本文档包用于让新的 AI 或开发者在不重走旧路的前提下接手当前 Unity 项目。

## 先记住的结论

### 已确定

- 当前阶段是 **Phase 1：验证塔成长与进化闭环**。
- 当前职业是 `Profession_Engineer`（守灯工程师）。职业拥有自己的开局塔池，不把所有职业的塔混进同一个公共池。
- Phase 1 的三座基础塔是：连弩机、爆破炮、牵引塔。
- 爆破炮拥有四个高级形态：攻城重炮、焚潮重炮、蜂巢重炮、震荡重炮。
- 高级形态不是只由当前塔单独升级获得；部分路线由其他塔、塔数量或塔系构成解锁，核心设计是“塔生态跨塔解锁”。
- 进化采用带 Run Seed 的受控随机；当前目标关系是四条高级路线中抽取三个可展示的未来，而不是完全无规则随机。
- 建造使用场景内固定 `BuildSpot`。点击空建造点，再通过建造 UI 选择塔。
- 当前开发模式是“最少手工挂接”：由 Unity Editor Setup Wizard 创建或更新数据、Prefab、测试 UI、运行对象和独立测试场景。
- 独立测试场景用于验证 Phase 1，不直接改造现有主场景。
- 面向 Unity 初学者：能由工具生成、连接和检查的内容，不要求用户手工填写数组、拖大量引用或搭复杂 UI。

### 冻结 / 待验证

- 法阵、完整职业扩展和正式美术 UI 不属于当前 Phase 1 的优先范围。
- Setup Wizard 与 `Phase1EvolutionTest` 已有基础实现，但仍需针对当前项目完成兼容加固和自动校验闭环。
- 四抽三的具体边界行为、跨塔条件刷新、升级/出售后的状态更新，需要在独立测试场景中逐项验证。
- `BlessingSystem` 兼容结构已经保留，但独立测试场景目前不等于已经完整验证赐福效果。
- 正式场景应采用哪套 Phase 1 运行代码和数据作为唯一权威源，需要在整合前明确；当前项目内存在原有系统和隔离测试系统两套实现。

### 已放弃 / 不要重新启用

- 不要恢复自由摆塔或鼠标跟随式摆塔。
- 不要让 `TowerPlacementManager` 再次成为建造主流程。
- 不要恢复“每波商店刷新塔”的旧方向。
- 不要在 Phase 1 扩展“全职业阵法”或把全部职业、全部塔混在一起。
- 不要为了测试玩法要求初学者手工创建大量 ScriptableObject、设置数组元素或逐个连接 UI 引用。
- 不要直接在主场景上进行高风险自动改造；先在独立测试场景验证。

## 推荐阅读顺序

1. [docs/GAME_DESIGN.md](docs/GAME_DESIGN.md)：理解 Phase 1 要验证的玩法。
2. [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)：理解当前代码、数据和场景如何协作。
3. [docs/DECISIONS.md](docs/DECISIONS.md)：了解已经作出的决定，以及哪些旧方向禁止回退。
4. [docs/CURRENT_STATE.md](docs/CURRENT_STATE.md)：了解实际项目中已经存在的内容和已知风险。
5. [docs/NEXT_TASK.md](docs/NEXT_TASK.md)：只执行当前下一项工作。

## AI 接手规则

1. 修改前先读取上述全部文档，并检查当前项目，不根据文件名猜测实现。
2. 保持固定 `BuildSpot` 流程和职业数据隔离。
3. 不扩大 Phase 1 范围；发现法阵、自由摆塔等历史代码时先标记，不擅自重新接入。
4. 优先自动生成、自动挂接、自动检查；操作说明只保留少量清晰步骤。
5. 不覆盖主场景。生成内容必须放在独立目录和独立测试场景中。
6. 保留对现有 `TowerAttack` 和 `BlessingSystem` 的兼容，避免无关战斗系统重写。
7. 任何迁移或删除前先查找场景、Prefab 和数据引用；历史代码存在不代表仍在使用。
8. 区分“脚本存在”“已生成”“已经在 Unity 中完整验收”三种状态，不把它们混写。

## 当前项目位置

已检查的项目副本位于：

```text
d:\unity\unity projcet\TestTD
```

这一路径是当前环境信息，不应被写死进运行时代码。

## 最近更新（2026-08-16）

### 已完成的兼容性修复

1. **金币桥接兼容**
   - 在 `Phase1EconomyBridge.cs` 的 `GoldMemberNames` 中添加了 `playerGold`
   - 新增 `GoldMethodNames` 数组支持 `GetGold()` 等方法
   - 添加 `TryReadIntFromMethod` 辅助方法，支持通过反射调用方法读取金币值
   - 现在可以正确识别 `GameManager.playerGold` 和 `GameManager.GetGold()`

2. **文件结构优化**
   - 将 `Phase1TestEconomy` 从 `Phase1EconomyBridge.cs` 拆分到独立文件
   - 新文件位置：`Assets/GuardLighthouse/Phase1/Runtime/Phase1TestEconomy.cs`
   - 保持了现有场景引用的兼容性

3. **文档完善**
   - 创建了 `docs/USAGE.md` 使用指南，包含：
     - 快速开始步骤
     - 详细的测试流程
     - 四种进化形态的解锁条件说明
     - 常见问题解答
     - 技术细节说明

### 当前状态

Phase 1 Setup Wizard 和验证系统已经基本完成，具备以下能力：
- ✅ 一键生成完整测试环境
- ✅ 自动配置数据和 Prefab
- ✅ 自动创建和连接 UI
- ✅ 兼容原有 GameManager 的金币系统
- ✅ 兼容原有 TowerAttack 和 BlessingSystem
- ✅ 提供详细的配置验证报告

### 待验证项

根据 `docs/NEXT_TASK.md`，以下验收场景需要在 Unity Editor 中实际测试：
- [ ] A. 安装与重复运行（验证幂等性）
- [ ] B. 固定建造点流程
- [ ] C. 爆破炮进化闭环（四条跨塔解锁路线）
- [ ] D. 受控随机（Seed 复现）
- [ ] E. 注册表与出售（状态一致性）

这些测试需要在 Unity Editor 的 Play 模式下完成。

