using UnityEngine;

namespace FinalDay
{
    public abstract class WorldInteractable : MonoBehaviour
    {
        public virtual float HoldDuration => 0;
        public abstract string Prompt { get; }
        public abstract string Use(Backpack backpack, Transform player);
    }
}
