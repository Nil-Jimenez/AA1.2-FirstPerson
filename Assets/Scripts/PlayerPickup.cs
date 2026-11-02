using UnityEngine;


public class PlayerPickup : MonoBehaviour
{
    [SerializeField] private float maxGrabDistance = 2f;
    [SerializeField] private LayerMask raycastLayers = 0;
    [SerializeField] private LayerMask pickupLayers;
    [SerializeField] private float minHoldDistance = 1f;
    [SerializeField] private float maxHoldDistance = 4f;
    [SerializeField] private float scrollStep = 0.25f;
    [SerializeField] private float followSpeed = 15f;
    [SerializeField] private float maxHoldSpeed = 25f;
    [SerializeField] private float maxDistancePoint = 1.5f;

    private InputSystem_Actions inputs;
    private Rigidbody body;
    private bool bodyGravity;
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
        if (body == null)
        {
            return;
        }

        Vector3 holdPoint = transform.position + transform.forward * currentHoldDistance;
        Vector3 offsetToHoldPoint = holdPoint - body.position;

        if (offsetToHoldPoint.sqrMagnitude > maxDistancePoint * maxDistancePoint)
        {
            ReleaseHeldBody();
            return;
        }

        Vector3 velocityToHoldPoint = offsetToHoldPoint * followSpeed;

        body.linearVelocity = Vector3.ClampMagnitude(velocityToHoldPoint, maxHoldSpeed);
    }

    private void TryGrab()
    {
        if (body != null)
        {
            return;
        }

        Debug.DrawRay(transform.position, transform.forward * maxGrabDistance, Color.yellow, 1f);

        RaycastHit hit;

        if (!Physics.Raycast(transform.position, transform.forward, out hit, maxGrabDistance, raycastLayers, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        body = hit.rigidbody;
        bodyGravity = body.useGravity;
        body.useGravity = false;

        float distanceToBody = Vector3.Distance(transform.position, body.position);
        currentHoldDistance = Mathf.Clamp(distanceToBody, minHoldDistance, maxHoldDistance);
    }

    private void ReleaseHeldBody()
    {
        if (body != null)
        {
            body.useGravity = bodyGravity;
        }

        body = null;
    }

    private void Scroll()
    {
        if (body == null)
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

}