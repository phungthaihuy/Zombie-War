using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform Playerr;
    [SerializeField] Animator animator;
    private enum State
    {
        Roaming,
        ChaseTarget,
    }
    private State state;
    private float radius = 30f;
    private float targetRange = 10f;
    private int damage = 10;
    private float nextDamageTime;
    [SerializeField] float range = 1.2f;
    [SerializeField] float cooldown = 1f;
    private Vector3 startPos;
    private NavMeshAgent navMeshAgent;
    private Animation anim;
    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animation>();
        state = State.Roaming;
    }
    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
        animator.SetTrigger("Walk_N_Land");
        //anim.Play("Walk_N_Land");
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Debug.Log(hit.gameObject.layer);
        if (hit.gameObject.layer == 3)
        {
            Debug.Log("hit");
        }
    }

    private void Update()
    {
        switch (state)
        {
            case State.Roaming:
                Vector3 point = startPos + Random.insideUnitSphere * radius;
                var filter = new NavMeshQueryFilter { agentTypeID = navMeshAgent.agentTypeID, areaMask = navMeshAgent.areaMask };
                if (NavMesh.SamplePosition(point, out NavMeshHit hit, 2f, filter))
                {
                    navMeshAgent.SetDestination(hit.position);
                }
                FindTarget();
                break;
            case State.ChaseTarget:
                navMeshAgent.destination = Player.Instance.transform.position;
                FindTarget();
                break;
        }

        Player player = Player.Instance;
        if (player == null || player.IsDead) return;
        if (Time.time < nextDamageTime) return;

        Vector3 offset = player.transform.position - transform.position;
        if (Mathf.Abs(offset.y) > 2f) return;

        offset.y = 0f;
        if (offset.sqrMagnitude > range * range) return;

        player.TakeDamage(damage);
        nextDamageTime = Time.time + cooldown;
    }
    private Vector3 GetRoamingPosition()
    {
        return startPos + GetRandomDir() * Random.Range(10f, 50f);
    }

    private Vector3 GetRandomDir()
    {
        return new Vector3(UnityEngine.Random.Range(-1f, 1f), transform.position.y, UnityEngine.Random.Range(-1f, 1f)).normalized;
    }
    private void FindTarget()
    {
        if (Vector3.Distance(transform.position, Player.Instance.transform.position) < targetRange)
        {
            state = State.ChaseTarget;
        }
        else
            state = State.Roaming;
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
