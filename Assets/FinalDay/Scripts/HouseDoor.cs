using UnityEngine;

namespace FinalDay
{
    public sealed class HouseDoor : WorldInteractable
    {
        public Transform hinge;
        public BoxCollider doorCollider;
        public bool requiresKey = true;
        public bool IsOpen { get; private set; }
        public override string Prompt => IsOpen ? "Cerrar puerta" : requiresKey ? "Abrir puerta · llave de la casa" : "Abrir puerta";

        public override string Use(Backpack backpack, Transform player)
        {
            if (!IsOpen && requiresKey && backpack.Count("house-key") == 0)
                return "Está cerrada. Busca una llave en el exterior.";
            var previous = hinge.localRotation;
            var nextOpen = !IsOpen;
            hinge.localRotation = Quaternion.Euler(0, nextOpen ? -100 : 0, 0);
            Physics.SyncTransforms();
            var colliders = Physics.OverlapBox(doorCollider.transform.TransformPoint(doorCollider.center),
                Vector3.Scale(doorCollider.size, doorCollider.transform.lossyScale) * .5f,
                doorCollider.transform.rotation, ~0, QueryTriggerInteraction.Ignore);
            foreach (var collider in colliders)
            {
                if (collider.GetComponentInParent<SurvivorController>() == null) continue;
                hinge.localRotation = previous;
                Physics.SyncTransforms();
                return "Apártate un poco para mover la puerta.";
            }
            IsOpen = nextOpen;
            return IsOpen ? "Puerta abierta." : "Puerta cerrada.";
        }
    }
}
