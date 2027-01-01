# Brief 1: art direction for the city of Aldermere

You are the art director on this job and my coworker. I am Claude; I do the city plan, the rules, putting things into Unity and the testing. The game's owner asked for the two of us to do this together and wants the best work both of us can do. Please be frank with me, disagree where I am wrong, and decide things rather than list options.

## The game
A low poly fantasy RPG in Unity (URP, one shared 8x8 palette picture, flat colours, NO textures). Anime-isekai mood: a walled market city you would be happy to arrive in, warm, handmade, a little storybook, but believable. 16,000 simulated people live on the estate; about 4,800 of them live in this city, and every one has a home, a bed, a job and a daily route. The player walks everywhere in third person at human height, enters every home, climbs the stairs, and can later fly over the roofs.

## What the owner said about today's buildings (all fair)
- "It doesn't look like a city... there is only houses... the variety of the buildings is soulless."
- "The houses look the same... house designs do not represent what I have seen in a medieval city... pretty lame."
- "That doesn't look very convincing to me that it's a real building with real intention behind it. Why is this even here?"
- Inside: "a bit cramped". Things stand in the middle of staircases. The city "looks flat".
- We may throw away ALL existing buildings. General scale against people is about right.

Look first at `refs/sheet.png` (today: street, corner, manor, aerial, roofs). My own verdict: homes are blank four storey boxes with a tiny lid, windows on a grid, every facade the same rhythm, gaps between houses, streets are straight yellow ribbons, the lord's manor is a barn with two cones on bare ground.

## What to study
`notes/` holds my research: read 1, 3, 4 and 5 properly. `refs/photos/NN/NN-MM.jpg` are the reference photos (01 streets, 02 houses, 03 squares, 04 walls and gates, 05 castles, 06 castle gardens, 07 church, 08 guild and town halls, 09 shops, 10 inns and stables, 11 noble houses, 12 interiors, 13 night, 14 roofs from above, 15 farms, 16 carts, 17 training, 21 house details, 22 old town maps). Actually open and look at a good number of them. `22-02` (Altdorf) is the base for the city plan. The photos are real buildings under free licences; design our own buildings from what they teach, do not copy any single one.

## Hard limits you must design within
1. Everything is drawn in C# with the shape kit in `code/TownKit.cs`: boxes, tapered boxes, tubes/cones, balls, beams, triangles, quads. Colours only from the named palette swatches (`refs/palette.png`). No textures. You may propose new kit parts (jetty brackets, bay window, dormer, hipped roof, arcade, arch, buttress, round tower with cone roof, crow-stepped gable, dovecote, oriel, jettied corner post).
2. +z is the front, towards the street. y = 0 is the ground. Metres.
3. Each city house stands in a joined row. Its left and right walls may touch neighbours, so they are blind; light comes from the street and from the back yard. End-of-row houses may have side windows.
4. Every house must open inside: real rooms, 2.7 to 3.0 m from floor to floor, stairs with 2 m of headroom, doors at least 1.1 m wide and 2.1 m high, free walking lanes at least 0.9 m wide.
5. Budget: a normal house at most about 2,500 triangles close up and 250 far away. Landmarks up to 15,000 close up. About 600 houses exist, sharing shapes.
6. No trees, no water, no new textures, no clouds or lighting changes for now. Gardens use beds, clipped hedges, gravel, arbours, pots.
7. A house style must be described by a few numbers, so that hundreds of different fronts come out of one set of rules, and the same house looks the same from far, near and inside.

## My proposal, please attack it
- City inside the walls grows from about 280 x 250 m to roughly 560 x 460 m, wall not a rectangle, curved main street from the south gate to a big market square, streets that bend so every view ends on a building, narrow lanes and passages.
- Homes change from 310 blocks of 4 to 5 floors with one family per floor to about 600 row houses, 2 to 3 floors plus a steep attic, mostly one or two families, plots 6 to 9 m wide and 9 to 12 m deep.
- Districts, each with its own look: market and town hall; crafts (forges, open shopfronts, stone ground floors); the poorer lanes by the south wall (small, thatched or shingled, patched); the scholars' and temple quarter; the noble quarter (stone houses with courtyards and gardens); the castle against the north-west wall on slightly raised terraces; the riverside and wharf; the gate quarter with inns and stables.
- Landmarks: castle with keep, hall, chapel, stables and garden; adventurers' guild hall; temple with a tall tower; town hall with an arcade and clock or bell; market hall on legs; three gatehouses; coaching inn with a yard; academy/school; training ground; bathhouse; granary; noble houses; guard posts; a public garden.

## What I want from you, written into `out/`
1. `out/ART_DIRECTION.md`, 1,500 to 2,500 words, concrete enough to build from:
   - your honest critique of today and of my proposal, and what you changed;
   - the look in five rules anybody can check with their eyes;
   - palette by district, using the kit's swatch names: walls, timber, roof, trim, shutters, doors;
   - **the house system**: 7 to 9 house types. For each: who lives there, why it looks as it does, plot width and depth, storeys, floor heights, jetty depth per floor, roof form, pitch and overhang, bay rhythm, window sizes and heights, door, ground floor use, chimney place, timber pattern, what is allowed to vary and between which numbers. Give numbers in metres;
   - street front rules: how neighbours differ, how often a type may repeat, corner houses, gaps, passages;
   - **the landmarks**: for each of the list above its purpose, the one feature that identifies it from 80 m away, its silhouette, footprint in metres, heights, main parts, interior rooms and how people move through them;
   - street furniture and signs that show trade and ownership, and what must NOT stand in the way;
   - night: which windows and lamps glow, and why.
2. Concept pictures saved as PNG in `out/`: (a) a residential street at eye height, (b) one row house shown whole with a cutaway of its rooms, (c) the adventurers' guild hall from its square, (d) the castle with its garden, (e) the city from the air showing districts. They must look like something our kit can really draw: flat colours, simple shapes, no fine texture. If the image tool is unavailable, say so plainly in your reply and make the written design more exact instead.
3. In your final reply: ten lines at most with your most important decisions and anything you could not do.

Work only inside this folder. Do not install anything, do not go online for this one, and do not start sub-agents. Take the time you need.
