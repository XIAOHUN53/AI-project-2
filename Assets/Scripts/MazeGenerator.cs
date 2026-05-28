using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [System.Serializable]
    public class LevelTheme
    {
        public string levelName;
        public int width;
        public int height;
        public float cellSize;
        public float wallHeight;
        public Color floorColor;
        public Color wallColor;
        public Color playerColor;
        public Color finishColor;
    }

    public LevelTheme[] themes;
    public static int CurrentLevel { get; set; } = 0;
    public static MazeGenerator Instance { get; private set; }

    private int[,] maze;
    private List<GameObject> spawnedObjects = new List<GameObject>();

    void Awake()
    {
        Instance = this;
        if (themes == null || themes.Length == 0)
        {
            themes = new LevelTheme[]
            {
                new LevelTheme { levelName = "翠绿迷宫", width = 8, height = 8, cellSize = 2f, wallHeight = 2f,
                    floorColor = new Color(0.2f, 0.5f, 0.15f), wallColor = new Color(0.35f, 0.35f, 0.35f),
                    playerColor = new Color(0.2f, 0.6f, 1f), finishColor = new Color(1f, 0.84f, 0f) },
                new LevelTheme { levelName = "沙漠迷踪", width = 12, height = 12, cellSize = 1.8f, wallHeight = 2f,
                    floorColor = new Color(0.76f, 0.6f, 0.35f), wallColor = new Color(0.55f, 0.35f, 0.15f),
                    playerColor = new Color(0.2f, 0.6f, 1f), finishColor = new Color(1f, 0.84f, 0f) },
                new LevelTheme { levelName = "冰晶迷宫", width = 16, height = 16, cellSize = 1.5f, wallHeight = 2f,
                    floorColor = new Color(0.7f, 0.85f, 0.95f), wallColor = new Color(0.25f, 0.35f, 0.5f),
                    playerColor = new Color(1f, 0.3f, 0.3f), finishColor = new Color(1f, 0.84f, 0f) }
            };
        }

        int level = CurrentLevel % themes.Length;
        GenerateMaze(themes[level].width, themes[level].height);
        BuildMaze(level);
    }

    void GenerateMaze(int w, int h)
    {
        maze = new int[w * 2 + 1, h * 2 + 1];
        for (int x = 0; x < w * 2 + 1; x++)
            for (int y = 0; y < h * 2 + 1; y++)
                maze[x, y] = 1;

        System.Random rng = new System.Random(CurrentLevel * 100 + (int)System.DateTime.Now.Ticks % 10000);
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        Vector2Int start = new Vector2Int(1, 1);
        maze[1, 1] = 0;
        stack.Push(start);

        Vector2Int[] dirs = { new Vector2Int(2, 0), new Vector2Int(-2, 0), new Vector2Int(0, 2), new Vector2Int(0, -2) };

        while (stack.Count > 0)
        {
            Vector2Int cur = stack.Peek();
            List<Vector2Int> neighbors = new List<Vector2Int>();
            foreach (var d in dirs)
            {
                Vector2Int n = cur + d;
                if (n.x > 0 && n.x < w * 2 && n.y > 0 && n.y < h * 2 && maze[n.x, n.y] == 1)
                    neighbors.Add(n);
            }

            if (neighbors.Count > 0)
            {
                Vector2Int next = neighbors[rng.Next(neighbors.Count)];
                maze[(cur.x + next.x) / 2, (cur.y + next.y) / 2] = 0;
                maze[next.x, next.y] = 0;
                stack.Push(next);
            }
            else stack.Pop();
        }

        maze[1, 1] = 0;
        maze[w * 2 - 1, h * 2 - 1] = 0;
        maze[1, 0] = 0;
        maze[w * 2 - 1, h * 2] = 0;
    }

    void BuildMaze(int level)
    {
        LevelTheme theme = themes[level];
        int w = theme.width;
        int h = theme.height;
        float cell = theme.cellSize;
        int gridW = w * 2 + 1;
        int gridH = h * 2 + 1;
        float totalW = gridW * cell;
        float totalH = gridH * cell;
        float margin = cell * 1.5f;

        foreach (var obj in spawnedObjects)
            if (obj != null) Destroy(obj);
        spawnedObjects.Clear();

        // 地面 — 加 margin 确保墙不超出
        GameObject floor = CreateFloor(totalW + margin * 2, totalH + margin * 2, theme.floorColor);
        spawnedObjects.Add(floor);

        Material wallMat = CreateMaterial("WallMat_" + level, theme.wallColor);
        float wallY = theme.wallHeight * 0.5f;
        float halfW = totalW * 0.5f;
        float halfH = totalH * 0.5f;

        for (int x = 0; x < gridW; x++)
        {
            for (int y = 0; y < gridH; y++)
            {
                if (maze[x, y] == 1)
                {
                    float px = -halfW + (x + 0.5f) * cell;
                    float pz = -halfH + (y + 0.5f) * cell;
                    GameObject wall = CreateWall(px, wallY, pz, cell, theme.wallHeight, cell, wallMat);
                    spawnedObjects.Add(wall);
                }
            }
        }

        // 玩家起点
        float startX = -halfW + 1.5f * cell;
        float startZ = -halfH + 1.5f * cell;
        GameObject player = CreatePlayer(startX, 0.4f, startZ, theme.playerColor);
        spawnedObjects.Add(player);

        // 终点
        float endX = -halfW + (gridW - 1.5f) * cell;
        float endZ = -halfH + (gridH - 1.5f) * cell;
        GameObject finish = CreateFinish(endX, 0.5f, endZ, theme.finishColor);
        spawnedObjects.Add(finish);

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.backgroundColor = Color.Lerp(theme.floorColor, Color.black, 0.5f);
            cam.orthographic = true;
            cam.orthographicSize = Mathf.Max(totalW, totalH) * 0.55f;
            cam.transform.position = new Vector3(0, Mathf.Max(totalW, totalH) * 0.75f, 0);
            cam.transform.rotation = Quaternion.Euler(90, 0, 0);
        }
    }

    GameObject CreateFloor(float w, float h, Color color)
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = Vector3.zero;
        // Plane 默认 10×10，缩放后覆盖 [-w/2, w/2]
        floor.transform.localScale = new Vector3(w * 0.1f, 1f, h * 0.1f);
        floor.GetComponent<MeshRenderer>().material = CreateMaterial("FloorMat", color);
        return floor;
    }

    GameObject CreateWall(float x, float y, float z, float sx, float sy, float sz, Material mat)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.tag = "Wall";
        wall.transform.position = new Vector3(x, y, z);
        // 墙块填满整个 cell，紧密无间隙
        wall.transform.localScale = new Vector3(sx, sy, sz);
        wall.GetComponent<MeshRenderer>().material = mat;
        return wall;
    }

    GameObject CreatePlayer(float x, float y, float z, Color color)
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(x, y, z);
        player.transform.localScale = Vector3.one * 0.6f;

        Rigidbody rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.drag = 0.5f;
        rb.angularDrag = 0.5f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionY;

        player.AddComponent<PlayerController>();
        player.GetComponent<MeshRenderer>().material = CreateMaterial("PlayerMat", color);
        return player;
    }

    GameObject CreateFinish(float x, float y, float z, Color color)
    {
        GameObject finish = GameObject.CreatePrimitive(PrimitiveType.Cube);
        finish.name = "Finish";
        finish.transform.position = new Vector3(x, y, z);
        finish.transform.localScale = new Vector3(0.5f, 0.3f, 0.5f);

        // 清除旧的Collider，添加Trigger
        Destroy(finish.GetComponent<Collider>());
        BoxCollider bc = finish.AddComponent<BoxCollider>();
        bc.isTrigger = true;

        Material mat = CreateMaterial("FinishMat", color);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", color * 0.8f);
        finish.GetComponent<MeshRenderer>().material = mat;

        finish.AddComponent<GameManager>();
        return finish;
    }

    Material CreateMaterial(string name, Color color)
    {
        Material mat = new Material(Shader.Find("Standard"));
        mat.name = name;
        mat.color = color;
        return mat;
    }

    public LevelTheme GetCurrentTheme()
    {
        return themes[CurrentLevel % themes.Length];
    }
}