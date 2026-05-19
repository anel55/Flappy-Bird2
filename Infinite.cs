using UnityEngine;
using System.Collections.Generic;


public class Infinite : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject roadPrefab;
    public GameObject leftAllPrefab;
    public GameObject rightAllPrefab;
    public GameObject pipePrefab;
    public GameObject pipePiranhaPrefab;
    public GameObject treePrefab;
    public GameObject obstaclePrefab;

    [Header("Tree settings")]
    public float treeSpawnChance = 0.3f;
    public Color[] lightColors = { Color.yellow, Color.red, Color.blue, Color.green };

    [Header("Rotation")]
    public Vector3 roadRotation     = new Vector3(90, 0, 0);
    public Vector3 leftRotation     = new Vector3(0, 180, 0);
    public Vector3 rightRotation    = new Vector3(-180, 0, -180);
    public Vector3 pipeRotation     = new Vector3(0, 0, 0);
    public Vector3 obstacleRotation = new Vector3(0, 0, 0);

    [Header("Lengths")]
    public float roadLength  = 75f;
    public float leftLength  = 75f;
    public float rightLength = 75f;

    [Header("Spawn settings")]
    [Range(0f, 1f)] public float pipeSpawnChance     = 0.7f;
    [Range(0f, 1f)] public float obstacleSpawnChance = 0.8f;
    public float spawnOffsetZ = 10f;

    [Header("Piranha Pipe variant")]
    public int piranhaActivationScore = 20;
    [Range(0f, 1f)] public float piranhaVariantChance = 0.5f;

    [Header("Obstacle position")]
    public float obstacleMinX = -8f, obstacleMaxX = 8f;
    public float obstacleMinY = -3f, obstacleMaxY = 4f;
    public Vector3 obstacleScale = Vector3.one;

    [Header("Obstacle movement (SideMode)")]
    public float obstacleMinSpeed = 2f;
    public float obstacleMaxSpeed = 5f;

    [Header("Spawn ahead/behind")]
    public float spawnAhead    = 400f;
    public float destroyBehind = 200f;

    [Header("Building offsets")]
    public float leftOffsetX  = -20f;
    public float rightOffsetX =  20f;

    float roadX, leftX, rightX;
    Transform player;

    readonly List<GameObject> roads     = new();
    readonly List<GameObject> lefts     = new();
    readonly List<GameObject> rights    = new();
    readonly List<GameObject> pipes     = new();
    readonly List<GameObject> obstacles = new();

    float nextRoadZ, nextLeftZ, nextRightZ;
    bool isSideMode;
    int currentSideModeCount;

    void Start()
    {
        roadX = transform.position.x;
        leftX = transform.position.x + leftOffsetX;
        rightX = transform.position.x + rightOffsetX;

        var go = GameObject.FindGameObjectWithTag("Player");
        if (go != null) player = go.transform;

        nextRoadZ = nextLeftZ = nextRightZ = transform.position.z;

        for (int i = 0; i < 8; i++) SpawnAll();
        HideAllObstacles();
    }

    void Update()
    {
        if (player == null) return;

        while (nextRoadZ > player.position.z - spawnAhead) SpawnAll();

        Cleanup(roads); Cleanup(lefts); Cleanup(rights);
        Cleanup(pipes); Cleanup(obstacles);
    }

    void SpawnAll()
    {
        if (roadPrefab != null)
            roads.Add(Instantiate(roadPrefab,
                new Vector3(roadX, 0, nextRoadZ),
                Quaternion.Euler(roadRotation)));
        nextRoadZ -= roadLength;

        if (leftAllPrefab != null)
        {
            lefts.Add(Instantiate(leftAllPrefab,
                new Vector3(leftX, 0, nextLeftZ),
                Quaternion.Euler(leftRotation)));
            SpawnTreeWithLight(new Vector3(leftX + 6, 0, nextLeftZ + 20));
            SpawnTreeWithLight(new Vector3(leftX + 6, 0, nextLeftZ + 50));
        }
        nextLeftZ -= leftLength;

        if (rightAllPrefab != null)
        {
            rights.Add(Instantiate(rightAllPrefab,
                new Vector3(rightX, 0, nextRightZ),
                Quaternion.Euler(rightRotation)));
            SpawnTreeWithLight(new Vector3(rightX - 6, 0, nextRightZ + 20));
            SpawnTreeWithLight(new Vector3(rightX - 6, 0, nextRightZ + 50));
        }
        nextRightZ -= rightLength;

        // Выбираем какую трубу спавнить
        if (Random.value <= pipeSpawnChance)
        {
            int score = ScoreManager.Instance != null ? ScoreManager.Instance.score : 0;

            bool usePiranhaVariant = pipePiranhaPrefab != null
                                     && score >= piranhaActivationScore
                                     && Random.value <= piranhaVariantChance;

            var prefabToSpawn = usePiranhaVariant ? pipePiranhaPrefab : pipePrefab;

            if (prefabToSpawn != null)
            {
                var pipe = Instantiate(prefabToSpawn,
                    new Vector3(roadX, 0, nextRoadZ + spawnOffsetZ),
                    Quaternion.Euler(pipeRotation));
                if (isSideMode) pipe.SetActive(false);
                pipes.Add(pipe);
            }
        }

        // Спавн препятствия (только в SideMode)
        if (obstaclePrefab != null && Random.value <= obstacleSpawnChance)
        {
            float rx = Random.Range(obstacleMinX, obstacleMaxX);
            float ry = Random.Range(obstacleMinY, obstacleMaxY);
            var obs = Instantiate(obstaclePrefab,
                new Vector3(rx, ry, nextRoadZ + spawnOffsetZ),
                Quaternion.Euler(obstacleRotation));
            obs.tag = "SideObstacle";
            obs.transform.localScale = obstacleScale;

            if (isSideMode)
            {
                obs.SetActive(true);
                if (currentSideModeCount >= 1)
                    AddMovement(obs);
            }
            else
            {
                obs.SetActive(false);
            }

            obstacles.Add(obs);
        }
    }

    void AddMovement(GameObject obs)
    {
        var mov = obs.GetComponent<ObstacleMovement>();
        if (mov != null) return;
        mov = obs.AddComponent<ObstacleMovement>();
        mov.minX  = obstacleMinX;
        mov.maxX  = obstacleMaxX;
        mov.speed = Random.Range(obstacleMinSpeed, obstacleMaxSpeed);
        mov.SetRandomDirection();
    }

    void Cleanup(List<GameObject> list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (list[i] == null) { list.RemoveAt(i); continue; }
            if (list[i].transform.position.z > player.position.z + destroyBehind)
            {
                Destroy(list[i]);
                list.RemoveAt(i);
            }
        }
    }

    void SpawnTreeWithLight(Vector3 pos)
    {
        if (treePrefab == null || Random.value > treeSpawnChance) return;
        var tree = Instantiate(treePrefab, pos, Quaternion.identity);

        var lightObj = new GameObject("TreeLight");
        lightObj.transform.parent = tree.transform;
        lightObj.transform.localPosition = new Vector3(0, 4, 0);

        var l = lightObj.AddComponent<Light>();
        l.type      = LightType.Point;
        l.color     = lightColors[Random.Range(0, lightColors.Length)];
        l.range     = 15f;
        l.intensity = 8f;
    }

    public void EnableSideMode(int sideModeCount)
    {
        isSideMode = true;
        currentSideModeCount = sideModeCount;

        foreach (var p in pipes) if (p != null) p.SetActive(false);

        foreach (var o in obstacles)
        {
            if (o == null) continue;
            o.SetActive(true);
            if (sideModeCount >= 1)
                AddMovement(o);
        }
    }

    public void DisableSideMode()
    {
        isSideMode = false;

        foreach (var p in pipes) if (p != null) p.SetActive(true);

        foreach (var o in obstacles)
        {
            if (o == null) continue;
            o.SetActive(false);
            var mov = o.GetComponent<ObstacleMovement>();
            if (mov != null) mov.enabled = false;
        }
    }

    void HideAllObstacles()
    {
        foreach (var o in obstacles)
            if (o != null) o.SetActive(false);
    }
}


public class ObstacleMovement : MonoBehaviour
{
    public float speed = 3f;
    public float minX  = -8f;
    public float maxX  =  8f;

    private int direction = 1;

    public void SetRandomDirection()
    {
        direction = Random.value > 0.5f ? 1 : -1;
    }

    void Update()
    {
        transform.position += Vector3.right * direction * speed * Time.deltaTime;

        if (transform.position.x >= maxX)
        {
            transform.position = new Vector3(maxX, transform.position.y, transform.position.z);
            direction = -1;
        }
        else if (transform.position.x <= minX)
        {
            transform.position = new Vector3(minX, transform.position.y, transform.position.z);
            direction = 1;
        }
    }
}