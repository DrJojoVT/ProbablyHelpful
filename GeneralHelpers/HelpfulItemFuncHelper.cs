using System;

namespace ProbablyHelpful
{
    public static class HelpfulItemFuncHelper
    {
        public static void AddThisTargetItemFunc(GameItem item, Func<GameItem, GameItem, bool> func, Action<GameItem, GameItem> onFunc)
        {
            if (item == null) return;
            item.mayThisTargetItemFunc = (Func<GameItem, GameItem, bool>)Delegate.Combine(item.mayThisTargetItemFunc, func);
            item.canThisTargetItemFunc = (Func<GameItem, GameItem, bool>)Delegate.Combine(item.canThisTargetItemFunc, func);
            item.onThisTargetItemFunc = (Action<GameItem, GameItem>)Delegate.Combine(item.onThisTargetItemFunc,
            (GameItem s, GameItem t) => { if (func(s, t)) onFunc(s, t); });
        }

        public static void AddActivateSlotItemFunc(GameItem item, Func<GameItem, GameInventory, SlotMarker, bool> func, Action<GameItem, GameInventory, SlotMarker> onFunc)
        {
            if (item == null) return;
            item.mayActivateSlotItemFunc = (Func<GameItem, GameInventory, SlotMarker, bool>)Delegate.Combine(item.mayActivateSlotItemFunc, func);
            item.canActivateSlotItemFunc = (Func<GameItem, GameInventory, SlotMarker, bool>)Delegate.Combine(item.mayActivateSlotItemFunc, func);
            item.onActivateSlotItemFunc = (Action<GameItem, GameInventory, SlotMarker>)Delegate.Combine(item.onActivateSlotItemFunc,
                (GameItem s, GameInventory inv, SlotMarker slot) => { if (func(s, inv, slot)) onFunc(s, inv, slot); });
        }

        public static void AddSlotAddItemEndFunc(GameInventory inventory, Action<GameItem, GameInventory, SlotMarker> action)
        {
            if (inventory == null) return;
            inventory.onSlotAddItemEndFunc = (Action<GameItem, GameInventory, SlotMarker>)Delegate.Combine(inventory.onSlotAddItemEndFunc, action);
        }

        public static void AddSlotRemoveItemEndFunc(GameInventory inventory, Action<GameItem, GameInventory, SlotMarker> action)
        {
            if (inventory == null) return;
            inventory.onSlotRemoveItemEndFunc = (Action<GameItem, GameInventory, SlotMarker>)Delegate.Combine(inventory.onSlotRemoveItemEndFunc, action);
        }

        public static void AddSlotChangeAmountItemFunc(GameInventory inventory, Action<GameItem, GameInventory, SlotMarker> action)
        {
            if (inventory == null) return;
            inventory.onSlotChangeAmountItemFunc = (Action<GameItem, GameInventory, SlotMarker>)Delegate.Combine(inventory.onSlotChangeAmountItemFunc, action);
        }
    }
}