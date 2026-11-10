using UnityEngine;

namespace FinalDay
{
    public sealed class LootPickup : WorldInteractable
    {
        public string itemId = "scrap";
        public string itemLabel = "Piezas recuperadas";
        public int quantity = 1;
        public int stackLimit = 10;
        public ItemRarity rarity;
        public override string Prompt => $"Recoger {itemLabel} ×{quantity}";

        public override string Use(Backpack backpack, Transform player)
        {
            if (!isActiveAndEnabled) return string.Empty;
            if (!backpack.TryAdd(itemId, itemLabel, quantity, stackLimit, rarity))
                return "Mochila llena. El objeto permanece en su lugar.";
            gameObject.SetActive(false);
            return $"Recogido: {itemLabel} ×{quantity}";
        }
    }
}
