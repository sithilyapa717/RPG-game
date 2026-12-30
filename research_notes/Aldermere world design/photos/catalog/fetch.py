from collect import *
from PIL import Image
import io,time
ids=[0,3,4,5,8,14,15,16,18,20,24,106,107,111,113,117,123,124,125,132,135,138,200,201,203,204,206,211,213,214,217,218,220,222,307,318,319,322,323,324,327,328,329,400,401,402,404,405,406,408,510,512,515,516,519,521,522,523,527,528,530,606,607,609,610,611,614,615,621,622,624,626,627,630,702,706,707,721,723,728,737]
def fetch(i):
 p=json.load(open(str(i//100)+'.json'))[i%100]
 if os.path.exists('../'+str(i)+'.jpg'):return
 try:
  if not p['thumb'].startswith(('https://upload.wikimedia.org/wikipedia/commons/','https://thumb.wikimedia.org/wikipedia/commons/')):return
  r=s.get(p['thumb'].split('?')[0],timeout=15)
  if r.status_code!=200:print(i,r.status_code,r.headers.get("Retry-After"),flush=True);return
  im=Image.open(io.BytesIO(r.content));im.thumbnail((1100,1100));im.convert('RGB').save('../'+str(i)+'.jpg',quality=90)
  time.sleep(2)
 except Exception as e:print(i,e,flush=True)
if __name__=='__main__':
 with concurrent.futures.ThreadPoolExecutor(2) as pool:list(pool.map(fetch,ids))


