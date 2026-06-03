using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ArrowBehaviour : MonoBehaviour
{
    private Rigidbody rb;
    private bool hasHit = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (!hasHit && rb.linearVelocity.magnitude > 0.5f)
        {
            transform.rotation = Quaternion.LookRotation(rb.linearVelocity);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;
        hasHit = true;

        rb.isKinematic = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        TargetHit target = collision.gameObject.GetComponentInParent<TargetHit>();
        if (target != null)
        {
            bool isBullseye = collision.gameObject.CompareTag("Bullseye");
            target.OnArrowHit(isBullseye);
        }
    }
}