using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameDemo
{
    /// <summary>Rebuildable sample assets; all masks and bindings are authored into prefabs.</summary>
    public static class TetrisProjectBuilder
    {
        private const string Root = "Assets/Game/Res";
        private static readonly Color Ink = Hex("101827"), Card = Hex("1B2940"), Muted = Hex("98AAC7"), White = Hex("F1F2EB"), Gold = Hex("F4C65E"), Mint = Hex("72D9B8");
        private static TMP_FontAsset font;
        private static PrefabBinder binder;

        public static void Build()
        {
            if (Shader.Find("TextMeshPro/Mobile/Distance Field") == null)
            {
                // Unity imports .unitypackage asynchronously. Build after its shaders are available.
                AssetDatabase.importPackageCompleted -= OnTMPImported;
                AssetDatabase.importPackageCompleted += OnTMPImported;
                var package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(TMP_Text).Assembly);
                AssetDatabase.ImportPackage(package.resolvedPath + "/Package Resources/TMP Essential Resources.unitypackage",false);
                return;
            }
            Directory.CreateDirectory(Root + "/UI"); Directory.CreateDirectory(Root + "/Prefabs"); Directory.CreateDirectory("Assets/Scenes");
            AssetDatabase.Refresh();
            font = PrepareFont();
            var menu = Menu(); var hud = HUD(); var settings = Settings(); var pause = Pause(); var over = GameOver();
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity",OpenSceneMode.Single);
            var container = new GameObject("TetrisGame",typeof(TetrisGame));
            var root = new GameObject("UIRoot",typeof(RectTransform),typeof(UIRoot)).GetComponent<UIRoot>();
            root.transform.SetParent(container.transform,false);
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080,1920); scaler.matchWidthOrHeight = .5f;
            root.GetLayer(UILayer.Normal);
            var events = new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            events.transform.SetParent(container.transform,false);
            var game = container.GetComponent<TetrisGame>();
            game.uiRoot = root; game.menuPrefab = menu; game.hudPrefab = hud;
            game.settingsPrefab = settings; game.pausePrefab = pause; game.gameOverPrefab = over;
            PrefabUtility.SaveAsPrefabAsset(container,Root + "/Prefabs/TetrisGame.prefab");
            UnityEngine.Object.DestroyImmediate(container);
            var entry = UnityEngine.Object.FindObjectOfType<Main>();
            if (entry == null) entry = new GameObject("Main",typeof(Main)).GetComponent<Main>();
            var mainData = new SerializedObject(entry);
            mainData.FindProperty("gamePrefabAddress").stringValue = "TetrisGame";
            mainData.ApplyModifiedPropertiesWithoutUndo();
            var camera = Camera.main;
            if (camera == null) { camera = new GameObject("Main Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>(); camera.tag = "MainCamera"; }
            camera.backgroundColor = Ink; camera.clearFlags = CameraClearFlags.SolidColor;
            var listener = camera.GetComponent<AudioListener>();
            if (listener == null) listener = camera.gameObject.AddComponent<AudioListener>();
            listener.enabled = true;
            EditorSceneManager.SaveScene(scene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity",true) };
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.defaultScreenWidth = 540; PlayerSettings.defaultScreenHeight = 960;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            AssetDatabase.SaveAssets();
            Debug.Log("TETRIS_BUILD_PASS: Main loads TetrisGame.prefab through AssetManager; all gameplay and UI live in the prefab.");
        }
        public static void BuildBatch()
        {
            try { Build(); EditorApplication.Exit(0); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }
        private static void OnTMPImported(string package)
        {
            AssetDatabase.importPackageCompleted -= OnTMPImported;
            EditorApplication.delayCall += Build;
        }
        private static TMP_FontAsset PrepareFont()
        {
            var path = Root + "/Fonts/TetrisCJK SDF.asset";
            var asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (asset != null) return asset;
            var source = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fonts/UnitySkillsCN-Regular.ttf");
            if (source == null) throw new InvalidOperationException("Missing bundled Chinese font.");
            asset = TMP_FontAsset.CreateFontAsset(source,72,8,GlyphRenderMode.SDFAA,2048,2048,AtlasPopulationMode.Dynamic,true);
            asset.name = "TetrisCJK SDF";
            var characters = File.ReadAllText("Assets/Editor/TetrisProjectBuilder.cs") + "0123456789,%.消除行等级最高纪录";
            asset.TryAddCharacters(new string(characters.Where(c => !char.IsControl(c)).Distinct().ToArray()),out _);
            AssetDatabase.CreateAsset(asset,path);
            asset.material.name = asset.name + " Material";
            AssetDatabase.AddObjectToAsset(asset.material,asset);
            foreach (var texture in asset.atlasTextures)
            {
                texture.name = asset.name + " Atlas";
                AssetDatabase.AddObjectToAsset(texture,asset);
            }
            EditorUtility.SetDirty(asset); AssetDatabase.SaveAssets(); return asset;
        }
        private static RectTransform View<T>(UILayer layer,bool modal) where T : UIView
        {
            var root = Node(typeof(T).Name,null,Vector2.zero,new Vector2(1080,1920)); Stretch(root);
            var view = root.gameObject.AddComponent<T>();
            var serialized = new SerializedObject(view); serialized.FindProperty("layer").enumValueIndex = (int)layer; serialized.ApplyModifiedPropertiesWithoutUndo();
            binder = root.gameObject.AddComponent<PrefabBinder>(); binder.BindScript = MonoScript.FromMonoBehaviour(view);
            var mask = Node("MASK",root,Vector2.zero,Vector2.zero); Stretch(mask);
            var image = mask.gameObject.AddComponent<Image>(); image.color = modal ? new Color(0.025f,.04f,.075f,.88f) : Ink;
            mask.gameObject.AddComponent<UIInputBlocker>(); Bind("MASK_Image",image);
            var content = Node("Content",root,Vector2.zero,Vector2.zero); Stretch(content); Bind("Content_RecTrans",content);
            var transition = root.gameObject.AddComponent<UIWindowTransition>();
            var so = new SerializedObject(transition);
            so.FindProperty("preset").enumValueIndex = (int)(modal ? UIWindowAnimationPreset.FadeScale : UIWindowAnimationPreset.Fade);
            so.FindProperty("duration").floatValue = .18f; so.FindProperty("hiddenScale").floatValue = .94f; so.ApplyModifiedPropertiesWithoutUndo();
            var safe = Node("SafeArea",content,Vector2.zero,Vector2.zero); Stretch(safe);
            var design = Node("Layout",safe,Vector2.zero,new Vector2(1080,1920));
            safe.gameObject.AddComponent<TetrisLayout>().design = design;
            return design;
        }
        private static GameObject Save(RectTransform design)
        {
            var root = design.root.gameObject;
            var prefab = PrefabUtility.SaveAsPrefabAsset(root,Root + "/UI/" + root.name + ".prefab");
            UnityEngine.Object.DestroyImmediate(root); return prefab;
        }
        private static GameObject Menu()
        {
            var p = View<TetrisMenuView>(UILayer.Normal,false);
            Label(p,"BLOCK / 01",92,1810,500,42,29,Mint,TextAnchor.MiddleLeft);
            Label(p,"经典 · 无限挑战",92,1710,850,60,34,Muted,TextAnchor.MiddleLeft);
            Label(p,"方块\n不打烊",84,1470,900,380,128,White,TextAnchor.MiddleLeft);
            Box(p,92,1244,100,8,Gold);
            var hero = Node("BlockArt",p,At(540,1010),new Vector2(800,330));
            Deco(hero,Tetromino.T,-220,15,320,240); Deco(hero,Tetromino.I,110,65,350,220); Deco(hero,Tetromino.O,310,-85,260,200);
            Label(p,"BEST SCORE",540,755,800,38,25,Muted);
            Label(p,"0",540,673,800,90,72,Gold,"Best");
            Button(p,"开始游戏",540,462,896,110,Gold,Ink,"Start");
            Button(p,"设  置",540,318,896,98,Card,White,"Settings");
            Label(p,"消除整行，保持空间。挑战没有终点。",540,177,920,50,27,Muted);
            Label(p,"ENDLESS BLOCKS",540,90,800,30,22,Muted);
            return Save(p);
        }
        private static GameObject HUD()
        {
            var p = View<TetrisHUDView>(UILayer.Normal,false);
            Label(p,"方块不打烊",68,1854,650,58,40,White,TextAnchor.MiddleLeft);
            Button(p,"暂停",912,1854,210,70,Card,White,"Pause",28);
            Label(p,"SCORE / 得分",70,1767,430,36,24,Muted,TextAnchor.MiddleLeft);
            Label(p,"0",70,1697,620,95,68,White,TextAnchor.MiddleLeft,"Score");
            Label(p,"最高纪录",899,1765,235,36,24,Muted);
            Label(p,"0",899,1705,235,65,38,Gold,"Best");
            Box(p,424,1004,650,1270,Hex("293951"));
            var board = Node("Board",p,At(424,1004),new Vector2(620,1240)); board.gameObject.AddComponent<TetrisBoardGraphic>().raycastTarget = false;
            Label(p,"接下来",890,1570,220,40,28,Muted);
            for (var i = 0; i < 3; i++)
            {
                Box(p,890,1458-i*190,220,165,Card);
                var preview = Node("Next"+i,p,At(890,1458-i*190),new Vector2(200,140)).gameObject.AddComponent<TetrisBoardGraphic>();
                preview.preview = true; preview.previewIndex = i; preview.raycastTarget = false;
            }
            Label(p,"等级",890,890,220,40,26,Muted); Label(p,"01",890,812,220,86,62,Mint,"Level");
            Label(p,"已消除",890,690,220,40,26,Muted); Label(p,"0",890,619,220,75,45,White,"Lines");
            Label(p,"每 10 行\n提升速度",890,465,220,85,23,Muted);
            Button(p,"一键落下  ↓",540,288,944,88,Gold,Ink,"Drop",32);
            var left = Button(p,"◀",171,153,206,120,Card,White,"Left",46); left.gameObject.AddComponent<TetrisRepeatButton>().direction = -1;
            var right = Button(p,"▶",417,153,206,120,Card,White,"Right",46); right.gameObject.AddComponent<TetrisRepeatButton>().direction = 1;
            Button(p,"旋转",663,153,206,120,Hex("284A4A"),Mint,"Rotate",35);
            var down = Button(p,"↓",909,153,206,120,Card,White,"Down",50); down.gameObject.AddComponent<TetrisRepeatButton>().direction = 0;
            Label(p,"长按移动 / 软降    ·    空格键：一键落下",540,50,980,35,22,Muted);
            return Save(p);
        }
        private static GameObject Pause()
        {
            var p = View<TetrisPauseView>(UILayer.Popup,true);
            Box(p,540,974,916,1030,Card);
            Label(p,"TAKE A BREAK",540,1378,800,36,25,Mint);
            Label(p,"休息一下",540,1277,800,100,70,White);
            Label(p,"方块已暂停，回来继续。",540,1178,800,50,29,Muted);
            Button(p,"继续游戏",540,1040,760,104,Gold,Ink,"Resume");
            Button(p,"设  置",540,906,760,94,Hex("263851"),White,"Settings");
            Button(p,"重新开始",540,778,760,94,Hex("263851"),White,"Restart");
            Button(p,"返回主菜单",540,650,760,94,Hex("263851"),Muted,"Menu");
            return Save(p);
        }
        private static GameObject Settings()
        {
            var p = View<TetrisSettingsView>(UILayer.Top,true);
            Box(p,540,975,916,1080,Card);
            Label(p,"MAKE IT YOURS",540,1410,800,35,25,Mint);
            Label(p,"设  置",540,1316,800,100,70,White);
            Toggle(p,"音效",1147,"Sound");
            Label(p,"音量",190,1028,550,55,34,White,TextAnchor.MiddleLeft);
            Label(p,"100%",817,1028,180,55,28,Gold,"VolumeValue");
            var sliderRect = Node("Volume",p,At(540,930),new Vector2(700,64));
            var slider = sliderRect.gameObject.AddComponent<Slider>(); slider.navigation = NoNavigation();
            var track = Node("Track",sliderRect,Vector2.zero,new Vector2(700,12)); track.gameObject.AddComponent<Image>().color = Hex("344962");
            var fillArea = Node("FillArea",sliderRect,Vector2.zero,new Vector2(666,12));
            var fill = Node("Fill",fillArea,Vector2.zero,Vector2.zero); Stretch(fill); fill.gameObject.AddComponent<Image>().color = Mint;
            var handleArea = Node("HandleArea",sliderRect,Vector2.zero,new Vector2(666,64));
            var handle = Node("Handle",handleArea,Vector2.zero,new Vector2(34,48)); var h = handle.gameObject.AddComponent<Image>(); h.color = White;
            slider.fillRect = fill; slider.handleRect = handle; slider.targetGraphic = h; slider.value = 1; Bind("Volume",slider);
            Toggle(p,"落点预览",809,"Ghost");
            Label(p,"显示方块落下的位置，帮助你规划。",540,715,750,50,25,Muted);
            Button(p,"保 存 并 返 回",540,568,760,104,Gold,Ink,"Back",31);
            return Save(p);
        }
        private static GameObject GameOver()
        {
            var p = View<TetrisGameOverView>(UILayer.Popup,true);
            Box(p,540,960,916,1100,Card);
            Label(p,"ONE MORE TRY?",540,1390,800,40,25,Gold);
            Label(p,"游戏结束",540,1290,800,100,72,White);
            Label(p,"本次得分",540,1158,800,45,29,Muted);
            Label(p,"0",540,1040,800,135,100,Gold,"Score");
            Label(p,"消除 0 行 / 等级 01",540,920,800,55,28,White,"Result");
            Label(p,"最高纪录 0",540,843,800,48,27,Mint,"Best");
            Button(p,"再来一局",540,687,760,104,Gold,Ink,"Retry");
            Button(p,"返回主菜单",540,548,760,94,Hex("263851"),White,"Menu");
            return Save(p);
        }
        private static void Toggle(RectTransform p,string title,float y,string key)
        {
            Label(p,title,190,y,550,60,34,White,TextAnchor.MiddleLeft);
            var r = Node(key,p,At(840,y),new Vector2(90,68)); var bg = r.gameObject.AddComponent<Image>(); bg.color = Hex("344962");
            var t = r.gameObject.AddComponent<Toggle>(); t.targetGraphic = bg; t.navigation = NoNavigation();
            var check = Node("Check",r,Vector2.zero,new Vector2(62,40)); var graphic = check.gameObject.AddComponent<Image>(); graphic.color = Mint;
            t.graphic = graphic; t.isOn = true; Bind(key,t);
        }
        private static void Deco(RectTransform p,Tetromino kind,float x,float y,float w,float h)
        {
            var r = Node(kind.ToString(),p,new Vector2(x,y),new Vector2(w,h));
            var g = r.gameObject.AddComponent<TetrisBoardGraphic>(); g.decorative = true; g.decoration = kind; g.raycastTarget = false;
        }
        private static RectTransform Node(string name,Transform parent,Vector2 position,Vector2 size)
        {
            var r = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(parent,false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f,.5f); r.sizeDelta = size; r.anchoredPosition = position; return r;
        }
        private static void Stretch(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
        private static Vector2 At(float x,float y) => new Vector2(x-540,y-960);
        private static void Box(RectTransform parent,float x,float y,float w,float h,Color color)
        { var r = Node("Panel",parent,At(x,y),new Vector2(w,h)); var i = r.gameObject.AddComponent<Image>(); i.color = color; i.raycastTarget = false; }
        private static TMP_Text Label(RectTransform parent,string value,float x,float y,float w,float h,int size,Color color,string binding = null)
            => Label(parent,value,x,y,w,h,size,color,TextAnchor.MiddleCenter,binding);
        private static TMP_Text Label(RectTransform parent,string value,float x,float y,float w,float h,int size,Color color,TextAnchor alignment,string binding = null)
        {
            var left = alignment == TextAnchor.MiddleLeft;
            var r = Node(binding ?? value.Replace('\n',' '),parent,At(left ? x+w/2 : x,y),new Vector2(w,h));
            var t = r.gameObject.AddComponent<TextMeshProUGUI>(); t.font = font; t.text = value; t.fontSize = size; t.color = color;
            t.alignment = left ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Midline;
            t.raycastTarget = false; t.enableWordWrapping = false; t.overflowMode = TextOverflowModes.Overflow;
            if (binding != null) Bind(binding,t); return t;
        }
        private static Button Button(RectTransform parent,string title,float x,float y,float w,float h,Color background,Color foreground,string key,int size = 36)
        {
            var r = Node(key,parent,At(x,y),new Vector2(w,h)); var image = r.gameObject.AddComponent<Image>(); image.color = background;
            var button = r.gameObject.AddComponent<Button>(); button.targetGraphic = image; button.navigation = NoNavigation();
            var colors = button.colors; colors.pressedColor = new Color(.7f,.7f,.7f,1); colors.highlightedColor = Color.white; button.colors = colors;
            var label = Node("Label",r,Vector2.zero,new Vector2(w-20,h)); var text = label.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font; text.fontSize = size; text.text = title; text.color = foreground; text.alignment = TextAlignmentOptions.Midline;
            text.enableWordWrapping = false; text.raycastTarget = false;
            Bind(key,button); return button;
        }
        private static Navigation NoNavigation() => new Navigation { mode = Navigation.Mode.None };
        private static void Bind(string name,UnityEngine.Object obj) => binder.items.Add(new PrefabBinder.Item { name = name,obj = obj });
        private static Color Hex(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out var color); return color; }
    }
}
