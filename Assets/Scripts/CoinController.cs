using UnityEngine;

public class CoinControllerRx : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    private Transform _player;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        transform.position += Vector3.left * _moveSpeed * Time.deltaTime;

        if (Mathf.Abs(_player.position.y - transform.position.y) < 0.5f)
        {
            transform.position = Vector3.MoveTowards(transform.position, _player.position, 5f * Time.deltaTime);
        }

        if (transform.position.x < -10f)
        {
            ObjectPoolRx.Instance.Return(gameObject);
        }
    }
}