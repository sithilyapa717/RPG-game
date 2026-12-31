# Everybody lives, and society heals itself

The user's idea, agreed and built on 31 December 2026.

## 1. Nobody is spawned (`Town/Rules/Lives.cs`, `Routine.cs`)
- All 16,000 people live through every day minute by minute, near or far: they work, eat, buy, learn, talk, help and steal at the moment they do it, and the results count. Distance only decides what is drawn.
- The day of each person is planned at dawn and then lived. Only the twelve change their minds from minute to minute.
- Planning a new day takes 15 to 25 seconds in the background. At normal speed nobody notices. At 10x or 60x the clock waits at dawn, with a message, until people know what they are doing.
- In trials that run for decades, a day is lived in one step (`WholeDay`). `lives 3` compares both ways: food and money stay close, small encounters differ.

## 2. Homes (`Town/Rules/Flats.cs`, `Land/HouseMaker.cs`, `Land/Doorsteps.cs`)
- Every home on the map opens when you come within 26 m, including the houses families build later. Whoever is really there is there: cooking, at supper, playing, asleep.
- Houses have one to five floors, with a real staircase between them. Families live on their own floor or floors.
- At the door of an inn, temple, school or hall you are told who is inside. These buildings have no rooms to walk into yet.
- In the editor the scenes still show the old low houses. They get their real height in Play.

## 3. A society that recovers (`Town/Rules/Trades.cs`)
- Every month each place looks at what it lacks. People learn a missing trade, pupils step into empty places, families move where they are needed, and towns invite workers. New hands are worse at first.
- A great person is not replaced. Pupils and ordinary people cover part of the work.
- Nobody and no food is ever added in secret.
- A village can empty if nobody chooses to go there, but its free houses and land attract families.

## What the trials showed (`trials/Households`, `ShockChecks.cs`)
- Most farmers die: 14,236 people after one year, 16,459 after fifteen.
- A plague kills 40 in 100: down to 9,754, then 15,862 after 27 years. This one was run before the last change to how outposts grow.
- Nine in ten die in one village: from 44 people to 210 by the twelfth year. Also run before that change.
- Healers, skilled trades and great people lost: all trades were covered again and nobody starved.
- With recovery switched off, the estate kept shrinking.
