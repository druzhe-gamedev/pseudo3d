using System;
using Pseudo3d.Math;

namespace Pseudo3d.Render
{
    class Render
    {
        public int Width { get; }
        public int Height { get; }
        private char[] _screen;

        public Render(int width, int height)
        {
            Width = width;
            Height = height;
            _screen = new char[Width * Height];
        }

        public void Init()
        {
            Console.CursorVisible = false;
            Console.SetWindowSize(Width, Height);
            Console.SetBufferSize(Width, Height);
            Array.Fill(_screen, '.');
        }

        public void Draw(Sprite sprite, Vector2Int position, bool fromRight = false)
        {
            int offsetX = position.X;
            int offsetY = position.Y;

            if (fromRight)
                offsetX = Width - offsetX - sprite.Size.X;

            for(int x = 0; x < sprite.Size.X; x++)
                for(int y = 0; y < sprite.Size.Y; y++)
                {
                    int currentX = x + offsetX;
                    int currentY = y + offsetY;

                    char symbol = sprite.Texture[y, x];
                    if (IsOutOfBounds(currentX, currentY) || sprite.Type == SpriteType.Transparent && symbol == ' ')
                        continue;

                    _screen[currentX + currentY * Width] = symbol; 
                }
        }

        public void Draw(string label, Vector2Int position)
        {
            for (int x = 0; x < label.Length; x++)
            {
                int currentX = x + position.X; 

                if (IsOutOfBounds(currentX, position.Y))
                    continue;

                _screen[currentX + position.Y * Width] = label[x];
            }
        }

        public void DrawVertical(char symbol, int x, int height)
        {
            int yOffset = Height / 2 - height / 2;

            for (int y = yOffset; y < yOffset + height; y++)
            {
                if (IsOutOfBounds(x, y))
                    continue;

                _screen[x + (y) * Width] = symbol;
            }
        }

        public void DrawFloorAndSky()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                {
                    if (y > Height / 2)
                        _screen[x + y * Width] = '░';
                }
        }

        public void DrawScreen()
        {
            Console.SetCursorPosition(0, 0);
            Console.Write("\u001b[38;5;183m");
            
            Console.Write(_screen);
            Array.Fill(_screen, ' ');
        }

        private bool IsOutOfBounds(int x, int y) => x < 0 || y < 0 || x >= Width || y >= Height;
    }
}
