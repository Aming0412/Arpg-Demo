using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MashTrail : MonoBehaviour
{
    public float ActiveTime = 2f;
    [Header("Mesh Related")]
    public float meshRefreshRate = 0.1f;
    public float MeshDistroyDelay = 2f;
    public Transform PositionToSpawn;
    [Header("Shader Related")]
    public Material[] mats;
    public string ShaderVarRef;
    public float ShaderVarRate = 0.1f;
    public float ShaderVarRefreshRate = 0.05f;
    public bool isTrailActive;
    private SkinnedMeshRenderer[] SMRs;//判断有多少蒙皮网格渲染器

    void Start()
    {

    }

    void Update()
    {
        // if(Input.GetKeyDown(KeyCode.LeftShift) && !isTrailActive)
        // {
        //     isTrailActive = true;
        //     StartCoroutine(ActivateTrail(ActiveTime));
        // }
        // isTrailActive = true;
        // StartCoroutine(ActivateTrail(ActiveTime));
    }

    public IEnumerator ActivateTrail(float TimeActive)
    {
        while (TimeActive > 0)//如果time大于0，则移除一个网格刷新率变量
        {
            TimeActive -= meshRefreshRate;

            if (SMRs == null)
                //蒙皮网格渲染器等于获取子组件
                SMRs = GetComponentsInChildren<SkinnedMeshRenderer>();

            for (int i = 0; i < SMRs.Length; i++)//遍历每个蒙皮网格,并为每个网格创建新的游戏对象
            {
                GameObject GO = new GameObject();
                GO.transform.SetPositionAndRotation(PositionToSpawn.position, PositionToSpawn.rotation);

                MeshRenderer mr = GO.AddComponent<MeshRenderer>();//添加两个组件，网格渲染器，网格过滤器(先缓存)
                MeshFilter mf = GO.AddComponent<MeshFilter>();

                Mesh mesh = new Mesh();
                SMRs[i].BakeMesh(mesh);

                mf.mesh = mesh;
                mr.materials = mats;

                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;//关闭render的阴影

                StartCoroutine(AnimateMaterialFloat(mr.material, 0, ShaderVarRate, ShaderVarRefreshRate));

                Destroy(GO, MeshDistroyDelay);
            }

            yield return new WaitForSeconds(meshRefreshRate);// 按照刷新率间隔创建新的网格
        }
        //激活时间归零，不在处于激活状态
        isTrailActive = false;
    }

    IEnumerator AnimateMaterialFloat(Material mat, float goal, float rate, float refreshRate)//接收一个材质 浮点目标 速率 刷新率
    {
        float ValueToAnimate = mat.GetFloat(ShaderVarRef);

        while (ValueToAnimate > goal)
        {
            ValueToAnimate -= rate;
            mat.SetFloat(ShaderVarRef, ValueToAnimate);
            yield return new WaitForSeconds(refreshRate);
        }
    }
}
