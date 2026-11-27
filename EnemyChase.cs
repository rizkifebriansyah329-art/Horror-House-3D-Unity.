using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public Transform player;
    public float chaseDistance = 8f;
    public float moveSpeed = 2f;
    public float catchDistance = 1.2f;

    void Update()
    {
        if (player == null || GameManager.instance == null)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= chaseDistance)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0f;

            transform.position += direction * moveSpeed * Time.deltaTime;
        }

        if (distance <= catchDistance)
        {
            GameManager.instance.GameOver();
        }
    }
}
