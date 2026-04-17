using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    public float moveSpeed = 5f;

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < -10f)
        {
            ObjectPoolRx.Instance.Return(gameObject);
        }
    }
}