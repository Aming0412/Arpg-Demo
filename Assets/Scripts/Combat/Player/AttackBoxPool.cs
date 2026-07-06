using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// 玩家固定攻击盒对象池（移动攻击盒仍走 Instantiate/Destroy）。
/// </summary>
public class AttackBoxPool : MonoBehaviour
{
    private static AttackBoxPool instance;

    public static AttackBoxPool Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<AttackBoxPool>();
                if (instance == null)
                {
                    var go = new GameObject(nameof(AttackBoxPool));
                    instance = go.AddComponent<AttackBoxPool>();
                }
            }
            return instance;
        }
    }

    [SerializeField] private int defaultCapacity = 8;
    [SerializeField] private int maxSize = 32;

    private GameObject attackBoxPrefab;
    private Transform poolRoot;
    private ObjectPool<GameObject> pool;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        Initialize();
    }

    void Initialize()
    {
        if (pool != null)
            return;

        attackBoxPrefab = Resources.Load<GameObject>("AttackBox");
        if (attackBoxPrefab == null)
        {
            Debug.LogError("AttackBoxPool: Resources/AttackBox prefab not found.");
            return;
        }

        poolRoot = new GameObject("AttackBox_Pooled").transform;
        poolRoot.SetParent(transform);

        pool = new ObjectPool<GameObject>(
            CreateInstance,
            OnGetFromPool,
            OnReleaseToPool,
            OnDestroyPooledObject,
            collectionCheck: true,
            defaultCapacity: defaultCapacity,
            maxSize: maxSize);
    }

    GameObject CreateInstance()
    {
        var go = Instantiate(attackBoxPrefab, poolRoot);
        go.SetActive(false);
        return go;
    }

    static void OnGetFromPool(GameObject go)
    {
        go.SetActive(true);
    }

    void OnReleaseToPool(GameObject go)
    {
        var ctrl = go.GetComponent<AttackBoxController>();
        if (ctrl != null)
            ctrl.OnReleaseToPool();

        go.SetActive(false);
        go.transform.SetParent(poolRoot);
    }

    static void OnDestroyPooledObject(GameObject go)
    {
        Destroy(go);
    }

    public GameObject Get(Vector3 position, Quaternion rotation)
    {
        if (pool == null)
            Initialize();
        if (pool == null)
            return null;

        var go = pool.Get();
        go.transform.SetPositionAndRotation(position, rotation);
        return go;
    }

    public void Release(GameObject go)
    {
        if (pool == null || go == null)
            return;
        pool.Release(go);
    }
}
