using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float Health;

    private void Update()
    {
        
    }

    public void TakeDamage(float Damage)
    {
        Health = Health - Damage;
        if (Health <= 0)
        {
            Destroy(gameObject);
        }
    }
    
}
