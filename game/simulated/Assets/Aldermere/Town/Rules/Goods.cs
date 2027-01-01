using System;

namespace Aldermere.Town
{
    /// What somebody is seen carrying. It follows from the errand they are on, so the picture never has to guess.
    public enum Goods { None, Crate, Sack, Basket, Timber, Ore, Sheaf, Water, Cloth, Bread, Tools, Parcel, Letters, Charcoal, Log, Firewood }

    public static class Cargo
    {
        static bool Has(string s,string word)=>s.IndexOf(word,StringComparison.Ordinal)>=0;
        /// What goes with this errand. The key only decides between things that would both be right.
        public static Goods Of(string doing,string job,uint key)
        {
            if(string.IsNullOrEmpty(doing)) return Goods.None;
            if(Has(doing,"sheaves") || Has(doing,"hay") || Has(doing,"for the farmers")) return Goods.Sheaf;
            if(Has(doing,"charcoal")) return Goods.Charcoal;
            if(Has(doing,"flour") || Has(doing,"sacks") || Has(doing,"grain")) return Goods.Sack;
            if(Has(doing,"chopping")) return Goods.Log; if(Has(doing,"firewood")) return Goods.Firewood;
            if(Has(doing,"timber") || Has(doing,"beams") || Has(doing,"repairing")) return Goods.Timber;
            if(Has(doing,"ore") && !Has(doing,"store") && !Has(doing,"before")) return Goods.Ore;
            if(Has(doing,"water")) return Goods.Water;
            if(Has(doing,"thread") || Has(doing,"cloth") || Has(doing,"yarn")) return Goods.Cloth;
            if(Has(doing,"bread")) return Goods.Bread;
            if(Has(doing,"tools") || Has(doing,"materials")) return Goods.Tools;
            if(Has(doing,"letters")) return Goods.Letters;
            if(Has(doing,"food") || Has(doing,"supper") || Has(doing,"kitchen")) return Goods.Basket;
            if(Has(doing,"order") || Has(doing,"parcel")) return Goods.Parcel;
            if(job=="weaver") return Goods.Cloth; if(job=="smith" || job=="farrier") return Goods.Tools; if(job=="farmer") return Goods.Sack; if(job=="cook" || job=="innkeeper") return Goods.Basket;
            switch(key%4) { case 0: return Goods.Crate; case 1: return Goods.Sack; case 2: return Goods.Parcel; default: return Goods.Cloth; }
        }
    }
}
