namespace ProbablyHelpful
{
    public static class HelpfulTagHelper
    {

        public static void SetGameItemType(GameItem item, string tag) => item.SetGameItemType(tag);
        public static void EnableTag(GameItem item, string tag)
        {
            item.ModifyTag(tag, (TagState state) =>
            {
                state.Enable();
            });
        }

        public static void RemoveTag(GameItem item, string tag)
        {
            item.ModifyTag(tag, (TagState state) =>
            {
                state.Disable();
            });
            item.RemoveGameItemType(tag);
        }

        public static void SetTag(GameItem item, string tag, string value) => item.ModifyTag(tag, (TagState state) => state.Enable().SetString(value));
        public static void SetTag(GameItem item, string tag, int value) => item.ModifyTag(tag, (TagState state) => state.Enable().SetInt(value));
        public static void SetTag(GameItem item, string tag, double value) => item.ModifyTag(tag, (TagState state) => state.Enable().SetDouble(value));
        public static void SetTag(GameItem item, string tag, bool value) => item.ModifyTag(tag, (TagState state) => state.Enable().SetBool(value));
        public static void SetTag(GameItem item, string tag, long value) => item.ModifyTag(tag, (TagState state) => state.Enable().SetLong(value));
        public static void SetTag(GameItem item, string tag, float value) => item.ModifyTag(tag, (TagState state) => state.Enable().SetFloat(value));

        public static void SetFoodTag(GameItem item, int calories)
        {
            FoodItemHelper.SetCalories(item, calories);
            SetGameItemType(item, TypeHelper.FOOD);
        }

        public static void SetMedical(GameItem item)
        {
            SetGameItemType(item, TypeHelper.MEDICAL);
        }

        public static void SetBrevage(GameItem item)
        {
            SetGameItemType(item, TypeHelper.BREVAGE);
        }

        public static void SetDocument(GameItem item)
        {
            SetGameItemType(item, TypeHelper.DOCUMENT);
        }

        public static void SetHouseholdGood(GameItem item)
        {
            SetGameItemType(item, TypeHelper.HOUSEHOLD_GOOD);
        }

        public static void HiddenToInspection(GameItem item)
        {
            SetTag(item, ContrabandHelper.ITEM_HIDDEN_TAG, true);
        }

        // public static 
    }
}