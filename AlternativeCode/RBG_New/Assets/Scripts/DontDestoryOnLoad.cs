using UnityEngine;

public class DontDestroyOnLoadSingleton : MonoBehaviour
{
    // Singleton 实例（全局唯一）
    public static DontDestroyOnLoadSingleton instance;

    private void Awake()
    {
        // 情况1：如果已经存在了一个 Singleton 实例，而当前不是它
        if (instance != null && instance != this)
        {
            Debug.Log($"销毁重复对象：{gameObject.name}");
            Destroy(gameObject); // 销毁当前多余的实例
            return;
        }

        // 情况2：当前是第一次创建 || 或 是已存在的唯一实例
        instance = this; // 设为全局唯一实例
        DontDestroyOnLoad(gameObject); // 保证场景切换时不销毁

        Debug.Log($"单例对象已创建/保留: {gameObject.name}");
    }
}