using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace ProbablyHelpful
{

    public interface IContainer
    {
        public GameInventory CreateContainer(GameItem item, int inventoryWidth, int inventoryHeight, bool allowAllItems = false)
        {
            var (window, inventory) = DirectoryUtils.CreateInventoryWindow(inventoryWidth, inventoryHeight, true);
            item.SetContentWindow(window);
            ContainerHelper.InitContainerItem(inventory, item);
            if (!allowAllItems)
            {
                inventory.mayInventoryAddItemFunc = (_, _) => false;
            }

            item.EnableTag(ContainerHelper.CONTAINER_TAG);
            item.EnableTag(ContainerHelper.CONTAINER_TOOLTIP_TAG);
            EnableRevalidation(item, inventory);
            return inventory;
        }

        public GameInventory[] CreateMultiContainer(GameItem item, params (int width, int height)[] sections)
        {
            var inventories = sections.Select(s => new GameGridInventory(s.width, s.height).SetMachineryStyle()).ToArray();

            var window = MachineHelper.CreateMachineryWindow(canMove: true,
                MachineHelper.Panel(null, MachineryStack.Horizontal(inventories)));
            item.SetContentWindow(window);

            for (int i = 0; i < sections.Length; i++)
            {
                ContainerHelper.InitContainerItem(inventories[i], item);
                EnableRevalidation(item, inventories[i]);
            }
            item.EnableTag(ContainerHelper.CONTAINER_TAG);
            return inventories;
        }

        public GameInventory[] CreateMultiContainer(GameItem item,params (int width, int height, List<string> allowedTags, List<string> allowedIds)[] sections)
        {
            var inventories = sections.Select(s => new GameGridInventory(s.width, s.height).SetMachineryStyle()).ToArray();

            var window = MachineHelper.CreateMachineryWindow(canMove: true,
                MachineHelper.Panel(null, MachineryStack.Horizontal(inventories)));
            item.SetContentWindow(window);

            for (int i = 0; i < sections.Length; i++)
            {
                ContainerHelper.InitContainerItem(inventories[i], item, sections[i].allowedTags, sections[i].allowedIds);
                EnableRevalidation(item, inventories[i]);
            }
            item.EnableTag(ContainerHelper.CONTAINER_TAG);
            return inventories;
        }

        public GameInventory[] CreateMultiContainerVertical(GameItem item, params (int width, int height)[] sections)
        {
            var inventories = sections.Select(s => new GameGridInventory(s.width, s.height).SetMachineryStyle()).ToArray();

            var window = MachineHelper.CreateMachineryWindow(canMove: true,
                MachineHelper.Panel(null, MachineryStack.Vertical(inventories)));
            item.SetContentWindow(window);

            for (int i = 0; i < sections.Length; i++)
            {
                ContainerHelper.InitContainerItem(inventories[i], item);
                EnableRevalidation(item, inventories[i]);
            }
            item.EnableTag(ContainerHelper.CONTAINER_TAG);
            return inventories;
        }

        public GameInventory[] CreateMultiContainerVertical(GameItem item, params (int width, int height, List<string> allowedTags, List<string> allowedIds)[] sections)
        {
            var inventories = sections.Select(s => new GameGridInventory(s.width, s.height).SetMachineryStyle()).ToArray();

            var window = MachineHelper.CreateMachineryWindow(canMove: true,
                MachineHelper.Panel(null, MachineryStack.Vertical(inventories)));
            item.SetContentWindow(window);

            for (int i = 0; i < sections.Length; i++)
            {
                ContainerHelper.InitContainerItem(inventories[i], item, sections[i].allowedTags, sections[i].allowedIds);
                EnableRevalidation(item, inventories[i]);
            }
            item.EnableTag(ContainerHelper.CONTAINER_TAG);
            return inventories;
        }

        public void ContainerOpenSound(GameItem item, string soundId)
        {
            item.soundContainerOpen = soundId;
        }

        public void ContainerCloseSound(GameItem item, string soundId)
        {
            item.soundContainerClose = soundId;
        }

        public void SetAsPouch(GameItem item)
        {
            HelpfulTagHelper.EnableTag(item, ContainerHelper.POUCH_TAG);
        }

        public void SetAsBackpack(GameItem item)
        {
            HelpfulTagHelper.EnableTag(item, ContainerHelper.BACKPACK_TAG);
        }

        public void StorableInBackpack(GameItem item)
        {
            StorableInContainers(item);
            HelpfulTagHelper.EnableTag(item, ContainerHelper.NESTABLE_DEVICE_TAG);
        }

        public void SetAsPrecontainer(GameItem item)
        {
            HelpfulTagHelper.RemoveTag(item, ContainerHelper.CONTAINER_TAG);
            HelpfulTagHelper.EnableTag(item, ContainerHelper.PRE_CONTAINER_TAG);

        }

        public void StorableInContainers(GameItem item)
        {
            HelpfulTagHelper.EnableTag(item, ContainerHelper.STORABLE_PACKAGE_TAG);
        }

        public void ContainerAllowedClear(GameInventory inventory)
        {
            inventory.mayInventoryAddItemFunc = (_, _) => false;
        }

        public void ContainerAllowedItems(GameInventory inventory, List<string> ids)
        {
            var prev = inventory.mayInventoryAddItemFunc;
            inventory.mayInventoryAddItemFunc = (item, inv) =>
            {
                if (prev(item, inv)) return true;
                return ids.Contains(item.identifier);
            };
        }

        public void ContainerAllowedTags(GameInventory inventory, List<string> tags)
        {
            var prev = inventory.mayInventoryAddItemFunc;
            inventory.mayInventoryAddItemFunc = (item, inv) =>
            {
                if (prev(item, inv)) return true;
                return tags.Any(tag => item.IsTag(tag));
            };
        }

        public void ModifySpriteFromInventory(GameItem item, Func<GameInventory, List<ItemSpriteModifier>> modifierFunc)
        {
            GameInventory inventory = GraphUtils.FindChildType<GameInventory>(item);
            if (inventory == null)
            {
                Mod.Warn("[ProbablyHelpful] ModifySpriteFromInventory on '" + item.identifier + "': no inventory found. Call it after SetContainer.");
                return;
            }
            ModifySpriteFromInventory(item, inventory, modifierFunc);
        }

        public void ModifySpriteFromInventory(GameItem item, GameInventory inventory, Func<GameInventory, List<ItemSpriteModifier>> modifierFunc)
        {
            var previous = item.getItemSpriteModifierForItemFunc;
            item.getItemSpriteModifierForItemFunc = self =>
            {
                var modifiers = new List<ItemSpriteModifier>();
                if (previous != null)
                {
                    modifiers.AddRange(previous(self));
                }

                if (modifierFunc != null)
                {
                    var extraModifiers = modifierFunc(inventory);
                    if (extraModifiers != null)
                    {
                        modifiers.AddRange(extraModifiers);
                    }
                }

                return modifiers;
            };
        }

        private static readonly ConditionalWeakTable<GameItem, HashSet<GameInventory>> _registeredRevalidations = new();
        public void EnableRevalidation(GameItem item, GameInventory inventory)
        {
            var inventories = _registeredRevalidations.GetOrCreateValue(item);
            if (!inventories.Add(inventory))
            {
                return;
            }
            Action<GameItem, GameInventory, SlotMarker> refresh = (_, _, _) => {
                item.Validate();
                OnValidation(item, inventory);
                var inventories2 = _registeredRevalidations.GetOrCreateValue(item);
                OnValidationMulti(item, inventories2.ToList());
            };
            HelpfulItemFuncHelper.AddSlotAddItemEndFunc(inventory, refresh);
            HelpfulItemFuncHelper.AddSlotRemoveItemEndFunc(inventory, refresh);
        }

        public void OnValidation(GameItem item, GameInventory inventory) { }
        public void OnValidationMulti(GameItem item, List<GameInventory> inventories) { }

        public static List<string> TagsInInventory(params GameInventory[] inventories)
        {
            return inventories
                .SelectMany(inv => inv.childItems)
                .SelectMany(item => item.state.dict)
                .Where(kvp => kvp.Value.IsEnabled())
                .Select(kvp => kvp.Key).Distinct().ToList();
        }
        public static List<string> TagsInInventory(List<GameInventory> inventories) => TagsInInventory(inventories.ToArray());

        public static List<GameItem> ItemsInInventory(params GameInventory[] inventory)
        {
            return inventory.SelectMany(inv => inv.childItems).Distinct().ToList();
        }
        public static List<GameItem> ItemsInInventory(List<GameInventory> inventories) => ItemsInInventory(inventories.ToArray());

        public void ContainerSetAllowed(GameInventory inventory, Func<GameItem, bool> func)
        {
            inventory.mayInventoryAddItemFunc = (item, _) => func(item);
        }
    }
}
