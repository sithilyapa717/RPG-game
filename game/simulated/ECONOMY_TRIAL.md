# Estate food, careers and education

The regional model uses a daily step. In the scene it excludes the 24 local characters. A standalone regional run starts with the full roster of 16,000. The detailed household and regional ledgers are separate. The N panel shows the estate food total, scarcity index and school cost. The save name is estate-v4.save. Older files stay untouched.

## Who teaches a child

The roster has two parent slots without identifying a father. Both parents can transmit a trade. A guardian can teach in place of a parent. The regional model favours an available producer when just one parent works in agriculture. Otherwise the child's temperament breaks the tie. Starting at eight, each month of available instruction builds practice. Switching occupations halves earlier practice. At 18, training raises the chance of choosing the family trade from 60% up to 90%. A farm claim or advanced schooling can take precedence. The alternative can be farm work during shortages, smithing or general labour.

Agricultural claims pass at retirement or death, favouring trained children and then a surviving partner. A claim abstracts use of the farm, herd and tools. There is no parcel map or separate equipment title. A new worker can take up an additional plot. No land scarcity or soil exhaustion is simulated yet.

## What it costs

The course fee of 1,200 copper is a provisional design choice. Initial regional pocket money ranges from 5 to 40 copper per person. A minority of households have merchant savings established before day one. High-priority savers can set aside up to three copper per working month after protecting a 24-copper balance. At that maximum, two people would need 200 months to save the full amount from zero. Many never reach it.

At ages 10 through 16 a regional household can pool savings and available cash above a debt and living allowance. One payment covers the course. School operations return funds to the public market over time. Study can lead to guard or warden work. Regional school attendance abstracts lessons and board. The detailed trial uses the existing 10–17 intake, campus capacity, meal checks and vacations. It now charges only on first admission and lets eligible guardians set aside money. Successful home lessons record an occupation and practice count. Local children do not age into autonomous workers yet. The court test gives three pupils explicit starting funds for comparing patronage.

## How an estate survives winter

- Districts start with 55 days of stored food plus an estate reserve of 12 days. These are declared opening balances from the previous season. The earlier trial began with four personal portions each and no granary. The results reflect several changes together.
- Farm work accumulates over three 90-day growing periods. Each harvest varies by district. The final 95 days are winter. Herders continue producing at reduced rates.
- Merchants, traders and carters move surplus. Municipal carriers can supplement capacity. Districts share deliveries in proportion to their shortfall against a fortnight of food. The reserve covers unmet demand. Imports have finite stock, transport limits and treasury costs. Overflow can spoil.
- A monthly price index from 1 to 5 responds to food cover and labour shortages. It adjusts market dues, farm pay and the likelihood of retraining. Households consume communal rations before personal food. Individual bids, cart paths, private grain transactions and local price bargaining remain outside this model.
- Treasury subsidies or personal funds help recruit new producers. Unattached workers without dependent children or strong local ties can move to a settlement with a labour deficit. This is limited work migration.
- If district stocks and personal supplies run out, capable adults may forage. They may return empty-handed, gather two portions, suffer an injury or die. Patrols and dangerous districts matter through local threat levels. Wildlife populations are deferred.
- Hunger and poor health delay pregnancy. Debt, grief, financial strain and severe scarcity increase the expected wait. Having little cash alone no longer prevents conception.

## Tests

From trials/Households run the following commands.

    dotnet run -c Release -- estate
    dotnet run -c Release -- check
    dotnet run -c Release -- decade 1459 100
    dotnet run -c Release -- decade 17
    dotnet run -c Release -- decade 83

The estate test deliberately empties household and district stores, disables day-one imports and later gives the treasury money and a limited outside supplier. The controlled run recorded 1,453 trips, 1,698 portions gathered, three fatal forest encounters on day one and 20,000 imported portions. Other checks cover succession at age 18, tuition, inheritance, theft, guardianship, school access, save replay and political comparisons.

The annual audit reconciles living population, household membership, marriages, cause of death, cash including savings, school payments, food stores, harvest, imports, consumption and spoilage. In the CSV, births and deaths are annual. Careers through forest trips are cumulative. Reserve is total stored food across the estate and all districts. An empty-day or extinction-day value of zero means the event has not occurred.

## Ten-year outcomes

Each seed starts with the same 16,000 roster. The original famine results remain in [decade.csv](../../trials/Households/decade.csv). The updated [annual comparison](../../trials/Households/economy-decade.csv) uses the same three seeds.

| Seed | Year ten population | Hunger deaths | Entered family trade | All new careers | Paid admissions |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1459 | 15,686 | 0 | 3,648 | 4,374 | 45 |
| 17 | 15,707 | 0 | 3,713 | 4,377 | 35 |
| 83 | 15,682 | 0 | 3,712 | 4,383 | 42 |

The career metric counts a match with the learned or preferred family occupation, even if the adult later retrains. Admissions accumulate across years and include children who have not graduated. These columns do not use the same denominator. In seed 1459 the first ten years included 47 hires into production, six workers relocating and 620 transfers of farm claims. The other seeds are ten-year tests only.

The controlled overflow check adds twelve million portions to one district. Stored food and discarded surplus must reconcile after carting and consumption. Storage above the estate target of 190 days is discarded from the central reserve first, then from overstocked districts.

## Century check

[Annual records for seed 1459](../../trials/Households/economy-century.csv) cover 36,500 simulated days. The estate had 15,686 residents in year 10, 17,880 in year 50 and 19,149 in year 100. The city ended with 6,550 residents. No starvation deaths were recorded. The last year ended with 6,067 working-age producers and 1,951,456 stored portions. One forest trip was triggered in this ordinary century. The controlled shortage test covers the rare encounter path.

Of 29,057 new careers, 25,846 matched the family trade. The high preference for agricultural mentors and the lack of a land limit can exaggerate food security. Only 54 regional pupils enrolled over the full century, 45 in the first decade. Opening merchant wealth makes access much easier for the first generation than later ones. Fees are deliberately high, but the current distribution risks starving the academies of students. These results describe one long seed and two shorter controls. They do not establish permanent stability.
