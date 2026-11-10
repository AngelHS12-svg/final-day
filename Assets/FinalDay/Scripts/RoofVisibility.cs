using UnityEngine;

namespace FinalDay
{
    public sealed class RoofVisibility : MonoBehaviour
    {
        Renderer[] roofs;
        void Start() { roofs = GetComponentsInChildren<Renderer>(); }
        void LateUpdate()
        {
            var session = SurvivalSession.Instance;
            if (session == null) return;
            var visible = session.view.Mode != ViewMode.Tactical;
            foreach (var roof in roofs) if (roof != null) roof.enabled = visible;
        }
    }
}
