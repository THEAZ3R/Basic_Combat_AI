using UnityEngine;
using UnityEngine.AI;
using BehaviorTree;
public class TaskFindCover : Node
{
    private Transform _transform;
    private NavMeshAgent _agent;
    private CoverPoint currentCover;
    public TaskFindCover(Transform transform, NavMeshAgent agent)

    { _transform = transform; _agent = agent; }
    public override NodeState Evaluate()
    {
        Transform threat = GetData("threat") as Transform;
        if (threat == null) { state = NodeState.FAILURE; return state; }
        if (currentCover != null)
        {
            currentCover.Release(_transform.gameObject);
            currentCover = null;
        }
        CoverPoint best = CoverSystem.Instance?.FindBestCover(_transform.position,
        threat.position, 20f);
        if (best == null) { state = NodeState.FAILURE; return state; }
        if (best.TryOccupy(_transform.gameObject))
        {
            currentCover = best;
            SetData("currentCover", best);
            _agent.SetDestination(best.Position);
            state = NodeState.SUCCESS;
            return state;
        }
        state = NodeState.FAILURE;
        return state;
    }
}