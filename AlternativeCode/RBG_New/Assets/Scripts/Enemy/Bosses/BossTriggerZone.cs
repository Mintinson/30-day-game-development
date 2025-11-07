using UnityEngine;

public class BossTriggerZone : MonoBehaviour
{
    [Header("Boss 和 UI 相关")]
    public GameObject boss;               // Boss 对象（可拖入 Inspector）
    public GameObject blockingDoor;       // 要封锁的道路，比如门（可拖入）
    public GameObject blockingDoor2;       // 要封锁的道路，比如门（可拖入）

    [Header("音乐相关")]
    public AudioClip bossBGM;             // Boss 战背景音乐
    public AudioClip defaultBGM;          // 默认背景音乐

    public AudioManager audioManager;     // 假设你有一个 AudioManager 脚本管理音乐

    private bool isBossDefeated = false;

    // 当玩家（带 Tag "Player"）进入触发区域时调用
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检查是不是玩家进入了这个区域
        if (other.CompareTag("Player"))
        {
            Debug.Log("玩家进入了 Boss 战触发区域");

            if (isBossDefeated)
            {
                Debug.Log("玩家再次进入 Boss 区域，但 Boss 战已经触发过了，不再重复触发");
                return;
            }

            // 1. 封锁后续道路（比如关闭门）
            if (blockingDoor != null)
            {
                blockingDoor.SetActive(true); // 直接隐藏门，或者调用关门方法
                // 如果门有脚本控制开关，比如 door.Close()，也可调用
            }

            // 2. 播放 Boss 战音乐
            PlayBossBGM();

            // 3. 激活 Boss（如果之前是隐藏的）
            if (boss != null)
            {
                boss.SetActive(true); // 显示 Boss
                // （可选）调用 Boss 开始战斗的逻辑，比如：boss.GetComponent<BossAI>().StartFight();
            }
        }
    }

    // 当 Boss 被击败时，你需要调用这个方法，或者监听 Boss 死亡事件
    // 比如 Boss 死亡时调用：FindObjectOfType<BossTriggerZone>()?.OnBossDefeated();
    public void OnBossDefeated()
    {
        if (isBossDefeated) return;
        isBossDefeated = true;

        Debug.Log("Boss 被击败了！开启后续道路，恢复音乐");

        // 1. 打开后续道路（比如重新显示门 / 激活传送点）
        if (blockingDoor != null)
        {
            blockingDoor.SetActive(false); // 打开门，或者调用开门方法
        }

        if (blockingDoor2 != null)
        {
            blockingDoor2.SetActive(false); // 打开门，或者调用开门方法
        }
        // 2. 播放默认背景音乐
        PlayDefaultBGM();
    }

    private void PlayBossBGM()
    {
        if (audioManager != null && bossBGM != null)
        {
            audioManager.PlayBGM(bossBGM); // 切换到 Boss 战音乐
        }
        // 或者直接控制某个 Audio Source 的 clip，如果你没有 AudioManager
    }

    private void PlayDefaultBGM()
    {
        if (audioManager != null && defaultBGM != null)
        {
            audioManager.PlayBGM(defaultBGM); // 恢复默认背景音乐
        }
    }
}