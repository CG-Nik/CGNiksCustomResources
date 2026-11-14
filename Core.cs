using Alta.Caves;
using Alta.Inventory;
using Alta.Networking;
using CustomDistributionAPI;
using MateriaLib;
using MelonLoader;
using SyncLib;
using SyncLib.Items;
using System.Reflection;
using UnityEngine;

[assembly: MelonInfo(typeof(CGNiksCustomResources.Core), "CGNiksCustomResources", "1.0.0", "CGNik", null)]
[assembly: MelonGame("Alta", "A Township Tale")]
[assembly: MelonPriority(-100)]

namespace CGNiksCustomResources
{
    public class Core : MelonMod
    {
        public static Distribution glassMaterialDistribution;
        public static PhysicalMaterial glassPhysicalMaterial;

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("Initialized.");
            MateriaLib.Main.SetupMaterial += SetupMaterial;
            NetworkPrefabRegistry.RegisterPrefabs += NetworkPrefabRegistry_RegisterPrefabs;
        }

        private static GameObject GetGameObjectFromAssetBundle(string embeddedPath, string objectName)
        {
            using (System.IO.Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(embeddedPath))
            {
                AssetBundle assetBundle = AssetBundle.LoadFromStream(stream);

                GameObject obj = (GameObject)assetBundle.LoadAsset(objectName);

                return obj;
            }
        }

        public static LibMaterial AddGlass(string name, int hash, MaterialConfig materialConfig, Vector4 color, bool addToDistribution, float baseValue = 1f, float noAttributeValue = 1f, AttributeCurveRange[] multipliers = null)
        {
            if (glassPhysicalMaterial == null) {
                MelonLogger.Msg("Cannot add new Glass PhysicalMaterials until the base Glass PhysicalMaterial is set up.");
                return null;
            }

            LibMaterial libMaterial = new LibMaterial(name, hash, glassPhysicalMaterial);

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

        private void NetworkPrefabRegistry_RegisterPrefabs()
        {
            // Remember to set your Asset Bundle as an "Embedded resource"!
            GameObject obj = GetGameObjectFromAssetBundle(
                embeddedPath: "CGNiksCustomCraftingIngredients.Resources.cgnikscustomcraftingingredients",
                objectName: "Glass Square"
            );

            // This only registers it as a Network Prefab, giving it a unique HashId per server that stays consistant even when uninstalled and reinstalled.
            // For some occasions, you will only need to register it as a NetworkPrefab for structures that require network behaviours.
            NetworkPrefab? prefab = this.RegisterCustomPrefab(
                prefab: obj,
                CustomPrefabId: "Glass Square"
            );
            
            if (prefab is null)
            {
                // Failed to register this prefab.

                // This can mean two things:
                // - An issue occured while registering (Which will be logged)
                // - The client had this mod, while the server didn't, so it was skipped.

                return;
            }

            // It will find the Item component, and setup accordingly.
            Item? item = prefab.RegisterCustomItem();
        }

        private void SetupMaterial()
        {
            glassMaterialDistribution = CustomDistributionAPI.Core.CreateEmptyDistribution(61450, "Glass Material Distribution", 0f);

            LibMaterial glassLibMaterial = new LibMaterial("Glass", 61460);
            glassPhysicalMaterial = glassLibMaterial.physicalMaterial;
            typeof(PhysicalMaterial).GetField("sourceMaterialHash", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(glassPhysicalMaterial, glassPhysicalMaterial.Hash);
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

            AddGlass(
                "Copper Glass",
                61461,
                new MaterialConfig { MaxCraftingDamageMultiplier = 1.2f, NailHealthMultiplier = 1.2f, WeightMultiplier = 1.2f },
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

            AddGlass(
                "Iron Glass",
                61462,
                new MaterialConfig { MaxCraftingDamageMultiplier = 1f, NailHealthMultiplier = 1f, WeightMultiplier = 1.1f },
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

            AddGlass(
                "Gold Glass",
                61463,
                new MaterialConfig { MaxCraftingDamageMultiplier = 1.5f, NailHealthMultiplier = 1.5f, WeightMultiplier = 1.5f },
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

            AddGlass(
                "Silver Glass",
                61464,
                new MaterialConfig { MaxCraftingDamageMultiplier = 1.1f, NailHealthMultiplier = 0.9f, WeightMultiplier = 1f },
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

            AddGlass(
                "Mythril Glass",
                61465,
                new MaterialConfig { MaxCraftingDamageMultiplier = 0.9f, NailHealthMultiplier = 0.9f, WeightMultiplier = 0.75f },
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

            AddGlass(
                "Red Iron Glass",
                61466,
                new MaterialConfig { MaxCraftingDamageMultiplier = 0.8f, NailHealthMultiplier = 0.8f, WeightMultiplier = 1.1f },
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

            AddGlass(
                "White Gold Glass",
                61467,
                new MaterialConfig { MaxCraftingDamageMultiplier = 1.4f, NailHealthMultiplier = 1.4f, WeightMultiplier = 0.9f },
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

            AddGlass(
                "Carsi Glass",
                61468,
                new MaterialConfig { MaxCraftingDamageMultiplier = 1.6f, NailHealthMultiplier = 1.6f, WeightMultiplier = 0.8f },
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

            AddGlass(
                "Orchi Glass",
                61469,
                new MaterialConfig { MaxCraftingDamageMultiplier = 1.8f, NailHealthMultiplier = 1.8f, WeightMultiplier = 0.7f },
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

            AddGlass(
                "Evinon Steel Glass",
                61470,
                new MaterialConfig { MaxCraftingDamageMultiplier = 2f, NailHealthMultiplier = 2f, WeightMultiplier = 0.6f },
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
        }
    }
}