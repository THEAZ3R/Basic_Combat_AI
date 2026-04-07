using UnityEngine;
[CreateAssetMenu(menuName = "AI/Actions/Attack")]
public class AttackAction : UtilityAction
{
    public override void Execute(CombatAIController ctrl)
    {
        if (ctrl.CurrentTarget == null || ctrl.CurrentWeapon == null) return;
        Vector3 dir = (ctrl.CurrentTarget.position -
        ctrl.transform.position).normalized;
        dir.y = 0;
        ctrl.transform.rotation = Quaternion.LookRotation(dir);
        ctrl.CurrentWeapon.Attack(ctrl.CurrentTarget.position,
        ctrl.CurrentTarget.gameObject);
    }
    public override bool CanExecute(CombatAIController ctrl)
    => ctrl.CurrentWeapon != null && ctrl.CurrentWeapon.CanAttack &&
    ctrl.HasLineOfSightToTarget;
}