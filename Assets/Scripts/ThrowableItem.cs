using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ThrowableItem : MonoBehaviour
{
    public float noiseRadius = 12f;
    private int worldLayer;

    void Awake()
    {
        worldLayer = gameObject.layer;
    }

    public void Hold(Transform view, Vector3 handOffset)
    {
        Rigidbody body = GetComponent<Rigidbody>();
        body.detectCollisions = false;
        body.collisionDetectionMode = CollisionDetectionMode.Discrete;
        body.isKinematic = true;

        int viewmodelLayer = LayerMask.NameToLayer("FirstPersonViewmodel");
        if (viewmodelLayer >= 0) gameObject.layer = viewmodelLayer;

        transform.SetParent(view, true);
        transform.SetPositionAndRotation(view.position + view.rotation * handOffset, view.rotation);
    }

    public void Throw(Vector3 velocity, Collider[] throwerColliders)
    {
        Rigidbody body = GetComponent<Rigidbody>();
        transform.SetParent(null, true);
        gameObject.layer = worldLayer;
        body.position = transform.position;
        body.rotation = transform.rotation;
        body.isKinematic = false;
        body.detectCollisions = true;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (TryGetComponent(out Collider itemCollider))
        {
            foreach (Collider throwerCollider in throwerColliders)
            {
                Physics.IgnoreCollision(itemCollider, throwerCollider);
            }
        }

        body.angularVelocity = Vector3.zero;
        body.linearVelocity = velocity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // emit noise on floor/wall impact
        Collider[] guards = Physics.OverlapSphere(transform.position, noiseRadius);
        foreach (var hit in guards)
        {
            if (hit.TryGetComponent<GuardAI>(out var guard))
            {
                guard.OnHearNoise(transform.position);
            }
        }
    }
}