using System;
using System.Collections.Generic;
using UnityEngine;

namespace FinalDay
{
    public enum ItemRarity { Common, Uncommon, Rare }

    [Serializable]
    public sealed class ItemStack
    {
        public string id;
        public string label;
        public int count;
        public int stackLimit;
        public ItemRarity rarity;
    }

    public sealed class Backpack : MonoBehaviour
    {
        [SerializeField, Min(1)] int capacity = 8;
        [SerializeField] List<ItemStack> stacks = new List<ItemStack>();
        public int Capacity => capacity;
        public IReadOnlyList<ItemStack> Stacks => stacks;
        public int Count(string id)
        {
            var count = 0;
            foreach (var stack in stacks) if (stack.id == id) count += stack.count;
            return count;
        }

        public bool TryRemove(string id, int quantity)
        {
            if (quantity <= 0 || Count(id) < quantity) return false;
            for (var i = stacks.Count - 1; i >= 0 && quantity > 0; i--)
            {
                if (stacks[i].id != id) continue;
                var remove = Mathf.Min(quantity, stacks[i].count);
                stacks[i].count -= remove;
                quantity -= remove;
                if (stacks[i].count == 0) stacks.RemoveAt(i);
            }
            return true;
        }

        // Check total space first, so a failed pickup never removes or partially adds loot.
        public bool TryAdd(string id, string label, int quantity, int limit, ItemRarity rarity)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(label) || quantity <= 0 || limit <= 0) return false;
            long space = (long)Mathf.Max(0, capacity - stacks.Count) * limit;
            foreach (var stack in stacks)
            {
                if (stack.id != id) continue;
                if (stack.stackLimit != limit || stack.rarity != rarity) return false;
                space += stack.stackLimit - stack.count;
            }
            if (space < quantity) return false;
            var remaining = quantity;
            foreach (var stack in stacks)
            {
                if (stack.id != id) continue;
                var add = Mathf.Min(remaining, stack.stackLimit - stack.count);
                stack.count += add;
                remaining -= add;
            }
            while (remaining > 0)
            {
                var add = Mathf.Min(remaining, limit);
                stacks.Add(new ItemStack { id = id, label = label, count = add, stackLimit = limit, rarity = rarity });
                remaining -= add;
            }
            return true;
        }
    }
}
