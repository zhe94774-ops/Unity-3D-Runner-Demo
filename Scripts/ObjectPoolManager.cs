using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance;

    public GameObject[] coinPrefabs;
    public GameObject[] obstaclePrefabs;
    public int coinPoolSize = 20;
    public int obstaclePoolSize = 20;

    private Queue<GameObject> coinPool = new Queue<GameObject>();
    private Queue<GameObject> obstaclePool = new Queue<GameObject>();

    void Awake()
    {
        Instance = this;
        Fill(coinPool, coinPrefabs, coinPoolSize);
        Fill(obstaclePool, obstaclePrefabs, obstaclePoolSize);
    }

    void Fill(Queue<GameObject> pool, GameObject[] prefabs, int size)
    {
        for (int i = 0; i < size; i++)
        {
            GameObject obj = Instantiate(prefabs[Random.Range(0, prefabs.Length)]);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject SpawnCoin(Vector3 position) => Take(coinPool, coinPrefabs, position);
    public GameObject SpawnObstacle(Vector3 position) => Take(obstaclePool, obstaclePrefabs, position);

    GameObject Take(Queue<GameObject> pool, GameObject[] prefabs, Vector3 position)
    {
        //GameObject obj = pool.Count > 0
        //    ? pool.Dequeue()
        //    : Instantiate(prefabs[Random.Range(0, prefabs.Length)]);
        GameObject obj = null;
        while (pool.Count > 0)
        {
            obj = pool.Dequeue();
            if (obj != null) break;
        }
        if (obj == null)
        {
            obj = Instantiate(prefabs[Random.Range(0,prefabs.Length)]);
        }

        obj.transform.position = position;
        obj.transform.rotation = Quaternion.identity;
        obj.SetActive(true);
        return obj;
    }

    public void ReturnObstacle(GameObject obj)
    {
        if (obj == null) return;
        obj.transform.SetParent(transform);
        obj.SetActive(false);
        if (obj.tag == "Coin") coinPool.Enqueue(obj);
        else obstaclePool.Enqueue(obj);
    }
}
