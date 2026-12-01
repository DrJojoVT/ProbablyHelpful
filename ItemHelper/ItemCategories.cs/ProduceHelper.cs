

using System;
using System.Linq;

namespace ProbablyHelpful
{
    public abstract class ProbablyHelpfulProduce : ProbablyHelpfulItem
    {
        public abstract int BaseCalories { get; }
        public abstract int BaseNutrimentLevel { get; }
        public abstract int BaseNutrimentRange { get; }
        public abstract int BaseMineralUseRate { get; }
        public abstract int BaseRequiredProgress { get; }
        public abstract int BaseHarvestQuantity { get; }
        public abstract string BaseSeedId { get; }
        public virtual string SeedId => $"{ModId}.{BaseSeedId}";
        private GameItem _seed;
        public GameItem Seed => _seed;
        internal PlantDefinition _plantDefinition;

        public override void Initialize()
        {
            // HydroponicDirectory.Add(ItemId, () => GameItem); // Is this class not used ???
            var plantName = ModHelper.GetLocalized(ModId, ItemId + "_name");
            _plantDefinition = new PlantDefinition(SeedId, plantName, ItemId, BaseRequiredProgress, BaseHarvestQuantity)
                .Nutriment(BaseNutrimentLevel, BaseNutrimentRange, BaseMineralUseRate)
                .OnGrowTick(OnGrowTick)
                .OnHarvest(OnHarvest);
            PlantRegistry.Add(_plantDefinition);
            Tag.Set(TypeHelper.FOOD);
            FoodItemHelper.SetCalories(GameItem, BaseCalories);
            AudioHelper.InitProduce(GameItem);
            base.Initialize();
            PlantGeneticsHelper.ApplyFactoryGenetics(GameItem, SeedId);
            CreateSeed();
        }

        public void CreateSeed()
        {
            if (BaseSeedId == ItemIdBase)
            {
                _seed = GameItem;
            } else
            {
                _seed = ItemDirectory.CreateEmptyItem(SeedId);
                CustomizeSeed();
            }
        }

        public virtual void CustomizeSeed() { }

        // FoodItemDirectory.TransformEdible(gameItem, 100);

        public void AddInnateGene(string traitId, int rank = 1)
        {
            _plantDefinition.Innate(traitId, rank);
        }

        public void ReturnsSeeds()
        {
            _plantDefinition.ReturnsSeeds();
        }

        public abstract void OnHarvest(PlantHarvestContext context);

        public void HarvestAutoWithSizes(PlantHarvestContext context
            , Func<GameItem> createSmall
            , Func<GameItem> createNormal
            , Func<GameItem> createLarge
            , Func<GameItem> createHuge = null)
        {
            seedReturnFunc?.Invoke(context);
            var moduleId = $"{ModId}.farm_module_{ItemIdBase}";
            var count = context.harvestCount + context.CountModule(moduleId);
            var quality = ModuleHelper.GetAjustedQuality(context.hydroponic);
            var health = context.health;
            var reduceCount = false;
            var split = PlantHarvest.SplitByHealth(count, health, reduceCount, createHuge != null, quality);
            PlantHarvest.OutputSplit(context, split, createSmall, createNormal, createLarge, createHuge);
        }

        public PlantHarvest.SizeSplit HarvestByHealth(PlantHarvestContext context,
            params (int healthTier, Func<PlantHarvestContext, PlantHarvest.SizeSplit> onHarvest)[] tiers)
        {
            foreach (var (healthTier, contextFunc) in tiers)
            {
                if (context.health <= healthTier)
                {
                    return contextFunc(context);
                }
            }
            return tiers.Last().onHarvest(context);
        }

        internal Func<PlantHarvestContext, int> seedReturnFunc;
        public void SetSeedReturn(int seedReturn) => seedReturnFunc = _ => seedReturn;
        public void SetSeedReturn(Func<PlantHarvestContext, int> returnFunc)
        {
            seedReturnFunc = returnFunc;
        }

        public virtual void OnGrowTick(GameItem seed, GameItem hydroponic) { }

        public GameItem CreateProduce()
        {
            GameItem produce = DirectoryMaster.Item(ItemId);
            return produce;
        }

        public GameItem CreateProduceWithSize(long unitValue, string sizeKey, int calories, Action<GameItem> customize = null)
        {
            GameItem produce = DirectoryMaster.Item(ItemId);
            if (!string.IsNullOrEmpty(sizeKey))
                produce.name = LocHelper.GetLocalizedItem($"{ItemId}_{sizeKey}_name");
            produce.SetSpriteAndShapeFromMod(ModId, $"{ItemId}_{sizeKey}");
            produce.unitValue = unitValue;
            FoodItemHelper.SetCalories(produce, calories);
            PlantGeneticsHelper.ApplyFactoryGenetics(produce, SeedId);
            customize?.Invoke(produce);
            return produce;
        }

    }
}