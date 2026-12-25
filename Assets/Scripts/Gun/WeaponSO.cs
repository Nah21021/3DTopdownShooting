using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
public class WeaponSO : ScriptableObject
{
    public string Name;
    public float Damage;
    public float FireRate;
    public int BulletCount;
    public float Speed;
    public WeaponType Type;
    
}
