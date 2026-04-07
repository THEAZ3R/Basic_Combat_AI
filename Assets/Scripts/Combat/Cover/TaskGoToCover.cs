using UnityEngine;
using UnityEngine.AI;
using BehaviorTree;
public class TaskGoToCover : Node
{
    private Transform _transform;
    private NavMeshAgent _agent;
    public TaskGoToCover(Transform transform, NavMeshAgent agent)
    { _transform = transform; _agent = agent; }
    public override NodeState Evaluate()
    {
        CoverPoint cover = GetData("currentCover") as CoverPoint;
        if (cover == null) { state = NodeState.FAILURE; return state; }

        if (!_agent.pathPending && _agent.remainingDistance <=
        _agent.stoppingDistance)
            if (!_agent.hasPath || _agent.velocity.sqrMagnitude == 0f)
            { state = NodeState.SUCCESS; return state; }
        state = NodeState.RUNNING;
        return state;
    }
}