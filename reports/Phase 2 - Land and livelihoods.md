# Phase 2 · Estate network

The live Land scene now uses the whole estate. See [Estate network and stress trials](Estate%20network%20and%20stress%20trials.md) for current controls and results. The earlier single-road experiments below are retained in the land test suite.

# Phase 2 · Land and livelihoods

The first playable experiment uses the existing Land scene. Keep the old neighbourhood scene for isolated experiments. The two scenes have separate save slots. Land starts a fresh estate at 09:00, after running the household simulation from 06:00. F9 restores the manual land save.

## A journey worth testing

1. At Aldermere, open the journal with J. T advances one hour. Look for the first trade at 10:00. Selection depends on availability, health, hunger, money and reserves.
2. Press C and choose Millbrook. The existing road measures 25.65 km. At 6 km/h that costs about 4 hours and 16 minutes. Long trips include 10 hours of rest between 9-hour driving shifts. The unscaled ride timer reaches the destination at ten seconds, resolved on the next Unity frame. X ends the ride early and keeps elapsed world time. Detailed tiles can finish loading after arrival.
3. Press H in Millbrook to accept 12 rations if a miller and funded trader agree. Travel back to Aldermere and press H to hand them over for one copper. Food comes out of village stock on pickup. The city cannot eat it until delivery.
4. Compare the granaries and journal. The independent farmer takes 385 minutes one way by loaded cart, rests 12 hours and returns empty. The farmer misses other work while assigned. The trader pays three copper to the miller and two to the driver. Sales protect 21 days of village stock and stop at 60 days of city supply. These are initial tuning values.
5. When fields flood, G spends four world hours draining one local plot. Existing public works can also restore production. Millbrook suspends its regular cart until the flood damage clears. Hand carriage remains possible while there is sufficient surplus.
6. F5 saves while off the carriage, including cargo, estate state and position. F9 loads land-v1.save from Unity's persistent data directory. Save and load are manual and synchronous.

## Verification and limits

Run each of land, check, plans and estate with the household runner. For example, run `dotnet run --project trials/Households -c Release -- land`.

The route test follows the parent roads in LandPaths.txt and checks 2,985 origin and destination combinations. It measures the clock and simulation offline. It does not exercise the camera, terrain streaming or Unity frame pacing. The empty-pantry comparison deliberately removes other supplies in two test worlds. The regular game keeps its opening stocks.

The estate uses daily regional decisions and minute-level household simulation. Only Millbrook's outbound grain trade has an individually timed cart. Other regional trade still uses pooled capacity. The journal exposes simulation events for testing. Detailed NPC bodies, a physical cart model, local information delays and full road logistics remain future work. No terrain, scene or build settings changed.
