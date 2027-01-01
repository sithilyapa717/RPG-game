# Job: animals, carts and the travelling carriage

The player rides a carriage behind two horses for minutes at a time, meets freight carts on every road and walks past herds. The animals in the game now are three boxes on sticks. These replace them.

**Class names begin with `Village`** (for example `static class VillageBeasts`). Method names and sizes exactly as below. Everything stands on y = 0 and looks towards +z. The animals do not move their legs by themselves, so give them a natural standing or slowly walking pose that looks right from every side. No textures, only the palette colours, big faceted planes, the same calm style as your buildings. Recognise the animal by its outline alone at 40 m.

1. **Horse** Size(.45, 1.25), 700. Shoulder height 1.6 m, brown with darker mane, tail and lower legs. A real horse: deep chest, arched neck, long head with ears, jointed legs with hocks and hooves, one hind hoof resting. No saddle. One Solid.
2. **HorseCart** Size(1.05, 3.4), 1,500. Freight cart with one horse in shafts and harness, two axles with spoked wheels, low boarded sides, eight sacks and two barrels tied down. The horse stands with its middle at z = 2.6 and the cart bed reaches from z = -2.15 to .55 at height .78. The driver sits on a board at (0, 1.17, .1): leave that place free.
3. **Carriage** Size(1.2, 5.6), 2,600. Open travelling carriage with TWO horses side by side (x = -.62 and .62, middles at z = 4.6), a bay and a dark one, full harness, pole and reins going back to the driver's seat. Teal body with a gold rail, red cushions, four spoked wheels, lanterns at the front corners, trunk rack behind. Body from z = -2.1 to 1.9, floor at .95, seats at z = 1.2 (driver), -.2 and -1.4. The player's eye is at (0, 2.45, -.2) looking to +z, so keep everything between that eye and the horses' backs lower than 1.9 m, and make the horses beautiful from behind and above. Lamp 2.
4. **Cow** Size(.45, 1.2), 600. Brown and cream, shoulder 1.35 m, horns, udder, head slightly lowered.
5. **CowPied** same shape as Cow in white with dark patches made of separate planes, head down grazing.
6. **Goat** Size(.3, .7), 450. Shoulder .75 m, beard, back-curved horns, alert.
7. **Sheep** Size(.35, .65), 400. Shoulder .7 m, a woolly faceted body, dark face and legs, grazing.
8. **Chicken** Size(.15, .25), 160. .42 m high, white with red comb. It lives in a pen beside a farmhouse.
9. **Cart** Size(.9, 1.9), 700. A handcart standing on its props with crates, a basket and sacks. Handles towards +z. One Solid.
10. **Boat** Size(1.1, 3), 700. A clinker rowing boat with two oars laid inside, keel at y = 0. One Solid.

The far version of a herd animal may use at most 90 triangles and must keep the outline.

Order: Horse, Carriage, HorseCart, Cow, CowPied, Sheep, Goat, Cart, Boat, Chicken.
