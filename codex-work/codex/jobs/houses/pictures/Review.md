# House studies

[Weavers Bend](WeaversBend_view.png) looks down the two occupied frontages towards a T junction. [Shuttle](RowB_view.png) is the district 2 example with a neighbouring tile roof. [Orchard Lane](OrchardLane_view.png) shows the cottage eaves. Individual fronts run left to right in ABCD.png, EFGH.png, abcde.png and fghi.png.

## What changed in the renders

- The loom lights crowded the door. The revised group leaves room for the jars. Long braces now miss the openings, with shorter beam ends in between.
- The interior floor shimmered along the projecting front. The sample slabs end at the inside of the ground wall. The front supplies the remaining strip and soffit.
- Similar ground floors made the shops hard to tell apart. The bread shelf, projecting apothecary window and stone entry now have different profiles. The cloth factor's hoist is shortened to clear the street.
- At the rear, identical spacing made the windows look stamped out. Spacing and sill groups now vary. The tall additions have fewer lights than the principal floors.
- Country houses needed deeper silhouettes. The thatch now has a kicked edge, with exposed rafters and a low binding course. The stone cottages have alternating corner blocks.

## Geometry sweep

500 seed and placement combinations per type at each height from one to five storeys. Each was built closed, open and distant. The five integer columns give maximum triangle counts for closed, open and distant at three storeys, then open and distant across all heights. Ratio is distant divided by closed. Extras give maximum projection along Z and excess width on a party side in metres. The sweep checked the two sides of the clear door against open colliders. It used the workshop stub. The moving leaf and furnished simulation interior are separate.

    A 2119 3317 129 3715 157 worst ratio 0.118 (491 n=1) failures 0 extras 1.1050/0.00000
    B 2006 3210 118 3584 146 worst ratio 0.097 (343 n=1) failures 0 extras 1.1850/0.00000
    C 2272 3530 152 3896 178 worst ratio 0.108 (51 n=1) failures 0 extras 1.1050/0.00000
    D 2316 3678 132 3956 158 worst ratio 0.085 (79 n=5) failures 0 extras 1.1890/0.00000
    E 2108 3442 138 3700 164 worst ratio 0.108 (51 n=1) failures 0 extras 1.1050/0.00000
    F 2296 3762 152 3892 174 worst ratio 0.111 (51 n=1) failures 0 extras 1.1050/0.00000
    G 2197 3501 133 3795 159 worst ratio 0.084 (363 n=5) failures 0 extras 1.1850/0.00000
    H 2025 3369 151 3707 177 worst ratio 0.113 (51 n=1) failures 0 extras 0.6500/0.00000
    a 2068 3100 104 3526 134 worst ratio 0.066 (136 n=5) failures 0 extras 0.9340/0.00000
    b 2124 3156 104 3586 134 worst ratio 0.064 (136 n=5) failures 0 extras 0.6500/0.00000
    c 1932 3072 110 3462 138 worst ratio 0.068 (1 n=5) failures 0 extras 0.6500/0.00000
    d 1941 3015 115 3441 145 worst ratio 0.075 (1 n=5) failures 0 extras 0.6500/0.00000
    e 2138 3278 132 3668 160 worst ratio 0.073 (17 n=5) failures 0 extras 0.6500/0.00000
    f 1966 2978 104 3404 134 worst ratio 0.067 (1 n=5) failures 0 extras 0.6500/0.00000
    g 2104 3136 104 3562 134 worst ratio 0.065 (63 n=5) failures 0 extras 0.9340/0.00000
    h 2138 3278 132 3668 160 worst ratio 0.073 (290 n=5) failures 0 extras 0.6500/0.00000
    i 2083 3381 127 3735 153 worst ratio 0.069 (7 n=5) failures 0 extras 0.9340/0.00000
