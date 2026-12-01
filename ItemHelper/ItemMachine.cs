using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace ProbablyHelpful
{
    public interface IProbablyHelpfulMachine
    {
        private static readonly ConditionalWeakTable<GameItem, PixelWindow> _pixelWindows = new();

        internal PixelWindow _pixelWindow
        {
            get
            {
                if (this is not ProbablyHelpfulItem helper || helper.GameItem == null) return null;
                return _pixelWindows.GetValue(helper.GameItem, _ => new PixelWindow(true, null, WindowStyle.Machinery));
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
        MachineryPanelRow AddPanelRow(PixelElement element)
        {
            MachineryPanelRow row = new MachineryPanelRow();
            element.Attach(row);
            return row;
        }
        MachineryPanelRow AddPanelRow() => AddPanelRow(_pixelWindow);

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
        MachineryPanel AddPanelPower(int basePowerUse) => AddPanelPower(_pixelWindow, basePowerUse);
        MachineryPanel AddPanelPower() => AddPanelPower(_pixelWindow);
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
        MachineryPanel AddPanelModules() => AddPanelModules(_pixelWindow);

        MachineryPanel AddPanelInventory(PixelElement element, string title, int width, int height) =>
            AddPanelInventory(element, title, width, height, (item) => true);
        MachineryPanel AddPanelInventory(string title, int width, int height) =>
            AddPanelInventory(_pixelWindow, title, width, height, (item) => true);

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
            AddPanelInventory(_pixelWindow, title, width, height, filter);

        internal MachineryPanel AddPanelSingleton(PixelElement element, string title, string role, string atlas, string spriteName, Func<GameItem, bool> filter = null)
        {
            GameSlotInventory inventory = new GameSlotInventory();
            if (filter != null) inventory.mayInventoryAddItemFunc = (added, inventory) => { return filter(added); };
            inventory.SetBackgroundFadeSprite(atlas, spriteName, 0.5f, 0.5f);
            MachineryPanel panel = MachineHelper.Panel(title, inventory, role);
            element.Attach(panel);
            return panel;
        }
        internal MachineryPanel AddPanelSingleton(string title, string role, string atlas, string spriteName, Func<GameItem, bool> filter = null) =>
            AddPanelSingleton(_pixelWindow, title, role, atlas, spriteName, filter);

        MachineryPanel AddPanelLiquid(string title, string role) =>
            AddPanelSingleton(title, role, "Items/water_container4", "xl", (item) => item.IsTag(WaterHelper.LIQUID_CONTAINER_TAG));
        MachineryPanel AddPanelLiquid(PixelElement element, string title, string role) =>
            AddPanelSingleton(element, title, role, "Items/water_container4", "xl", (item) => item.IsTag(WaterHelper.LIQUID_CONTAINER_TAG));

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
            AddPanelButton(_pixelWindow, title, role, onClick);

        public bool RemovePanel(PixelElement element, MachineryPanel panel)
        {
            return element.Detach(panel);
        }
        public bool RemovePanel(MachineryPanel panel) =>
            RemovePanel(_pixelWindow, panel);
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
            helper.GameItem.ModifyTag(MachineHelper.MACHINE_PERFORMANCE_RATIO_INT, (state) => { state.Enable().SetInt(ratio); });
        }
        public void SetPerformanceRatio(int ratio)
        {
            if (this is not ProbablyHelpfulItem helper) return;
            helper.GameItem.ModifyTag(MachineHelper.MACHINE_PERFORMANCE_RATIO_INT, (state) => { state.Enable().SetInt(ratio); });
        }
        public void SetQualityRatio(int ratio)
        {
            if (this is not ProbablyHelpfulItem helper) return;
            helper.GameItem.ModifyTag(MachineHelper.MACHIME_QUALITY_RATIO_INT, (state) => { state.Enable().SetInt(ratio); });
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
}
