/// <summary>
/// 可保存接口
/// 定义了游戏对象进行数据保存和加载的标准契约
/// 所有需要参与存档系统的组件都应实现此接口
/// 提供统一的保存和加载方法，支持游戏进度的持久化
/// </summary>
public interface ISaveable
{
    /// <summary>
    /// 加载数据
    /// 从游戏数据中读取并恢复对象的状态
    /// 在游戏启动或读档时调用
    /// </summary>
    /// <param name="data">包含保存数据的游戏数据对象</param>
    public void LoadData(GameData data);
    
    /// <summary>
    /// 保存数据
    /// 将对象的当前状态写入游戏数据中
    /// 在游戏存档或退出时调用
    /// </summary>
    /// <param name="data">用于存储数据的游戏数据对象，使用ref确保数据能被修改</param>
    public void SaveData(ref GameData data);
}
