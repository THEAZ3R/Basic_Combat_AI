using UnityEngine;
public enum WeaponType { Melee, Ranged, Special }
public abstract class Weapon : MonoBehaviour
{
    [Header("Weapon Stats")]
    public string weaponName;
    public WeaponType weaponType;
    public float damage = 10f;
    public float range = 10f;
    public float attackCooldown = 1f;
    [Header("VFX")]
    public GameObject muzzleFlashPrefab;
    public GameObject impactEffectPrefab;
    public AudioClip attackSound;
    protected float lastAttackTime;
    protected Transform shootPoint;
    public bool CanAttack => Time.time - lastAttackTime >= attackCooldown;
    public float CooldownProgress => Mathf.Clamp01((Time.time - lastAttackTime) /
    attackCooldown);
    protected virtual void Start()
    {
        shootPoint = transform.Find("ShootPoint");
        if (shootPoint == null)
        {
            GameObject sp = new GameObject("ShootPoint");
            sp.transform.SetParent(transform);
            sp.transform.localPosition = Vector3.forward;
            shootPoint = sp.transform;
        }

    }
    public abstract bool Attack(Vector3 targetPosition, GameObject target = null);
    protected void PlayAttackEffects()
    {
        if (muzzleFlashPrefab != null && shootPoint != null)
        {
            GameObject flash = Instantiate(muzzleFlashPrefab, shootPoint.position,
            shootPoint.rotation);
            Destroy(flash, 1f);
        }
        if (attackSound != null)
            AudioSource.PlayClipAtPoint(attackSound, transform.position);
    }
    protected void CreateImpactEffect(Vector3 position, Vector3 normal)
    {
        if (impactEffectPrefab != null)
        {
            GameObject impact = Instantiate(impactEffectPrefab, position,
            Quaternion.LookRotation(normal));
            Destroy(impact, 2f);
        }
    }
}