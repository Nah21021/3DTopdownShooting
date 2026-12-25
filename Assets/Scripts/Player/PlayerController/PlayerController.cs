using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float MoveSpeed;
    private Rigidbody _rb;
    private Camera _camera;
    public Bullet BulletPrefab;
    public Transform ShootingPoint;

    public List<WeaponBase> Weapons = new();
    private WeaponBase _currentWeapon;
    private Vector3 _lookRotation;
    private int _weaponIndex;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _camera = Camera.main;


    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentWeapon = Weapons[0];
        _weaponIndex = 0;


        for (int i = 1; i < Weapons.Count; i++) 
        {
            Weapons[i].gameObject.SetActive(_weaponIndex == i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButton(0)) 
        {
            InvokeRepeating(nameof(GetShooting), 0f, _currentWeapon.WeaponSO.FireRate);
        }
        if(Input.GetMouseButtonUp(0)) 
        {
            CancelInvoke(nameof(GetShooting));
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SwitchWeapon(1 - 1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SwitchWeapon(2 - 1);
        }

    }

    private void FixedUpdate()
    {
        Move();
        RotatePlayer();

    }
    private void Move()
    {
        var horizontal = Input.GetAxis("Horizontal");
        var vertical = Input.GetAxis("Vertical");

        Vector3 MoveDirection = new Vector3(horizontal, 0, vertical).normalized;
        _rb.MovePosition(_rb.position + MoveDirection * MoveSpeed);
    }
    private void RotatePlayer()
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out var hit, Mathf.Infinity)) 
        {
            var direction = hit.point - transform.position;
            _lookRotation = new Vector3(direction.x, 0, direction.z);
            transform.rotation = Quaternion.LookRotation(_lookRotation);
        }
    }
    public void SwitchWeapon(int index)
    {
        if(_weaponIndex == index) return;

        _currentWeapon.gameObject.SetActive(false);
        _currentWeapon = Weapons[index];
        _currentWeapon.gameObject.SetActive(true);
        _weaponIndex = index;

    }
    //private void Shooting()
    //{
    //    var bullet = Instantiate(BulletPrefab, ShootingPoint.position, Quaternion.identity);
    //    bullet.GetComponent<Bullet>();
    //    bullet.Fire(_lookRotation);
    //}
    private void GetShooting()
    {
        
        
            _currentWeapon.Fire();
        
    }

}
