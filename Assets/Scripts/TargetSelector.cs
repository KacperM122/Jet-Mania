using UnityEngine;

namespace FighterSim.Runtime.Combat
{
    public sealed class TargetSelector
    {
        public GameObject FindClosest(Vector3 origin, GameObject[] targets, float initialMaxDistance)
        {
            if (targets == null || targets.Length == 0) return null;

            GameObject closest = null;
            float bestDistance = initialMaxDistance;

            for (int i = 0; i < targets.Length; i++)
            {
                GameObject candidate = targets[i];
                if (candidate == null) continue;

                float distance = Vector3.Distance(origin, candidate.transform.position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    closest = candidate;
                }
            }

            return closest;
        }
    }
}
