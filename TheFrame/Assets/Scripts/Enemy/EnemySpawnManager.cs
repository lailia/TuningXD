using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemySpawnManager : MonoBehaviour
{
    //적 오브젝트
    public GameObject EnemyPrefab;

    //풀 매니저
    public ObjectPoolManager poolManager;

    //드랍아이템 매니저
    public DropItemManager dropItemManager;

    //순찰 경로
    public Dictionary<int, List<Vector3>> patrolRoutes = new Dictionary<int, List<Vector3>>();

    public void Start()
    {
        List<Vector3> patrolRoute_1 = new List<Vector3>();
        List<Vector3> patrolRoute_2 = new List<Vector3>();

        patrolRoute_1.Add(new Vector3(0f, 0f, 20f));
        patrolRoute_1.Add(new Vector3(5f, 0f, 20f));

        patrolRoute_2.Add(new Vector3(15f, 0f, 20f));
        patrolRoute_2.Add(new Vector3(15f, 0f, 10f));

        patrolRoutes.Add(0, patrolRoute_1);
        patrolRoutes.Add(1, patrolRoute_2);
    }

    //SpawnEnemy(생성 위치)
    public void SpawnEnemy(Vector3 spawnPos, List<Vector3> patrolRoute)
    {
        GameObject enemyObj = Instantiate(EnemyPrefab);
        Enemy enemy = enemyObj.GetComponent<Enemy>();

        enemy.Initialize(patrolRoute, poolManager, dropItemManager);
        enemy.transform.position = spawnPos;
    }

    //키를 누르면 적 생성
    public void Spawn(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            List<Vector3> patrolRoute = patrolRoutes[Random.Range(0, patrolRoutes.Count)];
            SpawnEnemy(patrolRoute[0], patrolRoute);
        }
    }
}
