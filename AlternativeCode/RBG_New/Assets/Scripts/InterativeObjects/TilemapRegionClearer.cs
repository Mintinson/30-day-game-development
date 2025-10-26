using UnityEngine;
using UnityEngine.Tilemaps;

public class ClearAllTiles : MonoBehaviour
{
    // 在 Inspector 中拖入你想要清除的 Tilemap
    public Tilemap tilemap;

    /// <summary>
    /// 清除该 Tilemap 上所有格子中的瓦片（即清空整个 Tilemap）
    /// </summary>
    public void ClearAll()
    {
        // 获取 Tilemap 上所有可能包含瓦片的格子范围
        BoundsInt bounds = tilemap.cellBounds;

        // 遍历这个范围内的每一个格子
        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            // 获取该位置的瓦片
            TileBase tile = tilemap.GetTile(pos);

            // 如果该位置有瓦片（不为 null），则清除它
            if (tile != null)
            {
                tilemap.SetTile(pos, null); // 设置为 null 表示移除瓦片
            }
        }

        Debug.Log("? 已清除该 Tilemap 上的所有瓦片！");
    }

    // 示例：在 Start() 中自动调用清除（可选，用于测试）
    void Start()
    {
        ClearAll();
    }

    // 示例：提供一个按钮调用的公开方法（可用于 UI 按钮 onclick 绑定）
    public void ClearAllTilesPublic()
    {
        ClearAll();
    }
}