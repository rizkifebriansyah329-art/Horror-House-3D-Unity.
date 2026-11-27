using UnityEngine;

// Simple prototype enemy. Assign the Player transform in the Inspector.
public class EnemyChase : MonoBehaviour
{
    public Transform player;
    public float chaseDistance = 8f;
    public float moveSpeed = 2f;
    public float catchDistance = 1.2f;

    void Update()
    {
        if (player == null || GameManager.Instance == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= chaseDistance)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(direction),
                    5f * Time.deltaTime
                );
            }

            transform.position += direction * moveSpeed * Time.deltaTime;
        }

        if (distance <= catchDistance)
            GameManager.Instance.GameOver();
    }
}
