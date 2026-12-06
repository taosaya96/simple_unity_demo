using UnityEngine;

namespace GameDemo
{
    /// <summary>Bridges the game's directional Light to its screen-space UI shader.</summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class TetrisLighting : MonoBehaviour
    {
        public Light source;
        public Canvas targetCanvas;
        [Range(0,1)] public float ambient = .38f;
        private static readonly int DirectionId = Shader.PropertyToID("_TetrisUILightDirection");
        private static readonly int ColorId = Shader.PropertyToID("_TetrisUILightColor");
        private static readonly int AmbientId = Shader.PropertyToID("_TetrisUIAmbient");
        private void OnEnable() { Canvas.willRenderCanvases += Apply; Apply(); }
        private void OnDisable()
        {
            Canvas.willRenderCanvases -= Apply;
            Shader.SetGlobalVector(ColorId,Vector4.zero);
        }
        public void Apply()
        {
            if (targetCanvas == null) return;
            targetCanvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
            var direction = source != null ? -source.transform.forward : new Vector3(-.4f,.5f,-.8f).normalized;
            var t = targetCanvas.transform;
            var local = new Vector3(Vector3.Dot(direction,t.right),Vector3.Dot(direction,t.up),-Vector3.Dot(direction,t.forward));
            Shader.SetGlobalVector(DirectionId,local.normalized);
            var c = source != null ? source.color : Color.white;
            if (QualitySettings.activeColorSpace == ColorSpace.Linear) c = c.linear;
            var intensity = source != null && source.isActiveAndEnabled && source.type == LightType.Directional ? source.intensity : 0;
            Shader.SetGlobalVector(ColorId,new Vector4(c.r*intensity,c.g*intensity,c.b*intensity,1));
            Shader.SetGlobalFloat(AmbientId,ambient);
        }
    }
}
