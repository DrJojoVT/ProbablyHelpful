using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace ProbablyHelpful
{
    public interface IProbablyHelpfulMachine
    {
        private static readonly ConditionalWeakTable<GameItem, PixelWindow> _pixelWindows = new();
        private static readonly ConditionalWeakTable<GameItem, MachineryPanelRow> _firstRows = new();
	        private static readonly ConditionalWeakTable<GameItem, PixelElement> _primaryColumnRoots = new();
	        private static readonly ConditionalWeakTable<GameItem, List<PixelElement>> _columnRoots = new();

        internal PixelWindow _pixelWindow
        {
            get
            {
                if (this is not ProbablyHelpfulItem helper || helper.GameItem == null) return null;
                return _pixelWindows.GetValue(helper.GameItem, _ => new PixelWindow(true, null, WindowStyle.Machinery));
            }
        }

        internal MachineryPanelRow _firstRow
        {
            get
            {
                if (this is not ProbablyHelpfulItem helper || helper.GameItem == null) return null;
                return _firstRows.GetValue(helper.GameItem, _ => new MachineryPanelRow());
            }
        }

	        internal PixelElement _primaryColumnRoot
	        {
	            get
	            {
	                if (this is not ProbablyHelpfulItem helper || helper.GameItem == null) return null;
	                return _primaryColumnRoots.GetValue(helper.GameItem, _ => MachineryStack.Vertical(_firstRow));
	            }
	        }

	        internal List<PixelElement> _columns
	        {
	            get
	            {
	                if (this is not ProbablyHelpfulItem helper || helper.GameItem == null) return null;
	                return _columnRoots.GetValue(helper.GameItem, _ => new List<PixelElement> { _primaryColumnRoot });
	            }
	        }

	        internal PixelElement _bodyRoot
	        {
	            get
	            {
	                if (_columns == null || _columns.Count == 0) return null;
	                if (_columns.Count == 1) return _columns[0];
	                return MachineryStack.Horizontal(_columns.ToArray());
	            }
	        }
        virtual int DrawnPower => 0;
        virtual string UniqueModuleTag => "";
        void InitializeMachine()
        {
            if (this is not ProbablyHelpfulItem helper) return;
            MachineryHelper.InitMachinery(helper.GameItem, DrawnPower);
            _pixelWindow.SetTitle(helper.GameItem.name);
            CustomizeMachine();
	            _pixelWindow.Attach(_bodyRoot);
            helper.GameItem.SetContentWindow(_pixelWindow);
            // ContainerHelper.AllowOnlyTaggedItemsOr() //
            // helper.GameItem.onCycleEndSlotItemFunc
        }
        void CustomizeMachine() { }

        void MachineRun() { }
        bool MachineCanStart(GameItem item) { return true; }
        bool MachineCanStartAllConditons()
        {
            if (this is not ProbablyHelpfulItem helper) return false;
            if (!MachineCanStart(helper.GameItem)) return false;
            // Battery Check
            return true;
        }
        
        #region Panel Methods
	        PixelElement AddPanelColumn()
	        {
	            if (this is not ProbablyHelpfulItem helper || helper.GameItem == null) return null;
	            var column = MachineryStack.Vertical();
	            _columns.Add(column);
	            return column;
	        }

        MachineryPanelRow AddPanelRow(PixelElement element)
        {
            MachineryPanelRow row = new MachineryPanelRow();
            element.Attach(row);
            return row;
        }
	        MachineryPanelRow AddPanelRow() => AddPanelRow(_primaryColumnRoot);
	        MachineryPanelRow AddPanelRowRight()
	        {
	            if (_columns == null) return null;
	            var rightColumn = _columns.Count >= 2 ? _columns[1] : AddPanelColumn();
	            return AddPanelRow(rightColumn);
	        }

        MachineryPanel AddPanelPower(PixelElement element, int basePowerUse)
        {
            SetPowerUsage(basePowerUse);
            return AddPanelPower(element);
        }
        MachineryPanel AddPanelPower(PixelElement element)
        {
            GameSlotInventory batterySlot = new GameSlotInventory();
            MachineryPanel panel = MachineHelper.PowerPanel(batterySlot);
            element.Attach(panel);
            return panel;
        }
        MachineryPanel AddPanelPower(int basePowerUse) => AddPanelPower(_firstRow, basePowerUse);
        MachineryPanel AddPanelPower() => AddPanelPower(_firstRow);
        MachineryPanel SetPowerUsage(int basePowerUse) 
        {
            if (this is not ProbablyHelpfulItem helper) return default;
            helper.GameItem.ModifyTag(MachineryHelper.MACHINERY_DRAWN_POWER_BASE, (state) => { state.Enable().SetInt(basePowerUse); });
            return default;
        }

        MachineryPanel AddPanelModules(PixelElement element)
        {
            GameGridInventory moduleGrid = new GameGridInventory(MachineHelper.DEFAULT_MODULE_BAY_CONFIG, MachineHelper.DEFAULT_MODULE_BAY_WIDTH);
            MachineryPanel panel = MachineHelper.Panel("Modules", moduleGrid, "module");
            element.Attach(panel);
            return panel;
        }
        MachineryPanel AddPanelModules() => AddPanelModules(_firstRow);

        MachineryPanel AddPanelInventory(PixelElement element, string title, int width, int height) =>
            AddPanelInventory(element, title, width, height, (item) => true);
        MachineryPanel AddPanelInventory(string title, int width, int height) =>
            AddPanelInventory(_firstRow, title, width, height, (item) => true);

        MachineryPanel AddPanelInventory(PixelElement element, string title, int width, int height, string[] requiredTags = null, string[] requiredIds = null)
        {
            return AddPanelInventory(element, title, width, height, (item) =>
            {
                return (requiredTags == null || requiredTags.Any(tag => item.IsTag(tag))) &&
                       (requiredIds == null  || requiredIds.Contains(item.identifier));
            });
        }

        MachineryPanel AddPanelInventory(PixelElement element, string title, int width, int height, Func<GameItem, bool> filter)
        {
            GameGridInventory grid = new GameGridInventory(width, height);
            grid.mayInventoryAddItemFunc = (added,inventory) => { return filter(added); };
            MachineryPanel panel = MachineHelper.Panel(title, grid, "inventory");
            element.Attach(panel);
            return panel;
        }
        MachineryPanel AddPanelInventory(string title, int width, int height, Func<GameItem, bool> filter) =>
            AddPanelInventory(_firstRow, title, width, height, filter);

        MachineryPanel AddPanelSingleton(PixelElement element, string title, string role, string atlas, string spriteName, Func<GameItem, bool> filter = null)
        {
            GameSlotInventory inventory = new GameSlotInventory();
            if (filter != null) inventory.mayInventoryAddItemFunc = (added, inventory) => { return filter(added); };
            inventory.SetBackgroundFadeSprite(atlas, spriteName, 0.5f, 0.5f);
            MachineryPanel panel = MachineHelper.Panel(title, inventory, role);
            element.Attach(panel);
            return panel;
        }
        MachineryPanel AddPanelSingleton(string title, string role, string atlas, string spriteName, Func<GameItem, bool> filter = null) =>
            AddPanelSingleton(_firstRow, title, role, atlas, spriteName, filter);

        MachineryPanel AddPanelLiquid(string title, string role) =>
            AddPanelSingleton(title, role, "Items/water_container4", "xl", (item) => item.IsTag(WaterHelper.LIQUID_CONTAINER_TAG));
        MachineryPanel AddPanelLiquid(PixelElement element, string title, string role) =>
            AddPanelSingleton(element, title, role, "Items/water_container4", "xl", (item) => item.IsTag(WaterHelper.LIQUID_CONTAINER_TAG));
        
        MachineryPanel AddPanelSingletonFromMod(PixelElement element, string title, string role, string spriteName, string modId, Func<GameItem, bool> filter = null)
        {
            GameSlotInventory inventory = new GameSlotInventory();
            if (filter != null) inventory.mayInventoryAddItemFunc = (added, inventory) => { return filter(added); };
            inventory.SetBackgroundSpriteFromMod(spriteName, modId, 0.5f, 0.5f);
            MachineryPanel panel = MachineHelper.Panel(title, inventory, role);
            element.Attach(panel);
            return panel;
        }
        MachineryPanel AddPanelSingletonFromMod(string title, string role, string spriteName, string modId, Func<GameItem, bool> filter = null) =>
            AddPanelSingletonFromMod(_firstRow, title, role, spriteName, modId, filter);

        

        MachineryPanel AddPanelButton(PixelElement element, string title, string role, Action<GameItem> onClick)
        {
            if (this is not ProbablyHelpfulItem helper) return default;
            MachineryButton button = new MachineryButton();
            button.SetCallback(() =>
            {
                onClick?.Invoke(helper.GameItem);
            });
            MachineryPanel panel = MachineHelper.Panel(title, button, role);
            element.Attach(panel);
            return panel;
        }
        MachineryPanel AddPanelButton(string title, string role, Action<GameItem> onClick) =>
            AddPanelButton(_firstRow, title, role, onClick);

        public bool RemovePanel(PixelElement element, MachineryPanel panel)
        {
            return element.Detach(panel);
        }
        public bool RemovePanel(MachineryPanel panel) =>
            RemovePanel(_firstRow, panel);
        #endregion

        #region Module Effects
        public void SetModuleEffectRatios(int efficiencyRatio, int performanceRatio, int qualityRatio)
        {
            SetEfficiencyRatio(efficiencyRatio);
            SetPerformanceRatio(performanceRatio);
            SetQualityRatio(qualityRatio);
        }
        public void SetEfficiencyRatio(int ratio)
        {
            if (this is not ProbablyHelpfulItem helper) return;
            ProbablyHelpfulHelper.ModifyTag(helper.GameItem, MachineHelper.MACHINE_EFFICIENCY_RATIO_INT, ratio);
        }
        public void SetPerformanceRatio(int ratio)
        {
            if (this is not ProbablyHelpfulItem helper) return;
            ProbablyHelpfulHelper.ModifyTag(helper.GameItem, MachineHelper.MACHINE_PERFORMANCE_RATIO_INT, ratio);
        }
        public void SetQualityRatio(int ratio)
        {
            if (this is not ProbablyHelpfulItem helper) return;
            ProbablyHelpfulHelper.ModifyTag(helper.GameItem, MachineHelper.MACHIME_QUALITY_RATIO_INT, ratio);
        }
        #endregion

        public void GenericConfirmation(string body)
        {
            GenericConfirmationUIManager.Instance.OpenPanelSingleButton(body, LocHelper.GetLocalizedMainMenu("confirm"), () =>
            {
                GenericConfirmationUIManager.Instance.ClosePanel();
            });
        }
        
        
    }

    public static class GameSlotInventoryModExtensions
    {
        private static readonly AccessTools.FieldRef<GameSlotInventory, TreeNodeRender> BackgroundImageRef =
            AccessTools.FieldRefAccess<GameSlotInventory, TreeNodeRender>("backgroundImage");

        private static readonly AccessTools.FieldRef<GameSlotInventory, TreeNodeRender> HighlightRef =
            AccessTools.FieldRefAccess<GameSlotInventory, TreeNodeRender>("highlight");

        public static void SetBackgroundSpriteFromMod(this GameSlotInventory inv, string spritePath, string modId, float opacity = 0.5f, float lightness = 0.5f)
        {
            if (inv == null) return;
            var sprite = CustomUIManager.Instance.GetModSprite(modId, spritePath);
            if (sprite == null) return;
            ref TreeNodeRender bg = ref BackgroundImageRef(inv);
            if (bg == null)
            {
                TreeNodeRender highlight = HighlightRef(inv);
                bg = TreeNodeRender.Instantiate().SetParent(highlight);
            }
            bg.image.sprite = sprite;
            bg.image.color = new Color(lightness, lightness, lightness, opacity);
            bg.image.SetNativeSize();
            bg.image.enabled = true;
            inv.Validate();
        }
    }
}
