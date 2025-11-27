using System;
using Pseudo3d.Game.Map;
using Pseudo3d.Math;

namespace Pseudo3d.Engine.Components.Impl
{
    class MovementComponent : Component
    {
        private readonly float _rotationSpeed;
        private readonly float _movementSpeed;
        private readonly Map _map;

        public MovementComponent(Gameobject gameobject, float rotationSpeed, float movementSpeed, Map map) : base(gameobject)
        {
            _rotationSpeed = rotationSpeed;
            _movementSpeed = movementSpeed;
            _map = map;
        }

        public void Process()
        {
            if (Console.KeyAvailable)
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.A:
                        Gameobject.Transform.RotataionZ += _rotationSpeed;
                        break;
                    case ConsoleKey.D:
                        Gameobject.Transform.RotataionZ -= _rotationSpeed;
                        break;
                    case ConsoleKey.W:
                        ProcessPosition(1, Gameobject.Transform.RotataionZ);
                        break;
                    case ConsoleKey.S:
                        ProcessPosition(-1, Gameobject.Transform.RotataionZ);
                        break;
                }
            }
        }

        private void ProcessPosition(int sign, float rotationZ)
        {
            float xFactor = MathF.Sin(rotationZ);
            float yFactor = MathF.Cos(rotationZ);
            double additionX = sign * xFactor * _movementSpeed;
            double additionY = sign * yFactor * _movementSpeed;
            Vector2 currentPosition = Gameobject.Transform.Position;
            Vector2 tilePosition = new Vector2(currentPosition.X + additionX, currentPosition.Y + additionY);

            if (!_map.TryGetTile(tilePosition.ToVector2Int(), out char tile))
                return;
            
            if (tile == '#')
                return;
            
            Gameobject.Transform.Position.X += additionX;
            Gameobject.Transform.Position.Y += additionY;
        }
    }
}
