using UnityEngine;

public class SummonerManager : MobManager
{
    BarrierManager barrierManager;
    private readonly float respawnTime = 10f;
    private LineRenderer lineRenderer;
    public Vector3 respawnLocation;
    protected override void Start()
    {
        barrierManager = GetComponentInParent<BarrierManager>();

        target = barrierManager.GetComponentInChildren<Transform>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.SetPosition(1, target.position);
        lineRenderer.useWorldSpace = true;
        lineRenderer.SetPosition(0, transform.position);
    }

    protected override void Die()
    {
        respawnLocation = transform.position;
        barrierManager.DeactivateSummoner(gameObject);
        Invoke("Respawn", respawnTime);
    }

    protected void Respawn()
    {
        gameObject.SetActive(true);
        transform.position = new Vector3(transform.position.x, respawnLocation.y - 2, transform.position.z);
        barrierManager.Invoke("ActivateBarrier", respawnTime);
    }

    protected override void Move()
    {
        if (transform.position.y < respawnLocation.y)
        {
            lineRenderer.enabled = false;
            transform.position += Vector3.up * 0.25f * Time.deltaTime;
        } else {
            lineRenderer.enabled = true;
        }
    }
}
