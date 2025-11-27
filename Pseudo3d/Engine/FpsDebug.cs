using Pseudo3d.Math;
using Pseudo3d.Render;

namespace Pseudo3d.Engine
{
    class FpsDebugger
    {
        private readonly Render.Render _render;

        public FpsDebugger(Render.Render render) => _render = render;

        public void Debug()
        {
            int fps = (int)System.Math.Floor(1 / (Time.DeltaTimeMs / 1000));
            char[] fpsLabel = fps.ToString().ToCharArray();

            Vector2Int fpsPosition = new Vector2Int(0, 0);

            for (int i = 0; i < fpsLabel.Length; i++)
            {
                int digit = int.Parse(fpsLabel[i].ToString());

                _render.Draw(new Sprite(Alphabet.Numbers[digit], SpriteType.Transparent), fpsPosition);
                fpsPosition.X += Alphabet.LetterSize.X + 1;
            }
        }
    }
}
