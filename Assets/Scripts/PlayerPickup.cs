using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpObject : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;

    [Header("Pickup settings")]
    public float pickupDistance = 2f;   // distancia actual a la que sujetas el objeto
    public float minDistance = 1f;      // límite mínimo
    public float maxDistance = 4f;      // límite máximo
    public float scrollSpeed = 2f;      // velocidad con la rueda
    public LayerMask pickupLayer;

    [Header("Hold physics")]
    public float holdStrength = 15f;    // fuerza con la que el objeto intenta ir a la posición
    public float holdDrag = 10f;        // drag mientras está cogido

    private Rigidbody heldObject;
    private float originalDrag;

    private bool isHolding => heldObject != null;

    void Update()
    {
        if (!isHolding)
        {
            // Ray desde el centro de la pantalla
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

            if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance, pickupLayer))
            {
                if (Input.GetMouseButton(0)) // click izquierdo mantenido
                {
                    Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        // Ajustamos la distancia inicial a la del objeto (con límites)
                        pickupDistance = Mathf.Clamp(hit.distance, minDistance, maxDistance);
                        PickupObject(rb);
                    }
                }
            }
        }
        else
        {
            // 1) Rueda del ratón para acercar / alejar
            HandleScroll();

            // 2) Mantener el objeto con física (choque con escenario)
            HoldObjectWithPhysics();

            // 3) Soltar con click derecho (y que mantenga velocidad)
            if (Input.GetMouseButtonUp(1))
            {
                DropObject();
            }
        }
    }

    void HandleScroll()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            pickupDistance += scroll * scrollSpeed;
            pickupDistance = Mathf.Clamp(pickupDistance, minDistance, maxDistance);
        }
    }

    void HoldObjectWithPhysics()
    {
        // Posición objetivo delante de la cámara
        Vector3 targetPos = playerCamera.transform.position +
                            playerCamera.transform.forward * pickupDistance;

        // Vector hacia el objetivo
        Vector3 toTarget = targetPos - heldObject.position;

        // Velocidad que queremos que tenga el objeto hacia el target
        Vector3 desiredVelocity = toTarget * holdStrength;

        // Asignamos velocity → así choca con paredes y no atraviesa
        heldObject.linearVelocity = desiredVelocity;
    }

    private void PickupObject(Rigidbody rb)
    {
        heldObject = rb;

        // Guardamos drag original para restaurarlo luego
        originalDrag = rb.linearDamping;

        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Más drag mientras está cogido para que no oscile tanto
        rb.linearDamping = holdDrag;

        // Opcional: asegúrate en el inspector de que el Rigidbody tiene
        // Collision Detection = Continuous e Interpolate activado
    }

    private void DropObject()
    {
        if (heldObject == null) return;

        // Volvemos a activar gravedad
        heldObject.useGravity = true;

        // Restauramos drag original
        heldObject.linearDamping = originalDrag;

        // IMPORTANTE: NO tocamos heldObject.velocity
        // → mantiene la velocidad que llevaba y se "lanza"
        heldObject = null;
    }
}