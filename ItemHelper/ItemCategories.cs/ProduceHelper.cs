

using System;
using System.Linq;

namespace ProbablyHelpful
{
    public abstract class ProbablyHelpfulProduce : ProbablyHelpfulItem
    {
        public struct NutrimentData
        {
            public int Level;
            public int Range;
            public int MineralUseRate;
            public int WaterUse;
            public int RequiredProgress;
            public int HarvestQuantity;
            public double Contaminant;
            public NutrimentData(int level, int range, int mineralUseRate, int waterUse, int requiredProgress, int harvestQuantity, double contaminant = 1.0)
            {
                Level = level;
                Range = range;
                MineralUseRate = mineralUseRate;
                WaterUse = waterUse;
                RequiredProgress = requiredProgress;
                HarvestQuantity = harvestQuantity;
                Contaminant = contaminant;
            }
        }
        public abstract NutrimentData Nutriment { get; }
        public abstract int BaseCalories { get; }
        public virtual bool SelfIsSeed { get; } = false;
        public virtual ProbablyHelpfulProduce ParentProduce { get; }
        public virtual string SeedId => $"{ModId}.{ItemIdBase}_seed";
        private GameItem _seed;
        public GameItem Seed => _seed;
        internal PlantDefinition _plantDefinition;

        public override void Initialize()
        {
            // HydroponicDirectory.Add(ItemId, () => GameItem); // Is this class not used ???
            var plantName = ModHelper.GetLocalized(ModId, ItemId + "_name");
            _plantDefinition = new PlantDefinition(SeedId, plantName, ItemId, Nutriment.RequiredProgress, Nutriment.HarvestQuantity)
                .Nutriment(Nutriment.Level, Nutriment.Range, Nutriment.MineralUseRate)
                .Water(Nutriment.WaterUse)
                .OnGrowTick(OnGrowTick)
                .OnHarvest(OnHarvest);
            if (!SelfIsSeed) _plantDefinition.ReturnsSeeds();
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
            if (ParentProduce != null)
            {
                _seed = ParentProduce.Seed;
            }
            else if (!SelfIsSeed)
            {
                _seed = ItemDirectory.CreateEmptyItem(SeedId);
                HydroponicHelper.InitSeedItem(_seed, ItemId);
                CustomizeSeed();
            } else
            {
                _seed = GameItem;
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