using UnityEngine;

public class SpawnLawan : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject spawnPoint;
    [SerializeField] private float delay = 1f;
    [SerializeField] private float spamInterval = 3f;
    void Start()
    {
        //Invoke(nameof(SpawnEnemy), delay);
        InvokeRepeating(nameof(SpawnEnemy), delay, spamInterval);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnPoint == null)
        {
            Debug.LogError("Prefab atau SpawnPoint belum di-assign");
            return;
        }
        Instantiate(enemyPrefab, spawnPoint.transform.position, Quaternion.identity);
    }

    public void StopSpawning() 
    {
        CancelInvoke(nameof(SpawnEnemy));
    }
}
