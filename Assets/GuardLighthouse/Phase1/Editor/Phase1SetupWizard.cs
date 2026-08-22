using System;
using System.Collections.Generic;
using GuardLighthouse.Phase1;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GuardLighthouse.Phase1.Editor
{
    public sealed class Phase1SetupWizard : EditorWindow
    {
        private const string RootFolder = "Assets/GuardLighthouse/Phase1Generated";
        private const string DataFolder = RootFolder + "/Data";
        private const string ProfessionFolder = DataFolder + "/Professions";
        private const string TowerFolder = DataFolder + "/Towers/Engineer";
        private const string PrefabFolder = RootFolder + "/Prefabs";
        public const string SceneFolder = RootFolder + "/Scenes";
        public const string TestScenePath = SceneFolder + "/Phase1EvolutionTest.unity";

        private const string ProfessionPath = ProfessionFolder + "/Profession_Engineer.asset";
        private const string BallistaPath = TowerFolder + "/Tower_Engineer_Ballista.asset";
        private const string BombardPath = TowerFolder + "/Tower_Engineer_Bombard.asset";
        private const string TractorPath = TowerFolder + "/Tower_Engineer_Tractor.asset";
        private const string SiegePath = TowerFolder + "/Tower_Engineer_SiegeCannon.asset";
        private const string TideburnPath = TowerFolder + "/Tower_Engineer_TideburnCannon.asset";
        private const string HivePath = TowerFolder + "/Tower_Engineer_HiveCannon.asset";
        private const string ShockPath = TowerFolder + "/Tower_Engineer_ShockCannon.asset";

        private const string SinglePrefabKey = "GuardLighthouse.Phase1.SinglePrefab";
        private const string CannonPrefabKey = "GuardLighthouse.Phase1.CannonPrefab";
        private const string SeedKey = "GuardLighthouse.Phase1.Seed";

        private GameObject singleTargetPrefab;
        private GameObject cannonPrefab;
        private int runSeed = 20260811;
        private Vector2 scroll;

        [MenuItem("守望灯塔/Phase 1 Setup")]
        public static void OpenWindow()
        {
            Phase1SetupWizard window = GetWindow<Phase1SetupWizard>(true, "守望灯塔 - Phase 1 Setup");
            window.minSize = new Vector2(560f, 520f);
            window.Show();
        }

        [MenuItem("守望灯塔/检查 Phase 1 配置")]
        public static void ValidateFromMenu()
        {
            Phase1SetupValidator.Validate(true);
        }

        private void OnEnable()
        {
            singleTargetPrefab = LoadRememberedPrefab(SinglePrefabKey);
            cannonPrefab = LoadRememberedPrefab(CannonPrefabKey);
            runSeed = EditorPrefs.GetInt(SeedKey, 20260811);
        }

        private void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.Space(12f);
            EditorGUILayout.LabelField("《守望灯塔》Phase 1 一键测试环境", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "这一版只验证核心进化闭环。你只需要选择两个现有塔 Prefab，然后点一次按钮。不会修改原 Prefab，也不会修改你的主场景。",
                MessageType.Info);

            EditorGUILayout.Space(8f);
            EditorGUI.BeginChangeCheck();
            singleTargetPrefab = (GameObject)EditorGUILayout.ObjectField("现有单体塔 Prefab", singleTargetPrefab, typeof(GameObject), false);
            cannonPrefab = (GameObject)EditorGUILayout.ObjectField("现有炮塔 Prefab", cannonPrefab, typeof(GameObject), false);
            runSeed = EditorGUILayout.IntField("Run Seed", runSeed);
            if (EditorGUI.EndChangeCheck())
            {
                RememberPrefab(SinglePrefabKey, singleTargetPrefab);
                RememberPrefab(CannonPrefabKey, cannonPrefab);
                EditorPrefs.SetInt(SeedKey, runSeed);
            }

            EditorGUILayout.Space(12f);
            EditorGUILayout.HelpBox(
                "自动生成：守灯工程师、3 个基础塔、4 个爆破炮高级形态、固定 Seed 的 4 抽 3、跨塔解锁条件、6 个固定 BuildSpot、测试 UI 和独立场景。\n\n本轮不生成精英怪、奖励管理器、灯塔过载等扩展系统。",
                MessageType.None);

            GUI.enabled = singleTargetPrefab != null && cannonPrefab != null;
            if (GUILayout.Button("一键创建 Phase 1 核心测试", GUILayout.Height(52f)))
            {
                CreatePhase1Test();
            }
            GUI.enabled = true;

            EditorGUILayout.Space(8f);
            if (GUILayout.Button("检查 Phase 1 配置", GUILayout.Height(34f)))
            {
                Phase1SetupValidator.Validate(true);
            }

            GUI.enabled = AssetDatabase.LoadAssetAtPath<SceneAsset>(TestScenePath) != null;
            if (GUILayout.Button("打开独立进化测试场景", GUILayout.Height(32f)))
            {
                OpenGeneratedScene();
            }
            GUI.enabled = true;

            EditorGUILayout.Space(12f);
            EditorGUILayout.HelpBox(
                "测试目标：爆破炮 Lv.1 → Lv.2 → 随机显示 3 个未来 → 建造并升级对应基础塔 → 条件变为已满足 → 完成进化。",
                MessageType.Info);
            EditorGUILayout.EndScrollView();
        }

        private void CreatePhase1Test()
        {
            if (singleTargetPrefab == null || cannonPrefab == null)
            {
                EditorUtility.DisplayDialog("Phase 1 Setup", "请先选择单体塔 Prefab 和炮塔 Prefab。", "确定");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            try
            {
                EnsureGeneratedFolders();

                TowerData ballista = GetOrCreateAsset<TowerData>(BallistaPath);
                TowerData bombard = GetOrCreateAsset<TowerData>(BombardPath);
                TowerData tractor = GetOrCreateAsset<TowerData>(TractorPath);
                TowerData siege = GetOrCreateAsset<TowerData>(SiegePath);
                TowerData tideburn = GetOrCreateAsset<TowerData>(TideburnPath);
                TowerData hive = GetOrCreateAsset<TowerData>(HivePath);
                TowerData shock = GetOrCreateAsset<TowerData>(ShockPath);
                ProfessionData profession = GetOrCreateAsset<ProfessionData>(ProfessionPath);

                GameObject ballistaPrefab = CreateGeneratedTowerPrefab(singleTargetPrefab, PrefabFolder + "/Tower_Engineer_Ballista.prefab", ballista);
                GameObject bombardPrefab = CreateGeneratedTowerPrefab(cannonPrefab, PrefabFolder + "/Tower_Engineer_Bombard.prefab", bombard);
                GameObject tractorPrefab = CreateGeneratedTowerPrefab(singleTargetPrefab, PrefabFolder + "/Tower_Engineer_Tractor.prefab", tractor);
                GameObject siegePrefab = CreateGeneratedTowerPrefab(cannonPrefab, PrefabFolder + "/Tower_Engineer_SiegeCannon.prefab", siege);
                GameObject tideburnPrefab = CreateGeneratedTowerPrefab(cannonPrefab, PrefabFolder + "/Tower_Engineer_TideburnCannon.prefab", tideburn);
                GameObject hivePrefab = CreateGeneratedTowerPrefab(cannonPrefab, PrefabFolder + "/Tower_Engineer_HiveCannon.prefab", hive);
                GameObject shockPrefab = CreateGeneratedTowerPrefab(cannonPrefab, PrefabFolder + "/Tower_Engineer_ShockCannon.prefab", shock);

                ballista.Configure(
                    "engineer_ballista", "连弩机", "高速持续单体输出的基础机械塔。",
                    TowerStage.Basic, null, ballistaPrefab, 1, 2,
                    new[] { TowerTag.SingleTarget, TowerTag.Mechanical },
                    50, 30, 0, 0.7f, 3, 0.6f, 1, 0.05f, 0.2f);

                bombard.Configure(
                    "engineer_bombard", "爆破炮", "低频范围攻击的基础火炮。达到 Lv.2 后进入成长瓶颈。",
                    TowerStage.Basic, null, bombardPrefab, 1, 2,
                    new[] { TowerTag.Area, TowerTag.Mechanical },
                    50, 30, 0, 0.7f, 5, 1.1f, 2, 0.05f, 0.3f);

                tractor.Configure(
                    "engineer_tractor", "牵引塔", "控制向基础工程塔。当前阶段复用单体塔外观。",
                    TowerStage.Basic, null, tractorPrefab, 1, 2,
                    new[] { TowerTag.Control, TowerTag.Mechanical },
                    50, 30, 0, 0.7f, 2, 0.8f, 1, 0.04f, 0.25f);

                siege.Configure(
                    "engineer_siege_cannon", "攻城巨炮", "偏向精英与高血量目标的高级火炮。",
                    TowerStage.Advanced, bombard, siegePrefab, 3, 3,
                    new[] { TowerTag.SingleTarget, TowerTag.Mechanical },
                    0, 0, 80, 0.7f, 14, 1.25f, 0, 0f, 0.3f);

                tideburn.Configure(
                    "engineer_tideburn_cannon", "焚潮重炮", "与控制体系联动的范围爆发高级火炮。",
                    TowerStage.Advanced, bombard, tideburnPrefab, 3, 3,
                    new[] { TowerTag.Area, TowerTag.Control, TowerTag.Mechanical },
                    0, 0, 80, 0.7f, 10, 0.9f, 0, 0f, 0.3f);

                hive.Configure(
                    "engineer_hive_cannon", "蜂巢火炮", "要求建立多种基础塔系的多目标高级火炮。",
                    TowerStage.Advanced, bombard, hivePrefab, 3, 3,
                    new[] { TowerTag.Area, TowerTag.Mechanical },
                    0, 0, 80, 0.7f, 8, 0.65f, 0, 0f, 0.25f);

                shock.Configure(
                    "engineer_shock_cannon", "震荡重炮", "依赖大规模机械防线的功能型高级火炮。",
                    TowerStage.Advanced, bombard, shockPrefab, 3, 3,
                    new[] { TowerTag.Area, TowerTag.Control, TowerTag.Mechanical },
                    0, 0, 80, 0.7f, 9, 1f, 0, 0f, 0.3f);

                siege.SetEvolutionRequirements(new[]
                {
                    EvolutionRequirement.TowerLevel(ballista, 2, "连弩机达到 Lv.2")
                });
                tideburn.SetEvolutionRequirements(new[]
                {
                    EvolutionRequirement.TowerLevel(tractor, 2, "牵引塔达到 Lv.2")
                });
                hive.SetEvolutionRequirements(new[]
                {
                    EvolutionRequirement.DistinctLineages(3, "拥有 3 个不同基础塔系")
                });
                shock.SetEvolutionRequirements(new[]
                {
                    EvolutionRequirement.TagCount(TowerTag.Mechanical, 3, "场上拥有至少 3 座机械塔")
                });

                ballista.SetEvolutionPool(Array.Empty<TowerData>());
                tractor.SetEvolutionPool(Array.Empty<TowerData>());
                bombard.SetEvolutionPool(new[] { siege, tideburn, hive, shock });
                siege.SetEvolutionPool(Array.Empty<TowerData>());
                tideburn.SetEvolutionPool(Array.Empty<TowerData>());
                hive.SetEvolutionPool(Array.Empty<TowerData>());
                shock.SetEvolutionPool(Array.Empty<TowerData>());

                profession.Configure(
                    "engineer",
                    "守灯工程师",
                    "以机械、火炮与工程装置抵御深潮的守灯人。",
                    new[] { ballista, bombard, tractor },
                    new[] { ballista, bombard, tractor, siege, tideburn, hive, shock });

                MarkDirty(ballista, bombard, tractor, siege, tideburn, hive, shock, profession);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                CreateTestScene(profession);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                OpenGeneratedScene();
                Phase1SetupValidator.Validate(false);
                EditorUtility.DisplayDialog("Phase 1 Setup", "核心测试环境已生成。现在直接点击 Play 即可。", "确定");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog("Phase 1 Setup 失败", exception.GetBaseException().Message, "确定");
            }
        }

        private static void CreateTestScene(ProfessionData profession)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Phase1EvolutionTest";

            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera));
            Camera camera = cameraObject.GetComponent<Camera>();
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            cameraObject.transform.rotation = Quaternion.identity;
            camera.orthographic = true;
            camera.orthographicSize = 6.5f;
            camera.backgroundColor = new Color(0.06f, 0.08f, 0.11f);

            GameObject runtimeRoot = new GameObject("Phase1_Runtime");
            RunContext context = runtimeRoot.AddComponent<RunContext>();
            context.Configure(profession, true, EditorPrefs.GetInt(SeedKey, 20260811));
            runtimeRoot.AddComponent<TowerRegistry>();
            Phase1TestEconomy economy = runtimeRoot.AddComponent<Phase1TestEconomy>();
            economy.Configure(1000);

            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            CreateBuildSpots();
            CreateGeneratedCanvas(profession);

            EditorSceneManager.SaveScene(scene, TestScenePath);
        }

        private static void CreateBuildSpots()
        {
            GameObject root = new GameObject("BuildSpots");
            Vector3[] positions =
            {
                new Vector3(-4.5f, 2.1f, 0f),
                new Vector3(-1.5f, 2.1f, 0f),
                new Vector3(1.5f, 2.1f, 0f),
                new Vector3(4.5f, 2.1f, 0f),
                new Vector3(-3f, -1.8f, 0f),
                new Vector3(0f, -1.8f, 0f),
                new Vector3(3f, -1.8f, 0f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject spot = GameObject.CreatePrimitive(PrimitiveType.Cube);
                spot.name = "BuildSpot_" + (i + 1);
                spot.transform.SetParent(root.transform, false);
                spot.transform.position = positions[i];
                spot.transform.localScale = new Vector3(1.2f, 1.2f, 0.25f);
                Renderer renderer = spot.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.sharedMaterial = CreateRuntimeMaterial(new Color(0.26f, 0.33f, 0.40f));
                }
                BuildSpot buildSpot = spot.AddComponent<BuildSpot>();
                buildSpot.ConfigureForGeneratedScene(renderer);
            }
        }

        private static void CreateGeneratedCanvas(ProfessionData profession)
        {
            GameObject canvasObject = new GameObject("Phase1Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600f, 900f);

            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();

            Text help = CreateText(canvasRect, "Help", "PHASE 1 核心测试\n点击灰色 BuildSpot 建塔。先造爆破炮并升到 Lv.2，再根据随机未来形态去培养其他基础塔。", 18, TextAnchor.UpperLeft);
            SetRect(help.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(660f, 105f));

            Text gold = CreateText(canvasRect, "GoldText", "GOLD", 20, TextAnchor.UpperRight);
            SetRect(gold.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-260f, -20f), new Vector2(240f, 32f));
            Text seed = CreateText(canvasRect, "SeedText", "SEED", 18, TextAnchor.UpperRight);
            SetRect(seed.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-260f, -56f), new Vector2(240f, 28f));
            Phase1TestHud hud = canvasObject.AddComponent<Phase1TestHud>();
            hud.Configure(gold, seed);

            CreateBuildMenu(canvasRect, profession);
            CreateActionMenu(canvasRect);
        }

        private static void CreateBuildMenu(RectTransform canvasRoot, ProfessionData profession)
        {
            GameObject panel = CreatePanel(canvasRoot, "BuildMenuPanel", new Color(0.08f, 0.11f, 0.15f, 0.97f));
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            SetRect(panelRect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20f, -220f), new Vector2(390f, 440f));

            Text title = CreateText(panelRect, "Title", "建造", 24, TextAnchor.MiddleCenter);
            SetRect(title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(12f, -54f), new Vector2(-24f, 44f));

            GameObject buttonRootObject = new GameObject("TowerButtons", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            RectTransform buttonRoot = buttonRootObject.GetComponent<RectTransform>();
            buttonRoot.SetParent(panelRect, false);
            buttonRoot.anchorMin = new Vector2(0f, 0f);
            buttonRoot.anchorMax = new Vector2(1f, 1f);
            buttonRoot.offsetMin = new Vector2(18f, 64f);
            buttonRoot.offsetMax = new Vector2(-18f, -70f);
            VerticalLayoutGroup layout = buttonRootObject.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 10f;
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
            ContentSizeFitter fitter = buttonRootObject.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            Button close = CreateEditorButton(panelRect, "Close", "关闭", new Color(0.32f, 0.22f, 0.22f));
            RectTransform closeRect = close.GetComponent<RectTransform>();
            SetRect(closeRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-80f, 14f), new Vector2(160f, 40f));

            BuildMenuUI menu = canvasRoot.gameObject.AddComponent<BuildMenuUI>();
            menu.ConfigureGeneratedUI(panel, title, buttonRoot, close, profession);
            panel.SetActive(false);
        }

        private static void CreateActionMenu(RectTransform canvasRoot)
        {
            GameObject panel = CreatePanel(canvasRoot, "TowerActionPanel", new Color(0.08f, 0.11f, 0.15f, 0.97f));
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            SetRect(panelRect, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-430f, -300f), new Vector2(410f, 600f));

            Text title = CreateText(panelRect, "Title", "塔", 24, TextAnchor.MiddleCenter);
            SetRect(title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(10f, -54f), new Vector2(-20f, 44f));

            Text status = CreateText(panelRect, "Status", "状态", 17, TextAnchor.UpperLeft);
            SetRect(status.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -140f), new Vector2(-36f, 76f));

            Button upgrade = CreateEditorButton(panelRect, "Upgrade", "升级", new Color(0.17f, 0.38f, 0.48f));
            SetRect(upgrade.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -205f), new Vector2(175f, 48f));
            Text upgradeText = upgrade.GetComponentInChildren<Text>();

            Button sell = CreateEditorButton(panelRect, "Sell", "出售", new Color(0.38f, 0.29f, 0.16f));
            SetRect(sell.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-193f, -205f), new Vector2(175f, 48f));
            Text sellText = sell.GetComponentInChildren<Text>();

            GameObject evolutionRootObject = new GameObject("EvolutionButtons", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            RectTransform evolutionRoot = evolutionRootObject.GetComponent<RectTransform>();
            evolutionRoot.SetParent(panelRect, false);
            evolutionRoot.anchorMin = new Vector2(0f, 0f);
            evolutionRoot.anchorMax = new Vector2(1f, 1f);
            evolutionRoot.offsetMin = new Vector2(18f, 74f);
            evolutionRoot.offsetMax = new Vector2(-18f, -225f);
            VerticalLayoutGroup evoLayout = evolutionRootObject.GetComponent<VerticalLayoutGroup>();
            evoLayout.spacing = 8f;
            evoLayout.childControlHeight = true;
            evoLayout.childForceExpandHeight = false;
            ContentSizeFitter evoFitter = evolutionRootObject.GetComponent<ContentSizeFitter>();
            evoFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            Button close = CreateEditorButton(panelRect, "Close", "关闭", new Color(0.32f, 0.22f, 0.22f));
            SetRect(close.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-80f, 14f), new Vector2(160f, 40f));

            TowerActionUI menu = canvasRoot.gameObject.AddComponent<TowerActionUI>();
            menu.ConfigureGeneratedUI(panel, title, status, upgrade, upgradeText, sell, sellText, evolutionRoot, close);
            panel.SetActive(false);
        }

        private static GameObject CreatePanel(RectTransform parent, string name, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private static Text CreateText(RectTransform parent, string name, string text, int fontSize, TextAnchor anchor)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            Text label = textObject.GetComponent<Text>();
            label.text = text;
            label.font = GetBuiltInFont();
            label.fontSize = fontSize;
            label.color = Color.white;
            label.alignment = anchor;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            return label;
        }

        private static Button CreateEditorButton(RectTransform parent, string name, string label, Color color)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            Image image = buttonObject.GetComponent<Image>();
            image.color = color;
            Button button = buttonObject.GetComponent<Button>();

            Text text = CreateText(rect, "Label", label, 18, TextAnchor.MiddleCenter);
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.offsetMin = new Vector2(8f, 4f);
            text.rectTransform.offsetMax = new Vector2(-8f, -4f);
            return button;
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
        }

        private static Font GetBuiltInFont()
        {
            Font font = null;
            try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch (UnityException) { }
            if (font == null)
            {
                try { font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch (UnityException) { }
            }
            return font;
        }

        private static Material CreateRuntimeMaterial(Color color)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private static GameObject CreateGeneratedTowerPrefab(GameObject sourcePrefab, string targetPath, TowerData definition)
        {
            string sourcePath = AssetDatabase.GetAssetPath(sourcePrefab);
            if (string.IsNullOrEmpty(sourcePath))
            {
                throw new InvalidOperationException("选择的塔必须是 Project 中的 Prefab 资源，而不是场景里的对象。" );
            }

            GameObject root = PrefabUtility.LoadPrefabContents(sourcePath);
            try
            {
                RemoveLegacyTowerBaseComponents(root);
                TowerBase phase1Base = root.GetComponent<TowerBase>();
                if (phase1Base == null)
                {
                    phase1Base = root.AddComponent<TowerBase>();
                }
                phase1Base.ConfigureDefinition(definition);
                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, targetPath);
                if (saved == null)
                {
                    throw new InvalidOperationException("无法保存生成 Prefab: " + targetPath);
                }
                return saved;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void RemoveLegacyTowerBaseComponents(GameObject root)
        {
            MonoBehaviour[] behaviours = root.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = behaviours.Length - 1; i >= 0; i--)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour != null && behaviour.GetType().Name == "TowerBase" && !(behaviour is TowerBase))
                {
                    Object.DestroyImmediate(behaviour, true);
                }
            }
        }

        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureGeneratedFolders()
        {
            EnsureFolder("Assets", "GuardLighthouse");
            EnsureFolder("Assets/GuardLighthouse", "Phase1Generated");
            EnsureFolder(RootFolder, "Data");
            EnsureFolder(DataFolder, "Professions");
            EnsureFolder(DataFolder, "Towers");
            EnsureFolder(DataFolder + "/Towers", "Engineer");
            EnsureFolder(RootFolder, "Prefabs");
            EnsureFolder(RootFolder, "Scenes");
        }

        private static void EnsureFolder(string parent, string child)
        {
            string path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        private static void MarkDirty(params Object[] objects)
        {
            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i] != null) EditorUtility.SetDirty(objects[i]);
            }
        }

        private static void RememberPrefab(string key, GameObject prefab)
        {
            EditorPrefs.SetString(key, prefab == null ? string.Empty : AssetDatabase.GetAssetPath(prefab));
        }

        private static GameObject LoadRememberedPrefab(string key)
        {
            string path = EditorPrefs.GetString(key, string.Empty);
            return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private static void OpenGeneratedScene()
        {
            SceneAsset scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(TestScenePath);
            if (scene == null)
            {
                EditorUtility.DisplayDialog("Phase 1 Setup", "测试场景尚未生成。", "确定");
                return;
            }
            EditorSceneManager.OpenScene(TestScenePath, OpenSceneMode.Single);
        }

        public static string GetProfessionPath() { return ProfessionPath; }
        public static string GetBallistaPath() { return BallistaPath; }
        public static string GetBombardPath() { return BombardPath; }
        public static string GetTractorPath() { return TractorPath; }
        public static string GetSiegePath() { return SiegePath; }
        public static string GetTideburnPath() { return TideburnPath; }
        public static string GetHivePath() { return HivePath; }
        public static string GetShockPath() { return ShockPath; }

        public static Component FindComponentByShortTypeName(GameObject root, string shortTypeName)
        {
            if (root == null || string.IsNullOrEmpty(shortTypeName)) return null;
            MonoBehaviour[] behaviours = root.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour != null && behaviour.GetType().Name == shortTypeName)
                {
                    return behaviour;
                }
            }
            return null;
        }
    }

    internal static class Phase1SetupValidator
    {
        public static bool Validate(bool showDialog)
        {
            ValidationReport report = new ValidationReport();
            ProfessionData profession = Load<ProfessionData>(Phase1SetupWizard.GetProfessionPath(), "Profession_Engineer", report);
            TowerData ballista = Load<TowerData>(Phase1SetupWizard.GetBallistaPath(), "Tower_Engineer_Ballista", report);
            TowerData bombard = Load<TowerData>(Phase1SetupWizard.GetBombardPath(), "Tower_Engineer_Bombard", report);
            TowerData tractor = Load<TowerData>(Phase1SetupWizard.GetTractorPath(), "Tower_Engineer_Tractor", report);
            TowerData siege = Load<TowerData>(Phase1SetupWizard.GetSiegePath(), "Tower_Engineer_SiegeCannon", report);
            TowerData tideburn = Load<TowerData>(Phase1SetupWizard.GetTideburnPath(), "Tower_Engineer_TideburnCannon", report);
            TowerData hive = Load<TowerData>(Phase1SetupWizard.GetHivePath(), "Tower_Engineer_HiveCannon", report);
            TowerData shock = Load<TowerData>(Phase1SetupWizard.GetShockPath(), "Tower_Engineer_ShockCannon", report);

            if (profession != null)
            {
                Check(profession.StartingTowers.Count == 3, "Profession_Engineer has exactly 3 starting towers.", "Profession_Engineer starting tower list should contain 3 entries.", report);
                Check(profession.CompleteTowerPool.Count == 7, "Profession_Engineer contains all 7 Phase 1 towers.", "Profession_Engineer complete tower pool should contain 7 entries.", report);
            }

            if (bombard != null)
            {
                Check(bombard.EvolutionPool.Count == 4, "Bombard evolution pool contains 4 advanced forms.", "Bombard evolution pool must contain 4 advanced forms.", report);
            }

            ValidateTowerPrefab(ballista, report);
            ValidateTowerPrefab(bombard, report);
            ValidateTowerPrefab(tractor, report);
            ValidateTowerPrefab(siege, report);
            ValidateTowerPrefab(tideburn, report);
            ValidateTowerPrefab(hive, report);
            ValidateTowerPrefab(shock, report);

            ValidateRequirement(siege, EvolutionRequirementKind.TowerAtLevel, "Siege Cannon requires Ballista Lv.2", report);
            ValidateRequirement(tideburn, EvolutionRequirementKind.TowerAtLevel, "Tideburn Cannon requires Tractor Lv.2", report);
            ValidateRequirement(hive, EvolutionRequirementKind.DistinctTowerLineages, "Hive Cannon requires 3 different lineages", report);
            ValidateRequirement(shock, EvolutionRequirementKind.TowerTagCount, "Shock Cannon requires 3 mechanical towers", report);

            SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(Phase1SetupWizard.TestScenePath);
            if (sceneAsset == null)
            {
                report.Error("Missing independent scene: " + Phase1SetupWizard.TestScenePath);
            }
            else
            {
                report.Pass("Independent test scene exists; no main scene path is used.");
                ValidateScene(profession, report);
            }

            string output = report.BuildText();
            if (report.ErrorCount > 0) Debug.LogError(output);
            else if (report.WarningCount > 0) Debug.LogWarning(output);
            else Debug.Log(output);

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    report.ErrorCount == 0 ? "Phase 1 配置检查完成" : "Phase 1 配置有缺失",
                    "错误：" + report.ErrorCount + "\n警告：" + report.WarningCount + "\n\n完整明细已输出到 Console。",
                    "确定");
            }
            return report.ErrorCount == 0;
        }

        private static void ValidateTowerPrefab(TowerData tower, ValidationReport report)
        {
            if (tower == null) return;
            if (tower.TowerPrefab == null)
            {
                report.Error(tower.name + " has no generated prefab reference.");
                return;
            }

            TowerBase phase1Base = tower.TowerPrefab.GetComponentInChildren<TowerBase>(true);
            Check(phase1Base != null, tower.name + " generated prefab has Phase 1 TowerBase.", tower.name + " prefab is missing GuardLighthouse.Phase1.TowerBase.", report);

            Component attack = Phase1SetupWizard.FindComponentByShortTypeName(tower.TowerPrefab, "TowerAttack");
            if (attack == null) report.Warning(tower.name + " has no existing TowerAttack; progression still works but attacks do not.");
            else report.Pass(tower.name + " retains existing TowerAttack.");

            MonoBehaviour[] behaviours = tower.TowerPrefab.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour != null && behaviour.GetType().Name == "TowerBase" && !(behaviour is TowerBase))
                {
                    report.Error(tower.name + " generated prefab still contains a legacy TowerBase component.");
                }
            }
        }

        private static void ValidateRequirement(TowerData tower, EvolutionRequirementKind expected, string label, ValidationReport report)
        {
            bool valid = tower != null && tower.EvolutionRequirements.Count == 1 && tower.EvolutionRequirements[0] != null && tower.EvolutionRequirements[0].Kind == expected;
            Check(valid, label + ".", label + " configuration is missing or has the wrong type.", report);
        }

        private static void ValidateScene(ProfessionData profession, ValidationReport report)
        {
            Scene scene = SceneManager.GetSceneByPath(Phase1SetupWizard.TestScenePath);
            bool wasLoaded = scene.IsValid() && scene.isLoaded;
            if (!wasLoaded)
            {
                scene = EditorSceneManager.OpenScene(Phase1SetupWizard.TestScenePath, OpenSceneMode.Additive);
            }

            try
            {
                List<RunContext> contexts = FindInScene<RunContext>(scene);
                List<TowerRegistry> registries = FindInScene<TowerRegistry>(scene);
                List<BuildSpot> spots = FindInScene<BuildSpot>(scene);
                List<BuildMenuUI> buildMenus = FindInScene<BuildMenuUI>(scene);
                List<TowerActionUI> actionMenus = FindInScene<TowerActionUI>(scene);
                List<Phase1TestEconomy> economies = FindInScene<Phase1TestEconomy>(scene);
                List<EventSystem> eventSystems = FindInScene<EventSystem>(scene);
                List<Camera> cameras = FindInScene<Camera>(scene);

                Check(contexts.Count == 1, "Scene has one RunContext.", "Scene must contain exactly one RunContext.", report);
                if (contexts.Count == 1)
                {
                    Check(contexts[0].StartingProfession == profession, "RunContext references Profession_Engineer.", "RunContext does not reference Profession_Engineer.", report);
                }
                Check(registries.Count == 1, "Scene has one TowerRegistry.", "Scene must contain exactly one TowerRegistry.", report);
                Check(spots.Count >= 6, "Scene has fixed BuildSpots (" + spots.Count + ").", "Scene should contain at least 6 fixed BuildSpots.", report);
                Check(buildMenus.Count == 1 && buildMenus[0].IsConfigured, "BuildMenuUI references are complete.", "BuildMenuUI is missing or has incomplete references.", report);
                Check(actionMenus.Count == 1 && actionMenus[0].IsConfigured, "TowerActionUI references are complete.", "TowerActionUI is missing or has incomplete references.", report);
                Check(economies.Count == 1, "Test economy is present.", "Phase1TestEconomy is missing.", report);
                Check(eventSystems.Count == 1, "EventSystem is present.", "EventSystem is missing; UI clicks will fail.", report);
                Check(cameras.Count >= 1, "Camera is present.", "Camera is missing.", report);
            }
            finally
            {
                if (!wasLoaded && scene.IsValid() && scene.isLoaded)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }

        private static List<T> FindInScene<T>(Scene scene) where T : Component
        {
            List<T> results = new List<T>();
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                results.AddRange(roots[i].GetComponentsInChildren<T>(true));
            }
            return results;
        }

        private static T Load<T>(string path, string label, ValidationReport report) where T : Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) report.Error("Missing " + label + " at " + path);
            else report.Pass(label + " exists.");
            return asset;
        }

        private static void Check(bool condition, string pass, string error, ValidationReport report)
        {
            if (condition) report.Pass(pass);
            else report.Error(error);
        }

        private sealed class ValidationReport
        {
            private readonly List<string> lines = new List<string>();
            public int ErrorCount { get; private set; }
            public int WarningCount { get; private set; }

            public void Pass(string text) { lines.Add("[PASS] " + text); }
            public void Warning(string text) { WarningCount++; lines.Add("[WARN] " + text); }
            public void Error(string text) { ErrorCount++; lines.Add("[ERROR] " + text); }

            public string BuildText()
            {
                lines.Insert(0, "[Phase 1 Check] Errors: " + ErrorCount + ", Warnings: " + WarningCount);
                return string.Join("\n", lines.ToArray());
            }
        }
    }
}
