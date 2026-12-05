using UnityEngine;

public class BoardGenerator : MonoBehaviour
{
    public GameObject cellPrefab;
    public GameObject discPrefab;

    void Start()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int z = 0; z < 8; z++)
            {
                Vector3 pos = new Vector3(x, 0.05f, z);
                GameObject cell = Instantiate(cellPrefab, pos, Quaternion.identity, transform);
                cell.name = $"Cell_{x}_{z}";
            }
        }

        // 中央4マスに初期配置（黒・白）
        SpawnDisc(3, 3, true);   // 白
        SpawnDisc(4, 4, true);   // 白
        SpawnDisc(3, 4, false);  // 黒
        SpawnDisc(4, 3, false);  // 黒
    }

    void SpawnDisc(int x, int z, bool isWhite)
    {
        Vector3 pos = new Vector3(x, 0.18f, z);
        Quaternion rot = isWhite ? Quaternion.Euler(180, 0, 0) : Quaternion.identity;
        GameObject disc = Instantiate(discPrefab, pos, rot, transform);
        disc.name = $"Disc_{x}_{z}";
    }
}