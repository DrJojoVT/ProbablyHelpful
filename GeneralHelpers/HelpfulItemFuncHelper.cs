using System;
using System.Reflection;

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
        public static void CanSelfActivate(GameItem item, Func<GameItem, GameInventory, SlotMarker, bool> canActivate)
        {
            item.mayActivateSlotItemFunc += canActivate;
            item.canActivateSlotItemFunc += canActivate;
            var helper = ItemRegistration.GetById(item.identifier);
            if (helper is IContainer)
            {
                RestrictActivationToContextMenu(item);
            }
        }

        public static void RestrictActivationToContextMenu(GameItem item)
        {
            Func<GameItem, GameInventory, SlotMarker, bool> inner = item.mayActivateSlotItemFunc;
            if (inner == null)
                return;
            item.mayActivateSlotItemFunc = (activated, inventory, slot) =>
                IsContextMenuTargeting(activated) &&
                inner.InvokeAllReduce(activated, inventory, slot, InvokeFuncExtensions.BoolReduceOR);
        }

        public static void CanSelfActivate(GameItem item, bool canActivate)
        {
            CanSelfActivate(item, (_, _, _) => canActivate);
        }

        public static void OnSelfActivate(GameItem item, Action<GameItem> activate)
        {
            OnSelfActivate(item, (item, _, _) => activate(item));
        }

        public static void OnSelfActivate(GameItem item, Action<GameItem, GameInventory> activate)
        {
            OnSelfActivate(item, (item, inventory, _) => activate(item, inventory));
        }

        public static void OnSelfActivate(GameItem item, Action<GameItem, GameInventory, SlotMarker> activate)
        {
            item.onActivateSlotItemFunc += activate;
        }

        private static readonly FieldInfo ContextMenuCurrentItemField =
            typeof(ItemContextHandler).GetField("currentItem", BindingFlags.Instance | BindingFlags.NonPublic);

        public static bool IsContextMenuTargeting(GameItem item)
        {
            ItemContextHandler handler = ItemContextHandler.current;
            if (handler == null || ContextMenuCurrentItemField == null) return false;
            return ReferenceEquals(ContextMenuCurrentItemField.GetValue(handler), item);
        }

        public static void SetItemActivateOnTarget(GameItem item, Func<GameItem, GameItem, bool> canExecute, Action<GameItem, GameItem> execute)
        {
            SetItemActivateOnTarget(item, (target, dragged) => dragged.identifier == item.identifier, canExecute, execute);
        }
        public static void SetItemActivateOnTarget(GameItem item, Func<GameItem, GameItem, bool> isValidTarget, Func<GameItem, GameItem, bool> canExecute, Action<GameItem, GameItem> execute)
        {
            item.mayThisTargetItemFunc += isValidTarget;
            item.canThisTargetItemFunc += (dragged, target) =>
                isValidTarget(dragged, target) && canExecute(dragged, target);
            item.onThisTargetItemFunc += execute;
        }
    }
}