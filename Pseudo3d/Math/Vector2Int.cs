namespace Pseudo3d.Math
{
    class Vector2Int
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Vector2Int(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static Vector2Int operator +(Vector2Int lhs, Vector2Int rhs) => new Vector2Int(lhs.X + rhs.X, lhs.Y + rhs.Y);
        public static Vector2Int operator -(Vector2Int lhs, Vector2Int rhs) => new Vector2Int(lhs.X - rhs.X, lhs.Y - rhs.Y);
        public static Vector2Int operator *(Vector2Int lhs, Vector2Int rhs) => new Vector2Int(lhs.X * rhs.X, lhs.Y * rhs.Y);
        public static Vector2Int operator /(Vector2Int lhs, Vector2Int rhs) => new Vector2Int(lhs.X / rhs.X, lhs.Y / rhs.Y);

    }
}
