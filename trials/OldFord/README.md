# Old Ford • twelve people and two rivets

This isolated .NET 8 console experiment reads only the twelve rows in people.csv. No scene, Editor, network, AI or background service participates. The rows retain the sample roster IDs. Jarl is a visiting innkeeper catering a booked supper in Old Ford, Afon is selling provisions there and Frida supplies a traveling metal lot. Duties are specific to this test. They do not change anyone's home record.

From this folder, use `dotnet run -c Release -- --check` for both eight-day reports and the regression suite. Omit `--check` for the comparison alone. [Recorded output](comparison.txt) includes all payments. [Checks](Checks.cs) contain additional scenarios.

## The experiment

An existing appointment brings Cadel to Three Nails at 07:45 on 10 Reaping. He can afford an 18-copper repair. The six-copper deposit remains in escrow until collection. Work needs an apprentice, two rivets, the smith's time, a 40-hour sealant cure and a load test. The cure and supplier route are trial assumptions. Collection is booked three days after acceptance. Cadel returns during business hours if the job is late. His escort booking at 08:00 on the 13th exists independently.

| Case | Shield ready | Cargo delivered | Supper served |
|---|---|---|---|
| Two rivets on hand | 12 Reaping 08:15 | 13 Reaping 11:00 | 4/4 |
| Remove both | 14 Reaping 08:15 | 14 Reaping 11:15 | 4/4 from backup |
| Remove both and keep the clerk away | 14 Reaping 08:15 | 14 Reaping 11:15 | 0/4 |
| Remove both and lend a spare shield | 14 Reaping 08:15 | 13 Reaping 11:00 | 4/4 |
| Remove both but give Antony two in stock | 12 Reaping 08:15 | 13 Reaping 11:00 | 4/4 |

In the default shortage Antony has to obtain stock from Frida. The proposed route covers 60 km in seven-hour working days. Emmet can witness the cart staying in the yard. He does not know why. A morning meeting lets him warn Jarl before Martin leaves at ten. Jarl checks actual inn stocks before buying a shortfall. Even without news he notices a missing cart at eleven, too late to buy from Martin. The warning changes the result without changing the delivery.

## Read the money trail

The opening 282 copper includes personal purses, the forge and the stall. Payments move between accounts. The 20-copper prepaid shipment and 12-copper delivery fee are distinct. The smithy receives 18, pays Tenn 3 and Runa 12, leaving 3 before replacement materials. Runa's purse still ends at one copper because she starts with seven, receives twelve and buys nine two-copper meals. Isabel never pays for her food. Bryn draws one per sale and the stall buys more portions from Afon while supplies last. A failed meal attempt is a retry count, not a count of unique skipped meals.

## Limits

This is a controlled case study. People have hunger thresholds, private observations and role-specific rules. Appointments, friendship, prices, the supplier route, stall hours and guest bookings are inputs. A role stands for a single worker. Market stocks are abstract inventories, and the four guest meals are a catering obligation, not extra simulated residents. The trial records item custody, rather than physical movement through a 3D space. It does not yet model competing workshops, general negotiation, family support, defaults or debt enforcement. A blocked order can remain open at day eight.

In a future scene a tag such as Forge can identify an object category. A stable ID, sight and access checks, ownership, inventory, a free work position and a permitted action would still be needed to use it. No Unity tags or models were changed here.
