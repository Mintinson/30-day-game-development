# Golem Boss - 石魔Boss

## 📁 文件结构

```
BossGolem/
├── GolemBoss.cs                           // Boss主类
├── GolemBoss_Health.cs                    // Boss血量管理（元素克制）
├── GolemSkill_TeleportBlastState.cs       // 技能1：瞬移爆炸
├── GolemSkill_RockThrowState.cs           // 技能2：飞石攻击
├── Golem_RockProjectile.cs                // 飞石投射物
├── GolemSkill_HealingShieldState.cs       // 技能3：原地回血
├── GolemSkill_SuperLaserState.cs          // 技能4：超级激光
├── GolemBoss_配置指南.md                   // Unity配置指南 ⭐
└── 开发完成总结.md                         // 开发总结文档 ⭐
```

## 🎮 Boss特性

### 基础特性
- ❌ **无法移动**：只能通过技能瞬移
- ⚔️ **普攻范围大**：攻击范围大，击飞，但频率慢

### 技能系统

#### 技能1：瞬移爆炸 💥
- **触发**：玩家靠近（3米内）
- **效果**：蓄力1.2秒后瞬移到远处（8米），原地产生爆炸
- **伤害**：30点范围伤害（3米）
- **冷却**：8秒

#### 技能2：飞石攻击 🪨
- **触发**：中等距离（4-8米）
- **效果**：发射飞石直线飞行，直到碰撞或达到最远距离（15米）
- **伤害**：25点直接伤害 + 流血（2秒，5伤害/秒）
- **冷却**：6秒

#### 技能3：原地回血 🛡️
- **触发**：血量低于50%
- **效果**：
  - 原地不动，缓慢回血（5%最大血量/秒）
  - 随机元素护盾（火/冰）
  - 免疫普通攻击
  - 需要使用克制元素攻击打破（累计100伤害）
- **持续**：8秒
- **冷却**：20秒

#### 技能4：超级激光 ⚡
- **触发**：任何时候（大招）
- **效果**：
  - 瞬移到战斗区域1/3位置
  - 蓄力2秒（玩家需躲到身后）
  - 向后2/3区域发射激光
  - 持续3秒，50伤害/秒 + 击退
- **冷却**：25秒

### 特殊机制
- 🛡️ **低血量强化**：血量低于30%时护甲提升50点

## 🚀 快速开始

### 1. 阅读配置指南
打开 `GolemBoss_配置指南.md` 获取详细的Unity配置步骤。

### 2. 准备预制体
需要创建以下预制体：
- 爆炸特效
- 飞石投射物（必须包含Golem_RockProjectile脚本）
- 护盾特效
- 激光特效

### 3. 创建Boss对象
1. 创建空GameObject命名为`Boss_Golem`
2. 添加必需组件（见配置指南）
3. 配置Rigidbody2D和Collider2D
4. 创建发射点子对象

### 4. 分配引用
在GolemBoss组件中：
- 分配所有预制体
- 分配发射点Transform
- 调整技能参数

### 5. 配置动画
创建Animator Controller并添加所需的Bool参数（见配置指南）

### 6. 测试
运行游戏，使用右键菜单测试各个技能。

## 📖 详细文档

- **配置指南**：`GolemBoss_配置指南.md` - Unity配置的完整步骤
- **开发总结**：`开发完成总结.md` - 技术实现和注意事项

## ⚙️ 关键参数

```
建议参数配置：
├─ Boss Detection Range: 10.0
├─ Boss Battle Area Radius: 20.0
├─ Battle Move Speed: 0 (不能移动)
├─ Attack Distance: 3.0
├─ Teleport Distance: 8.0
├─ Explosion Range: 3.0
├─ Rock Max Distance: 15.0
├─ Healing Trigger: 50% HP
└─ Low Health Threshold: 30% HP
```

## 🐛 常见问题

### Boss不攻击？
- 检查PlayerCheck位置和Layer Mask
- 确认Boss Detection Range足够大

### 技能不触发？
- 查看Console日志了解触发条件
- 调整Global Skill Interval

### 护盾无效？
- 确认使用GolemBoss_Health
- 检查元素类型获取逻辑

### 激光不造成伤害？
- 确保激光预制体有BoxCollider2D (IsTrigger)
- 调整Collider大小

## 🎨 自定义

### 添加新技能
1. 创建新的技能状态类继承EnemySkillState
2. 在`GolemBoss.InitializeBossSkills()`中添加

### 修改元素克制
在`GolemBoss.IsElementCountering()`中修改克制关系

### 调整血量阶段
重写`OnMidHealthReaction()`和`OnLowHealthReaction()`

## 📊 代码统计

- **总文件数**：9个（7个脚本 + 2个文档）
- **总代码量**：约2200+行
- **文档注释**：完整的XML注释
- **编译状态**：✅ 通过

## 🎯 后续TODO

- [ ] 创建预制体
- [ ] 配置动画控制器
- [ ] 创建GolemStats ScriptableObject
- [ ] 添加音效
- [ ] 添加更多视觉特效
- [ ] 平衡性测试

## 📞 需要帮助？

1. 查看 `GolemBoss_配置指南.md`
2. 查看 `开发完成总结.md`
3. 检查Console日志
4. 使用Scene视图Gizmos
5. 参考GhostBoss和IceBoss

---

**祝你游戏开发顺利！** 🚀
