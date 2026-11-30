using System.Collections.Generic;
using UnityEngine;

namespace FinalDay
{
    // Physical occupancy is separate from mission and persistence rules.
    [RequireComponent(typeof(SphereCollider), typeof(Rigidbody))]
    public sealed class ExtractionZone : MonoBehaviour
    {
        public SurvivalSession session;
        readonly HashSet<Collider> occupants = new HashSet<Collider>();
        SphereCollider area;

        public bool ContainsPlayer
        {
            get
            {
                if (session == null || session.player == null || occupants.Count == 0) return false;
                var controller = session.player.GetComponent<CharacterController>();
                return controller != null && controller.enabled && area.bounds.Intersects(controller.bounds);
            }
        }

        void Awake()
        {
            area = GetComponent<SphereCollider>();
            area.isTrigger = true;
            area.center = Vector3.up * .7f;
            area.radius = 2.6f;
            var body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        void OnTriggerEnter(Collider other) { Track(other); }
        void OnTriggerStay(Collider other) { Track(other); TryExtract(); }
        void Track(Collider other)
        {
            if (session != null && other.GetComponentInParent<SurvivorController>() == session.player)
                occupants.Add(other);
        }
        void OnTriggerExit(Collider other) { occupants.Remove(other); }
        void OnDisable() { occupants.Clear(); }
        public bool TryExtract() => ContainsPlayer && session.TryCompleteExpedition();
    }
}
