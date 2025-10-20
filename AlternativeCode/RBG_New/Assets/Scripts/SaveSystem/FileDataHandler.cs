using System;
using System.IO;
using UnityEngine;

/// <summary>
/// 文件数据处理器
/// 负责游戏数据的文件读写操作，支持数据加密和解密
/// 使用JSON格式进行数据序列化，提供完整的文件操作接口
/// 包含错误处理机制，确保数据操作的安全性和可靠性
/// </summary>
public class FileDataHandler
{
    #region 私有字段
    /// <summary>
    /// 完整的文件路径
    /// 包含目录和文件名的完整路径字符串
    /// </summary>
    private string fullPath;
    
    /// <summary>
    /// 数据加密标志
    /// 决定是否对保存的数据进行加密处理
    /// </summary>
    private bool encrpyData;
    
    /// <summary>
    /// 加密解密的密钥字符串
    /// 用于XOR加密算法的密钥，循环使用每个字符
    /// </summary>
    private string codeWord = "unityalexdev.com";
    #endregion

    /// <summary>
    /// 文件数据处理器构造函数
    /// 初始化文件路径和加密设置
    /// </summary>
    /// <param name="dataDirPath">数据目录路径</param>
    /// <param name="dataFileName">数据文件名</param>
    /// <param name="encryptData">是否启用数据加密</param>
    public FileDataHandler(string dataDirPath, string dataFileName, bool encryptData)
    {
        // 组合完整的文件路径
        fullPath = Path.Combine(dataDirPath, dataFileName);
        this.encrpyData = encryptData;
    }

    /// <summary>
    /// 保存游戏数据到文件
    /// 将GameData对象序列化为JSON并写入文件
    /// 支持可选的数据加密和自动目录创建
    /// </summary>
    /// <param name="gameData">要保存的游戏数据对象</param>
    public void SaveData(GameData gameData)
    {
        try
        {
            // 1. 如果目录不存在则创建目录
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            // 2. 将GameData对象转换为格式化的JSON字符串
            string dataToSave = JsonUtility.ToJson(gameData, true);

            // 3. 如果启用加密，则对数据进行加密处理
            if (encrpyData)
                dataToSave = EncryptDecrypt(dataToSave);

            // 4. 创建或打开文件流
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                // 5. 将JSON数据写入文件
                using (StreamWriter write = new StreamWriter(stream))
                {
                    write.Write(dataToSave);
                }
            }
        }
        catch (Exception e)
        {
            // 记录保存过程中发生的任何错误
            Debug.LogError("Error on trying to save data to file: " + fullPath + "\n" + e);
        }
    }

    /// <summary>
    /// 从文件加载游戏数据
    /// 读取文件内容并反序列化为GameData对象
    /// 支持数据解密和错误处理
    /// </summary>
    /// <returns>加载的游戏数据对象，如果加载失败则返回null</returns>
    public GameData LoadData()
    {
        GameData loadData = null;

        // 1. 检查存档文件是否存在
        if (File.Exists(fullPath))
        {
            try
            {
                string dataToLoad = "";

                // 2. 打开并读取文件内容
                using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                {
                    // 3. 读取文件的所有文本内容
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }

                // 4. 如果数据已加密，则进行解密
                if (encrpyData)
                    dataToLoad = EncryptDecrypt(dataToLoad);

                // 5. 将JSON字符串反序列化为GameData对象
                loadData = JsonUtility.FromJson<GameData>(dataToLoad);
            }
            catch (Exception e)
            {   
                // 记录加载过程中发生的任何错误
                Debug.LogError("Error on trying to load data from file: " + fullPath + "\n" + e);
            }
        }

        return loadData;
    }

    /// <summary>
    /// 删除存档文件
    /// 如果文件存在则将其删除，用于重置游戏进度
    /// </summary>
    public void Delete()
    {
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    /// <summary>
    /// 数据加密/解密方法
    /// 使用XOR算法对数据进行可逆的加密和解密
    /// 同一个方法既可以用于加密也可以用于解密（XOR的特性）
    /// </summary>
    /// <param name="data">要处理的数据字符串</param>
    /// <returns>加密或解密后的数据字符串</returns>
    private string EncryptDecrypt(string data)
    {
        string modifedData = "";

        // 逐字符进行XOR运算
        for (int i = 0; i < data.Length; i++)
        {
            // 使用密钥字符串中的字符与数据字符进行XOR运算
            // 通过取模运算循环使用密钥字符串
            modifedData += (char)(data[i] ^ codeWord[i % codeWord.Length]);
        }

        return modifedData;
    }
}
