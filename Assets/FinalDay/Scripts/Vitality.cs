using System;
using UnityEngine;

namespace FinalDay
{
    public sealed class Vitality : MonoBehaviour
    {
        public float Maximum { get; private set; } = 100;
        public float Current { get; private set; } = 100;
        public bool IsDead => Current <= 0;
        public float LastHitTime { get; private set; } = -100;
        public float LastHitUnscaledTime { get; private set; } = -100;
        public event Action Died;

        public void Initialize(float maximum)
        {
            Maximum = Mathf.Max(1, maximum);
            Current = Maximum;
            LastHitTime=LastHitUnscaledTime=-100;
        }

        public void Damage(float amount)
        {
            if (IsDead || amount <= 0 || float.IsNaN(amount)) return;
            Current = Mathf.Max(0, Current - amount);
            LastHitTime = Time.time;
            LastHitUnscaledTime=Time.unscaledTime;
            if (IsDead) Died?.Invoke();
        }

        public bool Heal(float amount)
        {
            if (IsDead || amount <= 0 || float.IsNaN(amount) || Current >= Maximum) return false;
            Current = Mathf.Min(Maximum, Current + amount);
            return true;
        }
    }
}
