using UnityEngine;

public class PlayerMove2 : MonoBehaviour
{
    [SerializeField] private AudioSource _footSteps;
    private CharacterController _controller;
    private Animator anim;
    private float _horAxis;
    private float _verAxis;
    private Vector3 _inputDirection;
    private Vector3 _moveDirection;
    private Vector3 _finalMove;
    public float speed = 5;
    public float gravity = 10;
    private void Start()
    {
        _controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        _horAxis = Input.GetAxis("Horizontal");
        _verAxis = Input.GetAxis("Vertical");
        _inputDirection = new Vector3(_horAxis,0, _verAxis).normalized;
        _moveDirection = transform.TransformDirection(_inputDirection);
        _finalMove = new Vector3(_moveDirection.x*speed * Time.deltaTime, 
        _finalMove.y, _moveDirection.z * speed* Time.deltaTime);
        if (!_controller.isGrounded)
        {
            _finalMove.y -= gravity * Time.deltaTime;
        }
        else
        {
            _finalMove.y = 0f;
        }
        if(_verAxis > 0)
        {
            anim.SetBool("run", true);
            anim.SetBool("runback", false);
        }
        else if (_verAxis < 0)
        {
            anim.SetBool("run", false);
            anim.SetBool("runback", true);
        }
        else
        {

        }
        _controller.Move(_finalMove);
    }
}
