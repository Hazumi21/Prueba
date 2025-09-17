using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private LayerMask _floorMask;
    [SerializeField] private float _speed = 6f;
    [SerializeField] private Transform _bulletSpawner;
    [SerializeField] private GameObject _bullet;

    private Vector3 _movement;
    private Rigidbody _playerRigidbody;

    private Animator _anim;

    private float _camRayLenght = 100f;
    private float _horz = 0f;
    private float _vert = 0f;

    private Ray _camRay;

    private RaycastHit _floorHit;
    private Vector3 _playerToMouse;

    void Awake()
    {
        _playerRigidbody = GetComponent<Rigidbody>();
        _anim = GetComponent<Animator>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        _horz = Input.GetAxis("Horizontal");
        _vert = Input.GetAxis("Vertical");

        if (GetComponent<PlayerHealth>().Health > 0)
        {
            Move();
            Turning();

            Animate(_horz, _vert);
        }
    }
    void Move()
    {
        _movement.Set(_vert, 0f, _horz * -1);

        _movement = _movement.normalized * _speed * Time.deltaTime;

        _playerRigidbody.MovePosition(transform.position + _movement);
    }

    void Turning()
    {
        _camRay = Camera.main.ScreenPointToRay(Input.mousePosition);

        Debug.DrawLine(_camRay.origin, _camRay.direction, Color.red);

        if (Physics.Raycast(_camRay, out _floorHit, _camRayLenght, _floorMask))
        {
            _playerToMouse = _floorHit.point - transform.position;

            _playerToMouse.y = 0f;

            Quaternion newRotation = Quaternion.LookRotation(_playerToMouse, Vector3.up);

            _playerRigidbody.MoveRotation(newRotation);
        }
    }

    void Animate(float h, float v)
    {
        bool walking = h != 0f || v != 0f;

        _anim.SetBool("IsWalking", walking);
    }
}
