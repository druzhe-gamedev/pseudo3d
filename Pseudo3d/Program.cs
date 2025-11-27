using Pseudo3d.Math;
using Pseudo3d.Game.Map;
using Pseudo3d.Engine;
using Pseudo3d.Engine.Components.Impl;
using Pseudo3d.Game.Weapon;

namespace Pseudo3d
{
    class Program
    {
        static void Main(string[] args)
        {
            Render.Render render = new Render.Render(270, 110);
            Map map = new Map(render);
            Gun gun = new Gun(render);
            Camera camera = new Camera(map, render);
            MovementComponent movement = camera.AddComponent<MovementComponent>(
                new MovementComponent(camera, 0.045f, 0.25f, map)
            );
            
            camera.Transform.Position = new Vector2(3, 3);
            string label = "w, s - движение; a, d - повороты";

            FpsDebugger fps = new FpsDebugger(render);
            render.Init();

            while (true)
            {
                render.DrawFloorAndSky();
                camera.Look();
                map.SetPlayer(camera.Transform.Position.ToVector2Int());
                fps.Debug();
                map.Draw();
                gun.Draw();
                render.Draw(label, new Vector2Int(render.Width / 2 - label.Length / 2, 0));
                
                render.DrawScreen();
                Time.Update();
                movement.Process();
                map.Update();
            }
        }
    }
}
