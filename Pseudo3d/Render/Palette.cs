namespace Pseudo3d.Render
{
    class Palette
    {
        public static readonly char[] GrayScale = new char[] { '█', '@', '#', '*', '+', ':', '-', '.', ' ' };

        public static char Get(double amount)
        {
            if (amount < 0 || amount > 1)
                return ' ';

            int index = (int)(GrayScale.Length * amount);

            if (index >= GrayScale.Length)
                return ' ';

            return GrayScale[index];
        }
    }
}
