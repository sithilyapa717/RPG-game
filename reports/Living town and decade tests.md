# Living town and decade tests

## Start here

1. In Unity Hub open the folder game/simulated with Unity 6000.6.12f1. Allow the FBX and script imports to finish.
2. Choose **Aldermere → Play living town**. Alternatively open Assets/Scenes/Land.unity and press Play. The buildings and people appear in the Game view during play. The terrain and scene files are unchanged. SampleScene remains the build default.
3. The camera starts on foot in the Old Ford market district of Aldermere. Hold the right mouse button to look around. WASD walks, Shift runs. Press F to fly and Q or E to move vertically. M returns you to the market while within the city.
4. Look at someone within 15 metres and press I. The panel follows that record until you press I again. Look at work, dependents, cash, hunger and recent decisions. J opens the estate journal. T adds an hour. Y advances a day while J is open. C requests a carriage. X leaves early.
5. F8 switches to a separate Millbrook flood drill. T advances from 09:00 through the market. G helps a flooded plot. Press F8 again to return. Save and load off the carriage in the main session using F5 and F9. The new land-v3.save is separate from incompatible earlier saves. Change Estate Seed on the Land object's Carriage component before Play to start another seed.

## What is visible

The older camera opened about 424 metres from the center. Its 85 metre view radius missed nearly all opening positions. The market now starts at map coordinates 112, -27. Three villager designs, four palettes, 18 homes, an inn, a forge, a well and five stalls populate the district. The game assigns 271 residents here at the opening seed. Up to 96 nearby people are drawn simultaneously. These are views of existing identities. Travel, hunger, job, household and time affect their positions. Walking uses approximate street schedules. Buildings are exterior models and the characters have no skeletal walking animations or physical crowd avoidance. The other settlements still use approximate positions.

The [Blender preview](../tools/TownArt/Market.png) uses a flat ground proxy and the 09:00 resident export. It is an offline illustration. Unity rendering, model import into the live editor and frame pacing remain unverified. [Editable art](../tools/TownArt/TownKit.blend) and [model overview](../tools/TownArt/TownPreview.png) are included.

## Repeat the tests

From the repository root use PowerShell with the .NET 8 runtime and SDK 8 or later.

    dotnet build trials/Households -c Release
    foreach ($mode in "opening","reserve","choices","network","land","check","plans","estate") {
        dotnet trials/Households/bin/Release/net8.0/Households.dll $mode
        if ($LASTEXITCODE) { throw "Failed $mode" }
    }
    foreach ($seed in 1459,4703,8821) {
        dotnet trials/Households/bin/Release/net8.0/Households.dll years $seed 10
    }
    dotnet trials/Households/bin/Release/net8.0/Households.dll season 365

The years mode uses all 16,000 original IDs with daily regional rules plus exact freight event times. To avoid double counting, this diagnostic replaces the 24 detailed household roles with regional counterparts. The season mode exercises the mixed game simulation, including the 24 detailed roles and 15,976 regional records. Its printed demographic totals are regional. Seed 1459 recorded 364 births, 255 deaths, 13,280 deliveries and a year-end reserve of 192,996 in [the mixed run](mixed-year-1459.txt).

## Ten-year findings

| Seed | Residents at day 3650 | Births | Deaths | Hunger deaths | Final reserve | Deliveries |
|---|---:|---:|---:|---:|---:|---:|
| [1459](estate10-1459.csv) | 15,746 | 1,784 | 2,038 | 0 | 181,305 | 152,425 |
| [4703](estate10-4703.csv) | 15,979 | 1,834 | 1,855 | 0 | 118,188 | 162,506 |
| [8821](estate10-8821.csv) | 15,663 | 1,785 | 2,122 | 0 | 91,738 | 154,613 |

The CSVs record cumulative totals except for the current balances, elapsed milliseconds, annual peak hungry and annual empty-reserve days. Day 90 is an extra sample within year one. Daily checks cover coin conservation, public stock reconciliation including grain on the road, nonnegative stores, driver count and calendar progress.

* Opening pregnancies now follow a seeded stage of the family cycle. Recent infants trigger a recovery interval. For the mixed simulation the first births fell on days 1, 3 and 2 respectively.
* Farms above 120 days of supplies can contribute real carts toward a twelve-day reserve. Spoilage protects this reserve ahead of excess local stocks. The reserve can still fall below target when released. Seed 4703 had one day empty in year one.
* The earlier decade-*.csv runs exposed excessive risk refusals. The intermediate study-*.csv runs exposed a lack of paying buyers in consumer towns. The final estate10-*.csv runs include adjusted risk, return trade for local services and emergency shipments from producers. Those earlier files document superseded tests.
* Temporary hunger remains possible. Seed 4703 peaked at 2,778 hungry people in year nine. Grain elsewhere did not guarantee a meal on time. No terminal hunger deaths were recorded in the three final runs.
* All seeds finished below the opening population. Births slowed from 343–377 in year one to 93–126 in year ten. Investigate new household formation, age distribution, partner eligibility and the six-child cap before changing fertility. Fever and monsters were leading causes of death. Three seeds cannot establish long-term stability.
* Drivers can decline for childcare or danger, consider debt and health, or take a public levy. Relatives can share food before neighbors intervene. The isolated drill produced 180 food gifts. In normal runs this intervention was rare, with only one kin gift across all three decades. Debt-motivated hauls also plateaued early. Future work should examine how households incur new debts and when private resources are used.
