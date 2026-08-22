# 当前代码状态

本文件基于 2026-08-16 对项目副本的只读检查。它描述“已经存在什么”，不代表所有内容都已完成 Unity 播放模式验收。

## 项目基础状态

### 已确定

- 项目使用 Unity `2022.3.62f3c1`。
- Build Settings 当前包含主场景 `Assets/Scenes/SampleScene.unity`。
- 项目资源的 `.meta` 文件检查未发现缺失。
- 项目内 `.meta` GUID 检查未发现重复。
- Assets 内 C# 文件通过独立语法解析检查；这不等同于 Unity Editor 的完整编译、序列化和播放模式测试。
- 当前项目副本没有发现 Git 仓库记录。

## 原有 Phase 1 相关运行代码

在 `Assets/Scripts` 中已经存在以下核心类型：

| 类型 | 当前已知职责 |
|---|---|
| `ProfessionData` | 职业信息和开局塔池 |
| `TowerData` | 塔配置、标签、升级与进化数据 |
| `RunContext` | 当前职业与 Run Seed |
| `TowerRegistry` | 当前塔群登记和进化条件查询 |
| `TowerBase` | 塔初始化、升级、瓶颈、进化、出售 |
| `TowerAttack` | 现有攻击逻辑及 `BlessingSystem` 倍率兼容 |
| `BuildSpot` | 固定建造点和当前塔占用状态 |
| `BuildMenuUI` | 空建造点上的三塔建造菜单 |
| `TowerActionUI` | 升级、出售、取消和三个进化选择 |

原有 `BuildMenuUI` 已明确采用固定 `BuildSpot`，不是自由摆塔。

## 原有场景和数据

### 主场景

`Assets/Scenes/SampleScene.unity` 当前已知包含：

- 8 个固定 `BuildSpot`。
- `RunContext`，引用原有 `Profession_Engineer`。
- `GameManager`、`RunManager`、`WaveManager`、`EnemySpawner`。
- `BuildMenuUI` 与 `TowerActionUI`。
- `BlessingSystem` / `BlessingManager`。
- 理智污染和法阵相关对象。

### 原有工程师数据

`Assets/GameData` 中已经存在：

- `Profession_Engineer`。
- 连弩机、爆破炮、牵引塔三个基础 `TowerData`。
- 攻城重炮、焚潮重炮、蜂巢重炮、震荡重炮四个高级 `TowerData`。
- 爆破炮的四条跨塔进化条件。

### 已知主场景引用问题

- `BuildMenuUI` 的第三个按钮文字引用为空；按钮可能仍存在，但牵引塔标签可能不显示。
- `TowerActionUI.statusText` 为空；成长瓶颈和状态说明可能无法显示。

这两项应由 Setup Wizard 或修复工具自动处理，不要求用户手工拖引用。

## 隔离 Phase 1 实现

项目中已有一套命名空间为 `GuardLighthouse.Phase1` 的隔离实现：

```text
Assets/GuardLighthouse/Phase1/
```

其中已有 Editor 工具：

```text
Assets/GuardLighthouse/Phase1/Editor/Phase1SetupWizard.cs
```

已有生成目录：

```text
Assets/GuardLighthouse/Phase1Generated/
```

生成目录当前包含：

- 一份生成的 `Profession_Engineer`。
- 3 个基础塔与 4 个高级形态的 `TowerData`。
- 7 个对应塔 Prefab。
- 测试用材质。
- 独立场景 `Scenes/Phase1EvolutionTest.unity`。
- 测试场景中的固定建造点、隔离的 `RunContext` / `TowerRegistry` 和测试 UI。

### 当前状态判断

Setup Wizard 和独立测试场景已有基础实现，并且此前已经解决过 `TowerData.Configure` 不存在和类型别名冲突等编译问题。当前不能因此认定全部自动化已经完成验收；下一步仍需以当前项目代码为准运行自动检查和完整玩法测试。

## 历史遗留

### `TowerPlacementManager`

`Assets/Scripts/TowerPlacementManager.cs` 仍存在。

当前静态检查没有发现主场景、原有塔 Prefab 或生成测试场景对它的脚本引用。它属于历史遗留候选，不是当前固定 `BuildSpot` 主流程。

处理规则：

- 不重新启用。
- 不因为文件存在就让新代码依赖它。
- 删除或归档前再次进行引用检查并准备恢复点。

## 已知兼容风险

### 金币桥接

隔离实现中的 `Phase1EconomyBridge` 当前识别 `Gold`、`CurrentGold` 等成员名，而原有 `GameManager` 使用 `playerGold`，并提供 `GetGold()`。

因此独立测试经济组件可以工作，但把隔离 UI 直接接入主场景前，需要补齐对原有金币 API 的兼容。

### `Phase1TestEconomy` 文件结构

`Phase1TestEconomy` 当前定义在 `Phase1EconomyBridge.cs` 内。现有测试场景已有对应序列化信息，但为了降低后续重导入或构建风险，建议在修改阶段将其拆到同名文件；此项尚未执行。

### 两套数据源

原有 `Assets/GameData` 与生成的 `Phase1Generated/Data` 同时存在同类职业和塔数据。测试隔离允许重复，但正式整合前必须选定唯一权威源，避免日后数值和条件不同步。

### 塔 ID 命名

原有部分高级塔使用 camelCase 片段，生成数据使用 snake_case。当前功能未因此被判定失效，但在引入存档或跨系统 ID 查询前需要统一策略。当前不自动改名。

### 测试场景与 BlessingSystem

生成塔保留现有 `TowerAttack`，因此保留了兼容入口；生成测试场景当前没有完整复现主场景的赐福系统，不能把它视为赐福兼容已验收。

## 冻结 / 待验证

- Unity Editor 内的完整编译结果。
- Wizard 重复运行是否完全幂等。
- 两个输入 Prefab 缺少必要组件时的错误提示。
- 四抽三在不同 Seed 下的复现。
- 跨塔条件在建造、升级、出售和进化后的刷新。
- BuildSpot 占用、释放与塔替换。
- 主场景 UI 空引用的自动修复。
- `BlessingSystem` 实际倍率在生成塔上的验证。

## 明确不做

- 不恢复自由摆塔。
- 不恢复每波商店。
- 不在当前阶段扩展全职业阵法。
- 不直接删除历史文件或覆盖主场景。

