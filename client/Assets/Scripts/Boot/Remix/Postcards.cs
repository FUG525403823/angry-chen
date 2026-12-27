using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        // One photograph per map and creature. Rebuild a lost GPU surface on demand.
        readonly RenderTexture[] album=new RenderTexture[18];
        int heroMap;
        public int HomeMap => Mode>=Mode.Cull ? Map:0;
        public void SelectAction(Mode mode,int map,int difficulty)
        {
            Mode=mode; Map=mode==Mode.Ranch?0:map; Difficulty=difficulty;
            Show(Page.Home);
        }
        void DecorateHome(int map)
        {
            if(scenery.Map!=map) { scenery.Dispose(); scenery=new Scenery(transform,map); }
            if(heroMap!=map) {
                hero.Root.gameObject.SetActive(false);
                Destroy(hero.Root.gameObject);
                hero=new Flock(transform,Breed.Boss,map);
                heroMap=map;
            }
        }
        static void Compose(Camera cam,Flock subject,int map,float time,bool poster)
        {
            float y=map==1 || map==5 ? 1.14f : map==3 ? 1.76f : 1.35f;
            float pitch=map==1?-6:map==5?-6:map==2?-4:map==3?1:-3;
            float heading=map==0?0:map==1?3:map==2?18:map==3?-12:map==4?5:6;
            var yaw=Quaternion.Euler(0,heading,0);
            var offset=map==3?V.left*4.19f:map==4?V.forward*5.9f:V.zero;
            cam.fieldOfView=poster?41:46;
            float depth=poster?5.85f:5.05f;
            if(map==2 || map==3 || map==1) depth+=.25f;
            cam.transform.SetPositionAndRotation(offset+yaw*At(0,y,-7.3f),Quaternion.Euler(pitch,heading,0));
            var pos=offset+yaw*At(poster?2.48f:1.58f,0,-7.3f+depth);
            subject.Place(new Sheep { Id=301, Radius=poster?1.07f:1.01f, At=new Point(pos.x,pos.z),
                Yaw=heading+208+Mathf.Sin(time*.7f)*6 },0,time,true);
        }

        // Run only outside a fight. Restore the active camera, sun and fog even when
        // the player changes location while viewing the route vote.
        public Texture Photo(int id)
        {
            if(album[id] && album[id].IsCreated()) return album[id];
            if(album[id]) Destroy(album[id]);
            bool scene=id<6, boss=id<12;
            int map=id%6;
            var old=RenderTexture.active;
            bool showHero=hero.Root.gameObject.activeSelf;
            bool showArena=arenaRoot.gameObject.activeSelf;
            bool showView=view.gameObject.activeSelf;
            var studio=Child(transform,"Postcard");
            var cam=Child(studio,"Lens").gameObject.AddComponent<Camera>();
            cam.enabled=false; cam.allowHDR=false; cam.nearClipPlane=.05f;cam.farClipPlane=148;
            Scenery set=null;
            int w=scene?(map==0?1152:816):336;
            int h=scene?w/2:224;
            var buffer=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            try {
                hero.Root.gameObject.SetActive(false);
                arenaRoot.gameObject.SetActive(false);
                view.gameObject.SetActive(false);
                cam.targetTexture=buffer;
                var actor=new Flock(studio,boss?Breed.Boss:Breed.Ram,map);
                if(scene) {
                    scenery.Root.gameObject.SetActive(false);
                    set=new Scenery(studio,map);
                    Compose(cam,actor,map,1.75f,true);
                    set.Animate(1.75f);
                    if(map==2) set.Effects(new State { Elapsed=650 });
                    cam.clearFlags=CameraClearFlags.Skybox;
                } else {
                    cam.clearFlags=CameraClearFlags.SolidColor;
                    cam.backgroundColor=Color.clear;
                    cam.orthographic=true;cam.orthographicSize=1.21f;
                    var offset=V.up*700;
                    actor.Place(new Sheep{Id=55,Radius=.7f,At=new Point(0,0),Yaw=207,Elite=boss?0:map+1},0,.7f,true);
                    actor.Root.position+=offset;
                    cam.transform.position=offset+At(0,1.4f,-6);
                    cam.transform.LookAt(offset+V.up*.97f);
                }
                cam.Render();
                var card=new RenderTexture(w,h,0,RenderTextureFormat.ARGB32) {
                    name="Postcard "+id, useMipMap=true, autoGenerateMips=true,
                    filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp };
                Graphics.Blit(buffer,card);
                return album[id]=card;
            } finally {
                cam.targetTexture=null;
                RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(buffer);
                set?.Dispose();
                studio.gameObject.SetActive(false);
                Destroy(studio.gameObject);
                scenery.Root.gameObject.SetActive(true);
                scenery.Activate();
                view.gameObject.SetActive(showView);
                hero.Root.gameObject.SetActive(showHero);
                arenaRoot.gameObject.SetActive(showArena);
            }
        }
        void DropPhotos() { foreach(var photo in album) if(photo) Destroy(photo); }
    }

    // The photograph and its frame share a slant. Crop excess at the edges,
    // so circles stay round as the same image moves between cards and banners.
    internal sealed class Print : RawImage
    {
        public float Slant;
        protected override void OnPopulateMesh(VertexHelper h)
        {
            h.Clear();
            if(!texture) return;
            var r=rectTransform.rect;
            float ratio=r.width/r.height*texture.height/texture.width;
            float x=Mathf.Min(1,ratio)*.5f, y=Mathf.Min(1,1/ratio)*.5f, s=Slant*.5f;
            h.AddVert(new Vector3(r.xMin-s,r.yMin),color,new Vector2(.5f-x,.5f-y));
            h.AddVert(new Vector3(r.xMin+s,r.yMax),color,new Vector2(.5f-x,.5f+y));
            h.AddVert(new Vector3(r.xMax+s,r.yMax),color,new Vector2(.5f+x,.5f+y));
            h.AddVert(new Vector3(r.xMax-s,r.yMin),color,new Vector2(.5f+x,.5f-y));
            h.AddTriangle(0,1,2); h.AddTriangle(2,3,0);
        }
    }
    internal sealed partial class Overlay
    {
        static Print Picture(Transform root,RemixGame g,int id,float x,float y,float w,float h,float slant=0)
        {
            var photo=g.Photo(id);
            var print=Rect(root,"Photo",x,y,w,h).gameObject.AddComponent<Print>();
            print.Slant=slant; print.texture=photo; print.raycastTarget=false;
            return print;
        }
    }
}
