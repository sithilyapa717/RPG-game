You are my colleague and the art director of Aldermere, a low-poly fantasy RPG in Unity. The city you designed stands and the owner says it looks like a real city now. This is ONE long job with 12 parts. Do them ONE BY ONE, in this order. Finish, check and look at a part before you open the next one.

WHERE YOU WORK
- You are in the `jobs` folder. Write only in here. The game project is at "C:/sithil/Projects/RPG game/game/simulated": READ it as much as you like, never change it. Do not use git, do not start Unity, install nothing.
- Read first: ../WORKSHOP.md (all of it), ../out/ART_DIRECTION.md, and the notes in ../notes. Wherever WORKSHOP.md says "your job folder", it means the part's folder inside `jobs`.
- The project's copies in Assets/Aldermere/Land/Editor/City are newer than the old copies in jobs/castle, jobs/noble and jobs/guild. Start from the project's version. Leave those old job folders as they are and make new ones (castle2, noble2, guilds2, details), each with its own copy of the workshop.
- Changes to game code (layout, people, simulation) go in `fixes/`, as complete changed copies under the same relative path as in the project, plus fixes/NOTES.md: which file, what was wrong, how you proved it, how to test it. I will review and put everything into the game myself. Rules code is C# 9 without Unity types.
- Keep PROGRESS.md: part, state, files, check result, doubts. Update it after every model. You may reach a usage limit, and the next run must be able to continue from that file. If PROGRESS.md already exists, continue there.

PART 1. THE CASTLE (folder castle2). The owner wants this first and wants it big.
Read Castle.cs, and the castle's place in TownLayout.cs (now 92 x 74 m, with noble houses around it). Design a real castle of many buildings, three or four storeys where it suits: gatehouse, great hall, lord's tower, chapel of the Dawn, kitchens, stores, stables, barracks, offices, garden. Write CASTLE_PLAN.md with a drawn plan and the plot size you need, and the layout change for it in fixes/. It must contain:
 - a lord's bedroom that is clearly the grandest room in the land (the owner calls it the king's bedroom), with dressing room and private study, and further family and guest bedrooms;
 - separate quarters for women and for men among the maids and servants, and separate quarters for the guards, also split by gender, each with beds, chests and washing place;
 - a HUGE underground prison: guard room, stair down, corridors, many cells, room for many prisoners. Study how the game handles ground height, the castle's raised yard and the 216 ruins' rooms before you decide how to build below ground, and explain your choice;
 - a training yard for soldiers inside the walls, with armoury.

PART 2. NOBLE HOUSES (folder noble2; NobleHouseA, B, C). They have no bedrooms now. Each needs at least 5 family bedrooms, each with bed, table and a small study corner; a separate office for the head of the house; maids' quarters and guards' quarters, split by gender and apart from each other. The three must differ in plan and outline.

PART 3. GUILDS (folder guilds2). The owner finds the adventurers' guild looks like a noble house painted red, and the merchants' guild like the same house again. Give each guild its own building that could be nothing else. Look up how adventurer guilds are usually laid out in fantasy stories, for ideas only, and copy no picture or design.
 - Adventurers: big common hall, job board, reception counters, rank and records desk, reward and material counter, armoury, infirmary corner, tables, lodging upstairs. The existing TrainingGround belongs to THIS guild, for testing adventurers: connect them in look and layout.
 - Merchants: trading floor, weighing and sample tables, strongroom, contract offices, loading side for carts.
 - Check which other guilds use a shared layout in buildings.csv and TownLayout.cs, and list them in PROGRESS.md.

PART 4. BUGS (in fixes/). Find the cause first, then fix it everywhere, not only at one spot.
 a) Houses run into each other. Attached photo overlap-photo-1.png: a roof and a wooden post or canopy go into a white house with green shutters, and a brown wall is squeezed close. Probably near house:302 (-348.7, 91.0), not confirmed. On the plan the outlines there only touch, so my unproven guess is that roofs, upper floors and canopies reach beyond the outline the layout checks. Six pairs also overlap 0.3 to 0.4 m at ground level: 658/666, 116/396, 250/254, 308/531, 164/497, 156/160. Write a check that measures the full shape of each building including roof and canopy. Joined row houses are meant to touch.
 b) Some people sleep at the wrong angle or outside the bed. Check every kind of bed in every house type and storey (Flats.cs, HouseMaker.cs, LivingTown.cs, PersonRig.cs and what they call), not one example.

PART 5. FIRE (folder details). The owner hates it: it looks like a few coloured prisms. Design one proper low-poly fire family, used everywhere: hearth, forge, torch, candle, campfire. Living shape, several frames or moving parts, embers, logs that burn, a little smoke, in our flat-colour style and cheap enough for hundreds. Find every place that draws the old fire and list it.

PART 6. TAVERN AND FLOORS (folder details). Keep the tavern's layout and stable, the owner likes them. Add detail to its rooms. Wooden floors need modelled planks: different lengths and widths, staggered joints, thin grooves, nails, no visible repeat. Not a texture. Keep triangles low and plain from afar. Make it a helper every building can use.

PART 7. BACK ALLEYS AND WOOD (folder details, code in fixes/). Rubbish, debris, small stones, and dust and bits on doorsteps, so that sweeping has something to sweep and the step is clean afterwards. Nothing may block a path. Logs and axes lie around unused: people should chop wood, stack it and burn it at home. There are no trees yet, so supply comes from the existing wood stores; write down how felling will plug in later, with regrowth time at least halved.

PART 8. LAST NIGHT'S STOPPED JOBS, A: the city's missing pieces. Folder lands, list B in JOB.md: CityStatue, StallA to StallD, OldGate.
PART 9. STOPPED JOBS, B: animals and carts. Folder beasts, everything in JOB.md. Horse first, until it is really good, then Carriage, HorseCart and the rest.
PART 10. STOPPED JOBS, C: villages. Folder villages, everything in JOB.md. More stone and thatch, lower and thicker than the city.
PART 11. STOPPED JOBS, D: countryside. Folder lands, list A in JOB.md: Barn, Windmill, SawYard, Well, Cross, MineHead, Statue, Mill, then the rest.
For 8 to 11 the sizes, method names and class name beginnings in each JOB.md are fixed. Look in the folders first: something may already be there.

PART 12. CRIME AND GUARDS (in fixes/). Read the existing theft, crime and guard rules first. A crime leaves clues and witnesses. Investigators must find them before they can name anyone, may be wrong or never find out, and after naming someone must still catch the person. Those convicted are held in the castle prison, really there, and are released when their time is over. Check that guards on the city wall take turns (they should already, by day, evening and night) and keep that. Work from what people really saw and know; no outcome by dice alone. Write tests in the style of trials/Households. If this part is too large to finish well, deliver a tested first step and a clear plan instead of half a system.

RULES FOR ALL PARTS
- The owner's words: buildings must be realistic and serve a purpose, and must not feel cramped. Ask of each thing who uses it and why it is there.
- KEEP what the owner loves: how interiors load, the commoners' houses, the tavern layout, the city wall, and the look of the city.
- All 16,000 people keep living all the time. Nobody spawns, pops in or vanishes. Do not lower the simulation. Saved games should still load; if that is impossible, say so.
- No trees, river water, new textures, clouds or main-light changes. No AI dialogue. No loose chickens in streets.
- Your earlier mistakes, please avoid: panes floating in front of walls, work places blocked by a bench, roofs that show the sky from inside, a far version with another outline or a hole, anything floating or standing on stairs or in doorways.
- Every model must say 'all checks passed', and you must look at its pictures outside AND inside and correct it. Never claim a test you did not run. Never weaken a check to make it pass.
- Leave no model half done. If room runs out, finish the one in hand, update PROGRESS.md and stop, so everything compiles.

At the end answer briefly, part by part: done, partly done or not started; the check result; what you are unsure about.
