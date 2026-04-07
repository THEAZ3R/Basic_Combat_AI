using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using System.Linq;
public class CombatAIController : MonoBehaviour
{
    [Header("References")]
    public Health Health;
    public NavMeshAgent Agent;
    public Weapon CurrentWeapon;

    [Header("Detection")]
    public float DetectionRange = 15f;
    public float FieldOfView = 120f;
    public LayerMask EnemyLayer;
    public LayerMask ObstacleLayer;
    [Header("Utility AI")]
    public UtilityAction[] availableActions;
    public float decisionInterval = 0.5f;
    public bool showDebug = true;
    public Transform CurrentTarget { get; private set; }
    private CoverPoint currentCover;
    private float lastDecisionTime;
    private UtilityAction currentAction;
    private float lastDamagedTime;
    public bool HasLineOfSightToTarget { get; private set; }
    public bool IsInCover => currentCover != null;
    public int NearbyEnemiesCount { get; private set; }
    public bool IsUnderFire => Time.time - lastDamagedTime < 2f;
    void Start()
    {
        if (Health == null) Health = GetComponent<Health>();
        if (Agent == null) Agent = GetComponent<NavMeshAgent>();
        if (CurrentWeapon == null) CurrentWeapon =
        GetComponentInChildren<Weapon>();
        Health?.OnDamageTaken.AddListener(dmg => lastDamagedTime = Time.time);
    }
    void Update() { UpdateTargeting(); UpdateDecisionMaking(); }
    private void UpdateTargeting()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position,
        DetectionRange, EnemyLayer);
        NearbyEnemiesCount = hits.Length;
        var visible = new List<Transform>();
        foreach (var hit in hits)
        {
            Vector3 dir = (hit.transform.position -
            transform.position).normalized;
            if (Vector3.Angle(transform.forward, dir) <= FieldOfView / 2f)
                if (Physics.Raycast(transform.position + Vector3.up, dir, out var
                rh, DetectionRange, EnemyLayer | ObstacleLayer))
                    if (rh.collider == hit) visible.Add(hit.transform);
        }
        if (visible.Count > 0)
        {
            CurrentTarget = visible.OrderBy(t =>
        Vector3.Distance(transform.position, t.position)).First(); HasLineOfSightToTarget
        = true;
        }
        else

        {
            HasLineOfSightToTarget = false; if (CurrentTarget != null && Time.time -
        lastDecisionTime > 5f) CurrentTarget = null;
        }
    }
    private void UpdateDecisionMaking()
    {
        if (Time.time - lastDecisionTime < decisionInterval) return;
        lastDecisionTime = Time.time;
        if (CurrentTarget == null) return;
        UtilityAction best = null; float bestScore = float.MinValue;
        foreach (var action in availableActions)
        {
            if (action == null || !action.CanExecute(this)) continue;
            float score = action.CalculateUtility(this);
            if (showDebug) Debug.Log($"{action.actionName}: {score:F2}");
            if (score > bestScore) { bestScore = score; best = action; }
        }
        if (best != null) { currentAction = best; currentAction.Execute(this); }
    }
    public void SetCover(CoverPoint cover)
    {
        currentCover?.Release(gameObject);
        currentCover = cover;
    }
}