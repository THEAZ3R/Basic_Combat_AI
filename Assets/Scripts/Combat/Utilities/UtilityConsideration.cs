using UnityEngine;
public enum ConsiderationType
{
    DistanceToTarget, HealthPercentage, TargetHealthPercentage,
    HasLineOfSight, IsInCover, WeaponCooldown, NumberOfNearbyEnemies, IsUnderFire
}
[System.Serializable]
public class UtilityConsideration
{
    public string name;
    public ConsiderationType type;
    public AnimationCurve responseCurve = AnimationCurve.Linear(0, 0, 1, 1);
    [Range(0f, 2f)] public float weight = 1f;
    public float Evaluate(CombatAIController ctrl)
    {
        float value = 0f;
        switch (type)
        {
            case ConsiderationType.DistanceToTarget:
                if (ctrl.CurrentTarget != null)
                    value = 1f -
                    Mathf.Clamp01(Vector3.Distance(ctrl.transform.position,
                    ctrl.CurrentTarget.position) / ctrl.DetectionRange);
                break;
            case ConsiderationType.HealthPercentage:
                value = ctrl.Health.HealthPercentage; break;
            case ConsiderationType.TargetHealthPercentage:
                if (ctrl.CurrentTarget != null)
                {
                    var h = ctrl.CurrentTarget.GetComponent<Health>(); value = h !=
                null ? h.HealthPercentage : 0f;
                }
                break;
            case ConsiderationType.HasLineOfSight:
                value =
            ctrl.HasLineOfSightToTarget ? 1f : 0f; break;
            case ConsiderationType.IsInCover:
                value = ctrl.IsInCover ? 1f
            : 0f; break;
            case ConsiderationType.WeaponCooldown:
                if (ctrl.CurrentWeapon != null) value =
                ctrl.CurrentWeapon.CooldownProgress; break;
            case ConsiderationType.NumberOfNearbyEnemies:
                value = Mathf.Clamp01(ctrl.NearbyEnemiesCount / 5f); break;
            case ConsiderationType.IsUnderFire:
                value = ctrl.IsUnderFire ?
            1f : 0f; break;
        }
        value = responseCurve.Evaluate(value);
        return Mathf.Clamp01(Mathf.Pow(value, weight));
    }
}