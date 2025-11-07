# Golem Boss Unity配置指南

## 📋 目录
1. [Boss对象配置](#boss对象配置)
2. [预制体准备](#预制体准备)
3. [动画控制器配置](#动画控制器配置)
4. [碰撞和检测配置](#碰撞和检测配置)
5. [参数调整建议](#参数调整建议)
6. [测试和调试](#测试和调试)

---

## 1. Boss对象配置

### 1.1 创建Boss对象

1. **创建GameObject**
   - 在Hierarchy中右键 → Create Empty
   - 命名为 `Boss_Golem`
   - 设置Position为Boss初始位置

2. **添加核心组件**
   ```
   必需组件：
   ├─ GolemBoss (脚本)
   ├─ GolemBoss_Health (脚本) 
   ├─ Entity_Stats (脚本)
   ├─ Entity_Combat (脚本)
   ├─ Entity_VFX (脚本)
   ├─ EntitySoundManager (脚本)
   ├─ Rigidbody2D
   ├─ BoxCollider2D (或其他Collider2D)
   └─ Animator
   ```

### 1.2 Rigidbody2D配置

```
Body Type: Dynamic
Material: None
Simulated: ✓
Use Auto Mass: ✓
Gravity Scale: 3.0
Collision Detection: Continuous
Sleeping Mode: Never Sleep
Interpolate: Interpolate
Constraints:
  - Freeze Rotation Z: ✓
```

### 1.3 Collider2D配置

```
BoxCollider2D:
  Size: (1.5, 2.0) // 根据Boss大小调整
  Offset: (0, 0)
  Is Trigger: ✗
```

---

## 2. 预制体准备

### 2.1 必需的预制体

创建以下预制体并分配到GolemBoss组件：

#### **爆炸特效 (Explosion Effect)**
- 路径：`Prefabs/VFX/GolemExplosion`
- 包含组件：
  - ParticleSystem（爆炸粒子）
  - AudioSource（爆炸音效）
  - VFX_AutoController（自动销毁）

#### **飞石投射物 (Rock Projectile)**
- 路径：`Prefabs/Projectiles/GolemRock`
- 包含组件：
  - Golem_RockProjectile（脚本）
  - Rigidbody2D
  - CircleCollider2D (IsTrigger = true)
  - SpriteRenderer
- Layer设置为：`EnemyProjectile`

#### **防御护盾特效 (Shield Effect)**
- 路径：`Prefabs/VFX/GolemShield`
- 包含组件：
  - SpriteRenderer（护盾图片）
  - Animator（护盾动画，可选）
  - ParticleSystem（护盾粒子，可选）
- 建议：使用半透明Sprite，根据元素类型改变颜色

#### **超级激光特效 (Laser Effect)**
- 路径：`Prefabs/VFX/GolemLaser`
- 包含组件：
  - SpriteRenderer 或 LineRenderer（激光视觉）
  - BoxCollider2D (IsTrigger = true)
  - ParticleSystem（激光粒子）
  - AudioSource（激光音效）

### 2.2 发射点设置

在Boss对象下创建子对象：

```
Boss_Golem
├─ RockFirePoint (Empty GameObject)
│   └─ Position: (1.0, 0.5, 0) // Boss前方
└─ LaserFirePoint (Empty GameObject)
    └─ Position: (0.5, 0, 0) // Boss中心略靠前
```

---

## 3. 动画控制器配置

### 3.1 动画参数

在Animator Controller中添加以下Bool参数：

```
参数名                      | 类型  | 用途
---------------------------|------|------------------
isIdle                    | Bool | 守卫/待机状态
isChasing                 | Bool | 追击状态
isReturning               | Bool | 回归状态
isAttack                  | Bool | 普通攻击
isDead                    | Bool | 死亡状态
isStunned                 | Bool | 眩晕状态
isUsingTeleportBlast      | Bool | 技能1：瞬移爆炸
isUsingRockThrow          | Bool | 技能2：飞石攻击
isUsingHealingShield      | Bool | 技能3：原地回血
isUsingSuperLaser         | Bool | 技能4：超级激光
```

### 3.2 动画状态机设置

```
Idle (守卫) ──┬──> Attack (普攻)
              │
              ├──> TeleportBlast (瞬移爆炸)
              │
              ├──> RockThrow (飞石攻击)
              │
              ├──> HealingShield (回血护盾)
              │
              ├──> SuperLaser (超级激光)
              │
              └──> Death (死亡)

所有技能状态完成后 → Idle
```

### 3.3 动画事件（可选）

在动画关键帧添加事件：

- **TeleportBlast动画**：在瞬移瞬间调用 `OnSkillAnimationEvent()`
- **RockThrow动画**：在发射瞬间调用 `OnSkillAnimationEvent()`
- **HealingShield动画**：在护盾激活瞬间调用 `OnSkillAnimationEvent()`
- **SuperLaser动画**：在激光发射瞬间调用 `OnSkillAnimationEvent()`

---

## 4. 碰撞和检测配置

### 4.1 Layer设置

```
Boss_Golem对象：
  Layer: Enemy

子对象Layer：
  RockFirePoint: Ignore Raycast
  LaserFirePoint: Ignore Raycast
```

### 4.2 Layer碰撞矩阵

在 `Edit → Project Settings → Physics 2D` 中配置：

```
                Player | Enemy | EnemyProjectile | Ground | Wall
Player            ✓   |   ✓   |       ✓        |   ✓   |  ✓
Enemy             ✓   |   ✗   |       ✗        |   ✓   |  ✓
EnemyProjectile   ✓   |   ✗   |       ✗        |   ✓   |  ✓
Ground            ✓   |   ✓   |       ✓        |   ✗   |  ✗
Wall              ✓   |   ✓   |       ✓        |   ✗   |  ✗
```

### 4.3 Boss检测点配置

在Boss对象下创建检测点：

```
Boss_Golem
├─ GroundCheck (Empty)
│   └─ Position: (0, -1.0, 0) // Boss底部
├─ PlayerCheck (Empty)
│   └─ Position: (1.0, 0, 0) // Boss前方
└─ WallCheck (Empty)
    └─ Position: (0.8, 0, 0) // 靠近前方
```

将这些Transform分配到GolemBoss对应字段。

---

## 5. 参数调整建议

### 5.1 GolemBoss组件参数

#### **基础配置**
```
Boss Name: Golem
Boss Detection Range: 10.0
Boss Battle Area Radius: 20.0
Battle Move Speed: 0 (Golem不能移动)
Attack Distance: 3.0
Global Skill Interval: 2.0
```

#### **技能1 - 瞬移爆炸**
```
Teleport Distance: 8.0
Explosion Range: 3.0
Explosion Damage: 30.0
Teleport Charge Time: 1.2
Teleport Cooldown: 8.0
Teleport Trigger Distance: 3.0
Explosion Effect Prefab: [拖入预制体]
```

#### **技能2 - 飞石攻击**
```
Rock Projectile Prefab: [拖入预制体]
Rock Fire Point: [拖入子对象]
Rock Damage: 25.0
Bleed Duration: 2.0
Bleed Damage Per Second: 5.0
Rock Speed: 10.0
Rock Max Distance: 15.0
Rock Throw Cooldown: 6.0
```

#### **技能3 - 原地回血**
```
Healing Trigger Threshold: 0.5 (50%血量)
Healing Duration: 8.0
Healing Per Second: 0.05 (5%/秒)
Healing Cooldown: 20.0
Shield Break Threshold: 100.0
Shield Effect Prefab: [拖入预制体]
```

#### **技能4 - 超级激光**
```
Laser Charge Time: 2.0
Laser Duration: 3.0
Laser Damage Per Second: 50.0
Laser Knockback Force: 10.0
Laser Cooldown: 25.0
Laser Effect Prefab: [拖入预制体]
Laser Fire Point: [拖入子对象]
```

#### **低血量强化**
```
Low Health Threshold: 0.3 (30%血量)
Armor Boost Amount: 50.0
```

### 5.2 Entity_Stats配置

创建Scriptable Object: `GolemStats`

```
基础属性：
  Max Health: 500
  Health Regeneration: 0
  
主属性：
  Strength: 50
  Agility: 5
  Intelligence: 10
  Vitality: 80
  
攻击属性：
  Attack Power: 40
  Attack Speed Multiplier: 0.5 (攻击慢)
  Critical Chance: 0
  Critical Damage: 0
  Armor Penetration: 20
  Element Type: None
  
防御属性：
  Armor: 30
  Magic Resist: 0.2
  Evasion: 0
  Fire Resist: 0
  Ice Resist: 0
```

将此SO分配到GolemBoss的`Default Stat Setup`字段。

---

## 6. 测试和调试

### 6.1 Scene视图调试

运行游戏后，在Scene视图中可以看到：

- **黄色圆圈**：Boss检测范围
- **蓝色圆圈**：Boss战斗区域
- **红色圆圈**：瞬移触发距离
- **橙色圆圈**：爆炸范围
- **青色圆圈**：瞬移距离
- **黄色线条**：飞石最大距离

### 6.2 调试功能

在Inspector中右键GolemBoss组件可以使用：

- **测试瞬移爆炸**：立即在Boss位置产生爆炸
- **测试发射飞石**：立即发射一个飞石
- **激活低血量强化**：强制激活护甲增强

### 6.3 常见问题排查

#### **Boss不攻击玩家**
- 检查`Player Check`位置是否正确
- 检查`What Is Player` Layer Mask是否包含Player层
- 检查Boss Detection Range是否足够大

#### **技能不触发**
- 查看Console日志，确认技能触发条件
- 检查技能冷却时间是否合理
- 确认Global Skill Interval不会太长

#### **飞石不造成伤害**
- 检查飞石预制体的Layer是否为`EnemyProjectile`
- 确认飞石Collider是Trigger
- 检查飞石与Player的碰撞矩阵

#### **护盾免疫不工作**
- 确认使用的是`GolemBoss_Health`而不是`Boss_Health`
- 检查玩家攻击是否有元素类型
- 查看护盾状态日志

#### **激光不造成伤害**
- 检查激光特效预制体是否有BoxCollider2D
- 确认激光Collider的Size足够大
- 检查激光的Layer设置

---

## 7. 完整配置清单

### ✅ 必需步骤

- [ ] 创建Boss GameObject并添加所有必需组件
- [ ] 配置Rigidbody2D和Collider2D
- [ ] 创建爆炸特效预制体
- [ ] 创建飞石投射物预制体
- [ ] 创建护盾特效预制体
- [ ] 创建激光特效预制体
- [ ] 设置RockFirePoint子对象
- [ ] 设置LaserFirePoint子对象
- [ ] 配置Animator Controller
- [ ] 创建并配置GolemStats SO
- [ ] 设置Layer和碰撞矩阵
- [ ] 配置所有检测点
- [ ] 分配所有预制体引用
- [ ] 调整技能参数
- [ ] 测试所有技能

### 🎨 可选优化

- [ ] 添加技能蓄力特效
- [ ] 添加护盾颜色变化效果
- [ ] 添加低血量视觉变化
- [ ] 添加技能音效
- [ ] 添加Boss UI血条
- [ ] 添加Boss进入战斗的开场动画
- [ ] 添加Boss死亡的特殊效果

---

## 8. 性能优化建议

### 8.1 粒子系统优化
- 限制最大粒子数：50-100
- 使用简单的材质球
- 启用粒子系统的Auto Random Seed

### 8.2 碰撞检测优化
- 使用最小必要的Collider大小
- 激光使用BoxCollider2D而不是多个CircleCollider2D
- 飞石销毁后及时清理

### 8.3 代码优化
- 技能使用Object Pool管理特效实例
- 减少频繁的GetComponent调用
- 使用缓存的Transform引用

---

## 9. 进阶自定义

### 9.1 添加新技能

1. 在`BossGolem`文件夹下创建新技能脚本
2. 继承`EnemySkillState`
3. 实现`SatisfyConditions()`和状态逻辑
4. 在`GolemBoss.InitializeBossSkills()`中添加

### 9.2 修改元素克制关系

在`GolemBoss.IsElementCountering()`中修改：

```csharp
public bool IsElementCountering(ElementType attackElement, ElementType shieldElement)
{
    // 添加新的克制关系
    if (shieldElement == ElementType.Lightning && attackElement == ElementType.Water)
        return true;
        
    // 原有的关系
    if (shieldElement == ElementType.Fire && attackElement == ElementType.Ice)
        return true;
    if (shieldElement == ElementType.Ice && attackElement == ElementType.Fire)
        return true;
        
    return false;
}
```

### 9.3 自定义血量阶段

重写`OnMidHealthReaction()`和`OnLowHealthReaction()`：

```csharp
public override void OnMidHealthReaction()
{
    base.OnMidHealthReaction();
    
    // 例如：减少技能冷却
    globalSkillInterval *= 0.8f;
    
    Debug.Log($"[GolemBoss] 进入愤怒阶段！");
}
```

---

## 10. 示例配置截图说明

由于这是代码文档，实际配置时建议：

1. **截图保存**：配置完成后截图保存Inspector设置
2. **创建预设**：将配置好的Boss保存为Prefab
3. **版本控制**：提交到Git以便团队共享
4. **文档更新**：记录任何参数调整的原因

---

## 📞 需要帮助？

如果在配置过程中遇到问题：

1. 检查Console日志中的错误信息
2. 使用Scene视图的Gizmos检查范围设置
3. 使用调试功能测试单个技能
4. 参考GhostBoss和IceBoss的配置

---

**配置完成后，记得保存场景和预制体！**
