using UnityEngine;
using UnityEngine.Rendering;

namespace Aldermere.Land
{
    /// <summary>Moves the sun and moon and colours the sky. Drag Hour in the Inspector to preview any time without pressing Play.</summary>
    [ExecuteAlways]
    public sealed class DayCycle : MonoBehaviour
    {
        [Range(0, 24)] public float hour = 9;
        [Tooltip("Real minutes for one full day while playing: 240 inside a settlement, 1440 in open country. The Land object sets this by place unless its Clock Follows Place is off.")] [Min(0.1f)] public float minutesPerDay = 240;
        [Min(1)] public int day = 1;
        public bool running = true;
        [Tooltip("Fast forward. 1 is the normal pace of the place you are in.")] [Range(1, 60)] public float speedUp = 1;
        [Tooltip("How far the sun leans to the south at noon, in degrees.")] [Range(0, 70)] public float lean = 35;
        [Tooltip("Haze over distance. 0 is perfectly clear.")] [Range(0, 3)] public float haze = 1;
        public Light sun, moon;

        static readonly int SunDir = Shader.PropertyToID("_LandSunDir"), MoonDir = Shader.PropertyToID("_LandMoonDir"),
            Zenith = Shader.PropertyToID("_LandZenith"), Horizon = Shader.PropertyToID("_LandHorizon"),
            Glow = Shader.PropertyToID("_LandGlow"), Night = Shader.PropertyToID("_LandNight");

        public Aldermere.Town.LandSession Session { get; private set; }
        int controlledFrame=-1;
        public void Bind(Aldermere.Town.LandSession session)
        {
            Session=session;
            Sync();
        }
        public void Sync()
        {
            controlledFrame=Time.frameCount;
            var town=Session.Town;
            day=town.Today+1;
            hour=(float)((town.Clock+Session.Second/60)/60);
            Apply();
        }

        void OnEnable() => Apply();
        void OnValidate() => Apply();
        void Update()
        {
            if (Application.isPlaying && running && controlledFrame!=Time.frameCount)
            {
                if(Session!=null) { if(LivingTown.Current!=null && LivingTown.Current.Waking) { var town=Session.Town; town.EstateRegion.Everyday.Until(town.Now%Aldermere.Town.World.Day); Apply(); return; } Session.AdvanceSeconds(Time.deltaTime * Rate * speedUp); Sync(); return; }
                Later(Time.deltaTime * Rate * speedUp / 3600);
            }
            Apply();
        }

        /// <summary>World seconds that pass in one real second.</summary>
        public float Rate { get => 1440 / minutesPerDay; set => minutesPerDay = 1440 / Mathf.Max(value, .01f); }
        public string Clock => Session!=null ? $"{Session.Town.Clock/60:00}:{Session.Town.Clock%60:00}" : Mathf.FloorToInt(hour).ToString("00") + ":" + Mathf.FloorToInt(hour % 1 * 60).ToString("00");
        public void Later(float hours) { if(Session!=null){ Session.AdvanceSeconds(hours*3600d); Sync(); return; } hour += hours; while (hour >= 24) { hour -= 24; day++; } }

        /// <summary>Set while the player is under the ground: no sun, no sky, only the lamps.</summary>
        public bool Indoors { get; set; }
        void Apply()
        {
            if (sun == null || moon == null) return;
            // Rises in the east at 06:00, highest in the south at 12:00, sets in the west at 18:00.
            var path = Quaternion.Euler(-lean, 0, 0);
            float a = (hour - 6) / 12 * Mathf.PI;
            Vector3 toSun = path * new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0), toMoon = path * new Vector3(-Mathf.Cos(a), -Mathf.Sin(a), 0);
            float up = toSun.y, day = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-0.2f, 0.16f, up));
            float low = Mathf.Exp(-up * up / 0.022f);          // strongest while the sun is near the horizon

            sun.transform.rotation = Quaternion.LookRotation(-toSun);
            moon.transform.rotation = Quaternion.LookRotation(-toMoon);
            sun.intensity = 1.55f * Mathf.Sqrt(Mathf.InverseLerp(-0.03f, 0.25f, up));
            sun.color = Color.Lerp(new Color(1, .56f, .29f), new Color(1, .96f, .89f), Mathf.InverseLerp(0.02f, 0.42f, up));
            moon.intensity = 0.28f * Mathf.InverseLerp(-0.02f, -0.2f, up);
            moon.color = new Color(.62f, .72f, 1);
            sun.enabled = sun.intensity > 0.001f; moon.enabled = !sun.enabled && moon.intensity > 0.001f;
            RenderSettings.sun = sun.enabled ? sun : moon;

            var zenith = Color.Lerp(new Color(.008f, .013f, .035f), new Color(.17f, .36f, .68f), day);
            var horizon = Color.Lerp(new Color(.022f, .034f, .07f), new Color(.62f, .74f, .86f), day);
            var glow = new Color(1, .44f, .16f) * (low * .8f);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(new Color(.045f, .06f, .115f), new Color(.46f, .55f, .68f), day) + glow * .10f;
            RenderSettings.ambientEquatorColor = Color.Lerp(new Color(.035f, .045f, .08f), new Color(.40f, .42f, .43f), day) + glow * .22f;
            RenderSettings.ambientGroundColor = Color.Lerp(new Color(.015f, .018f, .028f), new Color(.17f, .16f, .13f), day);
            RenderSettings.fog = haze > 0;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.000032f * haze;     // real mountain air: ranges fade over tens of kilometres
            RenderSettings.fogColor = Color.Lerp(horizon, zenith, .16f) * .95f + glow * .22f;

            if (Indoors) { sun.enabled = moon.enabled = false; RenderSettings.ambientSkyColor = new Color(.24f, .25f, .31f); RenderSettings.ambientEquatorColor = new Color(.2f, .2f, .24f); RenderSettings.ambientGroundColor = new Color(.1f, .1f, .11f); RenderSettings.fogColor = new Color(.02f, .02f, .03f); }
            Shader.SetGlobalVector(SunDir, toSun); Shader.SetGlobalVector(MoonDir, toMoon);
            Shader.SetGlobalColor(Zenith, zenith); Shader.SetGlobalColor(Horizon, horizon); Shader.SetGlobalColor(Glow, glow);
            Shader.SetGlobalFloat(Night, 1 - day);
        }
    }
}
