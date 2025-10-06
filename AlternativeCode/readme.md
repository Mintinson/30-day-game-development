# 代码结构说明

这套代码实现了简单的玩家操作，敌人巡逻，玩家与敌人的战斗，以及环境背景的切换。采用的**有限状态机**设计模式。

原库中代码实现也用了一定的有限状态机思想，但是不明显。这套代码利用 `C#` 强大的面向对象功能，实现了一个功能较为完备地有限状态机框架，减少代码复用同时解耦了部分功能（状态），方便后期调试和扩展。

该框架初学起来可能有点难以理解，但是后来会发现其越来越方便。这里作为建议，将该套代码贡献上来，可酌情考虑。

（由于花了较多时间学习这份代码，所以目前并没有结合我们的游戏需求和美术，不过只要更换一下背景和每一帧的图像即可无缝替换到我们的游戏）

## 核心架构设计

### 1. 状态机系统 (State Machine Architecture)


来自 AI: **有限状态机​**​，简称 ​**​FSM​**​，是一种用来模拟对象行为的数学模型。它的核心思想是：​**​一个对象在任意时刻，都只能处于一个给定的、有限的“状态”中，并且它可以根据特定的条件从一个状态切换到另一个状态。​**

#### FSM 的核心组成部分：

1. ​**​状态​**​： 对象可能处于的各种情况。例如，游戏主角有：`闲置`、`奔跑`、`跳跃`、`攻击`、`受伤`、`死亡` 等状态。
2. ​**​转换​**​： 从一个状态切换到另一个状态的规则。例如，从 `闲置` 状态转换到 `奔跑` 状态的条件是：“玩家按下方向键”。
3. ​**​事件/条件​**​： 触发状态转换的输入或游戏内事件。比如：“按下空格键”、“生命值<=0”、“攻击动画播放完毕”。
4. ​**​当前状态​**​： 对象当前正在处于的状态。FSM 在任何时候都只知道当前是哪一个状态是“活跃”的。

#### 为什么使用状态机？

1. **清晰的逻辑分离**：每个状态专注于特定的行为逻辑，避免复杂的条件判断
2. **易于维护和扩展**：新增状态只需创建新的状态类，不影响现有代码
3. **可预测的行为**：明确的状态转换规则，确保游戏行为的一致性
4. **调试友好**：可以轻松追踪当前状态和状态转换历史
5. **代码复用**：状态基类提供通用功能，具体状态只需实现差异化逻辑

#### 状态机的优势

- **封装性**：每个状态封装特定的行为和数据
- **可扩展性**：易于添加新状态和状态转换
- **可测试性**：每个状态可以独立测试
- **性能优化**：避免每帧检查大量条件，只更新当前状态

代码利用的核心状态：

```mermaid
graph TB
    SM[StateMachine 状态机] --> ES[EntityState 状态基类]
    ES --> PES[PlayerEntityState 玩家状态基类]
    ES --> EES[EnemyEntityState 敌人状态基类]
    
    PES --> PGS[Player_GroundedState 地面状态基类]
    
    PGS --> PIDLE[Player_IdleState 空闲]
    PGS --> PMOVE[Player_MoveState 移动]
    
    PES --> PAS[Player_AirState 空中状态基类]
    PAS --> PJUMP[Player_JumpState 跳跃]
    PAS --> PFALL[Player_FallState 下落]
    
    
    PES --> PDASH[Player_DashState 冲刺状态]
    PES --> PATTACK[Player_BasicAttackState 攻击状态]
    PES --> PDEATH[Player_DeathState 死亡状态]
    PES --> PWALL[Player_WallSlideState 墙滑]
    PES --> PWJUMP[Player_WallJumpState 墙跳]
	PES --> PJATTACK[Player_JumpAttackState 跳跃攻击]
	
    EES --> EGS[Enemy_GroundedState 敌人地面状态基类]
    EGS --> EIDLE[Enemy_IdleState 空闲]
    EGS --> EMOVE[Enemy_MoveState 移动]
    EES --> EBATTLE[Enemy_BattleState 战斗]
    EES --> EATTACK[Enemy_AttackState 攻击]
    EES --> EDEATH[Enemy_DeathState 死亡]
```

### 2. 实体系统 (Entity System)

#### 架构层次

```mermaid
graph TB
    Entity[Entity 实体基类] --> Player[Player 玩家]
    Entity --> Enemy[Enemy 敌人基类]
    Enemy --> ESkeleton[Enemy_Skeleton 骷髅敌人]
    
    Entity --> |组合| SM[StateMachine 状态机]
    Entity --> |组合| Animator[Animator 动画控制器]
    Entity --> |组合| Rigidbody2D[Rigidbody2D 物理组件]
    
    Entity --> EH[Entity_Health 生命系统]
    Entity --> EC[Entity_Combat 战斗系统]
    Entity --> EVfx[Entity_VFX 视觉效果]
    
    Player --> PInput[PlayerInputSet 输入系统]
    Enemy --> AI[Enemy AI System 敌人AI]
```

#### 核心组件说明

- **Entity**: 所有游戏实体的基类，提供基础的物理、动画、状态管理功能
- **StateMachine**: 有限状态机，管理实体的行为状态切换
- **Entity_Health**: 生命值系统，处理伤害、击退、死亡等逻辑
- **Entity_Combat**: 战斗系统，处理攻击判定和伤害计算
- **Entity_VFX**: 视觉效果系统，管理受伤闪烁等特效

### 3. 玩家系统 (Player System)

#### 玩家状态系统
```mermaid
graph TB
	SM[StateMachine 状态机] --> ES[EntityState 状态基类]
	ES --> PES[PlayerEntityState 玩家状态基类]
	
   PES --> PGS[Player_GroundedState 地面状态基类]
   
   PGS --> PIDLE[Player_IdleState 空闲]
   PGS --> PMOVE[Player_MoveState 移动]
   
   PES --> PAS[Player_AirState 空中状态基类]
   PAS --> PJUMP[Player_JumpState 跳跃]
   PAS --> PFALL[Player_FallState 下落]
   
   
   PES --> PDASH[Player_DashState 冲刺状态]
   PES --> PATTACK[Player_BasicAttackState 攻击状态]
   PES --> PDEATH[Player_DeathState 死亡状态]
   PES --> PWALL[Player_WallSlideState 墙滑]
   PES --> PWJUMP[Player_WallJumpState 墙跳]
PES --> PJATTACK[Player_JumpAttackState 跳跃攻击]
```

#### 状态转移过程图

```mermaid
stateDiagram-v2
    [*] --> Idle: 游戏开始
    
    Idle --> Move: 有移动输入
    Move --> Idle: 停止移动
    
    Idle --> Jump: 跳跃输入
    Move --> Jump: 跳跃输入
    Jump --> Fall: 速度向下
    Fall --> Idle: 着陆
    
    Fall --> WallSlide: 接触墙体
    WallSlide --> WallJump: 跳跃输入
    WallJump --> Fall: 速度向下
    
    Idle --> BasicAttack: 攻击输入
    Move --> BasicAttack: 攻击输入
    BasicAttack --> Idle: 攻击结束
    
    Jump --> JumpAttack: 空中攻击
    Fall --> JumpAttack: 空中攻击
    JumpAttack --> Idle: 着陆攻击结束
    
    Idle --> Dash: 冲刺输入
    Move --> Dash: 冲刺输入
    Dash --> Idle: 冲刺结束(地面)
    Dash --> Fall: 冲刺结束(空中)
    
    Idle --> Death: 生命值为0
    Move --> Death: 生命值为0
    Jump --> Death: 生命值为0
    Fall --> Death: 生命值为0
    BasicAttack --> Death: 生命值为0
```
![image.png](https://auto-imgs-1323334286.cos.ap-guangzhou.myqcloud.com/obsidian/20251006154428.png)

#### 玩家系统特性

1. **物理交互**: 地面检测、墙体检测、重力控制
2. **动作系统**: 目前支持：移动、跳跃、沿着墙体下滑（且按下键加速下滑），墙跳、冲刺等功能
3. **战斗系统**: 目前支持多段连击、跳跃攻击。

问题：
1. 冲刺还没有做出冷却，可以无限冲刺。
2. 跳跃攻击比较死板，仅仅是往下冲击，不是那么优雅。
3. 没有二段跳
4. 目前还没有想好怎么处理同时按住前后键时，玩家的反应。

### 4. 敌人 AI 系统 (Enemy AI System)

### 敌人状态系统

目前只简单实现了近战敌人效果

```mermaid
graph TB
    SM[StateMachine 状态机] --> ES[EntityState 状态基类]
    ES --> EES[EnemyEntityState 敌人状态基类]
    
	EES --> EGS[Enemy_GroundedState 敌人地面状态基类]
	EGS --> EIDLE[Enemy_IdleState 空闲]
	EGS --> EMOVE[Enemy_MoveState 移动]
	EES --> EBATTLE[Enemy_BattleState 战斗]
	EES --> EATTACK[Enemy_AttackState 攻击]
	EES --> EDEATH[Enemy_DeathState 死亡]
```

#### 状态转移过程图

```mermaid
stateDiagram-v2
    [*] --> Idle: 敌人生成
    
    Idle --> Move: 闲置时间结束
    Move --> Idle: 遇到障碍
    
    Idle --> Battle: 检测到玩家
    Move --> Battle: 检测到玩家
    
    Battle --> Attack: 进入攻击范围
    Attack --> Battle: 攻击完成
    
    Battle --> Idle: 战斗超时
    
    Idle --> Death: 生命值为0
    Move --> Death: 生命值为0
    Battle --> Death: 生命值为0
    Attack --> Death: 生命值为0
```



#### 敌人 AI 特性

1. **巡逻行为**: 在闲置和移动状态间循环，实现基础巡逻
2. **玩家检测**: 利用射线检测系统，发现玩家后进入战斗模式；或者在玩家主动攻击敌人时，发现玩家进入战斗模式。
3. **战斗 AI**: 在战斗模式的时候，会自动跟随玩家一段时间，即使玩家离开巡逻范围，也会跟随。
4. **碰撞避免**: 检测墙体和边缘，避免掉落或卡住
5. **状态记忆**: 当玩家离开敌人的检测范围一段时间后，退出战斗状态。

### 5. 战斗系统 (Combat System)

```mermaid
graph LR
    A[攻击触发] --> B[动画播放]
    B --> C[攻击判定帧]
    C --> D[范围检测]
    D --> E[命中计算]
    E --> F[伤害处理]
    F --> G[视觉反馈]
    F --> H[击退效果]
    F --> I[生命值扣除]
    I --> J{生命值检查}
    J -->|> 0| K[继续游戏]
    J -->|<= 0| L[死亡处理]
```

#### 战斗系统组件

1. **Entity_Combat**: 攻击判定和伤害计算
2. **Entity_Health**: 生命值管理，死亡和击退处理。
3. **Entity_VFX**: 受伤视觉反馈（目前主要实现了闪白光效果）
4. **BasicAttackEvent**: 动画事件处理器，用于在攻击结束后提示状态机改变状态；以及在对应帧通知伤害判定。

#### 战斗流程

1. **攻击输入** → 进入攻击状态
2. **动画播放** → 攻击动作表现
3. **判定触发** → 动画事件调用攻击判定
4. **范围检测** → 圆形范围内目标检测
5. **伤害计算** → 根据攻击力计算伤害
6. **效果应用** → 生命值扣除、击退、视觉反馈
7. **状态转换** → 攻击结束后的状态切换

### 6. 视差背景系统 (Parallax Background System)

**注意**：该模块目前有大 bug，只是知道有这一种解决方案，但是实现细节还有待琢磨（打算等美术出来再修）。

```mermaid
graph TB
    PM[ParallelBackground 管理器] --> PL1[ParallelLayer 远景层]
    PM --> PL2[ParallelLayer 中景层]
    PM --> PL3[ParallelLayer 近景层]
    
    Camera[主摄像机] --> |位置变化| PM
    PM --> |计算偏移| PL1
    PM --> |计算偏移| PL2
    PM --> |计算偏移| PL3
    
    PL1 --> |移动倍率: 0.2| BG1[背景图1]
    PL2 --> |移动倍率: 0.5| BG2[背景图2]
    PL3 --> |移动倍率: 0.8| BG3[背景图3]
```

#### 视差系统特性

1. **多层背景**: 支持任意数量的背景层
2. **不同移动倍率**: 远景移动慢，近景移动快，营造景深感
3. **无缝循环**: 自动处理背景图片的循环重复
4. **性能优化**: 只更新可见范围内的背景层

### 7. 输入系统 (Input System)

这里采用的输入系统使用的是 Unity 新版的输入系统，如果使用的是 Unity 2022. X 版本，可能需要下载插件 `Input System`

```mermaid
graph LR
    Input[用户输入] --> UIS[Unity Input System]
    UIS --> PIS[PlayerInputSet]
    PIS --> Player[Player 控制器]
    
    Player --> Move[移动处理]
    Player --> Jump[跳跃处理]
    Player --> Attack[攻击处理]
    Player --> Dash[冲刺处理]
    
    Move --> SM[状态机]
    Jump --> SM
    Attack --> SM
    Dash --> SM
```

## 模块间的协作关系

### 1. 状态机与实体的协作

- **Entity** 创建并管理 **StateMachine**
- **StateMachine** 控制 **EntityState** 的切换和更新
- **EntityState** 通过状态机引用请求状态切换

### 2. 玩家与敌人的交互

- **玩家攻击** → **Entity_Combat** → **Enemy_Health** → **敌人 AI 反应**
- **敌人攻击** → **Entity_Combat** → **Player_Health** → **玩家受伤反馈**

### 3. 动画与状态的同步

- **状态进入** → **设置动画参数** → **播放对应动画**
- **动画事件** → **BasicAttackEvent** → **状态机状态切换**

### 4. 物理与状态的关联

- **碰撞检测** → **更新实体状态标志** → **状态转换条件判断**
- **状态逻辑** → **设置物理参数** → **实现游戏机制**

