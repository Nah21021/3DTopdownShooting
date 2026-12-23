using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Speed;
    private Vector3 _direction;
    public float Damage = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Fire(_direction);
    }


    public void Fire(Vector3 dir)
    {
        _direction = dir;
        transform.Translate( _direction * Speed);
    }
    private void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<EnemyController>().TakeDamage(Damage);
            Destroy(gameObject);
        }
    }
}
