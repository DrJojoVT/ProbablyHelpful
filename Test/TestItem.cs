

// namespace ProbablyHelpful.Test
// {
//     public class TestItem : ItemBase<TestItem>, IHydroponic<TestItem, TestItem>, ISeed<TestItem>
//     {
//         static TestItem()
//         {
//             BaseItemId = "test_item";
//             DisplayName = Locale("test_item_name");
//             Description = "This is a test item.";

//             IHydroponic<TestItem, TestItem>.SetPlantDefinitionVariables(
//                 0, // Level
//                 0, // Range
//                 0, // Mineral Use
//                 0, // Water Use
//                 0, // Requried Progress
//                 0, // Harvest Quality
//                 0.0 // Contaminat Effect
//             );
//         }

//         PlantDefinition IHydroponic<TestItem, TestItem>.PlantDefinition { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

//         public void CustomizeHydroponic(GameItem item)
//         {
//             // Customize hydroponic settings for this item
//         }

//         public void OnHarvest(PlantHarvestContext context)
//         {
//             // throw new System.NotImplementedException();
//         }

//         public override void Register()
//         {
//             // throw new System.NotImplementedException();
//         }
//     }
// }