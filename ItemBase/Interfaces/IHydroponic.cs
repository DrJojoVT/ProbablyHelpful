using System;
using System.Collections.Generic;

namespace ProbablyHelpful
{
    public interface IHydroponic
    {
        public static List<(string, string, int)> InnateGenes = new List<(string, string, int)>();
        void Initialize(GameItem item);
        void RegisterInnateGene(string traitId, int rank = 1);
    }
    public interface IHydroponic<T, U>  : IHydroponic
        where T : ItemBase<T>, IHydroponic<T, U>
        where U : ItemBase<U>, ISeed<T>
    {
        public static int NutrimentLevel { get; protected set; } = 0;
        public static int NutrimentRange { get; protected set; } = 0;
        public static int NutrimentMineralUse { get; protected set; } = 0;
        public static int WaterUse { get; protected set; } = 0;
        public static int RequiredProgress { get; protected set; } = 0;
        public static int HarvestQuantity { get; protected set; } = 0;
        public static double ContaminantEffect { get; protected set; } = 0;
        public static void SetPlantDefinitionVariables(
            int nutrimentLevel,
            int nutrimentRange,
            int nutrimentMineralUse,
            int waterUse,
            int requiredProgress,
            int harvestQuantity,
            double contaminantEffect
        )
        {
            NutrimentLevel = nutrimentLevel;
            NutrimentRange = nutrimentRange;
            NutrimentMineralUse = nutrimentMineralUse;
            WaterUse = waterUse;
            RequiredProgress = requiredProgress;
            HarvestQuantity = harvestQuantity;
            ContaminantEffect = contaminantEffect;
        }
        public PlantDefinition PlantDefinition { get; protected set; }

        void IHydroponic.Initialize(GameItem item)
        {
            PlantDefinition = GeneratePlantDefinition();
        }

        void IHydroponic.RegisterInnateGene(string traitId, int rank)
        {
            InnateGenes.Add((ItemBase<T>.ItemId, traitId, rank));
        }

        public PlantDefinition GeneratePlantDefinition()
        {
            var itemId = ItemBase<T>.ItemId;
            var plantName = ItemBase<T>.DisplayName;
            var seedId = ItemBase<U>.ItemId;
            var plant = new PlantDefinition(
                    seedId, 
                    plantName,
                    itemId,
                    RequiredProgress,
                    HarvestQuantity
                )
                .Nutriment(NutrimentLevel, NutrimentRange, NutrimentMineralUse)
                .Water(WaterUse)
                .OnHarvest(OnHarvest);
            if (typeof(T) != typeof(U))
            {
                plant.ReturnsSeeds();
            }
            foreach (var (iid, traitId, rank) in InnateGenes)
            {
                if (iid == ItemBase<T>.ItemId)
                {
                    plant.Innate(traitId, rank);
                }
            }
            return plant;
        }

        void OnHarvest(PlantHarvestContext context);
    }
}