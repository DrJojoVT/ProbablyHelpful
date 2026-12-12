using System.Collections.Generic;

namespace ProbablyHelpful
{
    public static class ItemRegistration
    {
        public static List<ItemBase> Entries { get; } = new List<ItemBase>();
        public static ItemBase<T> Register<T>(T instance) where T : ItemBase<T>
        {
            Entries.Add(instance);
            return instance;
        }
        public static ItemBase<T> Get<T>() where T : ItemBase<T>
        {
            foreach (var entry in Entries)
            {
                if (entry is ItemBase<T> helper)
                {
                    return helper;
                }
            }
            return null;
        }
        public static List<ItemBase> GetByModId(string modId)
        {
            var result = new List<ItemBase>();
            foreach (var entry in Entries)
            {
                if (entry is ItemBase helper && helper.modId == modId)
                {
                    result.Add(helper);
                }
            }
            return result;
        }

        public static ItemBase GetById(string itemId)
        {
            foreach (var entry in Entries)
            {
                if (entry is ItemBase helper && helper.itemId== itemId)
                {
                    return helper;
                }
            }
            return null;
        }

        public static void RegisterItems(ModItemDirectory directory, string modId, string modName)
        {
            foreach (ItemBase entry in GetByModId(modId))
            {
                entry.Register();
                if (!directory.Add(entry.itemId, () =>
                {
                    GameItem item = entry.Build();
                    ModHelper.SetSource(item, modId, modName);
                    return item;
                })) Mod.Warn($"Failed to add item {entry.itemId} to the directory.");
            }
        }
    }
}