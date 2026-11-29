using Alta;
using Alta.Blacksmithing;
using Alta.Caves;
using Alta.Chunks;
using Alta.Crafting;
using Alta.Inventory;
using Alta.Networking;
using CustomDistributionAPI;
using HarmonyLib;
using MateriaLib;
using MelonLoader;
using SyncLib;
using SyncLib.Items;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using Alta.Loot;
using Glyph = Alta.Pages.Glyph;

[assembly: MelonInfo(typeof(CGNiksCustomResources.Core), "CGNiksCustomResources", "1.0.0", "CGNik", null)]
[assembly: MelonGame("Alta", "A Township Tale")]
[assembly: MelonPriority(-100)]
[assembly: MelonOptionalDependencies(["Ambrosia"])]

namespace CGNiksCustomResources
{
    using Ambrosia;

    internal class AmbrosiaCrossmod
    {
        internal static void AddAmbrosiaRecipes()
        {
            const uint sandstoneStoneHash = 55930u;

            Ambrosia.AmbrosiaRecipe.Create(
                "Annealed Glass Decraft Recipe",
                61201,
                [
                    new HashCount(Core.glassNetworkPrefabs[0].Hash, 1)
                ],
                [
                    new HashCount(sandstoneStoneHash, 1)
                ]
            );

            Ambrosia.AmbrosiaRecipe.Create(
                "Copper Annealed Glass Decraft Recipe",
                61202,
                [
                    new HashCount(Core.glassNetworkPrefabs[1].Hash, 3)
                ],
                [
                    new HashCount(sandstoneStoneHash, 3),
                    new HashCount(32850u, 1)
                ]
            );

            Ambrosia.AmbrosiaRecipe.Create(
                "Iron Annealed Glass Decraft Recipe",
                61203,
                [
                    new HashCount(Core.glassNetworkPrefabs[2].Hash, 3)
                ],
                [
                    new HashCount(sandstoneStoneHash, 3),
                    new HashCount(23012u, 1)
                ]
            );

            Ambrosia.AmbrosiaRecipe.Create(
                "Gold Annealed Glass Decraft Recipe",
                61204,
                [
                    new HashCount(Core.glassNetworkPrefabs[3].Hash, 3)
                ],
                [
                    new HashCount(sandstoneStoneHash, 3),
                    new HashCount(30092u, 1)
                ]
            );

            Ambrosia.AmbrosiaRecipe.Create(
                "Silver Annealed Glass Decraft Recipe",
                61205,
                [
                    new HashCount(Core.glassNetworkPrefabs[4].Hash, 3)
                ],
                [
                    new HashCount(sandstoneStoneHash, 3),
                    new HashCount(23528u, 1)
                ]
            );

            Ambrosia.AmbrosiaRecipe.Create(
                "Mythril Annealed Glass Decraft Recipe",
                61206,
                [
                    new HashCount(Core.glassNetworkPrefabs[5].Hash, 3)
                ],
                [
                    new HashCount(sandstoneStoneHash, 3),
                    new HashCount(24774u, 1)
                ]
            );

            Ambrosia.AmbrosiaRecipe.Create(
                "Red Iron Annealed Glass Decraft Recipe",
                61207,
                [
                    new HashCount(Core.glassNetworkPrefabs[6].Hash, 3)
                ],
                [
                    new HashCount(sandstoneStoneHash, 3),
                    new HashCount(31034u, 1)
                ]
            );

            Ambrosia.AmbrosiaRecipe.Create(
                "White Gold Annealed Glass Decraft Recipe",
                61208,
                [
                    new HashCount(Core.glassNetworkPrefabs[7].Hash, 3)
                ],
                [
                    new HashCount(sandstoneStoneHash, 3),
                    new HashCount(13158u, 1)
                ]
            );

            Ambrosia.AmbrosiaRecipe.Create(
                "Carsi Annealed Glass Decraft Recipe",
                61209,
                [
                    new HashCount(Core.glassNetworkPrefabs[8].Hash, 3)
                ],
                [
                    new HashCount(sandstoneStoneHash, 3),
                    new HashCount(60868u, 1)
                ]
            );

            Ambrosia.AmbrosiaRecipe.Create(
                "Orchi Annealed Glass Decraft Recipe",
                61210,
                [
                    new HashCount(Core.glassNetworkPrefabs[9].Hash, 3)
                ],
                [
                    new HashCount(sandstoneStoneHash, 3),
                    new HashCount(16464u, 1)
                ]
            );

            Ambrosia.AmbrosiaRecipe.Create(
                "Evinon Steel Annealed Glass Decraft Recipe",
                61211,
                [
                    new HashCount(Core.glassNetworkPrefabs[10].Hash, 3)
                ],
                [
                    new HashCount(sandstoneStoneHash, 3),
                    new HashCount(32198u, 1)
                ]
            );
        }
    }

    public class SpawnPatch
    {
        static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(SpawnHelper),
                "Spawn",
                new Type[]
                {
                    typeof(NetworkPrefab),
                    typeof(SpawnData),
                    typeof(Chunk),
                    typeof(Vector3),
                    typeof(Quaternion),
                    typeof(SpawnHelper.SpawningCallback)
                }
            );
        }
    }

    public class Core : MelonMod
    {
        public static Action PreSetUpGlassRecipes = () => { };
        public static Action SetUpGlassRecipes = () => { };
        public static Action PostSetUpGlassRecipes = () => { };

        private static AssetBundle assetBundle_workshop;
        private static AssetBundle assetBundle_exportedProject;

        public static Distribution glassMaterialDistribution;
        public static ItemSet glassItemSet;
        public static PhysicalMaterial[] glassPhysicalMaterials = new PhysicalMaterial[11];
        public static NetworkPrefab[] glassNetworkPrefabs = new NetworkPrefab[11];
        public static Item[] glassItems = new Item[11];
        public static NetworkPrefab glassSheetNetworkPrefab;
        public static Item glassSheetItem;

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("Initialized.");

            assetBundle_workshop = GetAssetBundle("CGNiksCustomResources.Resources.cgnikscustomresources");
            assetBundle_exportedProject = GetAssetBundle("CGNiksCustomResources.Resources.!cgnikscustomresources");

            MateriaLib.Main.SetupMaterial += SetupMaterial;
            NetworkPrefabRegistry.RegisterPrefabs += NetworkPrefabRegistry_RegisterPrefabs;
            NetworkPrefabRegistry.OnItemsFinishedRegistering += NetworkPrefabRegistry_OnItemsFinishedRegistering;
            SetUpGlassRecipes += SetUpBaseGlassRecipes;
        }

        private static AssetBundle GetAssetBundle(string embeddedPath)
        {
            using (System.IO.Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(embeddedPath))
            {
                return AssetBundle.LoadFromStream(stream);
            }
        }

        private static GameObject GetGameObjectFromAssetBundle(AssetBundle assetBundle, string objectName)
        {
            return (GameObject)assetBundle.LoadAsset(objectName);
        }

        public static LibMaterial AddGlass(string name, int hash, MaterialConfig materialConfig, Vector4 color, bool addToDistribution, float baseValue = 1f, float noAttributeValue = 1f, AttributeCurveRange[] multipliers = null)
        {
            if (glassPhysicalMaterials[0] == null) {
                MelonLogger.Msg("Cannot add new Glass PhysicalMaterials until the base Glass PhysicalMaterial is set up.");
                return null;
            }

            LibMaterial libMaterial = new LibMaterial(name, hash, glassPhysicalMaterials[0]);

            LibMaterial.NewMaterials.Add(libMaterial);

            libMaterial.Configure(materialConfig);

            Material[] materials = Resources.FindObjectsOfTypeAll<Material>();
            Material glassMaterial = Array.Find(materials, u => u.name == "Glass");
            Material material;

            material = UnityEngine.Object.Instantiate(glassMaterial);
            material.name = name;
            material.SetVector("_Color", color);

            libMaterial.ReplaceAllMaterials(material);

            if (addToDistribution)
            {
                CustomDistributionAPI.Core.AddToDistribution(glassMaterialDistribution, libMaterial.physicalMaterial, baseValue, noAttributeValue, multipliers);
            }

            return libMaterial;
        }

        private static void InvokeEach(Action action, string eventName)
        {
            if (action == null)
                return;

            foreach (Action subscriber in action.GetInvocationList())
            {
                try
                {
                    subscriber();
                }
                catch (Exception ex)
                {
                    MelonLogger.Error($"{eventName} subscriber {subscriber.Method.DeclaringType?.FullName}.{subscriber.Method.Name} from {subscriber.Method.DeclaringType?.Assembly.GetName().Name} failed, continuing with the others");
                    MelonLogger.Error(ex);
                }
            }
        }

        private (NetworkPrefab, Item) RegisterPrefab(AssetBundle assetBundle, string objectName, string customPrefabId, bool isItem)
        {
            GameObject obj = GetGameObjectFromAssetBundle(
                assetBundle,
                objectName
            );
            NetworkPrefab? prefab = this.RegisterCustomPrefab(
                prefab: obj,
                CustomPrefabId: customPrefabId
            );
            if (prefab is null) { return (null, null); }
            if (isItem) { return (prefab, prefab.RegisterCustomItem()); }
            return (prefab, null);
        }

        public static NetworkPrefab FindCustomPrefab(string id, string modName, string modAuthor)
        {
            HashRegistryFile registryFile = typeof(NetworkPrefabRegistry).GetProperty("Registry", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) as HashRegistryFile;

            ModHashRegistry modRegistry = registryFile?.Mods.FirstOrDefault(m => m.ModId == $"{modName}.{modAuthor}");
            if (modRegistry == null || !modRegistry.ItemHashes.TryGetValue($"{id} ({modName})", out int hash)) { return null; }

            return NetworkPrefabRegistry.RegisteredCustomPrefabs.TryGetValue(hash, out var prefab) ? prefab : null;
        }

        public static Item FindCustomItem(string prefabId, string modName, string modAuthor)
        {
            NetworkPrefab networkPrefab = FindCustomPrefab(prefabId, modName, modAuthor);
            return Item.All.Where(item => item.Hash == networkPrefab.Hash).FirstOrDefault(); 
        }

        private static void SetUpNetworkEntityBehaviour(NetworkEntityBehaviour networkEntityBehaviour, NetworkEntity networkEntity)
        {
            typeof(NetworkEntityBehaviour).GetField("entity", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(networkEntityBehaviour, networkEntity);

            FieldInfo fieldInfo = typeof(NetworkEntity).GetField("networkEntityBehaviours", BindingFlags.Instance | BindingFlags.NonPublic);
            List<MonoBehaviour> behaviours = ((MonoBehaviour[])fieldInfo.GetValue(networkEntity)).ToList();
            behaviours.Add(networkEntityBehaviour);
            fieldInfo.SetValue(networkEntity, behaviours.ToArray());
        }

        public static void RegisterGlyph(Glyph glyph)
        {
            Glyph.CheckItems();
            Dictionary<uint, Glyph> items = (Dictionary<uint, Glyph>)typeof(HashedGeneralValue<Glyph>).GetField("items", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            items.Add(glyph.Hash, glyph);
        }

        private void NetworkPrefabRegistry_RegisterPrefabs()
        {
            List<string> prefabsToRegister = [
                "Annealed Glass",
                "Copper Annealed Glass",
                "Iron Annealed Glass",
                "Gold Annealed Glass",
                "Silver Annealed Glass",
                "Mythril Annealed Glass",
                "Red Iron Annealed Glass",
                "White Gold Annealed Glass",
                "Carsi Annealed Glass",
                "Orchi Annealed Glass",
                "Evinon Steel Annealed Glass"
            ];

            for (int i = 0; i < prefabsToRegister.Count; i++)
            {
                (glassNetworkPrefabs[i], glassItems[i]) = RegisterPrefab(assetBundle_workshop, prefabsToRegister[i], prefabsToRegister[i], true);
            }

            (glassSheetNetworkPrefab, glassSheetItem) = RegisterPrefab(assetBundle_workshop, "Glass Sheet", "Glass Sheet", true);
        }

        private void NetworkPrefabRegistry_OnItemsFinishedRegistering()
        {
            List<string> prefabsToEdit = [
                "Annealed Glass",
                "Copper Annealed Glass",
                "Iron Annealed Glass",
                "Gold Annealed Glass",
                "Silver Annealed Glass",
                "Mythril Annealed Glass",
                "Red Iron Annealed Glass",
                "White Gold Annealed Glass",
                "Carsi Annealed Glass",
                "Orchi Annealed Glass",
                "Evinon Steel Annealed Glass"
            ];

            for (int i = 0; i < prefabsToEdit.Count; i++)
            {
                NetworkPrefab networkPrefab_annealedGlass = glassNetworkPrefabs[i];
                if (networkPrefab_annealedGlass != null)
                {
                    NetworkEntity networkEntity_annealedGlass = networkPrefab_annealedGlass.Entity;

                    // BreakOnImpact
                    BreakOnImpact breakOnImpact = networkPrefab_annealedGlass.gameObject.AddComponent<BreakOnImpact>();
                    SetUpNetworkEntityBehaviour(breakOnImpact, networkEntity_annealedGlass);

                    typeof(BreakOnImpact).GetField("breakVelocitySquared", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(breakOnImpact, 36f);
                    typeof(BreakOnImpact).GetField("hitVelocitySquared", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(breakOnImpact, 9f);

                    Type persistentCallType = typeof(UnityEventBase).Assembly.GetType("UnityEngine.Events.PersistentCall");

                    typeof(BreakOnImpact).GetField("onServerBreak", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(breakOnImpact, new BreakOnImpact.TransformProxyEvent());
                    BreakOnImpact.TransformProxyEvent onServerBreak = (BreakOnImpact.TransformProxyEvent)typeof(BreakOnImpact).GetField("onServerBreak", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(breakOnImpact);
                    BreakOnImpact.TransformProxyHandler triggered = (BreakOnImpact.TransformProxyHandler)typeof(AltaEvent<TransformProxy, BreakOnImpact.TransformProxyHandler>).GetField("triggered", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(onServerBreak);
                    var persistentCallGroup = typeof(UnityEventBase).GetField("m_PersistentCalls", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(triggered);
                    var persistentCall = Activator.CreateInstance(persistentCallType, true);
                    persistentCallType.GetMethod("RegisterPersistentListener", BindingFlags.Instance | BindingFlags.Public).Invoke(persistentCall,
                        [
                            networkEntity_annealedGlass,
                            typeof(NetworkEntity),
                            "SceneDestroy"
                        ]
                    );
                    persistentCallType.GetField("m_Mode", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(persistentCall, PersistentListenerMode.Void);
                    persistentCallGroup.GetType().GetMethod("AddListener", [persistentCallType]).Invoke(persistentCallGroup, [persistentCall]);
                    typeof(UnityEventBase).GetMethod("RebuildPersistentCallsIfNeeded", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(triggered, null);

                    typeof(BreakOnImpact).GetField("onClientBreak", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(breakOnImpact, new BreakOnImpact.TransformProxyEvent());
                    BreakOnImpact.TransformProxyEvent onClientBreak = (BreakOnImpact.TransformProxyEvent)typeof(BreakOnImpact).GetField("onClientBreak", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(breakOnImpact);
                    BreakOnImpact.TransformProxyHandler triggered_client = (BreakOnImpact.TransformProxyHandler)typeof(AltaEvent<TransformProxy, BreakOnImpact.TransformProxyHandler>).GetField("triggered", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(onClientBreak);
                    var persistentCallGroup_client = typeof(UnityEventBase).GetField("m_PersistentCalls", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(triggered_client);
                    var persistentCall_client = Activator.CreateInstance(persistentCallType, true);
                    persistentCallType.GetMethod("RegisterPersistentListener", BindingFlags.Instance | BindingFlags.Public).Invoke(persistentCall_client,
                        [
                            Resources.FindObjectsOfTypeAll<SoundEffectSet>().Where(sound => sound.name == "Glass Break").First(),
                            typeof(SoundEffectSet),
                            "PlayAtObject"
                        ]
                    );
                    persistentCallType.GetField("m_Mode", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(persistentCall_client, PersistentListenerMode.Object);
                    var arguments_client = persistentCallType.GetField("m_Arguments", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(persistentCall_client);
                    arguments_client.GetType().GetField("m_BoolArgument", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(arguments_client, true);
                    arguments_client.GetType().GetField("m_ObjectArgument", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(arguments_client, networkPrefab_annealedGlass.gameObject.transform);
                    arguments_client.GetType().GetField("m_ObjectArgumentAssemblyTypeName", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(arguments_client, typeof(Transform).AssemblyQualifiedName);
                    persistentCallGroup_client.GetType().GetMethod("AddListener", [persistentCallType]).Invoke(persistentCallGroup_client, [persistentCall_client]);
                    typeof(UnityEventBase).GetMethod("RebuildPersistentCallsIfNeeded", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(triggered_client, null);

                    // PhysicalMaterialPart
                    PhysicalMaterialPart physicalMaterialPart = networkPrefab_annealedGlass.gameObject.AddComponent<PhysicalMaterialPart>();
                    SetUpNetworkEntityBehaviour(physicalMaterialPart, networkEntity_annealedGlass);

                    typeof(PhysicalMaterialPart).GetField("physicalMaterial", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, glassPhysicalMaterials[i]);
                    typeof(PhysicalMaterialPart).GetField("materialChannel", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, PhysicalMaterialChannel.A);

                    Renderer[] renderers = networkPrefab_annealedGlass.gameObject.GetComponentsInChildren<Renderer>().ToArray();
                    typeof(PhysicalMaterialPart).GetField("renderers", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, renderers);

                    // PickupDecay
                    PickupDecay pickupDecay = networkPrefab_annealedGlass.gameObject.AddComponent<PickupDecay>();
                    SetUpNetworkEntityBehaviour(pickupDecay, networkEntity_annealedGlass);

                    typeof(BasicDecay).GetField("settings", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(pickupDecay,
                        Resources.FindObjectsOfTypeAll<PickupDecaySettings>().Where(settings => settings.name == "Crafted Resource").First()
                    );

                    // Pickup (interfereWithDockingObjects)
                    networkPrefab_annealedGlass.gameObject.GetComponent<Pickup>().GetInterferees();
                }
            }

            NetworkPrefab networkPrefab_glassSheet = glassSheetNetworkPrefab;
            if (networkPrefab_glassSheet != null)
            {
                Glyph glyph = ScriptableObject.CreateInstance<Glyph>();
                typeof(HashedGeneralValue<Glyph>).GetField("hash", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(glyph, 61801);
                Sprite sprite = Sprite.Create(
                    assetBundle_workshop.LoadAsset<Texture2D>("Glyph_GlassSheet"),
                    new Rect(new Vector2(0f, 0f), new Vector2(512f, 512f)),
                    new Vector2(0.5f, 0.5f),
                    100f
                );
                typeof(Glyph).GetField("sprite", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(glyph, sprite);
                typeof(Item).GetField("glyph", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(glassSheetItem, glyph);

                LootTable lootTable = Resources.Load<LootTable>("items/loot tables/[Global]");
                LootTable.RarityList rarityList = CustomDistributionAPI.Core.GetRarityListFromLootTable(lootTable, Resources.Load<Rarity>("items/rarities/2. Uncommon"));
                CustomDistributionAPI.Core.AddToRarityList(rarityList, glassSheetItem, 1, 3);

                NetworkEntity networkEntity_glassSheet = networkPrefab_glassSheet.Entity;

                // BreakOnImpact
                BreakOnImpact breakOnImpact = networkPrefab_glassSheet.gameObject.AddComponent<BreakOnImpact>();
                SetUpNetworkEntityBehaviour(breakOnImpact, networkEntity_glassSheet);

                typeof(BreakOnImpact).GetField("breakVelocitySquared", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(breakOnImpact, 100f);
                typeof(BreakOnImpact).GetField("hitVelocitySquared", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(breakOnImpact, 25f);

                Type persistentCallType = typeof(UnityEventBase).Assembly.GetType("UnityEngine.Events.PersistentCall");

                typeof(BreakOnImpact).GetField("onServerBreak", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(breakOnImpact, new BreakOnImpact.TransformProxyEvent());
                BreakOnImpact.TransformProxyEvent onServerBreak = (BreakOnImpact.TransformProxyEvent)typeof(BreakOnImpact).GetField("onServerBreak", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(breakOnImpact);
                BreakOnImpact.TransformProxyHandler triggered = (BreakOnImpact.TransformProxyHandler)typeof(AltaEvent<TransformProxy, BreakOnImpact.TransformProxyHandler>).GetField("triggered", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(onServerBreak);
                var persistentCallGroup = typeof(UnityEventBase).GetField("m_PersistentCalls", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(triggered);
                var persistentCall = Activator.CreateInstance(persistentCallType, true);
                persistentCallType.GetMethod("RegisterPersistentListener", BindingFlags.Instance | BindingFlags.Public).Invoke(persistentCall,
                    [
                        networkEntity_glassSheet,
                        typeof(NetworkEntity),
                        "SceneDestroy"
                    ]
                );
                persistentCallType.GetField("m_Mode", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(persistentCall, PersistentListenerMode.Void);
                persistentCallGroup.GetType().GetMethod("AddListener", [persistentCallType]).Invoke(persistentCallGroup, [persistentCall]);
                typeof(UnityEventBase).GetMethod("RebuildPersistentCallsIfNeeded", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(triggered, null);

                typeof(BreakOnImpact).GetField("onClientBreak", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(breakOnImpact, new BreakOnImpact.TransformProxyEvent());
                BreakOnImpact.TransformProxyEvent onClientBreak = (BreakOnImpact.TransformProxyEvent)typeof(BreakOnImpact).GetField("onClientBreak", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(breakOnImpact);
                BreakOnImpact.TransformProxyHandler triggered_client = (BreakOnImpact.TransformProxyHandler)typeof(AltaEvent<TransformProxy, BreakOnImpact.TransformProxyHandler>).GetField("triggered", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(onClientBreak);
                var persistentCallGroup_client = typeof(UnityEventBase).GetField("m_PersistentCalls", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(triggered_client);
                var persistentCall_client = Activator.CreateInstance(persistentCallType, true);
                persistentCallType.GetMethod("RegisterPersistentListener", BindingFlags.Instance | BindingFlags.Public).Invoke(persistentCall_client,
                    [
                        Resources.FindObjectsOfTypeAll<SoundEffectSet>().Where(sound => sound.name == "Glass Break").First(),
                        typeof(SoundEffectSet),
                        "PlayAtObject"
                    ]
                );
                persistentCallType.GetField("m_Mode", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(persistentCall_client, PersistentListenerMode.Object);
                var arguments_client = persistentCallType.GetField("m_Arguments", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(persistentCall_client);
                arguments_client.GetType().GetField("m_BoolArgument", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(arguments_client, true);
                arguments_client.GetType().GetField("m_ObjectArgument", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(arguments_client, networkPrefab_glassSheet.gameObject.transform);
                arguments_client.GetType().GetField("m_ObjectArgumentAssemblyTypeName", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(arguments_client, typeof(Transform).AssemblyQualifiedName);
                persistentCallGroup_client.GetType().GetMethod("AddListener", [persistentCallType]).Invoke(persistentCallGroup_client, [persistentCall_client]);
                typeof(UnityEventBase).GetMethod("RebuildPersistentCallsIfNeeded", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(triggered_client, null);

                // PhysicalMaterialPart
                PhysicalMaterialPart physicalMaterialPart = networkPrefab_glassSheet.gameObject.AddComponent<PhysicalMaterialPart>();
                SetUpNetworkEntityBehaviour(physicalMaterialPart, networkEntity_glassSheet);

                typeof(PhysicalMaterialPart).GetField("physicalMaterial", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, glassPhysicalMaterials[0]);
                typeof(PhysicalMaterialPart).GetField("materialChannel", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, PhysicalMaterialChannel.A);
                typeof(PhysicalMaterialPart).GetField("materialDistribution", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, glassMaterialDistribution);

                Renderer[] renderers = networkPrefab_glassSheet.gameObject.GetComponentsInChildren<Renderer>().ToArray();
                typeof(PhysicalMaterialPart).GetField("renderers", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, renderers);

                // PickupDecay
                PickupDecay pickupDecay = networkPrefab_glassSheet.gameObject.AddComponent<PickupDecay>();
                SetUpNetworkEntityBehaviour(pickupDecay, networkEntity_glassSheet);

                typeof(BasicDecay).GetField("settings", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(pickupDecay,
                    Resources.FindObjectsOfTypeAll<PickupDecaySettings>().Where(settings => settings.name == "Crafted Resource").First()
                );

                // GenericCraftingComponent
                GenericCraftingComponent genericCraftingComponent = networkPrefab_glassSheet.gameObject.AddComponent<GenericCraftingComponent>();
                SetUpNetworkEntityBehaviour(genericCraftingComponent, networkEntity_glassSheet);

                typeof(GenericCraftingComponent).GetField("part", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(genericCraftingComponent, physicalMaterialPart);
                typeof(GenericCraftingComponent).GetField("pickup", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(genericCraftingComponent, networkPrefab_glassSheet.gameObject.GetComponent<Pickup>());
                typeof(GenericCraftingComponent).GetMethod("CalculateCentrePointOffset", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(genericCraftingComponent, null);
                typeof(GenericCraftingComponent).GetField("cachedTransform", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(genericCraftingComponent, networkPrefab_glassSheet.gameObject.transform);

                // Pickup (interfereWithDockingObjects)
                networkPrefab_glassSheet.gameObject.GetComponent<Pickup>().GetInterferees();
            }

            glassItemSet = CustomRecipesAPI.Core.CreateItemSet("All Annealed Glass", glassItems.ToList());

            Material[] materials = Resources.FindObjectsOfTypeAll<Material>();
            Material glassMaterial = Array.Find(materials, u => u.name == "Glass");
            CustomRecipesAPI.Core.itemSetCustomMaterials[glassItemSet] = glassMaterial;

            float[] durations = [3f, 3f, 3f, 3f, 3f, 3f, 4f, 6f, 7f, 3f, 8f];

            for (int i = 0; i < 11; i++)
            {
                Ingot ingot = CustomRecipesAPI.Core.CreateIngot(glassItems[i] + " Ingot", durations[i], glassPhysicalMaterials[i]);
                CustomRecipesAPI.Core.AddItemComponent(glassItems[i], ingot);
            }

            // SmeltingRecipes
            InvokeEach(PreSetUpGlassRecipes, nameof(PreSetUpGlassRecipes));
            InvokeEach(SetUpGlassRecipes, nameof(SetUpGlassRecipes));
            InvokeEach(PostSetUpGlassRecipes, nameof(PostSetUpGlassRecipes));

            // AmbrosiaRecipes
            if (MelonBase.FindMelon("Ambrosia", "CGNik") != null)
            {
                AmbrosiaCrossmod.AddAmbrosiaRecipes();
            }
        }

        private void SetupMaterial()
        {
            SmelterUpgrades smelterUpgrades_default = SmelterUpgrades.All.Where(upgrade => upgrade.Hash == 35404u).First();
            SmelterUpgrades smelterUpgrades_gem1 = SmelterUpgrades.All.Where(upgrade => upgrade.Hash == 23872u).First();
            SmelterUpgrades smelterUpgrades_gem2 = SmelterUpgrades.All.Where(upgrade => upgrade.Hash == 28650u).First();
            SmelterUpgrades smelterUpgrades_gem3 = SmelterUpgrades.All.Where(upgrade => upgrade.Hash == 33428u).First();

            glassMaterialDistribution = CustomDistributionAPI.Core.CreateEmptyDistribution(61450, "Glass Material Distribution", 0f);

            LibMaterial glassLibMaterial = new LibMaterial("Glass", 61460);
            glassPhysicalMaterials[0] = glassLibMaterial.physicalMaterial;
            glassLibMaterial.SetSourceMaterialHash(glassPhysicalMaterials[0].Hash);
            LibMaterial.NewMaterials.Add(glassLibMaterial);
            glassLibMaterial.Configure(new MaterialConfig { });
            Material[] materials = Resources.FindObjectsOfTypeAll<Material>();
            Material glassMaterial = Array.Find(materials, u => u.name == "Glass");
            glassLibMaterial.ReplaceAllMaterials(glassMaterial);
            CustomDistributionAPI.Core.AddToDistribution(glassMaterialDistribution, glassLibMaterial.physicalMaterial, 1f, 1f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 1f),
                            new Keyframe(1f, 0.2f)
                        }),
                        0f,
                        30f
                    )
                }
            );
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(glassLibMaterial.physicalMaterial, smelterUpgrades_default, true);

            LibMaterial libMaterial_copperGlass = AddGlass(
                "Copper Glass",
                61461,
                new MaterialConfig { NailHealthMultiplier = 0.8f, MaxCraftingDamageMultiplier = 0.8f, WeightMultiplier = 0.85f },
                new Vector4(0.7f, 0.45f, 0.25f, 0.15f),
                true,
                0.75f,
                0.75f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 1f),
                            new Keyframe(1f, 0f)
                        }),
                        0f,
                        20f
                    )
                }
            );
            glassPhysicalMaterials[1] = libMaterial_copperGlass.physicalMaterial;
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(libMaterial_copperGlass.physicalMaterial, smelterUpgrades_default, true);

            LibMaterial libMaterial_ironGlass = AddGlass(
                "Iron Glass",
                61462,
                new MaterialConfig { MaxCraftingDamageMultiplier = 1f, NailHealthMultiplier = 1f, WeightMultiplier = 1f },
                new Vector4(0.475f, 0.45f, 0.45f, 0.15f),
                true,
                0.5f,
                0.5f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 0f),
                            new Keyframe(0.5f, 1f),
                            new Keyframe(1f, 0f)
                        }),
                        0f,
                        30f
                    )
                }
            );
            glassPhysicalMaterials[2] = libMaterial_ironGlass.physicalMaterial;
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(libMaterial_ironGlass.physicalMaterial, smelterUpgrades_default, true);

            LibMaterial libMaterial_goldGlass = AddGlass(
                "Gold Glass",
                61463,
                new MaterialConfig { NailHealthMultiplier = 0.8f, MaxCraftingDamageMultiplier = 0.7f, WeightMultiplier = 3f },
                new Vector4(0.775f, 0.65f, 0.135f, 0.15f),
                true,
                0.5f,
                0f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 0f),
                            new Keyframe(0.5f, 1f),
                            new Keyframe(1f, 0f)
                        }),
                        5f,
                        25f
                    )
                }
            );
            glassPhysicalMaterials[3] = libMaterial_goldGlass.physicalMaterial;
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(libMaterial_goldGlass.physicalMaterial, smelterUpgrades_default, true);

            LibMaterial libMaterial_silverGlass = AddGlass(
                "Silver Glass",
                61464,
                new MaterialConfig { NailHealthMultiplier = 3f, MaxCraftingDamageMultiplier = 0.85f, WeightMultiplier = 1.5f },
                new Vector4(0.55f, 0.65f, 0.85f, 0.15f),
                true,
                0.5f,
                0f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 0f),
                            new Keyframe(0.5f, 1f),
                            new Keyframe(1f, 0f)
                        }),
                        50f,
                        70f
                    )
                }
            );
            glassPhysicalMaterials[4] = libMaterial_silverGlass.physicalMaterial;
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(libMaterial_silverGlass.physicalMaterial, smelterUpgrades_gem1, true);

            LibMaterial libMaterial_mythrilGlass = AddGlass(
                "Mythril Glass",
                61465,
                new MaterialConfig { NailHealthMultiplier = 4f, MaxCraftingDamageMultiplier = 1.4f, WeightMultiplier = 0.75f },
                new Vector4(0.2f, 0.4f, 0.55f, 0.15f),
                true,
                0.3f,
                0f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 0f),
                            new Keyframe(0.5f, 1f),
                            new Keyframe(1f, 0f)
                        }),
                        70f,
                        90f
                    )
                }
            );
            glassPhysicalMaterials[5] = libMaterial_mythrilGlass.physicalMaterial;
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(libMaterial_mythrilGlass.physicalMaterial, smelterUpgrades_gem2, true);

            LibMaterial libMaterial_redIronGlass = AddGlass(
                "Red Iron Glass",
                61466,
                new MaterialConfig { NailHealthMultiplier = 1.5f, MaxCraftingDamageMultiplier = 0.9f, WeightMultiplier = 1.2f },
                new Vector4(0.625f, 0.225f, 0.225f, 0.15f),
                true,
                0.5f,
                0f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 0f),
                            new Keyframe(0.5f, 1f),
                            new Keyframe(1f, 0f)
                        }),
                        20f,
                        40f
                    )
                }
            );
            glassPhysicalMaterials[6] = libMaterial_redIronGlass.physicalMaterial;
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(libMaterial_redIronGlass.physicalMaterial, smelterUpgrades_gem1, true);

            LibMaterial libMaterial_whiteGoldGlass = AddGlass(
                "White Gold Glass",
                61467,
                new MaterialConfig { NailHealthMultiplier = 1.5f, MaxCraftingDamageMultiplier = 0.65f, WeightMultiplier = 1.6f },
                new Vector4(0.9f, 0.85f, 0.625f, 0.15f),
                true,
                0.5f,
                0f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 0f),
                            new Keyframe(0.5f, 1f),
                            new Keyframe(1f, 0f)
                        }),
                        60f,
                        80f
                    )
                }
            );
            glassPhysicalMaterials[7] = libMaterial_whiteGoldGlass.physicalMaterial;
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(libMaterial_whiteGoldGlass.physicalMaterial, smelterUpgrades_gem2, true);

            LibMaterial libMaterial_carsiGlass = AddGlass(
                "Carsi Glass",
                61468,
                new MaterialConfig { NailHealthMultiplier = 2.5f, MaxCraftingDamageMultiplier = 1f, WeightMultiplier = 1.25f },
                new Vector4(0.7f, 0.625f, 0.625f, 0.15f),
                true,
                0.3f,
                0f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 0f),
                            new Keyframe(0.5f, 1f),
                            new Keyframe(1f, 0f)
                        }),
                        60f,
                        80f
                    )
                }
            );
            glassPhysicalMaterials[8] = libMaterial_carsiGlass.physicalMaterial;
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(libMaterial_carsiGlass.physicalMaterial, smelterUpgrades_gem2, true);

            LibMaterial libMaterial_orchiGlass = AddGlass(
                "Orchi Glass",
                61469,
                new MaterialConfig { NailHealthMultiplier = 1.25f, MaxCraftingDamageMultiplier = 1.5f, WeightMultiplier = 1.75f },
                new Vector4(0.45f, 0.65f, 0.225f, 0.15f),
                true,
                0.4f,
                0f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 0f),
                            new Keyframe(0.5f, 1f),
                            new Keyframe(1f, 0f)
                        }),
                        80f,
                        100f
                    )
                }
            );
            glassPhysicalMaterials[9] = libMaterial_orchiGlass.physicalMaterial;
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(libMaterial_orchiGlass.physicalMaterial, smelterUpgrades_gem3, true);

            LibMaterial libMaterial_evinonSteelGlass = AddGlass(
                "Evinon Steel Glass",
                61470,
                new MaterialConfig { NailHealthMultiplier = 5f, MaxCraftingDamageMultiplier = 1.5f, WeightMultiplier = 3f },
                new Vector4(0.35f, 0.275f, 0.525f, 0.15f),
                true,
                0.2f,
                0f,
                new AttributeCurveRange[]
                {
                    new AttributeCurveRange(
                        (BiomeAttribute)Resources.FindObjectsOfTypeAll(typeof(BiomeAttribute)).Where(attribute => attribute.name == "_Depth").First(),
                        new AnimationCurve(new Keyframe[]
                        {
                            new Keyframe(0f, 0f),
                            new Keyframe(0.5f, 1f),
                            new Keyframe(1f, 0f)
                        }),
                        80f,
                        100f
                    )
                }
            );
            glassPhysicalMaterials[10] = libMaterial_evinonSteelGlass.physicalMaterial;
            CustomRecipesAPI.Core.AddPhysicalMaterialToSmelterUpgrades(libMaterial_evinonSteelGlass.physicalMaterial, smelterUpgrades_gem3, true);
        }

        private void SetUpBaseGlassRecipes()
        {
            SmelterUpgrades smelterUpgrades_default = SmelterUpgrades.All.Where(upgrade => upgrade.Hash == 35404u).First();
            SmelterUpgrades smelterUpgrades_gem1 = SmelterUpgrades.All.Where(upgrade => upgrade.Hash == 23872u).First();
            SmelterUpgrades smelterUpgrades_gem2 = SmelterUpgrades.All.Where(upgrade => upgrade.Hash == 28650u).First();
            SmelterUpgrades smelterUpgrades_gem3 = SmelterUpgrades.All.Where(upgrade => upgrade.Hash == 33428u).First();
            Item sandstoneStone = Item.All.Where(item => item.Hash == 19822u).First();

            CustomRecipesAPI.Core.itemsToAddToSmelter.Add(sandstoneStone);
            CustomRecipesAPI.Core.AddItemsToFilters();

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "Glass Recipe",
                61560,
                3f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[0],
                        1
                    )
                },
                smelterUpgrades_default,
                true
            );

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "Copper Glass Recipe",
                61561,
                5f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        3
                    ),
                    CustomRecipesAPI.Core.CreateItemCount(
                        CustomRecipesAPI.Core.VanillaOreAndIngotItems[(int)CustomRecipesAPI.Core.VanillaOreAndIngotIndexers.CopperIngot],
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[1],
                        3
                    )
                },
                smelterUpgrades_default,
                true
            );

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "Iron Glass Recipe",
                61562,
                5f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        3
                    ),
                    CustomRecipesAPI.Core.CreateItemCount(
                        CustomRecipesAPI.Core.VanillaOreAndIngotItems[(int)CustomRecipesAPI.Core.VanillaOreAndIngotIndexers.IronIngot],
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[2],
                        3
                    )
                },
                smelterUpgrades_default,
                true
            );

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "Gold Glass Recipe",
                61563,
                5f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        3
                    ),
                    CustomRecipesAPI.Core.CreateItemCount(
                        CustomRecipesAPI.Core.VanillaOreAndIngotItems[(int)CustomRecipesAPI.Core.VanillaOreAndIngotIndexers.GoldIngot],
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[3],
                        3
                    )
                },
                smelterUpgrades_default,
                true
            );

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "Silver Glass Recipe",
                61564,
                5f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        3
                    ),
                    CustomRecipesAPI.Core.CreateItemCount(
                        CustomRecipesAPI.Core.VanillaOreAndIngotItems[(int)CustomRecipesAPI.Core.VanillaOreAndIngotIndexers.SilverIngot],
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[4],
                        3
                    )
                },
                smelterUpgrades_gem1,
                true
            );

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "Mythril Glass Recipe",
                61565,
                5f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        3
                    ),
                    CustomRecipesAPI.Core.CreateItemCount(
                        CustomRecipesAPI.Core.VanillaOreAndIngotItems[(int)CustomRecipesAPI.Core.VanillaOreAndIngotIndexers.MythrilIngot],
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[5],
                        3
                    )
                },
                smelterUpgrades_gem2,
                true
            );

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "Red Iron Glass Recipe",
                61566,
                7f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        3
                    ),
                    CustomRecipesAPI.Core.CreateItemCount(
                        CustomRecipesAPI.Core.VanillaOreAndIngotItems[(int)CustomRecipesAPI.Core.VanillaOreAndIngotIndexers.RedIronIngot],
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[6],
                        3
                    )
                },
                smelterUpgrades_gem1,
                true
            );

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "White Gold Glass Recipe",
                61567,
                7f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        3
                    ),
                    CustomRecipesAPI.Core.CreateItemCount(
                        CustomRecipesAPI.Core.VanillaOreAndIngotItems[(int)CustomRecipesAPI.Core.VanillaOreAndIngotIndexers.WhiteGoldIngot],
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[7],
                        3
                    )
                },
                smelterUpgrades_gem2,
                true
            );

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "Carsi Glass Recipe",
                61568,
                7f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        3
                    ),
                    CustomRecipesAPI.Core.CreateItemCount(
                        CustomRecipesAPI.Core.VanillaOreAndIngotItems[(int)CustomRecipesAPI.Core.VanillaOreAndIngotIndexers.CarsiIngot],
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[8],
                        3
                    )
                },
                smelterUpgrades_gem2,
                true
            );

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "Orchi Glass Recipe",
                61569,
                8f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        3
                    ),
                    CustomRecipesAPI.Core.CreateItemCount(
                        CustomRecipesAPI.Core.VanillaOreAndIngotItems[(int)CustomRecipesAPI.Core.VanillaOreAndIngotIndexers.OrchiIngot],
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[9],
                        3
                    )
                },
                smelterUpgrades_gem3,
                true
            );

            CustomRecipesAPI.Core.SetUpSmeltingRecipeThroughCode(
                "Evinon Steel Glass Recipe",
                61570,
                10f,
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        sandstoneStone,
                        3
                    ),
                    CustomRecipesAPI.Core.CreateItemCount(
                        CustomRecipesAPI.Core.VanillaOreAndIngotItems[(int)CustomRecipesAPI.Core.VanillaOreAndIngotIndexers.EvinonSteelIngot],
                        1
                    )
                },
                new ItemCount[]
                {
                    CustomRecipesAPI.Core.CreateItemCount(
                        glassItems[10],
                        3
                    )
                },
                smelterUpgrades_gem3,
                true
            );

            MouldDefinition mouldDefinition = assetBundle_exportedProject.LoadAsset<MouldDefinition>("Glass Sheet Mould");
            CustomRecipesAPI.Core.SetUpMould(glassSheetItem, mouldDefinition, true, false, false, null, null, glassItemSet);
        }
    }
}