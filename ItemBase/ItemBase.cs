using System;

namespace ProbablyHelpful
{
    public abstract class ItemBase
    {
        public abstract string baseItemId { get; }
        public abstract string modId { get; }
        public string itemId => $"{modId}.{baseItemId}";
        // public GameItem gameItem;

        public abstract GameItem Build();
        public abstract void Register();

        
    }

    public abstract class ItemBase<T> : ItemBase where T : ItemBase<T>
    {
        public static string BaseItemId { get; protected set; }
        public static string ModId { get; protected set; }
        public static string ItemId => $"{ModId}:{BaseItemId}";
        public static string DisplayName { get; protected set; }
        public static string Description { get; protected set; }
        public static int Value { get; protected set; }
        public override string baseItemId => BaseItemId;
        public override string modId => ModId;

        public override GameItem Build()
        {
            GameItem item = ItemDirectory.CreateEmptyItem(ItemId);
            try
            {
                Initialize(item);
                if (this is IHydroponic hydroponic)
                {
                    hydroponic.Initialize(item);
                }
                Customize(item);
            } catch (Exception ex)
            {
                Mod.Error($"Failed to build item {ItemId}: {ex.Message}");
                Mod.Error(ex.InnerException?.Message ?? ex.StackTrace);
            }
            return null;
        }

        public override void Register() { }
        public void Initialize(GameItem item)
        {
            if (!string.IsNullOrEmpty(DisplayName))
                item.name = DisplayName;
            if (!string.IsNullOrEmpty(Description))
                item.shortDescription = Description;
            if (Value > 0)
                item.SetValue(Value);
        }

        void Customize(GameItem item) { }

        public static string Locale(string key)
        {
            return ModHelper.GetLocalized(ModId, key);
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
    }
}