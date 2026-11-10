using UnityEngine;

namespace FinalDay
{
    public sealed class SupplyContainer : WorldInteractable
    {
        public string label = "Registrar caja";
        public string itemId = "scrap";
        public string itemLabel = "Piezas recuperadas";
        public int quantity = 3;
        public ItemRarity rarity;
        public bool Empty { get; private set; }
        public override float HoldDuration => Empty ? 0 : 1.4f;
        public override string Prompt => Empty ? label + " · vacío" : label + " · mantener E";

        public override string Use(Backpack backpack, Transform player)
        {
            if (Empty) return "Ya registraste este lugar.";
            if (!backpack.TryAdd(itemId, itemLabel, quantity, 10, rarity))
                return "Mochila llena. El contenido sigue aquí.";
            Empty = true;
            DemoAudio.Play("pickup", transform.position);
            return $"Encontraste {itemLabel} ×{quantity}.";
        }
    }
}
