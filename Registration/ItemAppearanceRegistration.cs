

using System;
using System.Collections.Generic;
using HarmonyLib;

namespace ProbablyHelpful
{
    public static class ItemAppearanceRegistration
    {
        public static List<Action<List<GameItem>>> DirectSellActions = new List<Action<List<GameItem>>>();
        public static List<Action<bool, List<GameItem>>> DrJacksonStoreActions = new List<Action<bool, List<GameItem>>>();

        public static void RegisterDirectSell(Action<List<GameItem>> action)
        {
            DirectSellActions.Add(action);
        }

        public static void RegisterDrJacksonStore(Action<bool, List<GameItem>> action)
        {
            DrJacksonStoreActions.Add(action);
        }
    }

    [HarmonyPatch(typeof(Dialogue))]
    public static class DialoguePatches
    {
        public static int presellCount;
        [HarmonyPrefix]
        [HarmonyPatch(nameof(Dialogue.ExecuteEndAction))]
        public static bool ExecuteEndActionPrefix(Dialogue __instance)
        {
            presellCount = EmporiumEntry.Instance.GetAllNonOwnedItem().Count;
            return true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(Dialogue.ExecuteEndAction))]
        public static void ExecuteEndActionPostfix(Dialogue __instance)
        {
            var postsellCount = EmporiumEntry.Instance.GetAllNonOwnedItem().Count;
            if (presellCount < postsellCount)
            {
                var sells = EmporiumEntry.Instance.GetAllNonOwnedItem();
                foreach (var action in ItemAppearanceRegistration.DirectSellActions)
                {
                    action.Invoke(sells);
                }
            }
        }
    }

    // public static void PlaceInventorInventory(bool isVisitingPlayerStore = false)
    [HarmonyPatch(typeof(StoreClientList))]
    public static class StoreClientListPatches
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(StoreClientList.PlaceInventorInventory))]
        public static void PlaceInventorInventoryPostfix(bool isVisitingPlayerStore)
        {
            var sells = EmporiumEntry.Instance.GetAllNonOwnedItem();
            foreach (var action in ItemAppearanceRegistration.DrJacksonStoreActions)
            {
                action.Invoke(isVisitingPlayerStore,sells);
            }
        }

        //public static void PlaceInventorInventory(bool isVisitingPlayerStore = false)
    }
}