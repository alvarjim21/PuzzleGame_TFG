
using UnityEngine;

public class PlayerCarry : MonoBehaviour
{
    // Referencias
    private PickableObject picked;
    [SerializeField] private Transform pickedPivot;
    private CharacterController playerCollider;
    [SerializeField] private LayerMask obstructionLayers;
    private Camera cam;

    // Datos de seguimiento
    [SerializeField] private float followGain = 10f;
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float maxDistance = 3.5f;

    // Datos del objeto recogido
    private Rigidbody rb;
    private Collider pickedCollider;
    private RigidbodyConstraints originalConstraints;
    private RigidbodyInterpolation originalInterpolation;
    private bool originalUseGravity;

    private void Awake()
    {
        playerCollider = GetComponent<CharacterController>();
        cam = Camera.main;
        picked = null;

        if (pickedPivot == null)
        {
            Debug.LogWarning("No se ha asignado el Picked Pivot.");
        }
    }

    private void FixedUpdate()
    {
        if (!IsCarrying() || rb == null || pickedPivot == null)
            return;

        // Posición deseada
        Vector3 targetPosition = pickedPivot.position;

        // Comprobar si hay una pared entre la cámara y el punto de agarre
        Vector3 origin = cam.transform.position;
        Vector3 direction = targetPosition - origin;
        float distance = direction.magnitude;

        if (distance > 0.001f &&
            Physics.Raycast(origin, direction.normalized, out RaycastHit hit,
            distance, obstructionLayers, QueryTriggerInteraction.Ignore))
        {
            float margin = pickedCollider.bounds.extents.magnitude;
            targetPosition = hit.point - direction.normalized * margin;
        }

        // Comprobar distancia máxima respecto al destino corregido
        float dropDistance = Vector3.Distance(rb.position, targetPosition);

        if (dropDistance > maxDistance)
        {
            Drop();
            return;
        }

        // Calcular velocidad deseada
        Vector3 desiredSpeed = (targetPosition - rb.position) * followGain;

        desiredSpeed = Vector3.ClampMagnitude(desiredSpeed, maxSpeed);

        rb.linearVelocity = desiredSpeed;
    }

    public void PickUp(PickableObject pickable)
    {
        if (IsCarrying() || pickable == null)
            return;

        // Guardamos referencias
        picked = pickable;
        rb = picked.GetComponent<Rigidbody>();
        pickedCollider = picked.GetComponent<Collider>();

        if (rb == null || pickedCollider == null)
        {
            Debug.LogWarning("El objeto necesita Rigidbody y Collider.");
            picked = null;
            rb = null;
            pickedCollider = null;
            return;
        }

        // Guardamos valores originales
        originalConstraints = rb.constraints;
        originalInterpolation = rb.interpolation;
        originalUseGravity = rb.useGravity;

        // Cambiamos propiedades físicas
        rb.useGravity = false;
        rb.constraints |= RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Ignoramos colisión con el jugador
        if (playerCollider != null)
        {
            Physics.IgnoreCollision(pickedCollider, playerCollider, true);
        }
    }

    public void Drop()
    {
        if (!IsCarrying())
            return;

        // Restaurar propiedades físicas
        rb.useGravity = originalUseGravity;
        rb.constraints = originalConstraints;
        rb.interpolation = originalInterpolation;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Restaurar colisión con el jugador
        if (playerCollider != null)
        {
            Physics.IgnoreCollision(pickedCollider, playerCollider, false);
        }

        Debug.Log("Objeto soltado: " + picked.name);

        // Limpiar referencias
        picked = null;
        rb = null;
        pickedCollider = null;
    }

    public bool IsCarrying()
    {
        return picked != null;
    }
}
