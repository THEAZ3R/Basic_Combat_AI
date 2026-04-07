using UnityEngine;
public enum CoverType { Full, Half, Concealment }
public class CoverPoint : MonoBehaviour
{
    [Header("Cover Properties")]
    public CoverType coverType = CoverType.Full;
    public int maxOccupants = 1;
    [Header("Cover Positions")]
    public Transform[] coverPositions;
    private int currentOccupants = 0;
    public bool IsAvailable => currentOccupants < maxOccupants;
    public Vector3 Position => coverPositions != null && coverPositions.Length > 0
    ? coverPositions[0].position : transform.position;
    void Start()
    {
        if (coverPositions == null || coverPositions.Length == 0)
        {
            GameObject p = new GameObject("CoverPosition");
            p.transform.SetParent(transform);
            p.transform.localPosition = Vector3.zero;
            coverPositions = new Transform[] { p.transform };
        }
    }
    public bool TryOccupy(GameObject occupant)
    {
        if (!IsAvailable) return false;
        currentOccupants++; return true;
    }

    public void Release(GameObject occupant) => currentOccupants = Mathf.Max(0,
    currentOccupants - 1);
    public bool ProvidesCoverFrom(Vector3 threatPosition)
    {
        Vector3 dir = (Position - threatPosition).normalized;
        float dist = Vector3.Distance(Position, threatPosition);
        if (Physics.Raycast(threatPosition, dir, out RaycastHit hit, dist))
            return hit.collider.gameObject == gameObject ||
            hit.collider.transform.parent == transform;
        return false;
    }
    public Vector3 GetShootingPosition(Vector3 targetPosition)
    {
        Vector3 dir = (targetPosition - Position).normalized;
        return Position + Vector3.Cross(dir, Vector3.up).normalized * 0.5f +
        Vector3.up;
    }
    void OnDrawGizmos()
    {
        Gizmos.color = IsAvailable ? Color.green : Color.red;
        if (coverPositions != null)
            foreach (Transform p in coverPositions)
                if (p != null)
                {
                    Gizmos.DrawWireCube(p.position, new Vector3(1, 2,
                1)); Gizmos.DrawSphere(p.position, 0.3f);
                }
    }
}