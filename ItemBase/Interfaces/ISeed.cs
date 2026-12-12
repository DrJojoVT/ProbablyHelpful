

namespace ProbablyHelpful
{
    public interface ISeed {}
    public interface ISeed<T> : ISeed
        where T : ItemBase<T>, IHydroponic
    {
        // T = plant to grow into

        public void Initialize(GameItem item)
        {
            var itemId = ItemBase<T>.ItemId;
            HydroponicHelper.InitSeedItem(item, itemId);
            HelpfulTagHelper.SetGameItemType(item, "SEED");
        }
    }
}