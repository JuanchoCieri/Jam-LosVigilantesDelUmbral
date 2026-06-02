using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    [SerializeField] private float moveSpeed = 7f;

    [Header("Referencias")]
    [SerializeField] private Transform visualTransform;

    [SerializeField] private Animator anim;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (anim == null) anim = GetComponentInChildren<Animator>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Update()
    {
        if (anim != null)
        {
            anim.SetFloat("velocity", moveInput.magnitude);
        }

        if (moveInput.x != 0)
        {
            float direction = Mathf.Sign(moveInput.x);
            Transform target = visualTransform != null ? visualTransform : transform;
            target.localScale = new Vector3(direction, 1, 1);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
}