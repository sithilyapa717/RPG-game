using System;

namespace Aldermere.Town
{
    // True map metres. The district lies east of the Mere, north of the south road.
    public static class MarketQuarter
    {
        public const float East=112, North=-6;
        public static uint Key(string value)
        {
            uint h=2166136261;
            foreach(char c in value) h=unchecked((h^c)*16777619);
            return h;
        }
        public static bool Contains(float east,float north) =>
            Math.Abs(east-East)<53 && Math.Abs(north-North)<37;

        // Work and errands share the street grid. Travel follows two sides of a block.
        public static bool Place(MapResident person,double minute,out float x,out float z,out string task)
        {
            x=z=0; task=person.Action;
            if(person.Area!=LandSession.City) return false;
            uint key=Key(person.Id), home=Key(person.Home);
            if(!person.Detailed && home%19!=0) return false;
            float laneX=((key%31)-15f)*.095f, laneZ=(((key>>8)%31)-15f)*.095f;
            int hx=((int)(home%7)-3)*16, hz=((int)((home>>8)%5)-2)*16;
            int wx=((int)(key%7)-3)*16, wz=((int)((key>>12)%5)-2)*16;
            int start=380+(int)(key%135), finish=1010+(int)((key>>12)%150);
            bool market=person.Hungry || person.Job=="trader" || person.Job=="cook";
            if(person.Job=="smith") { wx=-16; wz=0; }
            if(market) { wx=key%2==0?0:16; wz=0; }
            if(person.Small) {wx=hx;wz=hz==32?16:hz+16;}
            double phase=minute+(key%177);
            bool atHome=minute<start || minute>=finish;
            if(!person.Detailed && !person.Hungry && atHome) task="At home";
            if(!person.Detailed && !atHome && person.Hungry) task="Looking for food";
            double t=Math.Min(1,Math.Max(0,Math.Min(minute-start,finish-minute)/14));
            // Spread people along the block instead of stacking them at a corner.
            double offset=5.5*Math.Sin(phase*.16);
            if(t>0 && t<1)
            {
                x=hx+(wx-hx)*(float)Math.Min(1,2*t);
                z=hz+(wz-hz)*(float)Math.Max(0,2*t-1);
            }
            else
            {
                x=atHome?hx:wx; z=atHome?hz:wz;
                if(key%2==0) x+=(float)offset; else z+=(float)offset;
            }
            x+=East+laneX; z+=North+laneZ;
            return true;
        }
    }
}
