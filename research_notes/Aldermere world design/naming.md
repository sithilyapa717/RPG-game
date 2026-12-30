# The names kept at first bell

[The register](names.csv) contains 587 whole given names and house names across six traditions. Order is an editorial preference within a tradition. Never build a name by rolling syllables. A name may be ordinary enough to recur. A person ID must be unique.

| Tradition | Custom and reason |
|---|---|
| Ford | Court clerks keep inherited names and distinguish namesakes by street or shop. |
| Tor | Quarry lineages preserve old place and craft names even after leaving the mountains. |
| Mere | River families often honor a ferry keeper or grandparent. Boats and landing names serve as spoken qualifiers. |
| Fields | Lease rolls preserve the holding name. A new tenant does not automatically become kin. |
| Wood | Woodland families keep a home grove or inherited byname. |
| Port | Birth names travel with sailors. A port of origin may distinguish two signatories. |

## During world generation

Keep named people from the Bible first, including exceptional house names such as Vey that remain reserved to the written lineage. A clerk accepts a single established name. Preserve an original spelling, alternative spoken forms, dates and the people who know each alias. A migrant brings their naming tradition. Residence is only a fallback when earlier records are absent.

Construct founding households before dependent children. Among available house names choose the least represented locally within a tradition, breaking ties by register order. Preserve both adults' names. A household agreement selects a transmitting line at each birth. The test uses the first recorded parent. Adopted children can retain their birth name. The game must record public parenthood separately, never reveal hidden kin through an automatic surname. Start with a named relative selected for honor, then local given names. Exclude names already used in the home. Prefer fewer exact local collisions, then honor, then lower town usage, then dictionary order. Reserve each result once. If all options are exhausted, allow a namesake and ask for a distinguishing byname.

A child of Eda and Martin can be named after Nell's family even after the parents move. The named Jo and Ada remain fixed by canon. Two people called Mara Reed can appear as “Mara Reed, the healer” and “Mara Reed of Eastmere” only when the listener knows that distinction. Use a visible seal or witness for contracts. Store the chosen name on first assignment. Never recompute names from a changing census. Marriage, adoption, apprenticeship or exile can add an alias through a dated event.

## What runs today

[The naming code](benchmark/naming.py) assigns names to the [16,000-row test roster](benchmark/sample-roster.csv) without random selection. It sorts founders before children and resolves ties by age and permanent ID. The test uses home geography for initial tradition and one designated transmitting parent. The optional canon and honor inputs are hooks for the full biography generator. The sample deliberately omits the authored cast. The same input roster yields the same assignments in reverse input order. Names can repeat across households. With seed 1459 the sample has 8,065 distinct full names. Never use a name as a save key.

Run `python benchmark/naming.py` from the chapter folder to regenerate the sample and check inherited surnames, replay order and household distinctions. The production version still needs historical migration, alias displays, living changes and the named cast. Freeze register revisions in each campaign.
