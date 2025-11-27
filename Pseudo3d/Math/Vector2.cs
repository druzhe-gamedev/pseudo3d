using System;

namespace Pseudo3d.Math
{
    class Vector2
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Magnitude => MathF.Sqrt((float)(X * X + Y * Y));

        public Vector2(double x, double y)
        {
            X = x;
            Y = y;
        }

        public static Vector2 operator +(Vector2 lhs, Vector2 rhs) => new Vector2(lhs.X + rhs.X, lhs.Y + rhs.Y);
        public static Vector2 operator -(Vector2 lhs, Vector2 rhs) => new Vector2(lhs.X - rhs.X, lhs.Y - rhs.Y);
        public static Vector2 operator *(Vector2 lhs, Vector2 rhs) => new Vector2(lhs.X * rhs.X, lhs.Y * rhs.Y);
        public static Vector2 operator /(Vector2 lhs, Vector2 rhs) => new Vector2(lhs.X / rhs.X, lhs.Y / rhs.Y);   
    }

    static class Vector2Extensions
    {
        public static Vector2Int ToVector2Int(this Vector2 v) => new Vector2Int((int)v.X, (int)v.Y);
        public static Vector2 Normalized(this Vector2 v) => new Vector2(v.X / v.Magnitude, v.Y / v.Magnitude);
    }
}
