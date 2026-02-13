using UnityEngine;

public class WaveSpawnManager : MonoBehaviour
{
    public Wave[] waves;
    public WaveController waveController;
    private int currenWave;

    void Start()
    {
        currenWave = 0;
        waveController.ChangeWave(waves[0]);
    }

    void Update()
    {
        if (waveController.IsCompleted())
        {
            currenWave++;
            waveController.ChangeWave(waves[currenWave]);
        }
    }
}