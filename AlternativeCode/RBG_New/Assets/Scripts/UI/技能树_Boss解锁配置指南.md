# 技能树系统 - Boss解锁配置指南

## 📋 系统概述

完整的技能树系统，支持：
- ✅ Boss击败条件检查
- ✅ 前置技能依赖
- ✅ 技能点消耗
- ✅ 技能冲突管理
- ✅ 自动进度追踪

---

## 🗂️ 已创建的文件

```
Managers/
└── GameProgressManager.cs          // ✅ Boss击败进度管理器

UI/
├── UI_TreeNode.cs                  // ✅ 已更新：支持Boss解锁条件
└── UI_SkillToolTip.cs              // ✅ 已更新：显示Boss需求

Enemy/Bosses/
└── Boss.cs                         // ✅ 已更新：死亡时通知进度管理器
```

---

## 🎮 技能树设计

### Dash技能分支

```
Dash (初始解锁条件：击败Boss_Ghost)
├── Dash_DecreaseCooldown (减少冷却)
├── Dash_IncreaseDistance (增加距离)
└── Dash_Invincibility (无敌时间)
```

**解锁条件**：击败幽灵Boss (Boss_Ghost)

### Blade技能分支

```
Blade_Sharpness (锋利度，无Boss需求)
    ├── Blade_Ice (冰霜附魔，需要击败Boss_Ice)
    │   └── 按K键激活，持续10秒
    │
    └── Blade_Fire (火焰附魔，需要击败Boss_Golem)
        └── 按J键激活，持续10秒
```

**技能关系**：
- Blade_Sharpness：初始技能，无需Boss
- Blade_Ice：前置Sharpness，需要击败冰霜Boss
- Blade_Fire：前置Sharpness，需要击败石魔Boss
- Ice和Fire：无冲突，可同时拥有

---

## 🚀 Unity配置步骤

### 步骤1：创建GameProgressManager

1. 在场景中创建空GameObject：`GameProgressManager`
2. 添加`GameProgressManager`组件
3. 该对象会自动成为DontDestroyOnLoad

```
Hierarchy:
└── GameProgressManager (GameObject)
    └── GameProgressManager (Component)
```

### 步骤2：创建Skill_DataSO资源

#### Blade_Sharpness.asset
```
Create → Entity Setup → Skill Data

配置：
├─ Skill Name: "Blade Sharpness"
├─ Description: "永久提升攻击力"
├─ Skill Point Cost: 1
├─ Skill Type: Blade
└─ Upgrade Data:
    ├─ Upgrade Type: Blade_Sharpness
    └─ Cool Down: 0
```

#### Blade_Ice.asset
```
Create → Entity Setup → Skill Data

配置：
├─ Skill Name: "Blade Ice"
├─ Description: "解锁冰霜附魔，按K键激活"
├─ Skill Point Cost: 2
├─ Skill Type: Blade
└─ Upgrade Data:
    ├─ Upgrade Type: Blade_Ice
    └─ Cool Down: 0
```

#### Blade_Fire.asset
```
Create → Entity Setup → Skill Data

配置：
├─ Skill Name: "Blade Fire"
├─ Description: "解锁火焰附魔，按J键激活"
├─ Skill Point Cost: 2
├─ Skill Type: Blade
└─ Upgrade Data:
    ├─ Upgrade Type: Blade_Fire
    └─ Cool Down: 0
```

#### Dash技能SO（同理创建3个）
- Dash_DecreaseCooldown.asset
- Dash_IncreaseDistance.asset
- Dash_Invincibility.asset

### 步骤3：配置技能树UI

#### 3.1 创建技能节点

在UI_SkillTree下创建技能节点：

```
UI_SkillTree
├─ ParentNode_Dash
│   └── UI_TreeNode (Component)
│       ├─ Skill Data: Dash_DecreaseCooldown.asset
│       ├─ Needed Nodes: []
│       ├─ Conflict Nodes: []
│       ├─ Requires Boss Defeat: ✓ (自动设置)
│       └─ Required Boss Name: "Boss_Ghost" (自动设置)
│
└─ ParentNode_Blade
    ├─ UI_TreeNode_Sharpness
    │   ├─ Skill Data: Blade_Sharpness.asset
    │   ├─ Needed Nodes: []
    │   ├─ Requires Boss Defeat: ✗ (无需Boss)
    │   └─ Required Boss Name: "" (自动设置)
    │
    ├─ UI_TreeNode_Ice
    │   ├─ Skill Data: Blade_Ice.asset
    │   ├─ Needed Nodes: [UI_TreeNode_Sharpness]
    │   ├─ Requires Boss Defeat: ✓ (自动设置)
    │   └─ Required Boss Name: "Boss_Ice" (自动设置)
    │
    └─ UI_TreeNode_Fire
        ├─ Skill Data: Blade_Fire.asset
        ├─ Needed Nodes: [UI_TreeNode_Sharpness]
        ├─ Requires Boss Defeat: ✓ (自动设置)
        └─ Required Boss Name: "Boss_Golem" (自动设置)
```

#### 3.2 节点配置说明

**Needed Nodes**：前置技能节点
- 拖入必须先解锁的技能节点
- 例如：Blade_Ice需要先解锁Blade_Sharpness

**Conflict Nodes**：冲突技能节点
- 拖入互斥的技能节点
- Blade_Ice和Blade_Fire无冲突，留空

**Requires Boss Defeat** 和 **Required Boss Name**：
- 会根据Skill_DataSO的upgradeType自动设置
- 无需手动配置

### 步骤4：Player技能管理器配置

确保Player对象有正确的技能管理器：

```csharp
Player
├─ Player_SkillManager
│   ├─ dash: Skill_Dash
│   └─ blade: Skill_Blade_MultiUpgrade (推荐)
│
└─ SkillHolder (Empty GameObject)
    ├─ Skill_Dash
    └─ Skill_Blade_MultiUpgrade
```

---

## 💡 技能解锁逻辑

### 自动检测流程

```
1. Boss死亡
   ↓
2. Boss.Die() 调用
   ↓
3. GameProgressManager.MarkBossAsDefeated()
   ↓
4. 记录Boss击败状态
   ↓
5. 触发OnBossDefeated事件
   ↓
6. 玩家打开技能树UI
   ↓
7. UI_TreeNode.CanBeUnlocked() 检查
   ↓
8. GameProgressManager.IsBossDefeated() 查询
   ↓
9. 如果Boss已击败 → 可以解锁
   如果Boss未击败 → 显示红色提示
```

### Boss名称映射

| Boss类型 | bossName | 进度名称 | 显示名称 |
|---------|----------|---------|----------|
| GhostBoss | Ghost | Boss_Ghost | 幽灵Boss |
| IceBoss | Ice | Boss_Ice | 冰霜Boss |
| GolemBoss | Golem | Boss_Golem | 石魔Boss |

**注意**：Boss的`bossName`字段需要设置正确！

---

## 🔧 代码集成示例

### 示例1：手动标记Boss击败（测试用）

```csharp
// 在测试场景中
void TestUnlockSkills()
{
    if (GameProgressManager.Instance != null)
    {
        // 击败Ghost Boss解锁Dash
        GameProgressManager.Instance.MarkBossAsDefeated("Boss_Ghost");
        
        // 击败Ice Boss解锁Blade_Ice
        GameProgressManager.Instance.MarkBossAsDefeated("Boss_Ice");
        
        // 击败Golem Boss解锁Blade_Fire
        GameProgressManager.Instance.MarkBossAsDefeated("Boss_Golem");
    }
}
```

### 示例2：检查玩家进度

```csharp
public class SkillTreeOpener : MonoBehaviour
{
    public void OpenSkillTree()
    {
        if (GameProgressManager.Instance != null)
        {
            // 检查哪些Boss已击败
            if (GameProgressManager.Instance.IsBossDefeated("Boss_Ghost"))
            {
                Debug.Log("已击败幽灵Boss，Dash技能可解锁");
            }
            
            if (GameProgressManager.Instance.IsBossDefeated("Boss_Ice"))
            {
                Debug.Log("已击败冰霜Boss，Blade_Ice可解锁");
            }
            
            if (GameProgressManager.Instance.IsBossDefeated("Boss_Golem"))
            {
                Debug.Log("已击败石魔Boss，Blade_Fire可解锁");
            }
        }
        
        // 打开技能树UI
        UI.instance.ToggleSkillTreeUI();
    }
}
```

### 示例3：订阅Boss击败事件

```csharp
public class QuestSystem : MonoBehaviour
{
    void Start()
    {
        if (GameProgressManager.Instance != null)
        {
            // 订阅Boss击败事件
            GameProgressManager.Instance.OnBossDefeated += HandleBossDefeated;
        }
    }
    
    void HandleBossDefeated(string bossName)
    {
        Debug.Log($"Boss已击败: {bossName}");
        
        switch (bossName)
        {
            case "Boss_Ghost":
                ShowNotification("解锁了Dash技能！");
                break;
                
            case "Boss_Ice":
                ShowNotification("解锁了冰霜附魔！");
                break;
                
            case "Boss_Golem":
                ShowNotification("解锁了火焰附魔！");
                break;
        }
    }
    
    void OnDestroy()
    {
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.OnBossDefeated -= HandleBossDefeated;
        }
    }
}
```

---

## 🎨 UI显示效果

### 技能节点状态颜色

| 状态 | 颜色 | 说明 |
|------|------|------|
| 已解锁 | 白色 | 技能已学习 |
| 可解锁 | 浅灰 | 满足所有条件 |
| 锁定 | 深灰 | 不满足条件 |

### ToolTip显示内容

```
Blade Ice
解锁冰霜附魔，按K键激活

Requirement:
✓ 2 skill points        (绿色 - 已满足)
✓ Blade Sharpness      (绿色 - 已解锁)
✗ Defeat 冰霜Boss       (红色 - 未击败)
```

满足所有条件后：

```
Blade Ice
解锁冰霜附魔，按K键激活

Requirement:
✓ 2 skill points        (绿色)
✓ Blade Sharpness      (绿色)
✓ Defeat 冰霜Boss       (绿色)

[可点击解锁]
```

---

## 🐛 调试功能

### GameProgressManager调试菜单

在Inspector中右键GameProgressManager组件：

```
右键菜单：
├─ 调试：击败所有Boss    // 标记所有Boss为已击败
├─ 调试：重置所有进度    // 清空所有进度
└─ 调试：显示进度        // 在Console显示当前进度
```

### Boss调试功能

在Inspector中右键Boss组件：

```
右键菜单：
├─ 重置Boss状态         // 回到初始位置，恢复满血
├─ 复活Boss            // 重置并恢复
└─ 保护Boss不被销毁     // 设置DontDestroyOnLoad
```

### Console日志

系统会输出详细日志：

```
[GameProgressManager] 游戏进度管理器初始化完成
[Boss] Ghost 初始化完成，共有 2 个技能
[Boss] Ghost 已被击败！
[Boss] Ghost 击败进度已记录: Boss_Ghost
[GameProgressManager] Boss已击败: Boss_Ghost
[GameProgressManager] 技能已解锁: Dash
[UI_TreeNode] MultiUpgrade: Blade_Ice 已解锁
```

---

## ⚠️ 注意事项

### 1. Boss名称一致性

确保以下名称匹配：
- Boss组件的`bossName`字段
- GameProgressManager中注册的Boss名称
- UI_TreeNode的`requiredBossName`字段

### 2. 技能管理器

推荐使用`Skill_Blade_MultiUpgrade`：
- 支持同时拥有Sharpness、Ice、Fire
- 更符合技能树的设计逻辑

### 3. 场景持久化

GameProgressManager会在场景切换时保留：
- 使用DontDestroyOnLoad
- 单例模式确保唯一性

### 4. 技能解锁顺序

推荐解锁顺序：
1. Blade_Sharpness（立即可用）
2. 击败Boss_Ghost → 解锁Dash系列
3. 击败Boss_Ice → 解锁Blade_Ice
4. 击败Boss_Golem → 解锁Blade_Fire

---

## 📊 完整配置清单

### ✅ 必需步骤

- [ ] 创建GameProgressManager对象
- [ ] 创建所有Skill_DataSO资源
- [ ] 配置UI_TreeNode节点
- [ ] 设置前置技能依赖（Needed Nodes）
- [ ] 确认Boss名称正确
- [ ] Player添加Skill_Blade_MultiUpgrade
- [ ] 测试所有解锁流程

### 🎨 可选优化

- [ ] 添加Boss击败通知UI
- [ ] 添加技能解锁动画
- [ ] 添加音效反馈
- [ ] 添加进度保存/加载
- [ ] 添加成就系统

---

## 🎓 扩展建议

### 1. 添加新Boss和技能

```csharp
// 在GameProgressManager.InitializeBossStates()中
RegisterBoss("Boss_Dragon", false);

// 在GameProgressManager.GetRequiredBossName()中
case SkillUpgradeType.Blade_Lightning:
    return "Boss_Dragon";
```

### 2. 进度保存

```csharp
public void SaveProgress()
{
    foreach (var kvp in defeatedBosses_)
    {
        PlayerPrefs.SetInt($"Boss_{kvp.Key}", kvp.Value ? 1 : 0);
    }
    PlayerPrefs.Save();
}

public void LoadProgress()
{
    foreach (var key in defeatedBosses_.Keys.ToList())
    {
        int value = PlayerPrefs.GetInt($"Boss_{key}", 0);
        defeatedBosses_[key] = value == 1;
    }
}
```

### 3. 多条件解锁

```csharp
// 在UI_TreeNode中添加
public int requiredPlayerLevel = 0;

private bool CanBeUnlocked()
{
    // ...现有检查...
    
    // 检查玩家等级
    if (requiredPlayerLevel > 0)
    {
        if (PlayerLevel.Current < requiredPlayerLevel)
            return false;
    }
    
    return true;
}
```

---

## 🎉 总结

现在你有了一个完整的技能树系统！

**核心功能**：
- ✅ Boss击败进度追踪
- ✅ 技能解锁条件检查
- ✅ UI自动更新显示
- ✅ 多重依赖管理
- ✅ 完整的调试功能

**技能树设计**：
- ✅ Blade_Sharpness（无需Boss）
- ✅ Blade_Ice（需要Boss_Ice）
- ✅ Blade_Fire（需要Boss_Golem）
- ✅ Dash系列（需要Boss_Ghost）

按照配置步骤操作，即可完成技能树的完整配置！🚀
