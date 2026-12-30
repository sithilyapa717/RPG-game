from fetch import *
os.chdir('..')
from html import escape as h
from pathlib import Path
from collections import defaultdict
import csv
groups=[
("Homes and workshops","Start with two wall bays, a corner post, one narrow door and a broad shutter. Let a shop open onto the lane while the rear room stays private. Modern museum fittings and nearby buildings mix periods."),
("Power and service","Look for a gate that filters visitors, a hall where they can be seen and smaller doors that allow household work to continue. Ruins, later additions and retrospective drawings preserve different kinds of evidence."),
("Streets and crossings","Trace the open ground between buildings. Test a cart turn, a busy lane and a passing place. Ignore asphalt, modern furniture, signs and vehicles. Surviving streets are layered over centuries."),
("Grain and machinery","Repeat the roof frame and make the entry generous enough for loads. Use later mills to study how parts fit together. Their fittings and power systems can be much later than our setting."),
("Care and communal halls","Study public thresholds and private ranges separately. St Cross is an almshouse precedent. Barley Hall shows a reconstructed domestic interior. Neither establishes the layout of a clinical ward."),
("Seasons and households","Use calendar pictures and manuscripts for posture, headwear and the arrangement of work. The French courtly calendar and the English Luttrell Psalter reflect different patrons. Scale and color are pictorial."),
("Trades and food","Block the work surface before drawing the tool. Find where hands meet props. A repeated action should read from above, even with no finger animation. These images include European comparisons beyond England."),
("Arms and equipment","Read helmet rim, shoulder width, armor length and grip. Mix cheap cloth silhouettes with occasional armored specialists. Includes earlier and continental comparisons. Keep social rank independent of body shape.")]
notes={3:"Separate the raised store from the low shed.",4:"Compare the spacing of public fronts.",5:"Vary the wall fill while keeping the same roof.",14:"Put cloth and bedding on a simple box frame.",15:"Preserve a clear path around the furniture.",16:"Give stock a separate access point.",18:"Use the roof as the main household landmark.",20:"Model one truss for repeated use.",24:"Build the shutter as a hinged prop.",107:"Separate arrival from inner access.",111:"Trace routes before blocking out walls.",132:"Test a visitor queue and a returning patrol.",135:"Read nested boundaries from the game camera.",138:"Keep working animals close to a service route.",201:"Test sight lines across the water.",203:"Give walkers a shallow alternative crossing.",211:"Check camera clipping below overhangs.",220:"Use the tower as a navigation marker.",323:"Reserve a long uninterrupted ridge for the large store.",324:"Size the portal against a loaded wagon.",400:"Place seating outside the main flow.",405:"Design a simple handout interaction.",510:"Study the grouping of mourners.",516:"Read indoor and outdoor work in a single image.",522:"Trace repeated field gestures.",528:"Separate serving space from seating.",530:"Study the visual hierarchy around the rider.",607:"Make the weighing step legible from the doorway.",611:"Read public visibility as part of punishment.",615:"Keep the hearth and rotation axis visible.",621:"Repeat round loaves to show stock level.",626:"Vary field rows by harvest progress.",721:"Preserve the helmet profile at distance.",728:"Indicate rivets with painted dots at close range only."}
rows=[]
for i in ids:
 fn=str(i)+'.jpg'
 if not os.path.exists(fn):continue
 p=json.load(open('catalog/'+str(i//100)+'.json'))[i%100]
 with Image.open(fn) as im:
  im.verify()
 title=p['name'].rsplit('.',1)[0].replace('_',' ')
 rows.append(dict(file=fn,section=groups[i//100][0],title=title,study=notes.get(i,''),artist=p.get('Artist') or 'Uncredited',source=p['page'],license=p['LicenseShortName'],terms=p.get('LicenseUrl',''),change='JPEG preview, scaled to fit where needed'))
with open('credits.csv','w',encoding='utf-8-sig',newline='') as f:
 w=csv.DictWriter(f,fieldnames=rows[0].keys()); w.writeheader();w.writerows(rows)
out="""<!doctype html><html lang=en><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1"><title>Aldermere • Visual fieldbook</title>
<style>*{box-sizing:border-box}body{max-width:1490px;margin:auto;background:#f6f2e8;color:#213b34;font:17px/1.5 Georgia,serif;padding:4vw}a{color:#146555}header{border-top:5px solid #be753d;padding-top:22px}h1{font:normal clamp(42px,6vw,88px)/1 Georgia;letter-spacing:-.04em;margin:.25em 0}h2{font:normal 36px/1.1 Georgia;margin:0}p{max-width:70ch}nav{display:flex;gap:8px;flex-wrap:wrap}nav a{border:1px solid #9da69c;text-decoration:none;padding:7px 11px;border-radius:3px}nav a:hover{background:white}section{margin-top:50px;padding-top:22px;border-top:1px solid #9da69c}.grid{display:grid;gap:18px;grid-template-columns:repeat(auto-fill,minmax(min(100%,285px),1fr))}article{background:#fffdf7;overflow-wrap:anywhere;padding:12px}img{display:block;background:#eae7df;width:100%;height:260px;object-fit:contain}h3{margin:12px 0 6px;line-height:1.25;font-size:20px}small,nav,b{font:14px/1.45 system-ui,sans-serif}b{letter-spacing:.15em;color:#99552a}small{display:block;color:#525d54}article p{margin:8px 0}.top{float:right;font:14px system-ui}</style>
<header id=top><b>ALDERMERE &nbsp; / &nbsp; ART DIRECTION &nbsp; 01</b><h1>Visual fieldbook</h1>"""
out+=f'<p>{len(rows)} photographs, illustrations and plans for a low-poly estate. Select a picture to enlarge it offline. Titles link to the original Wikimedia Commons records. All images are JPEG previews, scaled where needed, with their individual rights shown below. <a href="credits.csv">Credits spreadsheet</a>.</p></header><nav>'
for i,(name,_) in enumerate(groups):out+=f'<a href="#g{i}">{i+1:02} · {name}</a>'
out+='</nav>'
for i,(name,intro) in enumerate(groups):
 out+=f'<section id="g{i}"><a class=top href="#top">↑ Index</a><h2>{name}</h2><p>{intro}</p><div class=grid>'
 for r in rows:
  if r['section']!=name:continue
  fn,title,study,artist,url,lic,terms=[h(r[x]) for x in ['file','title','study','artist','source','license','terms']]
  if terms:lic=f'<a href="{terms}">{lic}</a>'
  out+=f'<article><a href="{fn}"><img loading=lazy src="{fn}" alt="{title}"></a><h3><a href="{url}">{title}</a></h3><p>{study}</p><small>{artist} · {lic}</small></article>'
 out+='</div></section>'
Path('index.html').write_text(out+'</html>',encoding='utf8')
print(len(rows),[row['file'] for row in rows])

