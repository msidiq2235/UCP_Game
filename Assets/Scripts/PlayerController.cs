using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private Sandal sandalPrefab;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private float cooldown = 0.4f;

    private Rigidbody rb;
    private Camera cam;
    private InputAction moveAction;
    private InputAction attackAction;
    private Vector2 moveInput;
    private bool canThrow = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
        moveAction = inputActions.FindAction("Player/Move", true);
        attackAction = inputActions.FindAction("Player/Attack", true);
    }

    private void OnEnable()
    {
        inputActions.FindActionMap("Player", true).Enable();
    }

    private void OnDisable()
    {
        inputActions.FindActionMap("Player", true).Disable();
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        Aim();

        if (attackAction.WasPressedThisFrame() && canThrow)
        {
            StartCoroutine(Throw());
        }
    }

    private void FixedUpdate()
    {
        if (moveInput.sqrMagnitude < 0.01f)
        {
            rb.linearVelocity = Vector3.zero;
        }
        else
        {
            rb.linearVelocity = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed;
        }

        // Batasi posisi Player biar nggak tembus pagar
        Vector3 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x, -14f, 14f);
        pos.z = Mathf.Clamp(pos.z, -14f, 14f);
        rb.position = pos;
    }

    private void Aim()
    {
        // Bidang datar khayalan setinggi pemain, dipotong sinar dari mouse
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 direction = ray.GetPoint(distance) - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f)
            {
                rb.rotation = Quaternion.LookRotation(direction);
            }
        }
    }

    private IEnumerator Throw()
    {
        canThrow = false;
        Instantiate(sandalPrefab, throwPoint.position, throwPoint.rotation);
        if (AudioManager.Instance != null)
            AudioManager.Instance.MainkanLempar();
        yield return new WaitForSeconds(cooldown);
        canThrow = true;
    }
}
