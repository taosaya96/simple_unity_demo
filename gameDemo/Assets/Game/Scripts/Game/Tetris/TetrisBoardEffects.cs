using UnityEngine;
using UnityEngine.UI;

namespace GameDemo
{
    /// <summary>Bounded, allocation-free UI particles. Coordinates follow the board, never the input or window root.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TetrisBoardEffects : MaskableGraphic
    {
        public Texture2D sparkleTexture;
        public override Texture mainTexture => sparkleTexture != null ? sparkleTexture : base.mainTexture;
        private struct Particle
        {
            public Vector2 position, velocity, size;
            public Color color;
            public float age, life;
            public bool streak;
        }
        private readonly Particle[] particles = new Particle[192];
        private int cursor;
        private TetrisGame owner;
        public int ActiveParticles { get; private set; }
        public float VisualTime { get; private set; }
        protected override void OnEnable()
        {
            base.OnEnable(); raycastTarget = false;
            owner = TetrisGame.Instance;
            if (owner != null) owner.PieceLocked += EmitLock;
        }
        protected override void OnDisable()
        {
            if (owner != null) owner.PieceLocked -= EmitLock;
            owner = null; Clear(); base.OnDisable();
        }
        public void Clear()
        {
            System.Array.Clear(particles,0,particles.Length); ActiveParticles = 0; SetVerticesDirty();
        }
        private void EmitLock(int dropDistance)
        {
            var m = owner.Model;
            var cell = rectTransform.rect.width / TetrisModel.Width;
            var origin = rectTransform.rect.min;
            var color = TetrisBoardGraphic.Palette[(int)m.LastLockedKind];
            foreach (var p in m.LastLockedCells)
            {
                if (p.y >= TetrisModel.Height) continue;
                var center = origin + ((Vector2)p + Vector2.one * .5f) * cell;
                Add(center,Vector2.zero,Vector2.one * cell * 1.5f,color,.24f,false);
                for (var i = 0; i < 5; i++)
                {
                    var angle = (i * 72 + p.x * 17) * Mathf.Deg2Rad;
                    Add(center,new Vector2(Mathf.Cos(angle)*130,70+Mathf.Sin(angle)*130),Vector2.one*18,color,.38f+i*.025f,false);
                }
                if (dropDistance > 0)
                {
                    var height = Mathf.Min(dropDistance,10) * cell;
                    Add(center + Vector2.up * height*.5f,Vector2.zero,new Vector2(cell*.65f,height),color,.18f,true);
                }
            }
            for (var row = 0; row < m.LastClear; row++)
            {
                var y = m.LastClearedRows[row];
                if (y >= TetrisModel.Height) continue;
                var center = origin + new Vector2(rectTransform.rect.width*.5f,(y+.5f)*cell);
                Add(center,Vector2.zero,new Vector2(rectTransform.rect.width,cell*.65f),Color.white,.3f,true);
                for (var x = 0; x < TetrisModel.Width; x++)
                {
                    var p = origin + new Vector2((x+.5f)*cell,(y+.5f)*cell);
                    Add(p,new Vector2((x-4.5f)*35,100+(x%3)*35),Vector2.one*32,
                        TetrisBoardGraphic.Palette[x%7],.55f+(x%3)*.06f,false);
                }
            }
            SetVerticesDirty();
        }
        private void Add(Vector2 p,Vector2 v,Vector2 size,Color c,float life,bool streak)
        {
            particles[cursor] = new Particle { position=p,velocity=v,size=size,color=c,life=life,streak=streak };
            cursor = (cursor+1)%particles.Length;
        }
        private void Update()
        {
            if (owner == null || !owner.CanControl) return;
            var dt = Time.unscaledDeltaTime; VisualTime += dt; ActiveParticles = 0;
            for (var i=0;i<particles.Length;i++)
            {
                ref var p = ref particles[i];
                if (p.life <= 0 || p.age >= p.life) continue;
                p.age += dt; p.position += p.velocity*dt;
                if (!p.streak) p.velocity += Vector2.down*260*dt;
                ActiveParticles++;
            }
            SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            foreach (var p in particles)
            {
                if (p.life <= 0 || p.age >= p.life) continue;
                var t = p.age/p.life;
                var size = p.size*(p.streak ? 1 : 1-.6f*t);
                var r = new Rect(p.position-size*.5f,size);
                var c = p.color; c.a *= (1-t)*(1-t)*(p.streak ? .65f : .9f);
                var n = vh.currentVertCount;
                vh.AddVert(new Vector3(r.xMin,r.yMin),c,new Vector2(0,0));
                vh.AddVert(new Vector3(r.xMin,r.yMax),c,new Vector2(0,1));
                vh.AddVert(new Vector3(r.xMax,r.yMax),c,new Vector2(1,1));
                vh.AddVert(new Vector3(r.xMax,r.yMin),c,new Vector2(1,0));
                vh.AddTriangle(n,n+1,n+2); vh.AddTriangle(n,n+2,n+3);
            }
        }
    }
}
