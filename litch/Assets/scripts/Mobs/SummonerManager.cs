using UnityEngine;
using System.Collections;

public class SummonerManager : MobManager
{
    BarrierManager barrierManager;
    private readonly float respawnTime = 10f;
    private readonly float DeathAnimation = 2.1f;
    private LineRenderer lineRenderer;
    private Animator summonerAnimator;
    public Vector3 respawnLocation;
    public GameObject roomMobs;
    protected override void Start()
    {
        barrierManager = GetComponentInParent<BarrierManager>();
        summonerAnimator = GetComponent<Animator>();

        target = barrierManager.GetComponentInChildren<Transform>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.SetPosition(1, target.position);
        lineRenderer.useWorldSpace = true;
        lineRenderer.SetPosition(0, transform.position + Vector3.up * 2);
    }

    protected override void Die()
    {
        respawnLocation = transform.position;
        summonerAnimator.SetBool("death", true);
        StartCoroutine(DieCoroutine());
    }

    protected IEnumerator DieCoroutine()
    {
        yield return new WaitForSeconds(DeathAnimation);
        if (roomMobs != null)
        {
            foreach (Transform child in roomMobs.transform)
            {
                ZombieManager zombieManager = child.GetComponent<ZombieManager>();
                SkeletonManager skeletonManager = child.GetComponent<SkeletonManager>();
                if (zombieManager != null) zombieManager.enabled = true;   
                else if (skeletonManager != null) skeletonManager.enabled = true;
                Animator animator = child.GetComponent<Animator>();
                animator.enabled = true;
            }
        }
        barrierManager.DeactivateSummoner(gameObject);
        Invoke("Respawn", respawnTime);
    }

    protected void Respawn()
    {
        gameObject.SetActive(true);
        summonerAnimator.SetBool("reviving", true);
        transform.position = new Vector3(transform.position.x, respawnLocation.y - 2, transform.position.z);
        StartCoroutine(RespawnCoroutine());
    }

    private IEnumerator RespawnCoroutine()
    {
        yield return new WaitForSeconds(respawnTime);
        Debug.Log("barrier activated");
        summonerAnimator.SetBool("death", false);
        summonerAnimator.SetBool("reviving", false);
        if (barrierManager != null && barrierManager.CheckSummoners())
        {
            barrierManager.ActivateBarrier();
        }
    }

    protected override void Move()
    {
        if (transform.position.y < respawnLocation.y)
        {
            lineRenderer.enabled = false;
            transform.position += Vector3.up * 0.25f * Time.deltaTime;
        }
        else
        {
            lineRenderer.enabled = true;
        }
    }
}
