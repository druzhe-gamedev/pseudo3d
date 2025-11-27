using System;
using System.Collections.Generic;
using System.Text;
using Pseudo3d.Math;

namespace Pseudo3d.Render
{
    enum SpriteType
    {
        Solid,
        Transparent
    }

    class Sprite
    {
        public char[,] Texture { get; set; }
        public Vector2Int Size { get; private set; }
        public SpriteType Type { get; private set; }

        public Sprite(char[,] texture, SpriteType type)
        {
            Texture = texture;
            Size = new Vector2Int(texture.GetLength(1), texture.GetLength(0));
            Type = type;
        }
    }
}
