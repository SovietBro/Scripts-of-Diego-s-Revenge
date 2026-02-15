using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Player : MonoBehaviour
{

    public static Player Instance {  get; private set; }

    [SerializeField] private float movingSpeed = 5f;
    Vector2 inputVector;

    private Rigidbody2D rb;

    private float minMovingSpeed = 0.1f;
    private bool isRunning = false;

    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        GameInput.Instance.OnPlayerAttack += Player_OnPlayerAttack;
    }

    private void Player_OnPlayerAttack(object sender, System.EventArgs e)
    {
        ActiveWeapon.Instance.GetActiveWeapon().Attack();
    }

    private void Update()
    {
        inputVector = GameInput.Instance.GetMovementVector();
    }

    private void FixedUpdate()
    {
        HandleMovement();

        //Vector2 inputVector = new Vector2(0, 0); [Old version of Player_Controller]

        //if (Input.GetKey(KeyCode.W))
        //{
        //    inputVector.y = 1f;
        //}
        //if (Input.GetKey(KeyCode.S))
        //{
        //    inputVector.y = -1f;
        //}
        //if (Input.GetKey(KeyCode.A))
        //{
        //    inputVector.x = -1f;
        //}
        //if (Input.GetKey(KeyCode.D))
        //{
        //    inputVector.x = 1f;
        //}

        

        
    }

    private void HandleMovement()
    {
        //inputVector = inputVector.normalized; (because of new unity_input_system)
        rb.MovePosition(rb.position + inputVector * (movingSpeed * Time.fixedDeltaTime));
        if (Mathf.Abs(inputVector.x) > minMovingSpeed || Mathf.Abs(inputVector.y) > minMovingSpeed)
        {
            isRunning = true;
        }
        else
        {
            isRunning = false;
        }
    }
    public bool IsRunning()
    {
        return isRunning;
    }
    public Vector3 GetPlayerScreenPosition() //position_of_the_character_(for_mouse_info)
    {
        Vector3 PlayerScreenPosition = Camera.main.WorldToScreenPoint(transform.position);
        return PlayerScreenPosition;
    }
}
