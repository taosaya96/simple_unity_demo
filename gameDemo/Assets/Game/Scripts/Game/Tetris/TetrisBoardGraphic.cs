using UnityEngine;
using UnityEngine.UI;

namespace GameDemo
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TetrisBoardGraphic : MaskableGraphic
    {
        public bool preview;
        public int previewIndex;
        public bool decorative;
        public Tetromino decoration;
        public Texture2D blockTexture;
        public override Texture mainTexture => blockTexture != null ? blockTexture : base.mainTexture;
        public static readonly Color[] Palette =
        {
            new Color32(83,206,226,255), new Color32(245,202,87,255), new Color32(178,141,241,255),
            new Color32(100,215,175,255), new Color32(244,125,141,255), new Color32(106,158,242,255), new Color32(245,168,100,255)
        };
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); var r = rectTransform.rect;
            var game = Application.isPlaying ? TetrisGame.Instance : null;
            var model = game != null ? game.Model : null;
            if (preview || decorative)
            {
                var kind = decorative ? decoration : model != null ? model.Preview(previewIndex) : (Tetromino)previewIndex;
                var min = new Vector2(99,99); var max = new Vector2(-99,-99);
                for (var i = 0; i < 4; i++) { var p = TetrisModel.ShapeCell(kind,0,i); min = Vector2.Min(min,p); max = Vector2.Max(max,p); }
                var size = Mathf.Min(r.width / 4.5f,r.height / 3f);
                var origin = r.center - (max + min + Vector2.one) * .5f * size;
                for (var i = 0; i < 4; i++) { var p = TetrisModel.ShapeCell(kind,0,i); Block(vh,origin+(Vector2)p*size,size,Palette[(int)kind],false); }
                return;
            }
            var cell = r.width / TetrisModel.Width;
            for (var y = 0; y < TetrisModel.Height; y++) for (var x = 0; x < TetrisModel.Width; x++)
            {
                var origin = r.min + new Vector2(x,y) * cell;
                Quad(vh,new Rect(origin+Vector2.one,Vector2.one*(cell-2)),new Color32(24,34,52,255));
                if (model != null && model.Cell(x,y) > 0) Block(vh,origin,cell,Palette[model.Cell(x,y)-1],false);
            }
            if (model == null || model.GameOver) return;
            if (TetrisPreferences.Ghost) DrawPiece(vh,model,r.min,cell,model.Position+Vector2Int.down*model.GhostDistance(),true);
            DrawPiece(vh,model,r.min,cell,model.Position,false);
        }
        private void DrawPiece(VertexHelper vh,TetrisModel model,Vector2 origin,float size,Vector2Int position,bool ghost)
        {
            for (var i = 0; i < 4; i++)
            {
                var p = position + TetrisModel.ShapeCell(model.Current,model.Rotation,i);
                if (p.y >= 0 && p.y < TetrisModel.Height) Block(vh,origin+(Vector2)p*size,size,Palette[(int)model.Current],ghost);
            }
        }
        private void Block(VertexHelper vh,Vector2 p,float size,Color color,bool ghost)
        {
            var r = new Rect(p+Vector2.one*2,Vector2.one*(size-4));
            if (ghost)
            {
                color.a = .45f;
                Quad(vh,new Rect(r.x,r.y,r.width,2),color); Quad(vh,new Rect(r.x,r.yMax-2,r.width,2),color);
                Quad(vh,new Rect(r.x,r.y,2,r.height),color); Quad(vh,new Rect(r.xMax-2,r.y,2,r.height),color); return;
            }
            if (blockTexture != null)
            {
                var index = vh.currentVertCount;
                LitVertex(vh,new Vector3(r.xMin,r.yMin),color,new Vector2(0,0));
                LitVertex(vh,new Vector3(r.xMin,r.yMax),color,new Vector2(0,1));
                LitVertex(vh,new Vector3(r.xMax,r.yMax),color,new Vector2(1,1));
                LitVertex(vh,new Vector3(r.xMax,r.yMin),color,new Vector2(1,0));
                vh.AddTriangle(index,index+1,index+2); vh.AddTriangle(index,index+2,index+3);
                return;
            }
            Quad(vh,r,color);
            Quad(vh,new Rect(r.x+3,r.yMax-5,r.width-6,2),Color.Lerp(color,Color.white,.38f));
            Quad(vh,new Rect(r.x,r.y,r.width,3),Color.Lerp(color,Color.black,.2f));
        }
        private static void LitVertex(VertexHelper vh,Vector3 position,Color color,Vector2 uv)
        {
            var vertex = UIVertex.simpleVert;
            vertex.position = position; vertex.color = color; vertex.uv0 = uv;
            vertex.uv1 = new Vector4(1,0,0,0); // Only solid blocks receive light.
            vh.AddVert(vertex);
        }
        private static void Quad(VertexHelper vh,Rect r,Color color)
        {
            var index = vh.currentVertCount;
            // Highlight texel is opaque white, so grid and ghost outlines remain flat.
            var uv = new Vector2(.5f,.86f);
            vh.AddVert(new Vector3(r.xMin,r.yMin),color,uv); vh.AddVert(new Vector3(r.xMin,r.yMax),color,uv);
            vh.AddVert(new Vector3(r.xMax,r.yMax),color,uv); vh.AddVert(new Vector3(r.xMax,r.yMin),color,uv);
            vh.AddTriangle(index,index+1,index+2); vh.AddTriangle(index,index+2,index+3);
        }
    }
}
