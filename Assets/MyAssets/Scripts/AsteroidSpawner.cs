using UnityEngine;
public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public float padding = 1f;
    public float minSpawnTime = 1;
    public float maxSpawnTime = 3;
    private float timer;
    private
    void Start()
    {
        ResetTimer();
    }
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Spawn();
            ResetTimer();
        }
    }
    private void Spawn()
    {
        // instantiate new GO from prefab on position off screen
        Instantiate(asteroidPrefab, GetRandomPositionOffScreen(),
        Quaternion.identity, transform);
    }
    private void ResetTimer()
    {
        timer = Random.Range(minSpawnTime, maxSpawnTime);
    }
    private Vector3 GetRandomPositionOffScreen()
    {
        // randomly choose which side to spawn
        int side = Random.Range(0, 4);
        // define padding as percentual screen w/h
        float paddingWidth = Screen.width * padding;
        float paddingHeight = Screen.height * padding;
        // define position vector in screen space
        Vector3 screenPosition = Vector3.zero;
        switch (side)
        {
            case 0: // top
                screenPosition = new Vector3(Random.Range(-paddingWidth,
                Screen.width + paddingWidth), Screen.height + paddingHeight);
                break;
            case 1: // right
                screenPosition = new Vector3(Screen.width + paddingWidth,
                Random.Range(-paddingHeight, Screen.height + paddingHeight));
                break;
            case 2: // bottom
                screenPosition = new Vector3(Random.Range(-paddingWidth,
                Screen.width + paddingWidth), -paddingHeight);
                break;
            case 3: // left
                screenPosition = new Vector3(-paddingWidth, Random.Range(-
                paddingHeight, Screen.height + paddingHeight));
                break;
        }
        // convert from view port space to world space
        Vector3 spawnPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        spawnPosition.y = 0;
        return spawnPosition;
    }
}