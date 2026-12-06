using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using TMPro;
using Cysharp.Threading.Tasks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameDemo
{
    [InitializeOnLoad]
    public static class TetrisValidation
    {
        private const string Pending = "TetrisValidation.Pending";
        private const string Batch = "TetrisValidation.Batch";
        private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
        private static readonly List<string> checks = new List<string>();
        static TetrisValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Pending,false))
                { SessionState.SetBool(Pending,false); PlayChecks().Forget(); }
            };
        }
        public static void ModelChecks()
        {
            checks.Clear();
            var m = new TetrisModel(42);
            var bag = new HashSet<Tetromino> { m.Current };
            for (var i = 0; i < 6; i++) bag.Add(m.Preview(i));
            Check(bag.Count == 7,"七袋随机首袋包含全部七种方块");
            for (var kind = 0; kind < 7; kind++) for (var i = 0; i < 4; i++)
                Check(TetrisModel.ShapeCell((Tetromino)kind,0,i) == TetrisModel.ShapeCell((Tetromino)kind,4,i),"四次旋转恢复原形");
            while (m.Move(-1)) { }
            var old = m.Position; Check(!m.Move(-1) && old == m.Position,"边界碰撞阻止越界");
            var softScore = m.Score; Check(m.StepDown(true) && m.Score == softScore+1,"软降得分");
            var before = m.Score; var distance = m.GhostDistance(); m.HardDrop();
            Check(m.Pieces == 1 && m.Score == before + distance*2,"硬降落点、锁定和计分一致");
            m = new TetrisModel(17);
            var board = (int[,])typeof(TetrisModel).GetField("cells",All).GetValue(m);
            var priorInterval = m.FallInterval;
            for (var round = 0; round < 10; round++)
            {
                Array.Clear(board,0,board.Length);
                Set(m,"Current",Tetromino.I); Set(m,"Rotation",1); Set(m,"Position",new Vector2Int(4,19));
                for (var y = 0; y < 4; y++) for (var x = 0; x < 10; x++) if (x != 4) board[x,y] = 2;
                var level = m.Level; var score = m.Score; distance = m.GhostDistance(); m.HardDrop();
                Check(m.LastClear == 4 && m.Score == score + 800L*level + distance*2,"四行消除与等级倍率");
                for (var y = 0; y < 20; y++) for (var x = 0; x < 10; x++)
                    if (board[x,y] != 0) throw new Exception("Row compaction left stale cells.");
                Check(!m.GameOver,"持续消行不会触发胜利或结束");
            }
            Check(m.Lines == 40 && m.Level == 5 && m.FallInterval < priorInterval,"无限等级循环与加速");
            Array.Clear(board,0,board.Length);
            Set(m,"Current",Tetromino.O); Set(m,"Rotation",0); Set(m,"Position",new Vector2Int(4,19));
            board[4,18] = 1; m.Lock(); Check(m.GameOver,"堆顶进入失败状态");
            m.Reset(); Check(!m.GameOver && m.Score == 0 && m.Lines == 0 && m.Level == 1,"重开清空整局状态");
            Debug.Log("TETRIS_MODEL_PASS: " + checks.Count + " assertions");
        }
        public static void RunBatch()
        { BeginChecks(true); }
        public static void RunEditor()
        { BeginChecks(false); }
        private static void BeginChecks(bool batch)
        {
            try
            {
                ModelChecks();
                foreach (var type in new[]{typeof(TetrisMenuView),typeof(TetrisHUDView),typeof(TetrisSettingsView),typeof(TetrisPauseView),typeof(TetrisGameOverView)})
                {
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Res/UI/"+type.Name+".prefab");
                    Check(prefab != null,"窗口预制体存在："+type.Name);
                    Check(prefab.GetComponentsInChildren<Text>(true).Length == 0,"窗口不含旧版 Text："+type.Name);
                    var texts = prefab.GetComponentsInChildren<TMP_Text>(true);
                    Check(texts.Length > 0 && Array.TrueForAll(texts,t => t.font != null && t.font.material != null),"TMP 字体、材质已绑定："+type.Name);
                }
                Directory.CreateDirectory("Docs/Tetris"); File.WriteAllLines("Docs/Tetris/validation.txt",checks);
                var gameAsset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Res/Prefabs/TetrisGame.prefab");
                Check(gameAsset != null && gameAsset.GetComponent<TetrisGame>() != null,"完整游戏入口为 TetrisGame 预制体");
                Check(gameAsset.GetComponentInChildren<UIRoot>(true) != null && gameAsset.GetComponentInChildren<EventSystem>(true) != null,"画布与输入系统都在游戏预制体内");
                Check(EditorBuildSettings.scenes.Length == 1 && EditorBuildSettings.scenes[0].path == "Assets/Scenes/Main.unity","构建入口只有 Main 场景");
                Check(!File.Exists("Assets/Scenes/Tetris.unity"),"不再保留独立 Tetris 场景");
                File.WriteAllLines("Docs/Tetris/validation.txt",checks);
                EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
                Check(UnityEngine.Object.FindObjectOfType<TetrisGame>() == null,"Main 场景未预放游戏实例");
                File.WriteAllLines("Docs/Tetris/validation.txt",checks);
                SetGameSize(750,1334);
                SessionState.SetBool(Batch,batch);
                SessionState.SetBool(Pending,true);
                EditorApplication.EnterPlaymode();
            }
            catch (Exception e) { Debug.LogException(e); if (batch) EditorApplication.Exit(1); }
        }
        private static async UniTaskVoid PlayChecks()
        {
            var batch = SessionState.GetBool(Batch,false);
            var best = PlayerPrefsUtility.GetEncryptedString("Tetris.BestScore");
            var ghostSetting = TetrisPreferences.Ghost;
            var volumeSetting = AudioKit.Settings.SoundVolume.Value;
            var succeeded = false;
            try
            {
                checks.Clear(); checks.AddRange(File.ReadAllLines("Docs/Tetris/validation.txt"));
                await UniTask.WaitUntil(() => TetrisGame.Instance != null && !TetrisGame.Instance.Busy && UIManager.Instance.Get<TetrisMenuView>() != null)
                    .Timeout(TimeSpan.FromSeconds(30));
                var g = TetrisGame.Instance;
                var main = UnityEngine.Object.FindObjectOfType<Main>();
                Check(main.GameRoot == g.gameObject && g.transform.parent == main.transform,"Main 通过资源系统实例化游戏预制体");
                Check(AssetManager.Instance.IsInitialized && AssetManager.Instance.LoadAsset<GameObject>("TetrisGame") != null,"游戏预制体经过 YooAsset 加载并缓存");
                Check(g != null && UIManager.Instance.Get<TetrisMenuView>().State == UIState.Open,"主菜单启动");
                await Capture("01-menu");
                await LightingChecks(g);
                Click<TetrisMenuView>("Settings"); await Wait();
                Check(g.SettingsOpen,"主菜单打开设置");
                var settings = UIManager.Instance.Get<TetrisSettingsView>().GetComponent<PrefabBinder>();
                var ghost = settings.GetObj<Toggle>("Ghost"); ghost.isOn = false;
                Check(!TetrisPreferences.Ghost,"落点开关保存"); ghost.isOn = true;
                settings.GetObj<Slider>("Volume").value = .6f;
                Check(Mathf.Abs(AudioKit.Settings.SoundVolume.Value-.6f)<.001f,"音量设置连接音效系统");
                await Capture("02-settings");
                Click<TetrisSettingsView>("Back"); await Wait();
                Click<TetrisMenuView>("Start"); await Wait();
                Check(g.State == TetrisState.Playing && g.Model.Score == 0,"开始新游戏");
                var left = UIManager.Instance.Get<TetrisHUDView>().GetComponent<PrefabBinder>().GetObj<Button>("Left");
                var pointer = new PointerEventData(EventSystem.current){pointerId=7};
                var startX = g.Model.Position.x;
                ExecuteEvents.Execute(left.gameObject,pointer,ExecuteEvents.pointerDownHandler);
                await UniTask.Delay(280);
                ExecuteEvents.Execute(left.gameObject,pointer,ExecuteEvents.pointerUpHandler);
                Check(g.Model.Position.x <= startX-2,"触屏长按连续移动，松开停止");
                g.Move(1); g.Move(1); g.Move(1);
                // Freeze only gravity for a reproducible screenshot; input is still exercised below.
                for (var i = 0; i < 4; i++) { g.Move(i%2==0 ? -1 : 1); g.Rotate(); g.HardDrop(); }
                Check(g.Model.Pieces == 4,"移动、旋转和落块已连接");
                await Capture("03-game");
                foreach (var graphic in UIManager.Instance.Get<TetrisHUDView>().GetComponentsInChildren<TetrisBoardGraphic>())
                {
                    var mesh = graphic.canvasRenderer.GetMesh();
                    Check(mesh != null && mesh.vertexCount > 0,"棋盘与预览实际生成可见网格");
                }
                Click<TetrisHUDView>("Pause"); await Wait();
                var position = g.Model.Position; var pieces = g.Model.Pieces;
                g.Move(-1); g.Rotate(); g.HardDrop(); await UniTask.Delay(1050);
                Check(g.State == TetrisState.Paused && position == g.Model.Position && pieces == g.Model.Pieces,"暂停同时阻止计时与全部玩法输入");
                await Capture("04-pause");
                Click<TetrisPauseView>("Settings"); await Wait(); Click<TetrisSettingsView>("Back"); await Wait();
                Check(g.State == TetrisState.Paused && !g.SettingsOpen,"从暂停设置返回仍保持暂停");
                Click<TetrisPauseView>("Resume"); await Wait(); Check(g.State == TetrisState.Playing,"继续游戏");
                g.Pause(); await Wait(); Click<TetrisPauseView>("Restart"); await Wait();
                Check(g.Model.Score == 0 && g.Model.Pieces == 0,"暂停重开");
                var fx = UIManager.Instance.Get<TetrisHUDView>().GetComponentInChildren<TetrisBoardEffects>();
                Check(fx != null && fx.sparkleTexture != null && !fx.raycastTarget,"特效已绑定星芒贴图且不拦截点击");
                var board = (int[,])typeof(TetrisModel).GetField("cells",All).GetValue(g.Model);
                Array.Clear(board,0,board.Length);
                Set(g.Model,"Current",Tetromino.I); Set(g.Model,"Rotation",1); Set(g.Model,"Position",new Vector2Int(4,19));
                for(var y=0;y<4;y++) for(var x=0;x<10;x++) if(x!=4) board[x,y]=2;
                g.HardDrop();
                Check(g.Model.LastClear==4 && g.Model.LastClearedRows[0]==0 && g.Model.LastClearedRows[3]==3,"消行特效使用压缩前的原始行坐标");
                await UniTask.DelayFrame(1);
                Check(fx.ActiveParticles>0,"硬降和四行消除实际发射特效");
                await Capture("08-clear-effects");
                g.Pause(); await Wait(); var visualTime=fx.VisualTime;
                await UniTask.Delay(200);
                Check(Mathf.Approximately(visualTime,fx.VisualTime),"暂停时特效时钟停止");
                Click<TetrisPauseView>("Restart"); await Wait();
                Check(fx.ActiveParticles==0,"重开清理旧粒子");
                Array.Clear(board,0,board.Length); Set(g.Model,"Current",Tetromino.O); Set(g.Model,"Rotation",0); Set(g.Model,"Position",new Vector2Int(4,19));
                board[4,18] = 1; g.HardDrop(); await Wait();
                Check(g.State == TetrisState.GameOver && UIManager.Instance.Get<TetrisGameOverView>().State == UIState.Open,"堆顶显示失败窗口");
                await Capture("05-gameover");
                Click<TetrisGameOverView>("Retry"); await Wait(); Check(g.State == TetrisState.Playing && !g.Model.GameOver,"失败后再来一局");
                g.Pause(); await Wait(); Click<TetrisPauseView>("Menu"); await Wait();
                Check(g.State == TetrisState.Menu && TetrisPreferences.BestScore > 0,"返回主菜单与最高分保存");
                SetGameSize(1080,2340); await Wait(); await Capture("06-menu-tall");
                Click<TetrisMenuView>("Start"); await Wait(); await Capture("07-game-tall");
                g.Pause(); await Wait();
                // Actual raycast must hit the popup mask, not the gameplay controls underneath it.
                var hits = new List<RaycastResult>();
                EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=new Vector2(Screen.width*.5f,Screen.height*.08f)},hits);
                Check(hits.Count > 0 && hits[0].gameObject.GetComponentInParent<TetrisPauseView>() != null,"弹窗预制体遮罩拦截背景按钮");
                await UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Main");
                await UniTask.WaitUntil(() => TetrisGame.Instance != null && !TetrisGame.Instance.Busy && UIManager.Instance.Get<TetrisMenuView>() != null)
                    .Timeout(TimeSpan.FromSeconds(30));
                Check(TetrisGame.Instance != g && UIManager.Instance.Get<TetrisMenuView>().State == UIState.Open,"重新加载场景清理旧窗口并回到主菜单");
                Directory.CreateDirectory("Docs/Tetris");
                File.WriteAllLines("Docs/Tetris/validation.txt",checks);
                Debug.Log("TETRIS_PLAY_PASS: navigation, rules, settings, blocking, persistence and portrait screenshots.");
                succeeded = true;
            }
            catch (Exception e) { Debug.LogException(e); }
            finally
            {
                PlayerPrefsUtility.SetEncryptedString("Tetris.BestScore",best);
                TetrisPreferences.Ghost = ghostSetting;
                AudioKit.Settings.SoundVolume.Value = volumeSetting; ArchiveManager.Save();
                if (batch) EditorApplication.Exit(succeeded ? 0 : 1);
                else EditorApplication.isPlaying = false;
            }
        }
        private static async UniTask LightingChecks(TetrisGame game)
        {
            var lighting=game.GetComponent<TetrisLighting>();
            Check(lighting!=null && lighting.source!=null && lighting.source.type==LightType.Directional,"游戏预制体包含可调方向光与 UI 光照桥接");
            var graphics=UIManager.Instance.Get<TetrisMenuView>().GetComponentsInChildren<TetrisBoardGraphic>();
            var originals=new Material[graphics.Length];
            var original=graphics[0].material;
            Check(original!=null && original.shader.name=="GameDemo/UI/Tetris Block Lit" && !ShaderUtil.ShaderHasError(original.shader),"方块受光 Shader 编译与绑定成功");
            var normal=original.GetTexture("_BumpMap");
            Check(normal!=null && ((TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(normal))).textureType==TextureImporterType.NormalMap,"真实法线贴图按 Normal Map 导入");
            var corners=new Vector3[4]; graphics[0].rectTransform.GetWorldCorners(corners);
            var region=new RectInt(Mathf.Max(0,(int)corners[0].x),Mathf.Max(0,(int)corners[0].y),
                Mathf.Min(Screen.width,(int)corners[2].x)-Mathf.Max(0,(int)corners[0].x),
                Mathf.Min(Screen.height,(int)corners[2].y)-Mathf.Max(0,(int)corners[0].y));
            var material=new Material(original);
            var source=lighting.source; var rotation=source.transform.localRotation;
            var intensity=source.intensity; var color=source.color;
            try
            {
                for(var i=0;i<graphics.Length;i++) { originals[i]=graphics[i].material; graphics[i].material=material; }
                source.transform.localRotation=Quaternion.Euler(35,-45,0); source.intensity=1; source.color=Color.white;
                material.SetFloat("_NormalStrength",1); lighting.Apply(); await Capture("09-light-left");
                source.transform.localRotation=Quaternion.Euler(-35,45,0); lighting.Apply(); await Capture("10-light-right");
                var directionDifference=CaptureDifference("09-light-left","10-light-right",region);
                Check(directionDifference>.001f,"旋转实际方向光改变方块明暗与高光，像素差="+directionDifference.ToString("F4"));
                material.SetFloat("_NormalStrength",0); await Capture("11-normal-flat");
                var normalDifference=CaptureDifference("10-light-right","11-normal-flat",region);
                Check(normalDifference>.001f,"同一光照下关闭法线改变晶面渲染，像素差="+normalDifference.ToString("F4"));
                material.SetFloat("_NormalStrength",1); source.intensity=0; lighting.Apply(); await Capture("12-light-off");
                Check(CaptureDifference("10-light-right","12-light-off",region)>.01f,"光强归零时方块只保留环境光");
                Check(CaptureDifference("10-light-right","12-light-off",new RectInt(0,Screen.height-90,Screen.width,70))<.001f,"方块光照不影响标题等普通 UI");
            }
            finally
            {
                source.transform.localRotation=rotation; source.intensity=intensity; source.color=color;
                for(var i=0;i<graphics.Length;i++) if(graphics[i]!=null) graphics[i].material=originals[i];
                UnityEngine.Object.Destroy(material); lighting.Apply();
            }
        }
        private static float CaptureDifference(string a,string b,RectInt region)
        {
            var first=new Texture2D(2,2); var second=new Texture2D(2,2);
            try
            {
                first.LoadImage(File.ReadAllBytes("Docs/Tetris/"+a+".png"));
                second.LoadImage(File.ReadAllBytes("Docs/Tetris/"+b+".png"));
                var p=first.GetPixels32(); var q=second.GetPixels32(); double difference=0;
                for(var y=region.yMin;y<region.yMax;y++) for(var x=region.xMin;x<region.xMax;x++)
                {
                    var i=y*first.width+x;
                    difference+=Math.Abs(p[i].r-q[i].r)+Math.Abs(p[i].g-q[i].g)+Math.Abs(p[i].b-q[i].b);
                }
                return (float)(difference/(region.width*region.height*3.0*255));
            }
            finally { UnityEngine.Object.Destroy(first); UnityEngine.Object.Destroy(second); }
        }
        private static void Click<T>(string name) where T : UIView => UIManager.Instance.Get<T>().GetComponent<PrefabBinder>().GetObj<Button>(name).onClick.Invoke();
        private static async UniTask Wait() { await UniTask.Delay(450); }
        private static void Check(bool condition,string message)
        { if (!condition) throw new Exception("Tetris assertion failed: " + message); checks.Add("PASS " + message); }
        private static void Set(TetrisModel model,string property,object value) => typeof(TetrisModel).GetField("<"+property+">k__BackingField",All).SetValue(model,value);
        private static async UniTask Capture(string name)
        {
            await UniTask.DelayFrame(5); Canvas.ForceUpdateCanvases();
            foreach (var layout in TetrisGame.Instance.uiRoot.GetComponentsInChildren<TetrisLayout>())
            {
                var corners = new Vector3[4]; layout.design.GetWorldCorners(corners);
                Check(corners[0].x >= -1 && corners[0].y >= -1 && corners[2].x <= Screen.width+1 && corners[2].y <= Screen.height+1,
                    "竖屏布局完整位于屏幕内："+name);
            }
            if (!Application.isBatchMode)
            {
                // Capture the actual overlay after presentation, without changing its camera/layout.
                await UniTask.WaitForEndOfFrame(TetrisGame.Instance);
                var screen = ScreenCapture.CaptureScreenshotAsTexture();
                Directory.CreateDirectory("Docs/Tetris"); File.WriteAllBytes("Docs/Tetris/"+name+".png",screen.EncodeToPNG());
                UnityEngine.Object.Destroy(screen); return;
            }
            // Batch validation uses a render target because there is no presented Game View frame.
            var canvas = TetrisGame.Instance.uiRoot.GetComponent<Canvas>(); var camera = Camera.main;
            var texture = new RenderTexture(Screen.width,Screen.height,24); var image = new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            var oldMode = canvas.renderMode; var oldCamera = canvas.worldCamera;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 10;
            camera.targetTexture = texture; await UniTask.DelayFrame(2); Canvas.ForceUpdateCanvases(); camera.Render();
            var oldRT = RenderTexture.active; RenderTexture.active = texture;
            image.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0); image.Apply();
            Directory.CreateDirectory("Docs/Tetris"); File.WriteAllBytes("Docs/Tetris/"+name+".png",image.EncodeToPNG());
            RenderTexture.active = oldRT; camera.targetTexture = null; canvas.renderMode = oldMode; canvas.worldCamera = oldCamera;
            UnityEngine.Object.Destroy(texture); UnityEngine.Object.Destroy(image);
        }
        private static void SetGameSize(int width,int height)
        {
            var a = typeof(Editor).Assembly; var sizesType = a.GetType("UnityEditor.GameViewSizes");
            var singleton = sizesType.BaseType.GetProperty("instance",All).GetValue(null);
            var groupEnum = a.GetType("UnityEditor.GameViewSizeGroupType");
            var group = sizesType.GetMethod("GetGroup",All).Invoke(singleton,new[]{Enum.Parse(groupEnum,"Standalone")});
            var sizeType = a.GetType("UnityEditor.GameViewSize"); var modeType = a.GetType("UnityEditor.GameViewSizeType");
            var size = Activator.CreateInstance(sizeType,All,null,new object[]{Enum.Parse(modeType,"FixedResolution"),width,height,"Tetris Validation"},null);
            var index = (int)group.GetType().GetMethod("GetTotalCount",All).Invoke(group,null);
            group.GetType().GetMethod("AddCustomSize",All).Invoke(group,new[]{size});
            var view = EditorWindow.GetWindow(a.GetType("UnityEditor.GameView"));
            view.GetType().GetProperty("selectedSizeIndex",All).SetValue(view,index); view.Repaint();
        }
    }
}
