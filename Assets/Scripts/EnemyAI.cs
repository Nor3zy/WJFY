using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;

    public float speed = 3f;
    public float attackDistance = 2f;
    public float damage = 10f;
    public float attackRate = 1f;

    private float nextAttackTime = 0f;

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > attackDistance)
        {
            MoveToPlayer();
        }
        else
        {
            Attack();
        }
    }

    void MoveToPlayer()
    {
        Vector3 dir = (player.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;

        transform.LookAt(player);
    }

    void Attack()
    {
        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackRate;

            Debug.Log("Enemy attacks!");
        }
    }
}