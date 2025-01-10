using UnityEngine;

public class MobSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] mobPrefabs;

    public void SpawnMob(Vector3 position, int mobType)
    {
        int randomMobType = Random.Range(0, mobPrefabs.Length);
        Instantiate(mobPrefabs[randomMobType], position, Quaternion.identity);
    }
}
