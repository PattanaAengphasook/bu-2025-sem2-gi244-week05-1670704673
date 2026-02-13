using UnityEngine;

public class WaveController : MonoBehaviour
{
    public Transform[] spawnPoints;

    public Wave wave;
    private int spawnEnemies = 0;
    private float nextSpawntime = 0;

    public void ChangeWave(Wave wave)
    {
        this.wave = wave;
        spawnEnemies = 0;
        nextSpawntime += Time.time;
    }
    public bool IsCompleted()
    {
        return spawnEnemies >= wave.enemyCount;
    }


    void Update()
    {
        float t = Time.time;

        if (spawnEnemies < wave.enemyCount && t > nextSpawntime)
        {
            Spawn();
            spawnEnemies++;
            nextSpawntime = t + wave.spawnInerval;
        }
    }
    void Spawn()
    {
        int enemyIndex = Random.Range(0, wave.enemyPrefabs.Length);
        int pointIndex = Random.Range(0, spawnPoints.Length);

        var prefab = wave.enemyPrefabs[enemyIndex];
        var point = spawnPoints[pointIndex];

        Instantiate(prefab, point.position, Quaternion.Euler(0, 180, 0));
    }
}
