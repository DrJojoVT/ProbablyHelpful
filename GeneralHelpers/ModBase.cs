using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ProbablyHelpful
{
    public abstract class ModBase<T> : IMod where T : ModBase<T>
    {
        private ModLog log;
        private static T instance;
        public static void Log(object message) => instance.log.Log($"[{ModName}] {message}");
        public static void Warn(object message) => instance.log.Warning($"[{ModName}] {message}");
        public static void Error(object message) => instance.log.Error($"[{ModName}] {message}");

        public abstract string MOD_ID { get; }
        public abstract string MOD_NAME { get; }
        public static string ModId => instance.MOD_ID;
        public static string ModName => instance.MOD_NAME;

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
            instance = (T)this;
            InitConfig(manifest);
            RegisterAll();
            Log($"{manifest.Name} v{manifest.ModVersion} loaded.");
            // OnModItemDirectoryInit
        }

        public virtual void InitConfig(ModManifest manifest) { }

        public virtual void RegisterAll()
        {
        }

        public ItemBase<U> RegisterItem<U>() where U : ItemBase<U>, new()
        {

            return ItemRegistration.Register(new U(), MOD_ID);
        }

        // public void RegisterLiquid(string liquidId, Action<Liquid> customize = null)
        // {
        // }

        private void RevalidateAllOwnedItems()
        {
            var itemsForMod = ItemRegistration.GetByModId(ModId);
            foreach (var itemHelper in itemsForMod)
            {
                EmporiumEntry.Instance.GetAllOwnedItems()
                    .Where(item => item.identifier == itemHelper.itemId)
                    .ToList().ForEach(itemHelper.Revalidate);
            }
        }

        public void ItemCollectionInit(ModItemDirectory directory)
        {
            ItemRegistration.RegisterItems(directory, ModId, ModName);
        }

        public void OnEnable()
        {
            ModHook.OnGenerateCustomerVeryEarly += OnGenerateCustomerVeryEarly;
            ModHook.OnGenerateCustomerEarly += OnGenerateCustomerEarly;
            ModHook.OnGenerateCustomerNormal += OnGenerateCustomerNormal;
            ModHook.OnGenerateCustomerLate += OnGenerateCustomerLate;
            ModHook.OnGenerateCustomerVeryLate += OnGenerateCustomerVeryLate;
            ModHook.OnGameLoadedInit += OnGameLoadedInit;
            ModHook.OnGameLoadedEarly += OnGameLoadedEarly;
            ModHook.OnGameLoadedNormal += OnGameLoadedNormal;
            ModHook.OnGameLoadedLate += OnGameLoadedLate;
            ModHook.OnGameLoadedLate += RevalidateAllOwnedItems;
            ModHook.OnShutterOpenedEarly += OnShutterOpenedEarly;
            ModHook.OnShutterOpenedLate += OnShutterOpenedLate;
            ModHook.OnShutterClosedEarly += OnShutterClosedEarly;
            ModHook.OnShutterClosedLate += OnShutterClosedLate;
            ModHook.OnGoingSleepEarly += OnGoingSleepEarly;
            ModHook.OnGoingSleepLate += OnGoingSleepLate;
            ModHook.OnWakingUpEarly += OnWakingUpEarly;
            ModHook.OnWakingUpLate += OnWakingUpLate;
            ModHook.OnLeavingStoreEarly += OnLeavingStoreEarly;
            ModHook.OnLeavingStoreLate += OnLeavingStoreLate;
            ModHook.OnReturningStoreEarly += OnReturningStoreEarly;
            ModHook.OnReturningStoreLate += OnReturningStoreLate;
            ModHook.OnHandlingNightlyServicesEarly += OnHandlingNightlyServicesEarly;
            ModHook.OnHandlingNightlyServicesLate += OnHandlingNightlyServicesLate;
            ModHook.OnPlaceInventorInventoryItemEarly += OnPlaceInventorInventoryItemEarly;
            ModHook.OnPlaceInventorInventoryItemLate += OnPlaceInventorInventoryItemLate;
            ModHook.OnCreateTooltipEarly += OnCreateTooltipEarly;
            ModHook.OnCreateTooltipLate += OnCreateTooltipLate;
            ModHook.OnCreateDevTooltipEarly += OnCreateDevTooltipEarly;
            ModHook.OnCreateDevTooltipLate += OnCreateDevTooltipLate;
            ModHook.OnModAssetsLoaded += OnModAssetsLoaded;
            ModHook.OnModConfigApplied += OnModConfigApplied;
            ModHook.OnLootTablesLoaded += OnLootTablesLoaded;
            ModHook.OnLootRolled += OnLootRolled;
            ModHook.OnPaperOpened += OnPaperOpened;
            ModHook.OnNetworkUpgradeUnlocked += OnNetworkUpgradeUnlocked;
            ModHook.OnNewGameStarted += OnNewGameStarted;
            ModHook.OnDifficultyApplied += OnDifficultyApplied;
            ModHook.OnAfterhourArriveEarly += OnAfterhourArriveEarly;
            ModHook.OnAfterhourArriveLate += OnAfterhourArriveLate;
            ModHook.OnAfterhourLeaveEarly += OnAfterhourLeaveEarly;
            ModHook.OnAfterhourLeaveLate += OnAfterhourLeaveLate;
            ModHook.OnAfterhourEventStarted += OnAfterhourEventStarted;
            ModHook.OnAfterhourEventEnded += OnAfterhourEventEnded;
            ModHook.OnModItemDirectoryInit += OnModItemDirectoryInit;
            ModHook.OnModItemDirectoryInit += ItemCollectionInit;
        }

        public void OnDisable()
        {
            ModHook.OnGenerateCustomerVeryEarly -= OnGenerateCustomerVeryEarly;
            ModHook.OnGenerateCustomerEarly -= OnGenerateCustomerEarly;
            ModHook.OnGenerateCustomerNormal -= OnGenerateCustomerNormal;
            ModHook.OnGenerateCustomerLate -= OnGenerateCustomerLate;
            ModHook.OnGenerateCustomerVeryLate -= OnGenerateCustomerVeryLate;
            ModHook.OnGameLoadedInit -= OnGameLoadedInit;
            ModHook.OnGameLoadedEarly -= OnGameLoadedEarly;
            ModHook.OnGameLoadedNormal -= OnGameLoadedNormal;
            ModHook.OnGameLoadedLate -= OnGameLoadedLate;
            ModHook.OnGameLoadedLate -= RevalidateAllOwnedItems;
            ModHook.OnShutterOpenedEarly -= OnShutterOpenedEarly;
            ModHook.OnShutterOpenedLate -= OnShutterOpenedLate;
            ModHook.OnShutterClosedEarly -= OnShutterClosedEarly;
            ModHook.OnShutterClosedLate -= OnShutterClosedLate;
            ModHook.OnGoingSleepEarly -= OnGoingSleepEarly;
            ModHook.OnGoingSleepLate -= OnGoingSleepLate;
            ModHook.OnWakingUpEarly -= OnWakingUpEarly;
            ModHook.OnWakingUpLate -= OnWakingUpLate;
            ModHook.OnLeavingStoreEarly -= OnLeavingStoreEarly;
            ModHook.OnLeavingStoreLate -= OnLeavingStoreLate;
            ModHook.OnReturningStoreEarly -= OnReturningStoreEarly;
            ModHook.OnReturningStoreLate -= OnReturningStoreLate;
            ModHook.OnHandlingNightlyServicesEarly -= OnHandlingNightlyServicesEarly;
            ModHook.OnHandlingNightlyServicesLate -= OnHandlingNightlyServicesLate;
            ModHook.OnPlaceInventorInventoryItemEarly -= OnPlaceInventorInventoryItemEarly;
            ModHook.OnPlaceInventorInventoryItemLate -= OnPlaceInventorInventoryItemLate;
            ModHook.OnCreateTooltipEarly -= OnCreateTooltipEarly;
            ModHook.OnCreateTooltipLate -= OnCreateTooltipLate;
            ModHook.OnCreateDevTooltipEarly -= OnCreateDevTooltipEarly;
            ModHook.OnCreateDevTooltipLate -= OnCreateDevTooltipLate;
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            ModHook.OnModConfigApplied -= OnModConfigApplied;
            ModHook.OnLootTablesLoaded -= OnLootTablesLoaded;
            ModHook.OnLootRolled -= OnLootRolled;
            ModHook.OnPaperOpened -= OnPaperOpened;
            ModHook.OnNetworkUpgradeUnlocked -= OnNetworkUpgradeUnlocked;
            ModHook.OnNewGameStarted -= OnNewGameStarted;
            ModHook.OnDifficultyApplied -= OnDifficultyApplied;
            ModHook.OnAfterhourArriveEarly -= OnAfterhourArriveEarly;
            ModHook.OnAfterhourArriveLate -= OnAfterhourArriveLate;
            ModHook.OnAfterhourLeaveEarly -= OnAfterhourLeaveEarly;
            ModHook.OnAfterhourLeaveLate -= OnAfterhourLeaveLate;
            ModHook.OnAfterhourEventStarted -= OnAfterhourEventStarted;
            ModHook.OnAfterhourEventEnded -= OnAfterhourEventEnded;
            ModHook.OnModItemDirectoryInit -= OnModItemDirectoryInit;
            ModHook.OnModItemDirectoryInit -= ItemCollectionInit;
        }

        public virtual void OnGenerateCustomerVeryEarly(StoreClientManager manager) { }
        public virtual void OnGenerateCustomerEarly(StoreClientManager manager) { }
        public virtual void OnGenerateCustomerNormal(StoreClientManager manager) { }
        public virtual void OnGenerateCustomerLate(StoreClientManager manager) { }
        public virtual void OnGenerateCustomerVeryLate(StoreClientManager manager) { }
        public virtual void OnGameLoadedInit() { }
        public virtual void OnGameLoadedEarly() { }
        public virtual void OnGameLoadedNormal() { }
        public virtual void OnGameLoadedLate() { }
        public virtual void OnShutterOpenedEarly() { }
        public virtual void OnShutterOpenedLate() { }
        public virtual void OnShutterClosedEarly() { }
        public virtual void OnShutterClosedLate() { }
        public virtual void OnGoingSleepEarly() { }
        public virtual void OnGoingSleepLate() { }
        public virtual void OnWakingUpEarly() { }
        public virtual void OnWakingUpLate() { }
        public virtual void OnLeavingStoreEarly() { }
        public virtual void OnLeavingStoreLate() { }
        public virtual void OnReturningStoreEarly() { }
        public virtual void OnReturningStoreLate() { }
        public virtual void OnHandlingNightlyServicesEarly() { }
        public virtual void OnHandlingNightlyServicesLate() { }
        public virtual void OnPlaceInventorInventoryItemEarly(List<GameItem> items) { }
        public virtual void OnPlaceInventorInventoryItemLate(List<GameItem> items) { }
        public virtual void OnCreateTooltipEarly(RichTextBuilder rtb, GameItem item) { }
        public virtual void OnCreateTooltipLate(RichTextBuilder rtb, GameItem item) { }
        public virtual void OnCreateDevTooltipEarly(RichTextBuilder rtb, GameItem item) { }
        public virtual void OnCreateDevTooltipLate(RichTextBuilder rtb, GameItem item) { }
        public virtual void OnModAssetsLoaded(LoadedMod loadedMod) { }
        public virtual void OnModConfigApplied(string config) { }
        public virtual void OnLootTablesLoaded() { }
        public virtual void OnLootRolled(LootRollContext context) { }
        public virtual void OnPaperOpened(string bookId, PaperUI ui) { }
        public virtual void OnNetworkUpgradeUnlocked(string upgradeId) { }
        public virtual void OnNewGameStarted(string scenarioId) { }
        public virtual void OnDifficultyApplied(string difficultyId) { }
        public virtual void OnAfterhourArriveEarly(string locationId) { }
        public virtual void OnAfterhourArriveLate(string locationId) { }
        public virtual void OnAfterhourLeaveEarly(string locationId) { }
        public virtual void OnAfterhourLeaveLate(string locationId) { }
        public virtual void OnAfterhourEventStarted(string locationId, string eventId) { }
        public virtual void OnAfterhourEventEnded(string locationId, string eventId) { }
        public virtual void OnModItemDirectoryInit(ModItemDirectory directory) { }
    }
}