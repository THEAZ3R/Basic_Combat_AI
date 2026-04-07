using UnityEngine;
using System.Collections.Generic;
using System.Linq;
public class CoverSystem : MonoBehaviour
{
    public static CoverSystem Instance { get; private set; }
    private List<CoverPoint> allCoverPoints = new List<CoverPoint>();
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start() { allCoverPoints.AddRange(FindObjectsOfType<CoverPoint>()); }
    public CoverPoint FindBestCover(Vector3 from, Vector3 threat, float maxDist =
    20f)
    {
        CoverPoint best = null; float bestScore = float.MinValue;
        foreach (var cover in allCoverPoints)
        {
            if (!cover.IsAvailable) continue;
            float dist = Vector3.Distance(from, cover.Position);
            if (dist > maxDist) continue;
            float score = EvaluateCover(cover, threat, dist, maxDist);
            if (score > bestScore) { bestScore = score; best = cover; }
        }
        return best;
    }
    private float EvaluateCover(CoverPoint cover, Vector3 threat, float dist,
    float maxDist)
    {
        float score = 0f;
        if (cover.ProvidesCoverFrom(threat)) score += 50f; // Protection réelle
        score += (1f - dist / maxDist) * 30f; // Proximité
        switch (cover.coverType) // Qualité
        {
            case CoverType.Full: score += 20f; break;
            case CoverType.Half: score += 10f; break;
            case CoverType.Concealment: score += 5f; break;
        }
        return score;
    }
}