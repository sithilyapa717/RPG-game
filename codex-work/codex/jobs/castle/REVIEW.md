# Castle review

Recreate the view from the garden with `./bin/out/Workshop.exe view Castle 19.6 5.85 29.45 6 19.62 -10`.

## What changed in the renders

1. The first layout cropped the keep and the beds filled the foreground. I pulled the beds back, widened the walk and lined the stairs up with the porch.
2. The hall ridge hid the chimney shafts. I raised them and joined the rays to the Dawn disc.
3. The leaf tips looked like spikes and the ramp sides flickered. I widened the leaves, folded their faces and rebuilt each ramp side with a single outer plane.
4. The kitchen eave cut through the hall wall. A shorter overhang closes that seam. Stone corbels support the trusses.
5. The first roof view looked into a battlement. I widened the central lookout, fitted a firing step and opened both gate towers for the wall circuit.
6. Visitors hid the smith in the first forge view. I set the smith beside the anvil. At the stable two of the six stalls are empty for arrivals.
7. The chapel eave met the hall roof. I separated the buildings and reduced the chapel scale to 92 percent. The hall and keep retain their planned footprints.
8. The distant model lost the garden gate, divided lights and roof undersides. I restored these and checked the final silhouette from above.

## Handoff

Both cart ramps rise 3 m in 18 m. The keep stair has eight flights of 19 rises, each 0.1875 m high with a 0.30 m tread. A collider sweep sampled the court approaches, both wall stairs, the complete wall circuit and the keep climb at centre and 0.36 m to either side. All 6,124 sections cleared 2.2 m. The workshop also walked to all 63 places. The sweep does not test the live follow camera.

Place.Height returns one surface per map coordinate. At the gate bridge and in the stacked stairwell the public route gets that surface. The player uses the physical deck, landings and sloped colliders above it.

## Round 2

The court levels, ramps, hall, chapel, cloister, keep footprint, stair flights and gate opening retain the first layout. The diagonal pair of tall drums rises to 16 and 17.55 m before the corbels and caps. A roofed timber gallery watches the stable side and an open battery stands behind the keep. The gate towers gained 3 m of stone and steep roofs. I used three gold towers above a white wave for Aldermere's shield.

### What the pictures changed

1. The first gate view showed the flat, empty keep behind the new towers. I added the two string courses, corner piers, paired pointed lights, garden oriel and a hipped roof on posts. The first ridge was almost invisible from the garden. A longer, higher ridge clears the crenellations, and the last stair landing remains open.
2. The distant curtain was still a single colour. The distant mesh now carries the base band, piers, slits, shield and all the principal roofs. The near wall has a sloping foot, spouts and individual stones on both faces.
3. Compared with picture 04 the old blue leaves dominated the foreground. The beds now have low rounded plants, 19 blooms per bed, clipped edges and chamfered inner corners to pass the sundial. Two pears grow along the dividing wall. The gate still puts more of the foreground in shadow than in 04.
4. The first close view showed firewood against the open kitchen door leaf. I moved the logs back along the wall. Crates and barrels sit below the kitchen lights. The hay cart stands clear of the cart ramp. The range uses the retaining wall as a backstop, with the two racks outside the shooting lanes.
5. I lifted the portcullis teeth above the central 4 m cart clearance, closed a strip of sky between the gate corbels, added depth around the keep lights and repeated the shield motif on the hall standards.

### Checks and reproduction

The curtained openings are on the dais beside the hearth and in the records partition beside the treasury. Both are 1.4 by 2.3 m. Each door stand looks inward 0.7 m behind the cloth. The private apartments remain unbuilt.

Workshop check passed with 35,277 near and 4,231 distant triangles, 45.5 m height, 92 by 74 m plot, 0.7 and 0.9 m projections, 38 lamps and 389 colliders. All 71 stands are reachable. There are 12 work, 11 guard, 12 visit, 24 sit (16 in the hall), 8 pray, 2 train and 2 door. Minimum stand spacing is 1.35 m.

Run `dotnet run -c Release --project review/verify.csproj` to check 6,479 sections including the wall circuit, keep stairs, curtain approaches, standing positions and training lanes. Zero clearance failures. The single-height map and live camera caveat above still apply.

Run `dotnet run -c Release --project review/verify.csproj -- save` to reproduce Outside, Gate, Court, Upper, Garden and Hall with the workshop renderer. Outside uses the distant mesh at 300 m from the origin. Garden uses a shifted field of view at eye height to frame both flowers and flag. The people are the workshop's stand markers.
