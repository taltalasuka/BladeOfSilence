using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public NavMeshAgent navMeshAgent;
    public Transform target;
    public Animator animator;
    private bool _hasCut;
    public int enemyHealth;
    private float _waitCounter;
    public BoxCollider origin;
    private bool _isChasing;
    public ExtDebug ed;

    private void Update()
    {
        if (!_isChasing)
        {
            if (_waitCounter <= 4f)
            {
                _waitCounter += Time.deltaTime;
            }
            else
            {
                _hasCut = false;
                navMeshAgent.SetDestination(RandomNavmeshLocation(15f));
                _waitCounter = 0f;
            }
        }
        if (enemyHealth <= 0)
        {
            transform.GetComponentInParent<GamePlay>().enemyCount--;
            Destroy(gameObject);
        }
        if (!_hasCut)
        {
            RaycastHit[] res = new RaycastHit[5];
            int hits = Physics.BoxCastNonAlloc(origin.bounds.center + transform.forward * 1.3f, origin.bounds.extents, transform.forward, res, Quaternion.identity, 5f);
            ed.DrawBoxCastBox(origin.bounds.center + transform.forward * 1.3f, origin.bounds.extents, Quaternion.identity,transform.forward, 5f, Color.yellow);
            if (hits != 0)
            {
                for (int i = 0; i < hits; i++)
                {
                    if (res[i].transform.CompareTag("Player"))
                    {
                        navMeshAgent.SetDestination(target.position);
                        _isChasing = true;
                        navMeshAgent.speed = 6.5f;
                    }
                }
            }
            if (Vector3.Magnitude(transform.position - target.position) < 1.5f)
            {
                _hasCut = true;
                _isChasing = false;
                _waitCounter = 0f;
                navMeshAgent.SetDestination(transform.position);
                animator.SetBool(Animator.StringToHash("isWalking"), false);
                animator.SetBool(Animator.StringToHash("isRunning"), false);
                animator.SetTrigger(Animator.StringToHash("IsCut"));
                navMeshAgent.speed = 3.5f;
            }
        }
    }
    
    private Vector3 RandomNavmeshLocation(float radius) {
        Vector3 randomDirection = Random.insideUnitSphere * radius;
        randomDirection += transform.position;
        NavMeshHit hit;
        Vector3 finalPosition = Vector3.zero;
        if (NavMesh.SamplePosition(randomDirection, out hit, radius, 1)) {
            finalPosition = hit.position;            
        }
        return finalPosition;
    }
    
    private void Start()
    {
        ed = new ExtDebug();
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        enemyHealth = 100;
        navMeshAgent.SetDestination(RandomNavmeshLocation(15f));
    }
}
