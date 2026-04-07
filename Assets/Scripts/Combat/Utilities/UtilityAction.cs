using UnityEngine;
public abstract class UtilityAction : ScriptableObject
{
    public string actionName;
    public float basePriority = 1f;
    public UtilityConsideration[] considerations;
    public float CalculateUtility(CombatAIController controller)
    {
        if (considerations == null || considerations.Length == 0)
            return basePriority;
        float score = 1f;
        foreach (var c in considerations)
        {
            if (c == null) continue;
            float value = c.Evaluate(controller);
            if (c.responseCurve != null) value = c.responseCurve.Evaluate(value);
            score *= value;
        }
        return score * basePriority;
    }
    public abstract void Execute(CombatAIController controller);
    public virtual bool CanExecute(CombatAIController controller) => true;
}