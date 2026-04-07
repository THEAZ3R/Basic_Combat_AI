using UnityEngine;
[CreateAssetMenu(menuName = "AI/Actions/Retreat")]
public class RetreatAction : UtilityAction
{
    public float retreatDistance = 10f;
    public override void Execute(CombatAIController ctrl)
    {
        if (ctrl.CurrentTarget == null) return;
        Vector3 away = (ctrl.transform.position -
        ctrl.CurrentTarget.position).normalized;
        Vector3 target = ctrl.transform.position + away * retreatDistance;
        if (UnityEngine.AI.NavMesh.SamplePosition(target, out var hit, 5f,
        UnityEngine.AI.NavMesh.AllAreas))
            ctrl.Agent.SetDestination(hit.position);
    }
    public override bool CanExecute(CombatAIController ctrl) =>
    ctrl.Health.IsCriticalHealth;
}