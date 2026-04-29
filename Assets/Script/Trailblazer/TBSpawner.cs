using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Pool;
public class TBSpawner : MonoBehaviour
{
    public static TBSpawner instance;

    [Header("初始位置")]
    public Vector2 Position;
    public float Interval;
    public Vector2[] trailBlazerPositions;
    public int[] RawNum;

    

    [Header("监听")]
    public TBSpawnEventSO tbSpawnEventSO;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        for (int i = 0; i < trailBlazerPositions.Length; i++)
        {
            trailBlazerPositions[i] = new Vector2(Position.x, Position.y - Interval * i);
        }
    }
    private void OnEnable()
    {
        tbSpawnEventSO.OnEventRaised += SpawnNode;
    }
    private void OnDisable()
    {
        tbSpawnEventSO.OnEventRaised -= SpawnNode;
    }
    private void Update()
    {
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        for (int i = 0; i < trailBlazerPositions.Length; i++) 
        {
            trailBlazerPositions[i] = new Vector2(Position.x, Position.y - Interval * i);

            Gizmos.DrawSphere((Vector3)trailBlazerPositions[i], 0.5f);

        }

        
    }

    public void SpawnNode(TBSpawn tBSpawn)
    {
        StartCoroutine(SpawnNodeInInerval(tBSpawn));
    }

    private IEnumerator SpawnNodeInInerval(TBSpawn tBSpawn)
    {

        for (int i = 0; i < tBSpawn.num; i++)
        {
            int n;
            if (tBSpawn.isRandomSpawn)
            {
                //随机行数
                n = Random.Range(0, RawNum.Length);
            }
            else
            {
                //均匀出怪
                n = CaculateMiniRaw();
            }
            Spawn(tBSpawn.pair, n);
            //统计僵尸

            RawNum[n]++;

            TBManager.instance.TBNumber++;

            yield return new WaitForSeconds(tBSpawn.interval);
        }
    }

    public void Spawn(TBPrefabPair pair, int line)
    {
        ObjectPool<GameObject> pool = TBManager.instance.GetPool(pair.TBPrefab);
        GameObject tb =  pool.Get();
        if(line > trailBlazerPositions.Length - 1)
        {
            Debug.LogError("僵尸出现的行数，超越了trailBlazerPosition");
            return;
        }
        tb.GetComponent<TrailBlazer>().Init(line);
        tb.transform.position = trailBlazerPositions[line];
        tb.GetComponent<TrailBlazer>().BePlaced(); // 立即激活刷怪点生成的僵尸

        Debug.Log("Spawn " + pair.type + " in line " + line);
    }

    private int CaculateMiniRaw()
    {
        //判断现在哪一行出的怪最少
        if(RawNum == null)
        {
            Debug.LogError("你没有为RawNum进行赋值");
            return 0;
        }
        int n = Random.Range(0, RawNum.Length);
        //设置随机数是为了防止，当一些行的数目相同的时候，永远从最上方出怪；
        int min = RawNum[n];
        for (int i = 0; i < RawNum.Length; i++)
        {
            if (RawNum[i] < min)
            {
                min = RawNum[i];
                n = i;
            }
        }
        return n;
    }
}
