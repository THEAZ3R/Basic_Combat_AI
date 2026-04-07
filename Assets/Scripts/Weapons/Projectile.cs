using UnityEngine;
public class Projectile : MonoBehaviour
{
    private float damage;
    private GameObject owner;
    [Header("Settings")]
    public float lifetime = 5f;
    public bool useGravity = false;
    public GameObject hitEffectPrefab;
    private Rigidbody rb;
    void Awake() => rb = GetComponent<Rigidbody>();
    public void Initialize(Vector3 dir, float speed, float dmg, GameObject own)
    {
        damage = dmg;
        owner = own;
        if (rb != null)
        {
            rb.linearVelocity = dir.normalized * speed; rb.useGravity =
        useGravity;
        }
        Destroy(gameObject, lifetime);
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == owner) return;
        Health health = collision.gameObject.GetComponent<Health>();
        if (health != null)
        {
            ContactPoint c = collision.contacts[0];
            health.TakeDamage(damage, c.point, c.normal);
        }
        if (hitEffectPrefab != null)
        {
            ContactPoint c = collision.contacts[0];
            Instantiate(hitEffectPrefab, c.point,
            Quaternion.LookRotation(c.normal));
        }
        Destroy(gameObject);
    }
}