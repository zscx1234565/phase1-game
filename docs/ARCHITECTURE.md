# 当前架构

## 架构目标

当前架构围绕四件事组织：职业数据隔离、固定建造点、跨塔条件统计、可复现进化选择。

```mermaid
flowchart LR
    ProfessionData["ProfessionData\n职业开局塔池"] --> RunContext["RunContext\n职业与 Run Seed"]
    RunContext --> BuildMenuUI["BuildMenuUI\n展示允许建造的塔"]
    BuildSpot["固定 BuildSpot"] --> BuildMenuUI
    BuildMenuUI --> BuildSpot
    BuildSpot --> TowerBase["TowerBase\n等级/进化/出售"]
    TowerData["TowerData\n塔配置与进化条件"] --> TowerBase
    TowerBase <--> TowerRegistry["TowerRegistry\n塔群统计与条件查询"]
    TowerActionUI["TowerActionUI\n升级/出售/进化"] --> TowerBase
    TowerBase --> TowerAttack["TowerAttack\n实际攻击"]
    BlessingSystem["BlessingSystem"] -.兼容.-> TowerAttack
```

## 运行时职责

### `ProfessionData`

- 表示职业配置。
- 持有职业身份信息和开局塔池。
- 当前已知职业为 `Profession_Engineer`。

### `TowerData`

- 表示塔的配置资产。
- 当前系统用它描述塔身份、Prefab、建造/升级信息、标签和进化选项。
- 进化条件可以引用其他塔或塔群统计，从而支持跨塔解锁。

### `RunContext`

- 持有本局职业和 Run Seed。
- 为职业塔池与受控随机提供运行上下文。

### `TowerRegistry`

- 记录当前已建造塔。
- 为进化条件提供塔数量、塔系、标签或指定塔等级等查询依据。
- 塔建造、替换、进化和出售后，注册状态必须保持一致。

### `BuildSpot`

- 表示场景中固定可建造位置。
- 持有当前塔或空闲状态。
- 是建造入口和进化后塔替换的落点。
- 当前建造流程不依赖自由坐标放置。

### `TowerBase`

- 表示场景中一座塔的成长状态。
- 负责初始化 `TowerData`、升级、成长瓶颈、进化和出售等流程。
- 与 `BuildSpot`、`TowerRegistry` 和 `TowerActionUI` 协作。

### `TowerAttack`

- 负责现有攻击行为。
- 现有单体塔和炮塔 Prefab 都包含该组件。
- Phase 1 自动化应复用它，不无故重写攻击系统。
- 现有实现会读取 `BlessingSystem` 的相关倍率，因此迁移时要保留兼容。

### `BuildMenuUI`

- 在选中空 `BuildSpot` 后展示当前职业允许建造的基础塔。
- 当前 UI 目标是测试可用和自动挂接，不是正式美术完成度。

### `TowerActionUI`

- 在选中已建造塔后提供升级、出售、取消和进化选择。
- 应显示成长状态、条件说明和三个受控随机进化按钮。

## Editor 自动化职责

当前初版入口脚本位于：

```text
Assets/GuardLighthouse/Phase1/Editor/Phase1SetupWizard.cs
```

目标菜单入口：

```text
守望灯塔/Phase 1 Setup
```

用户只提供：

- 现有单体塔 Prefab。
- 现有炮塔 Prefab。
- Run Seed（可使用工具默认值）。

工具负责：

- 创建或更新 `Profession_Engineer`。
- 创建或更新 3 个基础塔和 4 个高级形态的 `TowerData`。
- 写入标签、进化路线、权重与跨塔条件。
- 生成或更新塔 Prefab 包装/变体，同时保留现有 `TowerAttack`。
- 生成独立 `Phase1EvolutionTest` 场景。
- 创建 `RunContext`、`TowerRegistry`、固定 `BuildSpot` 和测试 UI。
- 自动连接 `BuildMenuUI`、`TowerActionUI` 及按钮文字引用。
- 提供只读配置检查并输出明确错误。

## 当前目录关系

### 原有主项目实现

```text
Assets/Scripts/
Assets/GameData/
Assets/Scenes/SampleScene.unity
```

### 隔离的 Phase 1 实现与生成物

```text
Assets/GuardLighthouse/Phase1/
Assets/GuardLighthouse/Phase1Generated/
```

生成的独立测试场景当前位于：

```text
Assets/GuardLighthouse/Phase1Generated/Scenes/Phase1EvolutionTest.unity
```

## 两套实现的边界

项目当前同时存在原有全局命名空间实现和 `GuardLighthouse.Phase1` 隔离实现。隔离实现适合保护主场景，但不能长期让两套数据都成为正式内容来源。

当前冻结原则：

- 不立即删除任一套实现。
- 不直接用生成器覆盖主场景。
- 先让独立测试场景通过自动校验和玩法验收。
- 正式整合前再明确唯一权威数据源，并制定迁移步骤。

## 兼容边界

- `GameManager`：原项目金币成员为 `playerGold`，并提供 `GetGold()`、`SpendGold()`、`AddGold()`。
- `BlessingSystem`：保留现有 `TowerAttack` 接入方式。
- `TowerPlacementManager`：历史代码可能仍在项目中，但当前检查没有发现它被主场景或 Phase 1 测试场景使用。
- TMP/uGUI：原主场景使用现有 UI 体系；测试 UI 可以简化，但必须自动连接引用。

## 禁止的架构回退

- 不把 `TowerPlacementManager` 重新接入主建造链。
- 不在运行时依赖人工填写的长数组来维持核心数据关系。
- 不把职业塔池合并为全局公共池。
- 不让测试场景反向修改主场景。
- 不因 Setup Wizard 方便而在每次运行时重复创建数据；生成行为应发生在 Editor 中并可重复执行。

