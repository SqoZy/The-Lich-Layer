using UnityEngine;

public class BarrierManager : MonoBehaviour
{
    private GameObject barrierTriggers;
    private GameObject barrierPart;
    private GameObject[] barrierSummoners;
    private GameObject[] barrierParts;
    private BossController boss;
    void Start()
    {
        barrierTriggers = transform.Find("BarrierSummoners").gameObject;
        barrierSummoners = new GameObject[barrierTriggers.transform.childCount];
        for (int i = 0; i < barrierTriggers.transform.childCount; i++)
        {
            barrierSummoners[i] = barrierTriggers.transform.GetChild(i).gameObject;
        }

        barrierPart = transform.Find("BarrierParts").gameObject;
        barrierParts = new GameObject[barrierPart.transform.childCount];
        for (int i = 0; i < barrierPart.transform.childCount; i++)
        {
            barrierParts[i] = barrierPart.transform.GetChild(i).gameObject;
        }

        boss = GameObject.Find("Boss").GetComponent<BossController>();
        ActivateBarrier();
    }

    public void DeactivateSummoner(GameObject summoner)
    {
        int index = System.Array.IndexOf(barrierSummoners, summoner);
        if (index != -1)
        {
            barrierSummoners[index].SetActive(false);
            CheckSummoners();
        }
        if (!CheckSummoners())
        {
            DeactivateBarrier();
        }
    }

    public bool CheckSummoners() 
    {
        foreach (GameObject summoner in barrierSummoners)
        {
            if (summoner.activeInHierarchy && summoner.transform.position.y >= 1)
            {
                return true;
            }
        }
        return false;
    }

    private void DeactivateBarrier()
    {
        foreach (GameObject part in barrierParts)
        {
            part.SetActive(false);
        }
        boss.Shielded = false;
    }

    public void ActivateBarrier()
    {
        if (!CheckSummoners()) return;

        foreach (GameObject part in barrierParts)
        {
            part.SetActive(true);
        }
        boss.Shielded = true;
    }
}
