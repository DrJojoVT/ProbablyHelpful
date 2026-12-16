using System.Runtime.CompilerServices;

namespace CulinaryDelights
{
    public interface IMachine
    {
        public static ConditionalWeakTable<GameItem, MachineBuilder> Machines = new();
        public static MachineBuilder Machine(GameItem item)
        {
            return Machines.GetValue(item, i =>
            {
                return new MachineBuilder(item);
            });
        }
    }

    public class MachineBuilder
    {
        private GameItem _item;
        // private MachinePanelBuilder _panelBuilder;
        PixelWindow _window;
        public MachineBuilder(GameItem item)
        {
            _item = item;
            // _panelBuilder = new MachinePanelBuilder();
            _window = new PixelWindow(true, null, WindowStyle.Machinery);
        }

        public MachinePanelBuilder AddRow()
        {
            var panelRow = new MachineryPanelRow();
            _window.Attach(panelRow);
            return new MachinePanelBuilder(panelRow);
        }
    }

    public class MachinePanelBuilder
    {
        private PixelElement _context; 
        public MachinePanelBuilder(PixelElement panelRow)
        {
            _context = panelRow;
        }
    }
}