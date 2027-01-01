using UnityEngine;
using static Aldermere.Town.Editing.Fronts;

namespace Aldermere.Town.Editing.Models
{
    public static class HousesShow
    {
        static readonly (float x, float z, int levels, int district, float door, int seed)[] Examples =
        {
            (3.25f,4.5f,2,1,-1.24f,1),
            (3.5f,5,2,2,1.4f,1357),
            (3.75f,5.25f,3,3,1.4f,17),
            (4.25f,5.75f,3,6,0,3),
            (4.25f,5.25f,2,3,-1.62f,4),
            (4.75f,5.75f,3,4,1.18f,6),
            (4.25f,5,3,5,0,8),
            (4.25f,5.25f,3,7,0,9),
            (3,2.9f,1,1,.83f,1), (3.1f,3,1,2,-.87f,4),
            (3.6f,3.7f,2,3,1.15f,5), (3.4f,4,1,1,-1,6),
            (4.6f,3.4f,1,2,0,7), (2.8f,4.4f,2,3,.8f,8),
            (3.2f,3.3f,1,2,-.97f,9), (3.7f,3.8f,2,1,1.2f,10),
            (5.2f,3.6f,2,3,-.81f,11)
        };

        internal static Spec Sample(char kind)
        {
            var a = Examples[kind >= 'a' ? 8 + kind - 'a' : kind - 'A'];
            return new Spec
            {
                Kind = kind,
                Hx = a.x,
                Hz = a.z,
                Storeys = a.levels,
                District = a.district,
                DoorX = a.door,
                Side = a.door < 0 ? -1 : 1,
                Seed = a.seed,
                LeftEnd = true,
                RightEnd = true
            };
        }

        // Mock the owner's slabs only in the walk-in studies.
        static void Single(Place p, char kind, bool open = false)
        {
            var s = Sample(kind);
            p.Size(s.Hx, s.Hz);
            s.Open = open;
            Draw(p.K, s);
            if (!open || Kit.Plain) return;
            p.Floor(0, 0, s.Hx, s.Hz, .2f);
            for (int i = 0; i < s.Storeys; i++)
                p.K.Box(0, .12f + i * 2.9f, 0, s.Hx * 2 - .4f, .16f, s.Hz * 2 - .4f, Kit.Plank);
        }

        static void Street(Place p, string kinds, int district = 0, int seed = 0, string heights = null)
        {
            float total = 0, depth = 0;
            foreach (char c in kinds)
            {
                var a = Sample(c);
                total += a.Hx;
                depth = Mathf.Max(depth, a.Hz);
            }
            p.Size(total, depth);
            float x = -total;
            for (int i = 0; i < kinds.Length; i++)
            {
                var s = Sample(kinds[i]);
                if (heights != null) s.Storeys = heights[i] - '0';
                s.LeftEnd = i == 0;
                s.RightEnd = i == kinds.Length - 1;
                if (kinds == "BACGD" && (i == 1 || i == 2 || i == 4)) s.District = 7;
                if (district != 0)
                {
                    s.District = district;
                    s.Seed = seed + i;
                    if (i % 2 != 0) { s.DoorX = -s.DoorX; s.Side = -s.Side; }
                }
                x += s.Hx;
                using (p.K.In(new Vector3(x, 0, depth - s.Hz))) Draw(p.K, s);
                x += s.Hx;
            }
        }

        public static void WeaversBend(Place p)
        {
            p.Size(29.25f, 17);
            foreach (int r in new[] { -1, 1 })
            {
                var line = new Place();
                Street(line, r < 0 ? "BACGD" : "DCAGB", r < 0 ? 0 : 7, 21);
                line.K.CopyTo(p.K, new Vector3(-8, 0, r * (line.Hz + 4.6f)), r < 0 ? 0 : 180);
                using (p.K.In(new Vector3(-8, 0, r * (line.Hz + 4.6f)), r < 0 ? 0 : 180))
                    foreach (var c in line.K.Colliders)
                        p.K.Solid(c.at.x, c.at.y, c.at.z, c.size.x, c.size.y, c.size.z, c.turn);
                if (!Kit.Plain) p.K.Box(-8, -.057f, r * 3.69f, 38, .198f, 1.82f, Kit.StonePale);
            }
            if (!Kit.Plain)
            {
                p.K.Box(-8, -.053f, 0, 38, .11f, 5.57f, Kit.StoneLight);
                p.K.Box(13.5f, -.053f, 0, 5, .11f, 33, Kit.StoneLight);
                p.K.Box(16.8f, -.057f, 0, 1.6f, .198f, 33, Kit.StonePale);
                p.K.Box(-8, .011f, 2, 38, .027f, .19f, Kit.Stone);
            }
            float z = -15.25f;
            foreach (char c in "ACBD")
            {
                var s = Sample(c);
                s.District = c == 'B' ? 3 : 7;
                s.Seed += 124;
                s.LeftEnd = c == 'A'; s.RightEnd = c == 'D';
                z += s.Hx;
                using (p.K.In(new Vector3(17.6f + s.Hz, 0, z), -90)) Draw(p.K, s);
                z += s.Hx;
            }
        }
        public static void ShuttleStreet(Place p) => Street(p, "BACGD");
        public static void SteppedLane(Place p) => Street(p, "EBDGACH", 5, 144, "1245323");
        public static void CarrierLane(Place p) => Street(p, "FECAHB", 4, 392);
        public static void WeaversRow(Place p) => Street(p, "BBABBCB", 2, 810);
        public static void OrchardLane(Place p)
        {
            p.Size(22.5f, 6);
            float x = -21.8f;
            foreach (char c in "abigd")
            {
                var s = Sample(c);
                x += s.Hx;
                using (p.K.In(new Vector3(x, 0, 4 - s.Hz))) Draw(p.K, s);
                x += s.Hx + 1.98f;
            }
        }

        public static void RowA(Place p) => Single(p, 'A');
        public static void RowB(Place p) => Single(p, 'B');
        public static void RowC(Place p) => Single(p, 'C');
        public static void RowD(Place p) => Single(p, 'D');
        public static void RowE(Place p) => Single(p, 'E');
        public static void RowF(Place p) => Single(p, 'F');
        public static void RowG(Place p) => Single(p, 'G');
        public static void RowH(Place p) => Single(p, 'H');
        public static void Farma(Place p) => Single(p, 'a');
        public static void Farmb(Place p) => Single(p, 'b');
        public static void Farmc(Place p) => Single(p, 'c');
        public static void Farmd(Place p) => Single(p, 'd');
        public static void Farme(Place p) => Single(p, 'e');
        public static void Farmf(Place p) => Single(p, 'f');
        public static void Farmg(Place p) => Single(p, 'g');
        public static void Farmh(Place p) => Single(p, 'h');
        public static void Farmi(Place p) => Single(p, 'i');

        public static void InsideB(Place p) => Single(p, 'B', true);
        public static void InsideD(Place p) => Single(p, 'D', true);
        public static void InsideG(Place p) => Single(p, 'G', true);
        public static void InsideFarm(Place p) => Single(p, 'i', true);
    }
}

