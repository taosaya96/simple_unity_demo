using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameDemo
{
    public enum Tetromino { I, O, T, S, Z, J, L }

    public sealed class TetrisModel
    {
        public const int Width = 10, Height = 20, StoredHeight = 22;
        private readonly int[,] cells = new int[Width, StoredHeight];
        private readonly Queue<Tetromino> next = new Queue<Tetromino>();
        private readonly System.Random random;
        private static readonly Vector2Int[][] Shapes =
        {
            new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0) },
            new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) },
            new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1) },
            new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(0,1), new Vector2Int(1,1) },
            new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(-1,1), new Vector2Int(0,1) },
            new[] { new Vector2Int(-1,1), new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0) },
            new[] { new Vector2Int(1,1), new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0) }
        };
        public Tetromino Current { get; private set; }
        public Vector2Int Position { get; private set; }
        public int Rotation { get; private set; }
        public long Score { get; private set; }
        public int Lines { get; private set; }
        public int Level => 1 + Lines / 10;
        public float FallInterval => Mathf.Max(0.065f, 0.85f * Mathf.Pow(0.82f, Level - 1));
        public bool GameOver { get; private set; }
        public int LastClear { get; private set; }
        public int Pieces { get; private set; }
        // Snapshot before row compaction/spawning, consumed synchronously by visual feedback.
        public Vector2Int[] LastLockedCells { get; } = new Vector2Int[4];
        public int[] LastClearedRows { get; } = new int[4];
        public Tetromino LastLockedKind { get; private set; }
        public bool Grounded => !CanPlace(Current, Position + Vector2Int.down, Rotation);
        public TetrisModel(int? seed = null) { random = seed.HasValue ? new System.Random(seed.Value) : new System.Random(); Reset(); }

        public void Reset()
        {
            Array.Clear(cells, 0, cells.Length);
            next.Clear(); Score = 0; Lines = 0; Pieces = 0; LastClear = 0; GameOver = false;
            FillBag(); FillBag(); Spawn();
        }
        private void FillBag()
        {
            var bag = new[] { Tetromino.I, Tetromino.O, Tetromino.T, Tetromino.S, Tetromino.Z, Tetromino.J, Tetromino.L };
            for (var i = bag.Length - 1; i > 0; i--) { var j = random.Next(i + 1); var swap = bag[i]; bag[i] = bag[j]; bag[j] = swap; }
            foreach (var piece in bag) next.Enqueue(piece);
        }
        private void Spawn()
        {
            if (next.Count < 7) FillBag();
            Current = next.Dequeue(); Rotation = 0; Position = new Vector2Int(4, Height - 1);
            if (!CanPlace(Current, Position, Rotation)) GameOver = true;
        }
        public Tetromino Preview(int index) => next.ToArray()[index];
        public int Cell(int x, int y) => cells[x, y];
        public static Vector2Int ShapeCell(Tetromino kind, int rotation, int index)
        {
            var p = Shapes[(int)kind][index];
            if (kind == Tetromino.O) return p;
            for (var i = 0; i < (rotation & 3); i++) p = new Vector2Int(p.y, -p.x);
            return p;
        }
        public bool CanPlace(Tetromino kind, Vector2Int position, int rotation)
        {
            for (var i = 0; i < 4; i++)
            {
                var p = position + ShapeCell(kind, rotation, i);
                if (p.x < 0 || p.x >= Width || p.y < 0 || p.y >= StoredHeight || cells[p.x, p.y] != 0) return false;
            }
            return true;
        }
        public bool Move(int dx)
        {
            if (GameOver || !CanPlace(Current, Position + new Vector2Int(dx, 0), Rotation)) return false;
            Position += new Vector2Int(dx, 0); return true;
        }
        public bool Rotate(int direction = 1)
        {
            if (GameOver || Current == Tetromino.O) return false;
            var rotation = (Rotation + direction + 4) & 3;
            // Gentle wall/floor kicks; no rotation can pass through occupied cells.
            var kicks = new[] { Vector2Int.zero, Vector2Int.left, Vector2Int.right, new Vector2Int(-2,0), new Vector2Int(2,0), Vector2Int.up, new Vector2Int(0,2) };
            foreach (var kick in kicks)
                if (CanPlace(Current, Position + kick, rotation)) { Position += kick; Rotation = rotation; return true; }
            return false;
        }
        public bool StepDown(bool softDrop = false)
        {
            if (GameOver || Grounded) return false;
            Position += Vector2Int.down;
            if (softDrop) Score++;
            return true;
        }
        public int GhostDistance()
        {
            var distance = 0;
            while (CanPlace(Current, Position + Vector2Int.down * (distance + 1), Rotation)) distance++;
            return distance;
        }
        public void HardDrop()
        {
            if (GameOver) return;
            var distance = GhostDistance(); Position += Vector2Int.down * distance; Score += distance * 2L; Lock();
        }
        public void Lock()
        {
            if (GameOver) return;
            if (!Grounded) throw new InvalidOperationException("Cannot lock an airborne piece.");
            LastLockedKind = Current;
            for (var i = 0; i < 4; i++) { var p = Position + ShapeCell(Current, Rotation, i); LastLockedCells[i] = p; cells[p.x, p.y] = (int)Current + 1; }
            var rowCount = 0;
            for (var y = 0; y < StoredHeight; y++)
            {
                var full = true;
                for (var x = 0; x < Width; x++) if (cells[x,y] == 0) { full = false; break; }
                if (full && rowCount < LastClearedRows.Length) LastClearedRows[rowCount++] = y;
            }
            Pieces++;
            var level = Level;
            LastClear = ClearRows();
            Score += new[] { 0, 100, 300, 500, 800 }[LastClear] * (long)level;
            Lines += LastClear;
            for (var y = Height; y < StoredHeight; y++) for (var x = 0; x < Width; x++) if (cells[x,y] != 0) GameOver = true;
            if (!GameOver) Spawn();
        }
        private int ClearRows()
        {
            var cleared = 0;
            for (var y = 0; y < StoredHeight;)
            {
                var full = true;
                for (var x = 0; x < Width; x++) if (cells[x,y] == 0) { full = false; break; }
                if (!full) { y++; continue; }
                cleared++;
                for (var row = y; row < StoredHeight - 1; row++) for (var x = 0; x < Width; x++) cells[x,row] = cells[x,row+1];
                for (var x = 0; x < Width; x++) cells[x,StoredHeight-1] = 0;
            }
            return cleared;
        }
    }
}
