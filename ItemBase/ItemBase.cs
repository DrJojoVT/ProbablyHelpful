using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ProbablyHelpful
{
    public abstract class ItemBase
    {
        public abstract string baseItemId { get; }
        public abstract string modId { get; }
        public string itemId => $"{modId}.{baseItemId}";
        // public GameItem gameItem;

        public abstract GameItem Build();
        public virtual void Register() { }
        public virtual void Revalidate(GameItem item) { }

        public abstract GameItem spawn();

        public virtual bool CanActivate(GameItem item, GameInventory inventory, SlotMarker slot) => false;
        public virtual void OnActivate(GameItem item, GameInventory inventory, SlotMarker slot) { }
    }

    public abstract class ItemBase<T> : ItemBase where T : ItemBase<T>
    {
        public static string BaseItemId { get; protected set; }
        public static string ModId { get; set; }
        public static string ItemId => $"{ModId}.{BaseItemId}";
        public static string DisplayName { get; protected set; }
        public static string Description { get; protected set; }
        public static string DisplayNameKey { get; protected set; }
        public static string DescriptionKey { get; protected set; }
        public static int Value { get; protected set; }
        public override string baseItemId => BaseItemId;
        public override string modId => ModId;
        public override GameItem spawn() => Spawn();

        public override GameItem Build()
        {
            try
            {
                GameItem item = ItemDirectory.CreateEmptyItem(ItemId);
                Initialize(item);
                if (this is IHydroponic hydroponic)
                {
                    hydroponic.Initialize(item);
                }
                Customize(item);
                return item;
            } catch (Exception ex)
            {
                Mod.Error($"Failed to build item {ItemId}: {ex.Message}");
                Mod.Error(ex.InnerException?.Message ?? ex.StackTrace);
            }
            return null;
        }
        public void Initialize(GameItem item)
        {
            var displayName = !string.IsNullOrEmpty(DisplayNameKey)
                ? Locale(DisplayNameKey)
                : DisplayName;
            if (!string.IsNullOrEmpty(displayName))
                item.name = displayName;

            var description = !string.IsNullOrEmpty(DescriptionKey)
                ? Locale(DescriptionKey)
                : Description;
            if (!string.IsNullOrEmpty(description))
                item.shortDescription = description;
            if (Value > 0)
                item.SetValue(Value);
            item.SetSpriteAndShapeFromMod(ModId, BaseItemId);
            HelpfulItemFuncHelper.AddActivateSlotItemFunc(item, CanActivate, OnActivate);
        }

        public virtual void Customize(GameItem item) { }

        public static GameItem Spawn()
        {
            return ModHelper.SpawnItem(ItemId);
        }
        

        public static string Locale(string key, params object[] args)
        {
            return ModHelper.GetLocalized(ModId, key, args);
        }

        public void SetShape(GameItem item, int width, int height)
        {
            var shape = new GridShapeBuilder().SetDataFill(width, height);
            SetShape(item, shape);
        }

        public void SetShape(GameItem item, int width, string data)
        {
            var shape = new GridShapeBuilder().SetData(data, width);
            SetShape(item, shape);
        }

        public void SetShape(GameItem item, GridShapeBuilder shape)
        {
            item.SetShape(shape);
            if (item is GameItemElement element)
            {
                element.background.image.alphaHitTestMinimumThreshold = 0f;
                element.fakeBackground.image.alphaHitTestMinimumThreshold = 0f;
            }
        }

        public static List<GameItem> ListOwned() => EmporiumEntry.Instance.GetAllOwnedItems().Where(item => item.identifier == ItemId).ToList();

        public static int CountOwned() => ListOwned().Count;

        //#region  Activation Logic
        public override bool CanActivate(GameItem item, GameInventory inventory, SlotMarker slot) { return true; }
        public override void OnActivate(GameItem item, GameInventory inventory, SlotMarker slot) { }
        //#endregion
    }
}
