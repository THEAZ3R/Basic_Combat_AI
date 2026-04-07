using UnityEngine;
public class MeleeWeapon : Weapon
{

    [Header("Melee Settings")]
    public float attackAngle = 90f;
    public LayerMask hitLayers;
    [Header("Knockback")]
    public float knockbackForce = 5f;
    public override bool Attack(Vector3 targetPosition, GameObject target = null)
    {
        if (!CanAttack) return false;
        lastAttackTime = Time.time;
        PlayAttackEffects();
        PerformMeleeAttack();
        return true;
    }
    private void PerformMeleeAttack()
    {
        Vector3 origin = shootPoint.position;
        Collider[] hits = Physics.OverlapSphere(origin, range, hitLayers);
        foreach (Collider hit in hits)
        {
            Vector3 dirToTarget = (hit.transform.position - origin).normalized;
            float angle = Vector3.Angle(shootPoint.forward, dirToTarget);
            if (angle <= attackAngle / 2f)
            {
                Health health = hit.GetComponent<Health>();
                if (health != null)
                {
                    Vector3 hitPoint = hit.ClosestPoint(origin);
                    Vector3 hitNormal = (origin - hitPoint).normalized;
                    health.TakeDamage(damage, hitPoint, hitNormal);
                    Rigidbody rb = hit.GetComponent<Rigidbody>();
                    if (rb != null) rb.AddForce((hit.transform.position -

                    origin).normalized * knockbackForce, ForceMode.Impulse);
                    CreateImpactEffect(hitPoint, hitNormal);
                }
            }
        }
    }
    void OnDrawGizmosSelected()
    {
        if (shootPoint == null) return;
        Gizmos.color = Color.red;
        Vector3 origin = shootPoint.position; Vector3 fwd = shootPoint.forward;
        Gizmos.DrawLine(origin, origin + fwd * range);
        Gizmos.DrawLine(origin, origin + Quaternion.Euler(0, attackAngle / 2f, 0)
        * fwd * range);
        Gizmos.DrawLine(origin, origin + Quaternion.Euler(0, -attackAngle / 2f, 0)
        * fwd * range);
        Gizmos.DrawWireSphere(origin, range);
    }
}