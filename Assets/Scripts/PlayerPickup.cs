using UnityEngine;


public class PlayerPickup : MonoBehaviour
{
    [SerializeField] private float maxGrabDistance = 2f;
    [SerializeField] private LayerMask raycastLayers = ~0;
    [SerializeField] private LayerMask pickupLayers;
    [SerializeField] private float minHoldDistance = 1f;
    [SerializeField] private float maxHoldDistance = 4f;
    [SerializeField] private float scrollStep = 0.25f;
    [SerializeField] private float followSpeed = 15f;
    [SerializeField] private float maxHoldSpeed = 25f;
    [SerializeField] private float maxDistanceFromHoldPoint = 1.5f;

    private InputSystem_Actions inputs;
    private Rigidbody heldBody;
    private bool heldBodyUsedGravity;
    private float currentHoldDistance;

    private void Awake()
    {
        inputs = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputs.Enable();
    }

    private void OnDisable()
    {
        ReleaseHeldBody();
        inputs.Disable();
    }

    private void Update()
    {
        if (inputs.Player.Grab.WasPressedThisFrame())
        {
            TryGrab();
        }

        if (inputs.Player.Grab.WasReleasedThisFrame())
        {
            ReleaseHeldBody();
        }

        Scroll();
    }

 
    private void FixedUpdate()
    {
        if (heldBody == null)
        {
            return;
        }

        Vector3 holdPoint = transform.position + transform.forward * currentHoldDistance;
        Vector3 offsetToHoldPoint = holdPoint - heldBody.position;

        if (offsetToHoldPoint.sqrMagnitude > maxDistanceFromHoldPoint * maxDistanceFromHoldPoint)
        {
            ReleaseHeldBody();
            return;
        }

        Vector3 velocityToHoldPoint = offsetToHoldPoint * followSpeed;

        heldBody.linearVelocity = Vector3.ClampMagnitude(velocityToHoldPoint, maxHoldSpeed);
    }

    private void TryGrab()
    {
        if (heldBody != null)
        {
            return;
        }

        Debug.DrawRay(transform.position, transform.forward * maxGrabDistance, Color.yellow, 1f);

        RaycastHit hit;

        if (!Physics.Raycast(transform.position, transform.forward, out hit, maxGrabDistance, raycastLayers, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        if (hit.rigidbody == null || !IsInLayerMask(hit.rigidbody.gameObject.layer, pickupLayers))
        {
            return;
        }

        heldBody = hit.rigidbody;
        heldBodyUsedGravity = heldBody.useGravity;
        heldBody.useGravity = false;

        float distanceToBody = Vector3.Distance(transform.position, heldBody.position);
        currentHoldDistance = Mathf.Clamp(distanceToBody, minHoldDistance, maxHoldDistance);
    }

    private void ReleaseHeldBody()
    {
        if (heldBody != null)
        {
            heldBody.useGravity = heldBodyUsedGravity;
        }

        heldBody = null;
    }

    private void Scroll()
    {
        if (heldBody == null)
        {
            return;
        }

        float scrollValue = inputs.Player.Scroll.ReadValue<Vector2>().y;

        if (scrollValue > 0f)
        {
            currentHoldDistance += scrollStep;
        }
        else if (scrollValue < 0f)
        {
            currentHoldDistance -= scrollStep;
        }

        currentHoldDistance = Mathf.Clamp(currentHoldDistance, minHoldDistance, maxHoldDistance);
    }

    private static bool IsInLayerMask(int layer, LayerMask mask)
    {
        return (mask.value & (1 << layer)) != 0;
    }
}