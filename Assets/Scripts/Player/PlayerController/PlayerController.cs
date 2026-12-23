using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float MoveSpeed;
    private Rigidbody _rb;
    private Camera _camera;
    public Bullet BulletPrefab;
    public Transform ShootingPoint;
    private Vector3 _lookRotation;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _camera = Camera.main;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetShooting();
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
    private void Shooting()
    {
        var bullet = Instantiate(BulletPrefab, ShootingPoint.position, Quaternion.identity);
        bullet.GetComponent<Bullet>();
        bullet.Fire(_lookRotation);
    }
    private void GetShooting()
    {
        if(Input.GetMouseButtonDown(0)) 
        {
            Shooting();
        }
    }

}
