using UnityEngine;
using UnityEngine.AI;

namespace FinalDay
{
    public sealed class BreakableWindow : WorldInteractable
    {
        public bool Broken { get; private set; }
        public override string Prompt => "Romper ventana · atrae zombis";
        public override string Use(Backpack backpack, Transform player)
        {
            Break();
            return "Cristal roto. Los zombis cercanos oyeron el ruido.";
        }

        public void Break()
        {
            if (Broken) return;
            Broken = true;
            foreach (var collider in GetComponentsInChildren<Collider>()) collider.enabled = false;
            foreach (var renderer in GetComponentsInChildren<Renderer>()) renderer.enabled = false;
            var obstacle = GetComponent<NavMeshObstacle>();
            if (obstacle != null) obstacle.enabled = false;
            SurvivalSession.Instance?.EmitNoise(transform.position, 19);
            DemoAudio.Play("glass", transform.position);
            enabled = false;
        }
    }
}
