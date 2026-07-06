using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LockOnArcLine : MonoBehaviour
{
    public Transform player;           // 玩家
    public int segmentCount = 20;      // 弧线分段
    public float arcHeight = 0.5f;     // 上下弧度
    public float arcSideOffset = 0.5f; // 左右弧度
    public bool curveToLeft = true;    // 是否往左弯

    private LineRenderer line;
    private ThirdPersonCam TPC;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = segmentCount;
        line.startWidth = 0.02f;
        line.endWidth = 0.02f;
        line.material = new Material(Shader.Find("Unlit/Color"));
        line.material.color = Color.white;
    }

    void Start()
    {
        // 自动在场景中寻找 ThirdPersonCam
        TPC = FindObjectOfType<ThirdPersonCam>();
        if (TPC != null && player == null)
            player = TPC.player;
    }

    void Update()
    {
        // 若无TPC或玩家则隐藏
        if (TPC == null || player == null)
        {
            line.enabled = false;
            return;
        }

        // 若没锁定敌人或未处于锁定状态，则隐藏弧线
        if (!TPC.m_lock || TPC.lockTarget == null)
        {
            line.enabled = false;
            return;
        }

        // 绘制弧线
        line.enabled = true;
        DrawArc(player.position + Vector3.up * 1.2f, TPC.lockTarget.position + Vector3.up * 1.2f);
    }

    void DrawArc(Vector3 start, Vector3 end)
    {
        Vector3 dir = end - start;
        Vector3 sideDir = Vector3.Cross(Vector3.up, dir).normalized;

        // 用相机方向修正偏移方向
        if (TPC != null && TPC.CameraTarget != null)
        {
            sideDir = TPC.CameraTarget.transform.right;
            if (curveToLeft)
                sideDir = -sideDir;
        }

        for (int i = 0; i < segmentCount; i++)
        {
            float t = i / (float)(segmentCount - 1);

            // 基础插值
            Vector3 pos = Vector3.Lerp(start, end, t);

            // 上抛
            float height = Mathf.Sin(t * Mathf.PI) * arcHeight;
            pos.y += height;

            // 左右偏移
            float side = Mathf.Sin(t * Mathf.PI) * arcSideOffset;
            pos += sideDir * side;

            line.SetPosition(i, pos);
        }
    }
}
