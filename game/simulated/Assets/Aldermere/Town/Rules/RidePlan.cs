using System;

namespace Aldermere.Town
{
    // Sample absolute elapsed time so a missed frame cannot add extra driving or a second night.
    public sealed class RidePlan
    {
        public const int Seconds = 10;
        public readonly double Hours;
        readonly double shift, cycle, speed, length;
        public RidePlan(double metres, double kmh=6, double driveHours=9, double restHours=10)
        {
            if (metres<=0 || kmh<=0 || driveHours<=0 || restHours<0) throw new ArgumentOutOfRangeException();
            length=metres; speed=kmh*1000; shift=driveHours; cycle=shift+restHours;
            double driving=metres/speed;
            Hours=driving+(Math.Ceiling(driving/shift)-1)*restHours;
        }
        public double Sample(double seconds, out double metres, out double rest)
        {
            if(seconds>=Seconds) { metres=length; rest=0; return Hours; }
            double elapsed=Hours*Math.Max(0,seconds)/Seconds;
            double shifts=Math.Floor(elapsed/cycle), part=elapsed-shifts*cycle;
            rest=part>=shift ? cycle-part : 0;
            metres=Math.Min(length,(shifts*shift+Math.Min(part,shift))*speed);
            return elapsed;
        }
    }
}
