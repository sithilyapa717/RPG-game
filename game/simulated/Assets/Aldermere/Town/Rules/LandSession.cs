using System;
namespace Aldermere.Town
{
    public sealed partial class LandSession
    {
        public World Town;
        public float X,Y,Z,Yaw,Pitch;
        long remainder;
        public double Second => remainder/1000000d;

        public LandSession(string folder,int seed)
        {
            Town=new World(folder,seed);
            Town.StartEstate(folder,seed);
        }
        public void AdvanceSeconds(double seconds)
        {
            if(!(seconds>=0)) throw new ArgumentOutOfRangeException(nameof(seconds));
            AdvanceMicros(checked((long)Math.Round(seconds*1000000)));
        }
        public void AdvanceMicros(long micros)
        {
            if(micros<0) throw new ArgumentOutOfRangeException(nameof(micros));
            long total=checked(remainder+micros);
            int minutes=checked((int)(total/60000000));
            remainder=total%60000000;
            while(minutes>0)
            {
                int part=TripMinutes==0 ? minutes : Math.Min(minutes,NextStop()-Town.Now);
                if(part<=0) throw new InvalidOperationException("Freight schedule is behind the clock");
                Town.Advance(part); minutes-=part;
                if(Network) Arrivals();
                if(TripMinutes>0 && Town.Now==NextEvent)
                {
                    if(Network) Exchange(); else MarketEvent();
                }
            }
        }
        public void Save(string file) => World.WriteState(file,this);
        public static LandSession Load(string file)
        {
            var state=World.ReadState<LandSession>(file);
            if(state.TripMinutes>0) state.Town.EstateRegion.Haul=state;
            return state;
        }
    }
}
