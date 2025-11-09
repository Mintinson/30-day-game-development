using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏进度管理器
/// 追踪Boss击败状态、技能解锁条件等游戏进度
/// 单例模式，持久化保存游戏进度
/// </summary>
public class GameProgressManager : MonoBehaviour
{
    #region 单例
    public static GameProgressManager Instance { get; private set; }
    #endregion

    #region Boss击败状态
    /// <summary>
    /// Boss击败状态字典
    /// Key: Boss类型名称，Value: 是否已击败
    /// </summary>
    private Dictionary<string, bool> defeatedBosses_ = new Dictionary<string, bool>();

    /// <summary>
    /// Boss击败事件
    /// 当任何Boss被击败时触发
    /// </summary>
    public event Action<string> OnBossDefeated;
    #endregion

    #region 技能解锁状态
    /// <summary>
    /// 已解锁的技能类型集合
    /// </summary>
    private HashSet<SkillType> unlockedSkills_ = new HashSet<SkillType>();

    /// <summary>
    /// 技能解锁事件
    /// </summary>
    public event Action<SkillType> OnSkillUnlocked;
    #endregion

    #region 初始化
    private void Awake()
    {
        // 单例模式
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 初始化Boss状态
        InitializeBossStates();

        Debug.Log("[GameProgressManager] 游戏进度管理器初始化完成");
    }

    /// <summary>
    /// 初始化所有Boss的击败状态
    /// </summary>
    private void InitializeBossStates()
    {
        // 注册所有Boss（默认未击败）
        RegisterBoss("Boss_Ghost", false);
        RegisterBoss("Boss_Ice", false);
        RegisterBoss("Boss_Golem", false);
        // 可以继续添加其他Boss
    }
    #endregion

    #region Boss状态管理
    /// <summary>
    /// 注册一个Boss
    /// </summary>
    /// <param name="bossName">Boss名称</param>
    /// <param name="isDefeated">是否已击败</param>
    private void RegisterBoss(string bossName, bool isDefeated = false)
    {
        if (!defeatedBosses_.ContainsKey(bossName))
        {
            defeatedBosses_[bossName] = isDefeated;
        }
    }

    /// <summary>
    /// 标记Boss为已击败
    /// </summary>
    /// <param name="bossName">Boss名称</param>
    public void MarkBossAsDefeated(string bossName)
    {
        if (defeatedBosses_.ContainsKey(bossName))
        {
            if (!defeatedBosses_[bossName])
            {
                defeatedBosses_[bossName] = true;
                OnBossDefeated?.Invoke(bossName);

                Debug.Log($"[GameProgressManager] Boss已击败: {bossName}");

                // 检查是否解锁新技能
                CheckSkillUnlocks(bossName);
            }
        }
        else
        {
            Debug.LogWarning($"[GameProgressManager] 未注册的Boss: {bossName}");
        }
    }

    /// <summary>
    /// 检查Boss是否已被击败
    /// </summary>
    /// <param name="bossName">Boss名称</param>
    /// <returns>是否已击败</returns>
    public bool IsBossDefeated(string bossName)
    {
        if (defeatedBosses_.ContainsKey(bossName))
        {
            return defeatedBosses_[bossName];
        }

        Debug.LogWarning($"[GameProgressManager] 未注册的Boss: {bossName}");
        return false;
    }

    /// <summary>
    /// 获取所有已击败的Boss列表
    /// </summary>
    /// <returns>已击败的Boss名称列表</returns>
    public List<string> GetDefeatedBosses()
    {
        List<string> defeated = new List<string>();
        foreach (var kvp in defeatedBosses_)
        {
            if (kvp.Value)
            {
                defeated.Add(kvp.Key);
            }
        }
        return defeated;
    }
    #endregion

    #region 技能解锁管理
    /// <summary>
    /// 检查Boss击败后是否解锁新技能
    /// </summary>
    /// <param name="bossName">被击败的Boss名称</param>
    private void CheckSkillUnlocks(string bossName)
    {
        // 根据Boss类型解锁对应技能
        switch (bossName)
        {
            case "Boss_Ghost":
                UnlockSkill(SkillType.Dash);
                break;

            case "Boss_Ice":
                UnlockSkill(SkillType.Blade); // 解锁Blade_Ice
                break;

            case "Boss_Golem":
                UnlockSkill(SkillType.Blade); // 解锁Blade_Fire
                break;
        }
    }

    /// <summary>
    /// 解锁一个技能
    /// </summary>
    /// <param name="skillType">技能类型</param>
    private void UnlockSkill(SkillType skillType)
    {
        if (!unlockedSkills_.Contains(skillType))
        {
            unlockedSkills_.Add(skillType);
            OnSkillUnlocked?.Invoke(skillType);

            Debug.Log($"[GameProgressManager] 技能已解锁: {skillType}");
        }
    }

    /// <summary>
    /// 检查技能是否已解锁
    /// </summary>
    /// <param name="skillType">技能类型</param>
    /// <returns>是否已解锁</returns>
    public bool IsSkillUnlocked(SkillType skillType)
    {
        return unlockedSkills_.Contains(skillType);
    }
    #endregion

    #region 技能解锁条件检查
    /// <summary>
    /// 检查是否满足Dash技能的解锁条件
    /// </summary>
    /// <returns>是否可解锁</returns>
    public bool CanUnlockDash()
    {
        return IsBossDefeated("Boss_Ghost");
    }

    /// <summary>
    /// 检查是否满足Blade_Ice技能的解锁条件
    /// </summary>
    /// <returns>是否可解锁</returns>
    public bool CanUnlockBladeIce()
    {
        return IsBossDefeated("Boss_Ice");
    }

    /// <summary>
    /// 检查是否满足Blade_Fire技能的解锁条件
    /// </summary>
    /// <returns>是否可解锁</returns>
    public bool CanUnlockBladeFire()
    {
        return IsBossDefeated("Boss_Golem");
    }

    /// <summary>
    /// 通用的升级解锁条件检查
    /// </summary>
    /// <param name="upgradeType">升级类型</param>
    /// <returns>是否可解锁</returns>
    public bool CanUnlockUpgrade(SkillUpgradeType upgradeType)
    {
        switch (upgradeType)
        {
            // Dash系列
            case SkillUpgradeType.Dash_DecreaseCooldown:
            case SkillUpgradeType.Dash_IncreaseDistance:
            case SkillUpgradeType.Dash_Invincibility:
                return CanUnlockDash();

            // Blade基础（Sharpness不需要Boss条件）
            case SkillUpgradeType.Blade_Sharpness:
                return true;

            // Blade_Ice需要击败Ice Boss
            case SkillUpgradeType.Blade_Ice:
                return CanUnlockBladeIce();

            // Blade_Fire需要击败Golem Boss
            case SkillUpgradeType.Blade_Fire:
                return CanUnlockBladeFire();

            default:
                return false;
        }
    }

    /// <summary>
    /// 获取升级解锁所需的Boss名称
    /// </summary>
    /// <param name="upgradeType">升级类型</param>
    /// <returns>需要击败的Boss名称，如果不需要则返回null</returns>
    public string GetRequiredBossName(SkillUpgradeType upgradeType)
    {
        switch (upgradeType)
        {
            case SkillUpgradeType.Dash_DecreaseCooldown:
            case SkillUpgradeType.Dash_IncreaseDistance:
            case SkillUpgradeType.Dash_Invincibility:
                return "Boss_Ghost";

            case SkillUpgradeType.Blade_Ice:
                return "Boss_Ice";

            case SkillUpgradeType.Blade_Fire:
                return "Boss_Golem";

            case SkillUpgradeType.Blade_Sharpness:
            default:
                return null; // 不需要Boss条件
        }
    }

    /// <summary>
    /// 获取Boss的显示名称（用于UI）
    /// </summary>
    /// <param name="bossName">Boss内部名称</param>
    /// <returns>显示名称</returns>
    public string GetBossDisplayName(string bossName)
    {
        switch (bossName)
        {
            case "Boss_Ghost":
                return "幽灵Boss";
            case "Boss_Ice":
                return "冰霜Boss";
            case "Boss_Golem":
                return "石魔Boss";
            default:
                return bossName;
        }
    }
    #endregion

    #region 调试功能
    /// <summary>
    /// 调试：标记所有Boss为已击败
    /// </summary>
    [ContextMenu("调试：击败所有Boss")]
    public void DebugDefeatAllBosses()
    {
        foreach (var bossName in defeatedBosses_.Keys)
        {
            MarkBossAsDefeated(bossName);
        }
        Debug.Log("[GameProgressManager] 所有Boss已标记为击败");
    }

    /// <summary>
    /// 调试：重置所有进度
    /// </summary>
    [ContextMenu("调试：重置所有进度")]
    public void DebugResetProgress()
    {
        defeatedBosses_.Clear();
        unlockedSkills_.Clear();
        InitializeBossStates();
        Debug.Log("[GameProgressManager] 所有进度已重置");
    }

    /// <summary>
    /// 调试：显示当前进度
    /// </summary>
    [ContextMenu("调试：显示进度")]
    public void DebugShowProgress()
    {
        Debug.Log("===== 游戏进度 =====");
        Debug.Log("已击败的Boss:");
        foreach (var boss in GetDefeatedBosses())
        {
            Debug.Log($"  - {GetBossDisplayName(boss)}");
        }
        Debug.Log("已解锁的技能:");
        foreach (var skill in unlockedSkills_)
        {
            Debug.Log($"  - {skill}");
        }
        Debug.Log("==================");
    }
    #endregion
}
