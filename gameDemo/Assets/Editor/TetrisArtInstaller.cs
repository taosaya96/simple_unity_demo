using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace GameDemo
{
    /// <summary>Original deterministic geometric artwork. Re-running preserves existing prefab GUIDs.</summary>
    public static class TetrisArtInstaller
    {
        private const string Root = "Assets/Game/Res/";
        public static string Apply()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop play mode before installing artwork.");
            Directory.CreateDirectory(Root+"Textures");
            Directory.CreateDirectory(Root+"Sprites");
            CreateBlockTextures();
            Texture("Textures/TetrisStarGlow.png",128,128,(x,y) =>
            {
                var p = new Vector2(x-.5f,y-.5f)*2;
                var core = Mathf.Exp(-p.sqrMagnitude*20);
                var rays = Mathf.Pow(Mathf.Max(0,1-Mathf.Abs(p.x)),10)*Mathf.Pow(Mathf.Max(0,1-Mathf.Abs(p.y)),2)
                    + Mathf.Pow(Mathf.Max(0,1-Mathf.Abs(p.y)),10)*Mathf.Pow(Mathf.Max(0,1-Mathf.Abs(p.x)),2);
                return new Color(1,1,1,Mathf.Clamp01(core+rays*.45f));
            },false);
            Texture("Sprites/TetrisAuroraBackground.png",512,1024,(x,y) =>
            {
                var c = new Color(.045f,.068f,.115f);
                var a = Mathf.Exp(-((x-.05f)*(x-.05f)*7+(y-.9f)*(y-.9f)*18));
                var b = Mathf.Exp(-((x-.95f)*(x-.95f)*8+(y-.12f)*(y-.12f)*16));
                c += new Color(.015f,.105f,.105f)*a + new Color(.065f,.035f,.12f)*b;
                var line = Mathf.Abs(Mathf.Repeat(x*9+y*4,1)-.5f);
                c += new Color(.01f,.018f,.025f)*Mathf.Pow(Mathf.Clamp01(1-line*40),2)*Mathf.Pow(Mathf.Abs(x-.5f)*2,3);
                return c;
            },true);
            Texture("Sprites/TetrisGlassPanel.png",128,128,(x,y) =>
            {
                var p = new Vector2(Mathf.Abs(x-.5f),Mathf.Abs(y-.5f));
                var q = p-new Vector2(.38f,.38f);
                var distance = new Vector2(Mathf.Max(q.x,0),Mathf.Max(q.y,0)).magnitude+Mathf.Min(Mathf.Max(q.x,q.y),0)-.1f;
                if (distance > 0) return Color.clear;
                var rim = Mathf.Clamp01(1+distance*50);
                var c = Color.Lerp(new Color(.75f,.82f,.9f),Color.white,rim*.75f);
                c.a = Mathf.Clamp01(-distance*128); return c;
            },true, new Vector4(20,20,20,20));
            AssetDatabase.Refresh();
            var tile = AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Textures/TetrisCrystalTile.png");
            var star = AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Textures/TetrisStarGlow.png");
            var background = AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Sprites/TetrisAuroraBackground.png");
            var panel = AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Sprites/TetrisGlassPanel.png");
            foreach (var view in new[]{"TetrisMenuView","TetrisHUDView","TetrisSettingsView","TetrisPauseView","TetrisGameOverView"})
            {
                var path = Root+"UI/"+view+".prefab";
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var content = root.transform.Find("Content");
                    if (content == null) throw new InvalidOperationException(view+" is missing Content.");
                    if (view == "TetrisMenuView" || view == "TetrisHUDView")
                    {
                        var existing = content.Find("ArtBackground");
                        var go = existing != null ? existing.gameObject : new GameObject("ArtBackground",typeof(RectTransform),typeof(Image));
                        var rt = (RectTransform)go.transform; rt.SetParent(content,false); rt.SetAsFirstSibling();
                        rt.anchorMin=Vector2.zero; rt.anchorMax=Vector2.one; rt.offsetMin=rt.offsetMax=Vector2.zero;
                        var image=go.GetComponent<Image>(); image.sprite=background; image.color=Color.white; image.raycastTarget=false;
                    }
                    foreach (var graphic in root.GetComponentsInChildren<TetrisBoardGraphic>(true))
                    {
                        graphic.blockTexture=tile; graphic.raycastTarget=false;
                        if (view != "TetrisHUDView" || graphic.preview || graphic.decorative) continue;
                        var existing=graphic.transform.Find("BoardEffects");
                        var go=existing!=null ? existing.gameObject : new GameObject("BoardEffects",typeof(RectTransform),typeof(TetrisBoardEffects));
                        var rt=(RectTransform)go.transform; rt.SetParent(graphic.transform,false);
                        rt.anchorMin=Vector2.zero; rt.anchorMax=Vector2.one; rt.offsetMin=rt.offsetMax=Vector2.zero;
                        var fx=go.GetComponent<TetrisBoardEffects>(); fx.sparkleTexture=star; fx.raycastTarget=false;
                    }
                    foreach(var button in root.GetComponentsInChildren<Button>(true))
                    {
                        var image=button.targetGraphic as Image;
                        if (image == null) continue;
                        image.sprite=panel; image.type=Image.Type.Sliced; image.pixelsPerUnitMultiplier=.35f;
                    }
                    PrefabUtility.SaveAsPrefabAsset(root,path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            AssetDatabase.SaveAssets();
            ApplyLighting();
            return "TETRIS_ART_INSTALLED: 5 original PNG assets, lit material, UI prefabs and game light updated; MASK, bindings and Main preserved.";
        }
        public static string ApplyLighting()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop play mode before installing lighting.");
            Directory.CreateDirectory(Root+"Textures"); Directory.CreateDirectory(Root+"Materials");
            CreateBlockTextures();
            var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Game/Shaders/TetrisBlockLit.shader");
            if(shader == null || ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Block lighting shader missing or failed compilation.");
            var path=Root+"Materials/TetrisBlockLit.mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(material == null)
            {
                material=new Material(shader);
                material.SetFloat("_NormalStrength",1); material.SetFloat("_Glossiness",.65f); material.SetFloat("_SpecularStrength",.3f);
                AssetDatabase.CreateAsset(material,path);
            }
            material.shader=shader;
            var tile=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Textures/TetrisCrystalTile.png");
            material.SetTexture("_MainTex",tile);
            material.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Textures/TetrisCrystalNormal.png"));
            EditorUtility.SetDirty(material);
            foreach(var view in new[]{"TetrisMenuView","TetrisHUDView"})
            {
                var prefabPath=Root+"UI/"+view+".prefab";
                var root=PrefabUtility.LoadPrefabContents(prefabPath);
                try
                {
                    foreach(var graphic in root.GetComponentsInChildren<TetrisBoardGraphic>(true))
                    { graphic.blockTexture=tile; graphic.material=material; graphic.raycastTarget=false; }
                    PrefabUtility.SaveAsPrefabAsset(root,prefabPath);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            var gamePath=Root+"Prefabs/TetrisGame.prefab";
            var game=PrefabUtility.LoadPrefabContents(gamePath);
            try
            {
                var canvas=game.GetComponentInChildren<Canvas>(true);
                canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
                var driver=game.GetComponent<TetrisLighting>();
                if(driver==null) driver=game.AddComponent<TetrisLighting>();
                var existing=game.transform.Find("BlockLight");
                var light=existing!=null ? existing.GetComponent<Light>() : null;
                if(existing==null)
                {
                    var go=new GameObject("BlockLight",typeof(Light)); go.transform.SetParent(game.transform,false);
                    go.transform.localRotation=Quaternion.Euler(35,-35,0);
                    light=go.GetComponent<Light>(); light.type=LightType.Directional; light.intensity=1;
                    light.color=new Color(1,.96f,.9f); light.shadows=LightShadows.None;
                }
                if(light==null || light.type!=LightType.Directional) throw new InvalidOperationException("BlockLight must be a directional Light.");
                driver.source=light; driver.targetCanvas=canvas;
                PrefabUtility.SaveAsPrefabAsset(game,gamePath);
            }
            finally { PrefabUtility.UnloadPrefabContents(game); }
            AssetDatabase.SaveAssets();
            return "TETRIS_LIGHTING_INSTALLED: normal-map texture, lit material, menu/HUD bindings and prefab directional Light.";
        }
        private static float BlockHeight(float x,float y)
        {
            var edge=Mathf.Min(Mathf.Min(x,1-x),Mathf.Min(y,1-y));
            return .11f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.035f,.20f,edge));
        }
        private static void CreateBlockTextures()
        {
            // Albedo has no directional highlights; bevel lighting comes from the normal map.
            Texture("Textures/TetrisCrystalTile.png",128,128,(x,y) =>
            {
                var edge=Mathf.Min(Mathf.Min(x,1-x),Mathf.Min(y,1-y));
                var value=edge<.025f ? .32f : edge<.045f ? .7f : 1;
                return new Color(value,value,value,1);
            },false);
            Texture("Textures/TetrisCrystalNormal.png",128,128,(x,y) =>
            {
                const float step=1f/128;
                var dx=(BlockHeight(x+step,y)-BlockHeight(x-step,y))/(2*step);
                var dy=(BlockHeight(x,y+step)-BlockHeight(x,y-step))/(2*step);
                var n=new Vector3(-dx,-dy,1).normalized;
                return new Color(n.x*.5f+.5f,n.y*.5f+.5f,n.z*.5f+.5f,1);
            },false,normal:true);
        }
        private static void Texture(string path,int width,int height,Func<float,float,Color> pixel,bool sprite,Vector4 border=default,bool normal=false)
        {
            var texture=new Texture2D(width,height,TextureFormat.RGBA32,false);
            try
            {
                var pixels=new Color[width*height];
                for(var y=0;y<height;y++) for(var x=0;x<width;x++) pixels[y*width+x]=pixel((x+.5f)/width,(y+.5f)/height);
                texture.SetPixels(pixels); texture.Apply(); File.WriteAllBytes(Root+path,texture.EncodeToPNG());
            }
            finally { UnityEngine.Object.DestroyImmediate(texture); }
            AssetDatabase.ImportAsset(Root+path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(Root+path);
            importer.textureType=normal ? TextureImporterType.NormalMap : sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
            importer.spriteImportMode=SpriteImportMode.Single; importer.spriteBorder=border;
            importer.alphaIsTransparency=!normal; importer.sRGBTexture=!normal; importer.mipmapEnabled=false; importer.wrapMode=TextureWrapMode.Clamp;
            if(normal) importer.convertToNormalmap=false;
            importer.filterMode=FilterMode.Bilinear; importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.maxTextureSize=1024; importer.SaveAndReimport();
        }
    }
}
