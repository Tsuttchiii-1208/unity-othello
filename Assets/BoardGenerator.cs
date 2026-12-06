using System.Collections.Generic;
using UnityEngine;

public class BoardGenerator : MonoBehaviour
{
    public GameObject cellPrefab;
    public GameObject discPrefab;

    // 0: 空, 1: 黒, 2: 白
    private int[,] boardState = new int[8, 8];
    // 配置済みの石オブジェクトを保持（裏返すときに使う）
    private GameObject[,] discObjects = new GameObject[8, 8];

    // true: 黒の番, false: 白の番
    private bool isBlackTurn = true;

    // 8方向（X, Z 平面上の移動量）
    private static readonly Vector2Int[] Directions = new Vector2Int[]
    {
        new Vector2Int(-1,  0), // 左
        new Vector2Int( 1,  0), // 右
        new Vector2Int( 0, -1), // 手前（-Z）
        new Vector2Int( 0,  1), // 奥（+Z）
        new Vector2Int(-1, -1), // 左手前
        new Vector2Int( 1, -1), // 右手前
        new Vector2Int(-1,  1), // 左奥
        new Vector2Int( 1,  1)  // 右奥
    };

    void Start()
    {
        // 8x8のマスを生成
        for (int x = 0; x < 8; x++)
        {
            for (int z = 0; z < 8; z++)
            {
                Vector3 pos = new Vector3(x, 0.05f, z);
                GameObject cell = Instantiate(cellPrefab, pos, Quaternion.identity, transform);
                cell.name = $"Cell_{x}_{z}";
                boardState[x, z] = 0;
            }
        }

        // 中央4マスに初期配置（(3,3),(4,4)に白、(3,4),(4,3)に黒）
        PlaceDisc(3, 3, isBlack: false);
        PlaceDisc(4, 4, isBlack: false);
        PlaceDisc(3, 4, isBlack: true);
        PlaceDisc(4, 3, isBlack: true);
    }

    void Update()
    {
        // 左クリックされた瞬間だけ判定
        if (Input.GetMouseButtonDown(0))
        {
            TryPlaceDiscAtMouse();
        }
    }

    void TryPlaceDiscAtMouse()
    {
        if (Camera.main == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // 当たったオブジェクトの座標から8x8のインデックスを計算
            int x = Mathf.RoundToInt(hit.collider.transform.position.x);
            int z = Mathf.RoundToInt(hit.collider.transform.position.z);

            // 盤面範囲内かチェック
            if (!IsInsideBoard(x, z)) return;

            // すでに石があるマスには置かない
            if (boardState[x, z] != 0) return;

            int player = isBlackTurn ? 1 : 2;
            List<Vector2Int> flippableDiscs = GetFlippableDiscs(x, z, player);

            // 1枚も裏返せないマスには置けない
            if (flippableDiscs.Count == 0) return;

            // 石を配置し、挟んだ相手の石をすべて裏返す
            PlaceDisc(x, z, isBlackTurn);
            FlipDiscs(flippableDiscs, isBlackTurn);

            // 手番を交代
            isBlackTurn = !isBlackTurn;
        }
    }

    // 8方向を調べて、指定位置 (startX, startZ) に置いたとき裏返せる石の座標一覧を返す
    List<Vector2Int> GetFlippableDiscs(int startX, int startZ, int player)
    {
        List<Vector2Int> result = new List<Vector2Int>();
        int opponent = (player == 1) ? 2 : 1;

        foreach (Vector2Int dir in Directions)
        {
            List<Vector2Int> candidates = new List<Vector2Int>();
            int cx = startX + dir.x;
            int cz = startZ + dir.y;

            // 隣から順に相手の石が続く間は候補に追加
            while (IsInsideBoard(cx, cz) && boardState[cx, cz] == opponent)
            {
                candidates.Add(new Vector2Int(cx, cz));
                cx += dir.x;
                cz += dir.y;
            }

            // 相手の石の並びの先に自分の石があり、1枚以上挟めていれば確定
            if (candidates.Count > 0 && IsInsideBoard(cx, cz) && boardState[cx, cz] == player)
            {
                result.AddRange(candidates);
            }
        }

        return result;
    }

    // 挟んだ石の状態と向き（X軸回転）を更新する
    void FlipDiscs(List<Vector2Int> targets, bool isBlack)
    {
        int newState = isBlack ? 1 : 2;
        Quaternion targetRot = isBlack ? Quaternion.identity : Quaternion.Euler(180f, 0f, 0f);

        foreach (Vector2Int pos in targets)
        {
            boardState[pos.x, pos.y] = newState;
            GameObject disc = discObjects[pos.x, pos.y];
            if (disc != null)
            {
                disc.transform.rotation = targetRot;
            }
        }
    }

    bool IsInsideBoard(int x, int z)
    {
        return x >= 0 && x < 8 && z >= 0 && z < 8;
    }

    void PlaceDisc(int x, int z, bool isBlack)
    {
        Vector3 pos = new Vector3(x, 0.18f, z);
        // 黒が上なら Quaternion.identity、白が上なら X軸180度回転
        Quaternion rot = isBlack ? Quaternion.identity : Quaternion.Euler(180f, 0f, 0f);

        GameObject disc = Instantiate(discPrefab, pos, rot, transform);
        disc.name = $"Disc_{x}_{z}";

        boardState[x, z] = isBlack ? 1 : 2;
        discObjects[x, z] = disc;
    }
}