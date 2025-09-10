using UnityEngine;

public class Enemy_Respaner : MonoBehaviour
{

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] respawnPoints;
    [SerializeField] private float cooldown;
    [Space]
    [SerializeField] private float cooldownDecreaseRate = .05f;
    [SerializeField] private float cooldownCap = .7f;
    private float timer;
    private Transform player;

    private void Awake()
    {
        player = GameObject.FindFirstObjectByType<Player>().transform;
    }

    // Update is called once per frame
   private void Update()
    {
        
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            timer = cooldown;
            CreateNewEnemy();

            cooldown = Mathf.Max(cooldownCap, cooldown - cooldownDecreaseRate);
        }
        
    }

    private void CreateNewEnemy()
    {
        int respawnPointIndex = Random.Range(0, respawnPoints.Length);
        Vector3 spawnPoint = respawnPoints[respawnPointIndex].position;

        GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint, Quaternion.identity);

        bool createdOnRight = newEnemy.transform.position.x > player.position.x;
       
        if (createdOnRight)
        {
            newEnemy.GetComponent<Enemy>().Flip();
        }
    }
}
