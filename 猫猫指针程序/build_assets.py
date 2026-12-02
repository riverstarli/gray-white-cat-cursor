from pathlib import Path
import struct
import numpy as np
from PIL import Image,ImageDraw,ImageOps

root=Path(__file__).resolve().parent
roles="Arrow Help AppStarting Wait Crosshair IBeam NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Hand".split()
# Coordinates in the approved design tiles, before trimming.
spots=[(42,160),(40,171),(31,174),(119,244),(174,201),(71,199),(24,278),(153,195),(68,162),(137,184),(171,155),(156,189),(156,177),(146,35),(70,95)]
for n,(role,spot) in enumerate(zip(roles,spots),1):
    path=next((root.parent/'猫猫指针设计稿').glob(f'{n:02d}-*.png'))
    im=Image.open(path).convert('RGBA')
    arr=np.array(im).astype(int)
    rgb=arr[:,:,:3]
    # Fill the silhouette bounded by the dark pixel-art outline.
    edge=((rgb.max(2)<164)|(rgb.max(2)-rgb.min(2)>22))&(arr[:,:,3]>100)
    mask=ImageOps.expand(Image.fromarray(edge.astype('uint8')*255),1)
    ImageDraw.floodfill(mask,(0,0),128)
    mask=mask.crop((1,1,im.width+1,im.height+1)).point(lambda v: 0 if v==128 else 255)
    im.putalpha(mask)
    box=mask.getbbox()
    im=im.crop(box)
    entries=[]; frames=[]
    for size in (32,48,64,96,128):
        scale=(size-2)/max(im.size)
        w,h=[max(1,round(v*scale)) for v in im.size]
        left,top=(size-w)//2,(size-h)//2
        frame=Image.new('RGBA',(size,size))
        frame.paste(im.resize((w,h),Image.Resampling.LANCZOS),(left,top))
        if size==128 and n==1: frame.save(root/'assets'/'preview.png')
        hx=min(size-1,max(0,left+round((spot[0]-box[0])*w/im.width)))
        hy=min(size-1,max(0,top+round((spot[1]-box[1])*h/im.height)))
        data=np.array(frame)[::-1]
        xor=data[:,:,[2,1,0,3]].tobytes()
        bits=np.packbits(data[:,:,3]==0,axis=1)
        andmask=np.pad(bits,((0,0),(0,(-bits.shape[1])%4))).tobytes()
        blob=struct.pack('<IiiHHIIiiII',40,size,size*2,1,32,0,len(xor),0,0,0,0)+xor+andmask
        entries.append(struct.pack('<BBBBHHII',size,size,0,0,hx,hy,len(blob),86+sum(map(len,frames))))
        frames.append(blob)
    (root/'assets'/f'{role}.cur').write_bytes(struct.pack('<HHH',0,2,5)+b''.join(entries+frames))
