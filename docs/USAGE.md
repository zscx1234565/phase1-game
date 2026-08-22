# Phase 1 使用指南

## 快速开始

### 第一步：生成测试环境

1. 在 Unity Editor 中打开菜单：**守望灯塔 > Phase 1 Setup**
2. 在弹出的窗口中：
   - **现有单体塔 Prefab**：拖入 `Assets/Prefabs/ArrowTower.prefab`
   - **现有炮塔 Prefab**：拖入 `Assets/Prefabs/CannonTower.prefab`
   - **Run Seed**：保持默认值 `20260811`（或输入任意整数）
3. 点击 **"一键创建 Phase 1 Test"** 按钮
4. 等待进度条完成，系统会自动打开测试场景

### 第二步：验证配置

在同一个窗口中，点击 **"检查 Phase 1 配置"** 按钮，查看 Console 输出的验证结果：
- ✓ 绿色 PASS 表示该项配置正确
- ✗ 红色 ERROR 表示需要修复的问题

### 第三步：测试游戏流程

1. 确保 `Phase1EvolutionTest` 场景已打开
2. 点击 Unity Editor 的 **Play** 按钮
3. 按照以下流程测试：

#### 建造塔
- 点击地图上的灰色方块（固定 BuildSpot）
- 在弹出的建造菜单中选择一座塔
- 确认金币足够，塔会出现在该位置

#### 升级塔
- 点击已建造的塔
- 在右侧菜单中点击 **UPGRADE** 按钮
- 观察塔的等级和状态变化

#### 进化塔（核心验证流程）

**目标：将爆破炮进化为高级形态**

1. **建造爆破炮**（Bombard）并升级到 Lv.2
2. **观察进化选项**：右侧会显示"FUTURE FORMS (3 OF 4)"，展示三个可能的高级形态
3. **解锁条件**：每个形态都有解锁条件，需要满足后才能进化

##### 四种高级形态及解锁条件

| 高级形态 | 解锁条件 | 如何满足 |
|---------|---------|---------|
| **攻城重炮** (Siege Cannon) | 拥有 Lv.2 连弩机 | 建造并升级连弩机到 Lv.2 |
| **焚潮重炮** (Tideburn Cannon) | 拥有 Lv.2 牵引塔 | 建造并升级牵引塔到 Lv.2 |
| **蜂巢重炮** (Hive Cannon) | 拥有 3 个不同塔系 | 建造 3 种不同的基础塔 |
| **震荡重炮** (Shock Cannon) | 拥有 3 座机械塔 | 建造任意 3 座机械塔 |

4. **完成进化**：满足条件后，点击对应的进化按钮，爆破炮会被替换为高级形态

#### 出售塔
- 点击已建造的塔
- 在右侧菜单中点击 **SELL** 按钮
- 会返还 70% 的投资金币，建造点变为空闲

## 自动生成的内容

运行 Setup Wizard 后，会在以下位置生成内容：

```
Assets/GuardLighthouse/Phase1Generated/
├── Data/
│   ├── Professions/
│   │   └── Profession_Engineer.asset          # 工程师职业数据
│   └── Towers/
│       └── Engineer/
│           ├── Tower_Engineer_Ballista.asset  # 连弩机
│           ├── Tower_Engineer_Bombard.asset   # 爆破炮
│           ├── Tower_Engineer_Tractor.asset   # 牵引塔
│           ├── Tower_Engineer_SiegeCannon.asset      # 攻城重炮
│           ├── Tower_Engineer_TideburnCannon.asset   # 焚潮重炮
│           ├── Tower_Engineer_HiveCannon.asset       # 蜂巢重炮
│           └── Tower_Engineer_ShockCannon.asset      # 震荡重炮
├── Prefabs/
│   └── [7 个对应的塔 Prefab]
├── Materials/
│   ├── BuildSpot.mat                          # 建造点材质
│   └── TestRoad.mat                           # 测试道路材质
└── Scenes/
    └── Phase1EvolutionTest.unity              # 独立测试场景
```

## 重复运行

Setup Wizard 支持重复运行：
- **第一次运行**：创建所有数据、Prefab 和场景
- **后续运行**：更新现有内容，不会产生重复资产
- 可以安全地调整 Run Seed 并重新生成

## 验证清单

使用"检查 Phase 1 配置"功能会验证以下内容：

- [ ] 7 个 TowerData 资产存在且配置完整
- [ ] 职业引用了 3 个开局塔和全部 7 个塔
- [ ] 爆破炮的进化池包含 4 个高级形态
- [ ] 4 个高级形态各有 1 个进化条件
- [ ] 7 个塔 Prefab 存在且包含必要组件
- [ ] 测试场景存在且包含必要的运行时对象
- [ ] 场景中有 8 个固定 BuildSpot
- [ ] BuildMenuUI 和 TowerActionUI 的引用完整
- [ ] 不依赖已废弃的 TowerPlacementManager

## 常见问题

### Q: 点击建造点没有反应？
A: 检查以下内容：
- 场景中是否有 EventSystem 对象
- BuildMenuUI 是否正确配置
- Console 中是否有错误信息

### Q: 塔建造后不攻击？
A: 这是正常的。Phase 1 主要验证塔的成长和进化流程，源 Prefab 中的 TowerAttack 组件会被保留，但测试场景没有敌人生成系统。

### Q: 进化按钮显示但无法点击？
A: 进化条件未满足。查看按钮下方的条件说明，构建相应的塔群即可解锁。

### Q: 如何测试不同的随机结果？
A: 修改 Run Seed 值并重新运行 Setup Wizard，相同的 Seed 会产生相同的进化候选顺序。

## 下一步

Phase 1 验证通过后，可以考虑：
1. 将 Phase 1 系统整合到主场景
2. 添加更多职业和塔
3. 实现敌人生成和波次系统
4. 完善 UI 美术
5. 添加法阵和赐福系统

## 技术细节

### 金币系统桥接
Phase 1 系统可以同时兼容：
- 测试场景中的 `Phase1TestEconomy`（独立金币系统）
- 主场景中的 `GameManager.playerGold`（原有金币系统）

桥接代码会自动检测并使用可用的金币系统。

### 数据隔离
Phase 1 使用 `GuardLighthouse.Phase1` 命名空间，与全局命名空间中的原有代码隔离，避免冲突。

### 组件保留
生成的塔 Prefab 会保留源 Prefab 中的 TowerAttack 组件，确保与现有攻击系统和 BlessingSystem 兼容。
