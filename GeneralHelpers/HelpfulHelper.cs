using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ProbablyHelpful
{
    public static class HelpfulHelper
    {
        public static int AddSellContainer<T>(List<GameItem> validItems) where T : ItemBase<T>, IContainer
        {
            GameItem container = ItemBase<T>.Spawn();
            int total = 0;
            int heat = 0;
            foreach (var item in validItems)
            {
                ModHelper.SetItemOwnerShip(item, true);
                var slot = container.TryFindOneValidInventorySlot(item);
                var n = slot?.TryAcceptOnce() ?? 0;
                if (n == 0)
                {
                    ModHelper.SetItemOwnerShip(item, false);
                    continue;
                }
                int h2 = item.GetTagReadonly(StolenHelper.STOLEN_VALUE_INT)?.GetInt() ?? 0;
                heat = Math.Max(heat, h2);
                // Remove Stolen Discount Features
                item.RemoveItemFeatureByID("stolenBonusBuyingLow");
                item.RemoveItemFeatureByID("stolenBonusBuyingMid");
                item.RemoveItemFeatureByID("stolenBonusBuyingHigh");
                item.RemoveItemFeatureByID("stolenBonusBuying");
                total += n;
            }
            ModHelper.SetItemOwnerShip(container, false);
            ModHelper.MoveItemToBackCounter(container);
            ModHelper.MoveItemToFrontCounter(container);
            if (heat > 0)
            {
                StolenHelper.InitStolenItem(container, heat);
                StolenHelper.ApplyStolenDiscount(container);
            }
            return total;
        }

        public static List<Vector2> GetVectorPatter79(int ox, int oy, int w, int h, int rows, int cols)
        {
            List<Vector2> vectors = new List<Vector2>();
            for (var i = 0; i < rows * cols; i++)
            {
                int x = i % cols;
                int dx = ox + x * w;
                int y = i / cols;
                int dy = -oy - y * h;
                var pos = new Vector2(dx, dy);
                vectors.Add(pos);
            }
            return vectors;
        }

        public static List<Sprite> GetModSprites(string modId, string prefix, params GameItem[] items)
        {
            var sprites = new List<Sprite>();
            foreach (var item in items)
            {
                // TODO - Strip Mod Id from item.identifier if present
                var sprite = CustomUIManager.Instance.GetModSprite(modId, prefix + item.identifier, true);
                if (sprite != null) sprites.Add(sprite);
            }
            return sprites;
        }

        public static List<ItemSpriteModifier> GetItemSpriteModifiersFromInventory(Func<GameItem, int, ItemSpriteModifier> callback, GameInventory inventory, int startIndex = 0, int maxItems = int.MaxValue)
        {
            var modifiers = new List<ItemSpriteModifier>();
            for (var i = startIndex; i < startIndex + maxItems; i++)
            {
                GameItem item = inventory.childItems.ElementAtOrDefault(i);
                if (item == null) break;
                modifiers.Add(callback.Invoke(item, i));
            }

            return modifiers;
        }

        public static void MoveContents(GameInventory source, GameInventory destination)
        {
            if (source == null || destination == null || source == destination) return;
            foreach (GameItem content in new List<GameItem>(source.childItems))
            {
                GraphUtils.TryAcceptAll(destination, content);
            }
        }

        public static void MoveContents(GameItem source, GameInventory destination)
        {
            GameInventory inventory1 = GraphUtils.FindChildType<GameInventory>(source);
            MoveContents(inventory1, destination);
        }

        public static void MoveContents(GameItem source, GameItem destination)
        {
            GameInventory inventory1 = GraphUtils.FindChildType<GameInventory>(source);
            GameInventory inventory2 = GraphUtils.FindChildType<GameInventory>(destination);
            MoveContents(inventory1, inventory2);
        }

        public static void AddItemSpriteModifierForItemFunc(GameItem item, Func<GameItem, List<ItemSpriteModifier>> func)
        {
            if (item == null) return;

            var previous = item.getItemSpriteModifierForItemFunc;
            item.getItemSpriteModifierForItemFunc = self =>
            {
                var modifiers = new List<ItemSpriteModifier>();
                if (previous != null)
                {
                    var previousModifiers = previous(self);
                    if (previousModifiers != null)
                    {
                        modifiers.AddRange(previousModifiers);
                    }
                }

                if (func != null)
                {
                    var extraModifiers = func(self);
                    if (extraModifiers != null)
                    {
                        modifiers.AddRange(extraModifiers);
                    }
                }

                return modifiers;
            };
        }

        

    }
}