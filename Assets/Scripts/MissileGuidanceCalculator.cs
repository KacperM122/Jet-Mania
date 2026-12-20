using UnityEngine;

namespace FighterSim.Runtime.Combat
{
    public sealed class MissileGuidanceCalculator
    {
        public Vector3 ComputeAngularVelocity(Vector3 currentUp, Vector3 missilePos, Vector3 targetPos, float rotateSpeed)
        {
            Vector3 direction = (targetPos - missilePos).normalized;
            float angle = Vector3.Angle(currentUp, direction);
            Vector3 amountToRotate = Vector3.Cross(direction, currentUp) * angle;
            return -amountToRotate * rotateSpeed;
        }
    }
}
