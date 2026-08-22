# 下一任务：完成 Phase 1 一键搭建闭环

## 任务名称

**Phase 1 Setup Wizard + 独立进化测试场景 + 自动配置校验**

## 当前起点

项目已经存在 `Phase1SetupWizard.cs`、隔离运行代码和生成的 `Phase1EvolutionTest.unity` 初版。下一任务不是从零重新设计，而是基于当前项目完成加固、统一行为和验收。

## 目标结果

Unity 初学者只需要：

1. 打开菜单 `守望灯塔/Phase 1 Setup`。
2. 指定现有单体塔 Prefab。
3. 指定现有炮塔 Prefab。
4. 点击“一键创建 Phase 1 Test”。
5. 打开自动生成的独立测试场景并 Play。
6. 点击“检查 Phase 1 配置”，获得清楚的成功或错误列表。

用户不需要手工创建 ScriptableObject、填写数组、创建按钮、设置文字或连接运行对象。

## 必须完成的工作

### 1. 一键 Setup Wizard

- 保留菜单入口 `守望灯塔/Phase 1 Setup`。
- 输入项只保留现有单体塔 Prefab、现有炮塔 Prefab和必要的 Run Seed。
- 对输入 Prefab 做预检查，明确指出是否缺少现有 `TowerAttack` 或其他必需条件。
- 重复点击时采用创建或更新，不产生无穷重复资产或重复场景对象。
- 不修改或覆盖 `SampleScene.unity`。

### 2. 自动创建或更新数据

- `Profession_Engineer`。
- 基础塔：连弩机、爆破炮、牵引塔。
- 爆破炮高级形态：攻城重炮、焚潮重炮、蜂巢重炮、震荡重炮。
- 工程师开局塔池。
- 塔标签、Prefab 引用、进化成本/权重字段中已经确定的配置。
- 四条已确定的跨塔解锁条件。
- Run Seed 驱动的四抽三关系。

不要在本任务中发明新的塔技能或数值。

### 3. 独立测试场景

自动创建或更新：

```text
Assets/GuardLighthouse/Phase1Generated/Scenes/Phase1EvolutionTest.unity
```

场景至少包含：

- 固定 `BuildSpot`。
- `RunContext`。
- `TowerRegistry`。
- 测试经济来源或与现有 `GameManager` 的兼容桥。
- `BuildMenuUI`。
- `TowerActionUI`。
- 必需的 Canvas、EventSystem、按钮和文字。

场景目的只是验证塔成长闭环，不加入每波商店、自由摆塔或全职业阵法。

### 4. UI 自动挂接

- 三个建造按钮和各自文字。
- 塔名称、状态说明、升级、出售和取消按钮。
- 三个进化按钮及文字。
- 所有 Panel、Text/TMP_Text 和 Button 引用。
- 不要求用户在 Inspector 中手工拖引用。

### 5. 自动配置检查

检查按钮必须至少报告：

- 两个源 Prefab 是否存在。
- 必需脚本是否存在、能否解析。
- 职业是否引用三个基础塔。
- 七个 `TowerData` 是否齐全，ID 是否为空或重复。
- 七个塔 Prefab 是否齐全，是否保留 `TowerAttack`。
- 四条进化路线和条件是否正确连接。
- `RunContext`、`TowerRegistry`、测试经济对象是否存在且引用有效。
- 固定 `BuildSpot` 是否存在，是否错误地依赖 `TowerPlacementManager`。
- `BuildMenuUI`、`TowerActionUI` 及全部按钮文字引用是否为空。
- 独立测试场景是否存在。
- 是否意外修改或依赖主场景对象。

输出应使用逐项结果，例如：

```text
✓ Profession_Engineer 已连接 3 个开局塔
✓ 找到 8 个固定 BuildSpot
✗ TowerActionUI.statusText 未连接
✗ 炮塔 Prefab 缺少 TowerAttack
```

不能只抛出 `NullReferenceException`。

### 6. 当前兼容修复

- 让 `Phase1EconomyBridge` 识别原有 `GameManager.playerGold` 和 `GetGold()`。
- 保留 `SpendGold()` 与 `AddGold()` 兼容。
- 将 `Phase1TestEconomy` 拆到同名脚本文件，保持现有场景引用可迁移。
- 不重写现有 `TowerAttack`。
- 保留 `BlessingSystem` 兼容入口。
- 不让新代码调用 `TowerPlacementManager`。

## 验收场景

### A. 安装与重复运行

1. 选择两个有效 Prefab。
2. 点击一键创建。
3. 确认七个数据和七个生成 Prefab 存在。
4. 再点击一次。
5. 确认没有生成重复资产、重复 UI 或重复运行对象。

### B. 固定建造点

1. 点击空 `BuildSpot`。
2. 建造三个基础塔中的任意一座。
3. 确认建造发生在该固定位置。
4. 确认流程不创建自由摆塔预览，不调用 `TowerPlacementManager`。

### C. 爆破炮进化闭环

1. 建造并升级爆破炮。
2. 观察成长瓶颈和三个进化按钮。
3. 建造/升级连弩机，验证攻城重炮条件。
4. 建造/升级牵引塔，验证焚潮重炮条件。
5. 构成 3 个不同塔系，验证蜂巢重炮条件。
6. 构成 3 座机械塔，验证震荡重炮条件。
7. 完成一次进化，确认原 `BuildSpot` 被正确更新。

### D. 受控随机

1. 使用固定 Seed 运行两次，确认候选结果可复现。
2. 更换 Seed，确认候选允许变化。
3. 确认每次只显示三个未来，且条件说明正确。

### E. 注册表与出售

1. 建造、升级、进化和出售塔。
2. 每一步后检查 `TowerRegistry` 统计。
3. 确认出售释放固定建造点，并刷新其他塔的解锁状态。

## 完成定义

只有同时满足以下条件，才能把下一任务标记为完成：

- Unity Editor 无新增编译错误。
- Wizard 可以从两个源 Prefab 一键生成完整测试内容。
- Wizard 重复运行不会堆叠重复内容。
- 自动检查对正确配置全绿，对故意破坏的引用能给出明确错误。
- 独立场景完成至少一次爆破炮跨塔解锁和进化。
- 主场景没有被自动覆盖。
- 没有重新引入自由摆塔、每波商店或全职业阵法。
- 用户操作说明不要求复杂 Inspector 手工挂接。

## 本任务之外

- 正式 UI 美术。
- 完整数值平衡。
- 新职业。
- 全职业阵法。
- 存档系统。
- 删除所有历史代码。

这些内容没有被否定，但不是当前下一步，不能用来扩大本任务范围。

