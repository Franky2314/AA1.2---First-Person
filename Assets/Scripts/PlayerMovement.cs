using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement base")]
    public float moveSpeed = 6f;
    public float jumpForce = 5f;

    [Header("Advanced movement")]
    public float sideMultiplier = 0.75f;      // laterales (75%)
    public float backMultiplier = 0.5f;       // atrás (50%)
    public float airControlMultiplier = 0.5f; // control en el aire (50%)
    public float sprintMultiplier = 2f;       // sprint (200%)

    [Header("Ground Check")]
    public float extraGroundCheckDistance = 0.2f;
    public LayerMask groundMask;

    [Header("Jetpack")]
    public float jetpackForce = 20f;      // fuerza hacia arriba del jetpack
    public float fuel = 1f;               // 0–1 (1 = 100% fuel)
    public float fuelBurnTime = 1f;       // se gasta en 1s
    public float fuelRechargeTime = 0.5f; // se recarga de 0 a 100% en 0.5s
    public float emptyRechargeDelay = 0.5f; // delay si está totalmente vacío
    public Image jetpackFillImage;        // imagen radial de la UI
    public Animator animator;

    Rigidbody rb;
    Collider col;
    bool isGrounded;
    bool wasGroundedLastFrame;
    float emptyRechargeTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rb.freezeRotation = true;
    }

    void Start()
    {
        // Forzar a empezar en el estado de suelo (Idle/Walk Blend Tree)
        if (animator != null)
        {
            // OJO: este nombre debe ser el del estado por defecto del suelo en tu Animator
            // Si tu estado se llama distinto, cambia "GroundBlend" por ese nombre
            animator.Play("GroundBlend", 0, 0f);
        }
    }

    void Update()
    {
        CheckGround();
        HandleMovement();
        HandleJump();
        HandleJetpack();
        UpdateJetpackUI();
        UpdateAnimations();

        // guardar estado de suelo para el próximo frame
        wasGroundedLastFrame = isGrounded;
    }

    void CheckGround()
    {
        Vector3 origin = col.bounds.center;
        float rayLength = col.bounds.extents.y + extraGroundCheckDistance;

        // Versión simple: sin LayerMask, golpea cualquier cosa con collider
        isGrounded = Physics.Raycast(origin, Vector3.down, rayLength);

        Debug.DrawRay(origin, Vector3.down * rayLength, isGrounded ? Color.green : Color.red);
    }

    void HandleMovement()
    {
        float inputX = Input.GetAxisRaw("Horizontal"); // A/D
        float inputZ = Input.GetAxisRaw("Vertical");   // W/S

        Vector3 inputDir = new Vector3(inputX, 0f, inputZ);

        if (inputDir.sqrMagnitude < 0.01f)
        {
            Vector3 vel = rb.linearVelocity;
            vel.x = 0f;
            vel.z = 0f;
            rb.linearVelocity = vel;
            return;
        }

        inputDir.Normalize();

        float speedMul = 1f;

        if (inputZ > 0f)
        {
            // hacia delante
            speedMul = 1f;
        }
        else if (Mathf.Approximately(inputZ, 0f) && inputX != 0f)
        {
            // lateral
            speedMul = sideMultiplier;
        }
        else if (inputZ < 0f)
        {
            // hacia atrás
            speedMul = backMultiplier;
        }

        bool movingForward = inputZ > 0f;
        if (isGrounded && movingForward && Input.GetKey(KeyCode.LeftShift))
        {
            speedMul *= sprintMultiplier;
        }

        float currentSpeed = moveSpeed * speedMul;

        if (!isGrounded)
        {
            currentSpeed *= airControlMultiplier;
        }

        Vector3 moveWorld = (transform.forward * inputZ + transform.right * inputX).normalized * currentSpeed;

        Vector3 velocity = rb.linearVelocity;
        velocity.x = moveWorld.x;
        velocity.z = moveWorld.z;

        rb.linearVelocity = velocity;
    }

    void HandleJump()
    {
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            Vector3 v = rb.linearVelocity;
            v.y = 0f;
            rb.linearVelocity = v;

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            // Disparar la animación de salto / aire
            if (animator != null)
            {
                animator.SetTrigger("Jump"); // Trigger que debe existir en el Animator
            }
        }
    }

    void HandleJetpack()
    {
        // 1) Usar jetpack en el aire mientras se mantenga espacio y haya combustible
        if (!isGrounded && Input.GetKey(KeyCode.Space) && fuel > 0f)
        {
            // consumir combustible
            float burnRate = 1f / fuelBurnTime;           // 1 unidad en fuelBurnTime segundos
            fuel -= burnRate * Time.deltaTime;
            if (fuel < 0f) fuel = 0f;

            // fuerza hacia arriba
            rb.AddForce(Vector3.up * jetpackForce, ForceMode.Acceleration);
        }

        // 2) Recarga de combustible SOLO en el suelo
        if (isGrounded && fuel < 1f)
        {
            bool fuelIsEmpty = fuel <= 0.0001f;

            if (fuelIsEmpty)
            {
                // si acabo de aterrizar con fuel vacío, reinicio el temporizador
                if (!wasGroundedLastFrame)
                {
                    emptyRechargeTimer = 0f;
                }

                // espero 0.5s antes de empezar a recargarse
                emptyRechargeTimer += Time.deltaTime;
                if (emptyRechargeTimer >= emptyRechargeDelay)
                {
                    RechargeFuel();
                }
            }
            else
            {
                // fuel parcialmente gastado → recarga inmediata
                RechargeFuel();
                emptyRechargeTimer = emptyRechargeDelay; // para que no moleste luego
            }
        }
    }

    void RechargeFuel()
    {
        float rechargeRate = 1f / fuelRechargeTime; // 1 unidad en fuelRechargeTime segundos
        fuel += rechargeRate * Time.deltaTime;
        if (fuel > 1f) fuel = 1f;
    }

    void UpdateJetpackUI()
    {
        if (jetpackFillImage != null)
        {
            // la imagen radial espera un valor 0–1
            jetpackFillImage.fillAmount = fuel;
        }
    }

    void UpdateAnimations()
    {
        if (animator == null) return;

        
        Vector3 horizontalVel = rb.linearVelocity;
        horizontalVel.y = 0f;
        float speed = horizontalVel.magnitude;

        animator.SetFloat("Speed", speed);
        
    }
}