using UnityEngine;
[CreateAssetMenu(menuName = "AI/Actions/TakeCover")]
public class TakeCoverAction : UtilityAction
{
    public override void Execute(CombatAIController ctrl)
    {
        if (ctrl.CurrentTarget == null) return;
        CoverPoint cover = CoverSystem.Instance?.FindBestCover(
        ctrl.transform.position, ctrl.CurrentTarget.position, 20f);
        if (cover != null && cover.TryOccupy(ctrl.gameObject))
        {
            ctrl.SetCover(cover);
            ctrl.Agent.SetDestination(cover.Position);
        }
    }

    public override bool CanExecute(CombatAIController ctrl) =>
    CoverSystem.Instance != null;
}