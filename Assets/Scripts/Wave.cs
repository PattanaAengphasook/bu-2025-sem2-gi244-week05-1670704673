
using System;
using UnityEngine;

[Serializable]
public class Wave
{
    public GameObject[] enemyPrefabs;
    public int enemyCount;
    public float spawnInerval = 1f;
    public float waveInterval = 5f;
}