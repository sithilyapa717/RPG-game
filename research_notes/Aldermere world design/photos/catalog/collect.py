import requests,json,concurrent.futures,bs4,os
os.chdir(os.path.dirname(os.path.abspath(__file__)))
s=requests.Session()
s.headers['User-Agent']='AldermereVisualResearch/1.0 (local art study; https://openai.com/) requests'
def clean(x):return ' '.join(bs4.BeautifulSoup(x,'html.parser').get_text(' ',strip=True).split())
def load(arg):
 i,t=arg
 try:
  j=s.get('https://en.wikipedia.org/w/api.php',params=dict(action='query',format='json',generator='images',titles=t,gimlimit=100,prop='imageinfo',iiprop='url|extmetadata',iiurlwidth=960,iiextmetadatafilter='Artist|LicenseShortName|LicenseUrl|ImageDescription|Credit'),timeout=25).json()
  rows=[]
  for k,p in j['query']['pages'].items():
   if 'imageinfo' not in p or not p['title'].lower().endswith(('.jpg','.jpeg','.png')):continue
   f=p['imageinfo'][0]
   m={k:clean(v['value']) for k,v in f['extmetadata'].items()}
   if not m.get('LicenseShortName','').startswith(('CC BY','CC0','Public domain')):continue
   rows.append(dict(name=p['title'][5:],url=f['url'],thumb=f.get('thumburl'),page=f['descriptionurl'],**m))
  json.dump(rows,open(str(i)+'.json','w'))
  print(i,len(rows),flush=True)
 except Exception as e: print(i,str(e),flush=True)
if __name__=='__main__':
 titles=['Weald and Downland Living Museum|Wealden hall house|Bayleaf farmhouse|Medieval Merchant\'s House','Goodrich Castle|Stokesay Castle|Great Chalfield Manor|Penshurst Place','The Shambles|Lavenham|Lacock|Castle Combe|Clun Bridge','Tithe Barn, Bradford-on-Avon|Great Coxwell Barn|Cressing Temple|Bourn Windmill|Watermill|Medieval agriculture','Hospital of St Cross|The Hospital of St Thomas the Martyr of Eastbridge|Great Hall, Winchester Castle|St Mary\'s Guildhall, Coventry|Barley Hall','Luttrell Psalter|Tacuinum Sanitatis|Très Riches Heures du Duc de Berry','Medieval cuisine|Medieval medicine of Western Europe|14th century in European fashion|15th century in European fashion','Medieval warfare|Arming sword|Sallet|Gambeson|Brigandine|Pottage|Medieval household']
 with concurrent.futures.ThreadPoolExecutor(3) as pool:list(pool.map(load,enumerate(titles)))

