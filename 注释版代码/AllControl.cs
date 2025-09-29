using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllControl : MonoBehaviour
{
    // 定义一个名为 GameManager 的内部类，用于管理游戏相关数据（如分数）
    public class GameManager
    {
        // 私有静态字段，用于保存 GameManager 类的唯一实例（单例模式）
        private static GameManager _instance;

        // 公开的静态属性，用于外部访问 GameManager 的唯一实例
        // 如果实例不存在，则创建一个新实例；否则返回已存在的实例
        public static GameManager Instance
        {
            get
            {
                if(_instance == null)
                {
                    _instance = new GameManager();
                }
                return _instance;
            }
        }

        // 公开字段，用于记录当前游戏得分，外部可以直接访问和修改
        public int score = 0;
    }

}
