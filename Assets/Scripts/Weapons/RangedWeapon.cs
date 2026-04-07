using UnityEngine;
public class RangedWeapon : Weapon
{
    [Header("Ranged Settings")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 20f;
    public float spread = 0f;
    public int projectilesPerShot = 1;
    [Header("Accuracy")]
    public float baseAccuracy = 0.9f;
    public float movementAccuracyPenalty = 0.3f;
    private Rigidbody ownerRigidbody;
    protected override void Start()
    {

        base.Start();
        ownerRigidbody = GetComponentInParent<Rigidbody>();
    }
    public override bool Attack(Vector3 targetPosition, GameObject target = null)
    {
        if (!CanAttack) return false;
        lastAttackTime = Time.time;
        PlayAttackEffects();
        for (int i = 0; i < projectilesPerShot; i++)
            FireProjectile(targetPosition);
        return true;
    }
    private void FireProjectile(Vector3 targetPosition)
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("No projectile prefab!");
            return;
        }
        Vector3 direction = (targetPosition - shootPoint.position).normalized;
        direction = ApplyAccuracy(direction);
        GameObject proj = Instantiate(projectilePrefab, shootPoint.position,
        Quaternion.LookRotation(direction));
        Projectile ps = proj.GetComponent<Projectile>();
        if (ps != null) ps.Initialize(direction, projectileSpeed, damage,
        gameObject);
        else
        {
            Rigidbody rb = proj.GetComponent<Rigidbody>(); if (rb != null)
                rb.linearVelocity = direction * projectileSpeed;
        }
    }
    private Vector3 ApplyAccuracy(Vector3 baseDir)
    {
        float accuracy = baseAccuracy;
        if (ownerRigidbody != null && ownerRigidbody.linearVelocity.magnitude > 0.1f)
            accuracy -= movementAccuracyPenalty;
        accuracy = Mathf.Clamp01(accuracy);
        float inaccuracy = (1f - accuracy) * spread;
        Vector3 offset = new Vector3(Random.Range(-inaccuracy, inaccuracy),
        Random.Range(-inaccuracy, inaccuracy), 0);
        return (baseDir + offset).normalized;
    }
}