using System;
using UnityEngine;

/// <summary>
/// 游戏数据类
/// 序列化类，包含所有需要持久化保存的游戏数据
/// 作为存档系统的核心数据容器，支持JSON序列化
/// 目前主要包含检查点位置，未来可扩展为完整的游戏进度数据
/// </summary>
[Serializable]
public class GameData
{
    #region 未来扩展的数据字段
    /*
    /// <summary>
    /// 玩家金币数量
    /// </summary>
    public int gold;

    /// <summary>
    /// 物品列表
    /// </summary>
    public List<Inventory_Item> itemList;
    
    /// <summary>
    /// 背包物品字典
    /// 键：物品保存ID，值：堆叠数量
    /// </summary>
    public SerializableDictionary<string, int> inventory; // itemSaveId -> stackSize
    
    /// <summary>
    /// 仓库物品字典
    /// </summary>
    public SerializableDictionary<string, int> storageItems;
    
    /// <summary>
    /// 仓库材料字典
    /// </summary>
    public SerializableDictionary<string, int> storageMaterials;

    /// <summary>
    /// 装备物品字典
    /// 键：物品保存ID，值：装备槽类型
    /// </summary>
    public SerializableDictionary<string, ItemType> equipedItems; // itemSaveId -> slotType;

    /// <summary>
    /// 技能点数
    /// </summary>
    public int skillPoints;
    
    /// <summary>
    /// 技能树UI状态字典
    /// 键：技能名称，值：解锁状态
    /// </summary>
    public SerializableDictionary<string, bool> skillTreeUI; // skill name -> unlock status
    
    /// <summary>
    /// 技能升级字典
    /// 键：技能类型，值：升级类型
    /// </summary>
    public SerializableDictionary<SkillType, SkillUpgradeType> skillUpgrades; // skill type -> upgrade type 
    */
    #endregion
    
    #region 当前使用的数据字段
    /// <summary>
    /// 保存的检查点位置
    /// 记录玩家最后激活的检查点的世界坐标
    /// 用于死亡重生或重新加载游戏时的位置恢复
    /// </summary>
    public Vector3 savedCheckpoint;

    public SerializableDictionary<string, bool> unlockCheckpoints;
    public Vector3 lastPlayerPosition;
    public string lastScenePlayed;
    #endregion


    /// <summary>
    /// 游戏数据构造函数
    /// 初始化所有字典类型的数据容器
    /// </summary>
    public GameData()
    {
        //inventory = new SerializableDictionary<string, int>();
        //storageItems = new SerializableDictionary<string, int>();
        //storageMaterials = new SerializableDictionary<string, int>();

        //equipedItems = new SerializableDictionary<string, ItemType>();

        //skillTreeUI = new SerializableDictionary<string, bool>();
        //skillUpgrades = new SerializableDictionary<SkillType, SkillUpgradeType>();

        unlockCheckpoints = new SerializableDictionary<string, bool>();
    }

}
