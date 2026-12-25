using UnityEngine;

public class RifleGun : WeaponBase
{
    public Transform ShootPoint;

    private float _fireTimer;
    public override void Fire()
    {
        if (_fireTimer >= FireCooldown)
        {
            var bullet = Instantiate(BulletPrefab, ShootPoint.position, Quaternion.identity);
            bullet.GetComponent<Bullet>().Fire(ShootPoint.forward);
        }
        _fireTimer = 0;
    }
    private void Update()
    {
        if ( _fireTimer < FireCooldown) 
        {
            _fireTimer += Time.deltaTime;
        }
    }
    public void Reload()
    {

    }
}
