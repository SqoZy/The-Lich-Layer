using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;


public class BossController : MonoBehaviour
{
    [SerializeField] private GameObject[] orbPrefabs;
    [SerializeField] private PillarController[] pillarControllers;
    [SerializeField] private Transform staffLocation;
    [SerializeField] private GameObject meteorPrefab;
    [SerializeField] private Transform meteorLocation;
    [SerializeField] private float timeBetweenOrbs;

    private readonly float maxHealth = 100f;
    private float currentHealth;
    private HealthManager healthManager;
    private bool shielded;
    private int orbCount;
    private bool isShooting;
    private bool fightStarted;

    void Start()
    {
        currentHealth = maxHealth;
        healthManager = FindObjectOfType<HealthManager>();

        shielded = true;
    }

    private void SpawnOrb()
    {
        int orbIndex = Random.Range(0, orbPrefabs.Length);
        Instantiate(orbPrefabs[orbIndex], staffLocation.position, Quaternion.identity);
    }

    private void SpawnMeteor()
    {
        Instantiate(meteorPrefab, meteorLocation.position, Quaternion.identity);
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth > 0)
        {
            currentHealth -= damage;
            healthManager.TakeDamage(false, damage);
        }
        else
        {
            SceneManager.LoadScene("GameEnd", LoadSceneMode.Single);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    void Update()
    {
        if (fightStarted && !isShooting)
        {
            StartCoroutine(BossShoot());
        }
    }

    private IEnumerator BossShoot()
    {
        isShooting = true;
        yield return new WaitForSeconds(timeBetweenOrbs); // Wait to shoot
        orbCount++;
        if (orbCount % 2 == 0) SpawnMeteor();
        if (orbCount % 5 == 0)
        {
            var destroyedPillars = new List<PillarController>();
            foreach (PillarController pillar in pillarControllers)
            {
                if (pillar.state == PillarController.PillarState.Inactive) destroyedPillars.Add(pillar);
            }

            if (destroyedPillars.Count > 0)
            {
                int randomIndex = Random.Range(0, destroyedPillars.Count);
                destroyedPillars[randomIndex].StartCoroutine(destroyedPillars[randomIndex].RespawnPillar());
            }
        }

        //else SpawnOrb();
        isShooting = false;
    }

    public bool Shielded
    {
        get { return shielded; }
        set { shielded = value; }
    }

    public bool FightStarted
    {
        get { return fightStarted; }
        set { fightStarted = value; }
    }
}
