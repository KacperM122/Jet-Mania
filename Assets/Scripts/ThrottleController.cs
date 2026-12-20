using System;
using UnityEngine;

namespace FighterSim.Runtime.Combat
{
    public sealed class ThrottleController
    {
        public float Value { get; private set; }

        public float Adjust(float delta, float min = 0f, float max = 100f)
        {
            Value = Mathf.Clamp(Value + delta, min, max);
            return Value;
        }

        public float ComputeResponseModifier(float mass, float responsiveness)
        {
            if (mass <= 0f) throw new ArgumentOutOfRangeException(nameof(mass));
            return (mass / 10f) * responsiveness;
        }
    }
}
