using System;

namespace Pseudo3d.Engine
{
    class Time
    {
        public static double DeltaTimeMs = 1;
        public static DateTime LastUpdate = DateTime.Now;

        public static void Update()
        {
            DeltaTimeMs = (DateTime.Now - LastUpdate).TotalMilliseconds;
            LastUpdate = DateTime.Now;
        }
    }
}
