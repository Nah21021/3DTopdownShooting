using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
public enum WeaponType
{
    Rifle,
    Shotgun, 
    Pistol,
    Melee,
}
public abstract class WeaponBase : MonoBehaviour
{
    public WeaponSO WeaponSO;
    public int BulletCount { get; set; }
    public GameObject BulletPrefab;
    public float FireCooldown;
    

    private void Start()
    {
        BulletCount = WeaponSO.BulletCount;
        FireCooldown = 1 / WeaponSO.FireRate;
    }

    

    public abstract void Fire();
    
}
