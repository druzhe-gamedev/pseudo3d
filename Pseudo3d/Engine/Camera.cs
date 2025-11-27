using Pseudo3d.Math;
using Pseudo3d.Game.Map;
using System;
using Pseudo3d.Render;

namespace Pseudo3d.Engine
{
     class Camera : Gameobject
     {
         private float _fov = MathF.PI / 2;
         private readonly Map _map;
         private readonly Render.Render _render;
         private readonly int _depth = 47;
         public Camera(Map map, Render.Render render)
         {
             _map = map;
             _render = render;
         }

         public void Look()
         {
             for (float ray = 0; ray < _render.Width; ray += 0.5f)
             {
                float rayAngle = Transform.RotataionZ + _fov / 2 - ray * _fov / _render.Width;
                 Vector2 rayVector = new Vector2(MathF.Sin(rayAngle), MathF.Cos(rayAngle));
                 float distance = 0;

                 while (distance < _depth)
                 {
                     distance += 0.5f;

                     Vector2 vector = new Vector2(
                         Transform.Position.X + rayVector.X * distance,
                         Transform.Position.Y + rayVector.Y * distance
                     );

                     Vector2Int vectorInt = vector.ToVector2Int();

                     if (!_map.TryGetTile(vectorInt, out char ch))
                         break;

                     _map.DrawPoint(vectorInt);

                     if(ch == '#')
                     {
                         DrawWall((int)ray, (vector - Transform.Position).Normalized(), new Vector2(MathF.Sin(Transform.RotataionZ), MathF.Cos(Transform.RotataionZ)), distance);
                         break;
                     }
                 }
             }
         }

         private float DegToRad(double deg) => (float)(deg * MathF.PI / 180);

         private void DrawWall(int ray, Vector2 rayDirection, Vector2 cameraDirection, double distance)
         {
             float maxHeight = _render.Height / 20f;

             float cosAngle = (float)(rayDirection.X * cameraDirection.X + rayDirection.Y * cameraDirection.Y);
             int ceiling = (int)(maxHeight * (_depth / distance));
             char ch = Palette.Get(distance / _depth);

             _render.DrawVertical(ch, (int)(ray), (int)(ceiling));
         }
     }
}
