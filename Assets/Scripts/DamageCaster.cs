using UnityEngine;

public class DamageCaster : MonoBehaviour
{
    public ExtDebug ed;
    public BoxCollider origin;
    public GameObject myVFX;
    public GamePlay gamePlay;
    public GameObject cutVFX;
    
    void SpawnEffect(Vector3 pos)
    {
        GameObject spawnedVFX = Instantiate(myVFX, pos, Quaternion.identity);
        Destroy(spawnedVFX, 5f);
    }
    private void Start()
    {
        ed = new ExtDebug();
        gamePlay = GameObject.FindGameObjectWithTag("GamePlay").GetComponent<GamePlay>();
    }

    public void CutRotate()
    {
        if (transform.CompareTag("Player"))
        {
            RaycastHit[] res = new RaycastHit[5];
            int hits = Physics.BoxCastNonAlloc(origin.bounds.center, Vector3.one * 2.5f, transform.up, res, Quaternion.identity, 0f);
            if (hits != 0)
            {
                for (int i = 0; i < hits; i++)
                {
                    if (res[i].transform.CompareTag("Enemy"))
                    {
                        transform.rotation =
                            Quaternion.LookRotation(res[i].transform.position - transform.position, Vector3.up);
                        break;
                    }
                }
            }
        } else if (transform.CompareTag("Enemy"))
        {
            RaycastHit[] res = new RaycastHit[5];
            int hits = Physics.BoxCastNonAlloc(origin.bounds.center, Vector3.one * 2.5f, transform.up, res, Quaternion.identity, 0f);
            if (hits != 0)
            {
                for (int i = 0; i < hits; i++)
                {
                    if (res[i].transform.CompareTag("Player"))
                    {
                        transform.rotation =
                            Quaternion.LookRotation(res[i].transform.position - transform.position, Vector3.up);
                        break;
                    }
                }
            }
        }
    }

    public void CutEffect()
    {
        GameObject tempVFX = Instantiate(cutVFX, transform.position + Vector3.up * 1.5f, Quaternion.identity);
        Destroy(tempVFX, 1.2f);
    }

    public void CutSound()
    {
        gamePlay.backGroundMusic.PlaySound(gamePlay.backGroundMusic.hit);
    }

    public void DealDamage()
    {
        if (transform.CompareTag("Player"))
        {
            RaycastHit[] res = new RaycastHit[5];
            int hits = Physics.BoxCastNonAlloc(origin.bounds.center, origin.bounds.extents * 1.5f, transform.forward, res, Quaternion.identity, 1.3f);
            if (hits != 0)
            {
                for (int i = 0; i < hits; i++)
                {
                    if (res[i].transform.CompareTag("Enemy"))
                    {
                        SpawnEffect(res[i].transform.position);
                        res[i].transform.GetComponent<EnemyMovement>().enemyHealth -= gamePlay.playerDamage;
                    }
                }
            }
        } else if (transform.CompareTag("Enemy"))
        {
            RaycastHit[] res = new RaycastHit[5];
            int hits = Physics.BoxCastNonAlloc(origin.bounds.center + transform.forward * 1.3f, origin.bounds.extents * 1f, Vector3.forward, res, Quaternion.identity, 1.2f);
            if (hits != 0)
            {
                for (int i = 0; i < hits; i++)
                {
                    if (res[i].transform.CompareTag("Player"))
                    {
                        gamePlay.backGroundMusic.PlaySound(gamePlay.backGroundMusic.oof);
                        SpawnEffect(res[i].transform.position);
                        gamePlay.playerHealth -= 20;
                    }
                }
            }
        }
    }

    private void Update()
    {
        //ed.DrawBoxCastBox(origin.bounds.center + transform.forward * 1.3f, origin.bounds.extents * 1.5f, Quaternion.identity,transform.forward, 1.2f, Color.blue);
        ed.DrawBoxCastBox(origin.bounds.center, Vector3.one * 2.5f, Quaternion.identity, transform.forward, 0f, Color.blue);
    }
}
