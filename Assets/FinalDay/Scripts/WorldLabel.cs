using UnityEngine;

namespace FinalDay
{
    // Keep location signs readable from either approach and out of close-up views.
    public sealed class WorldLabel : MonoBehaviour
    {
        Renderer label;
        void Awake() { label=GetComponent<Renderer>(); }
        void LateUpdate()
        {
            var session=SurvivalSession.Instance;
            var camera=session!=null?session.view?.ViewCamera:null;
            if(label==null||camera==null) return;
            var offset=transform.position-camera.transform.position;
            var distance=offset.magnitude;
            label.enabled=session.IsRunning && distance>3.3f && distance<25
                && Vector3.Dot(camera.transform.forward,offset.normalized)>.15f;
            transform.rotation=camera.transform.rotation;
        }
    }
}
