using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed class Turntable : MonoBehaviour, IDragHandler, IScrollHandler, IPointerClickHandler
    {
        Camera lens;
        RenderTexture canvas;
        Transform holder;
        float yaw=72, pitch, released, zoom=1, zoomGoal=1, shotAt=-5, baseSize;
        Transform mechanism, flash, shell;
        V extents;
        int kind, variant, rounds, id, gadget;
        bool melee;
        int strikeStep;
        Quaternion strikeFrom=Quaternion.identity, strikeRotation=Quaternion.identity;
        bool manual;
        float idleOrbit;
        public Action PreviewSound;
        public Action<bool> ZoomHint;
        public const int FrameWidth=1280, FrameHeight=552;
        Vector2 framing;
        V station;
        bool hint;
        public Vector2 Framing => framing;
        public float Zoom => zoom;
        public bool Ejecting => shell && shell.gameObject.activeSelf;
        Squad actor;
        Player dressed;
        public void Display(int gun,int skin,int mod,bool outfit,Turntable previous,int role,FieldKit kit,int gadgetId=-1)
        {
            gadget=gadgetId;
            id=Data.Loadouts[role,gun]; kind=id==8?1:gun; variant=mod;
            melee=role==2 && gun!=0;
            var root=Child(transform,"Studio");
            root.localScale=V.one;
            root.position=At(0,-700,0);
            var pivot=Child(root,"Turntable");
            holder=pivot;
            var weapon=Child(pivot,"Exhibit");
            var bounds=new Bounds();
            if(gadget>=0) {
                yaw=153;
                Put(weapon,GadgetModel.Make(gadget),default,false);
            } else if(outfit) {
                yaw=154;
                weapon.localPosition=V.down*(kit.Suit==0?.99f:1.055f);
                actor=new Squad(weapon,0);
                dressed=new Player {Hp=100,Skin=skin,Role=role,Gun=gun,Mods=mod<<(gun*2),Kit=kit};
                actor.Pose(dressed,0,0,true);
            } else for(int i=0;i<=(int)Part.Accessory;++i) {
                if(!GearMesh.HasPart(id,(Part)i) || kind==2 && i==(int)Part.Feed) continue;
                var piece=GearMesh.Mount(weapon,gun,skin,mod,(Part)i,false,role,kit);
                if(i==1) mechanism=piece;
                var local=piece.GetComponent<MeshFilter>().sharedMesh.bounds;
                if(i==0) bounds=local; else bounds.Encapsulate(local);
            }
            if(!outfit && gadget<0) {
                extents=bounds.extents;
                weapon.localPosition=-bounds.center;
                if(!melee) {
                    flash=Put(weapon,Armory.FlashMesh(),default,false);
                    shell=Put(weapon,Brass.Model(kind),default,false);
                    shell.GetComponent<MeshRenderer>().sharedMaterial=Resources.Load<Material>("RemixGear");
                }
            }
            else if(outfit) Put(weapon,Cached("Fitting dais",a=>{
                a.Tube(V.down*.13f,V.up*.012f,.91f,.88f,0x26354d,22);
                a.Ring(V.up*.018f,.87f,.033f,Lit(Mint),30,true);
                a.Ring(V.up*.017f,.69f,.014f,0x6687aa);
            }),default,false);
            // Detach the model from canvas scaling in both the game and the capture camera.
            if(previous && previous.id==id && (previous.actor!=null)==outfit && previous.gadget==gadget) {
                // Preserve a chosen angle when comparing two parts on the same weapon.
                manual=previous.manual; framing=previous.framing;
                yaw=previous.yaw; pitch=previous.pitch;
                zoom=previous.zoom; zoomGoal=previous.zoomGoal; released=previous.released;
            }
            root.SetParent(null,false);
            root.position=At(0,-700,0);
            studio=root;
            lens=Child(root,"Inspect",At(0,.08f,-1.8f)).gameObject.AddComponent<Camera>();
            lens.transform.LookAt(root);
            station=lens.transform.localPosition;
            lens.enabled=false;
            lens.orthographic=true;
            baseSize=gadget>=0?.84f:outfit?(kit.Suit==0?1.22f:1.32f):Mathf.Max(.146f,bounds.size.z*.27f);
            lens.orthographicSize=baseSize;
            lens.nearClipPlane=.1f;lens.farClipPlane=4;
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=Overlay.Alpha(Overlay.Dark,0);
            lens.allowHDR=false;lens.allowMSAA=true;
            canvas=RenderTexture.GetTemporary(FrameWidth,FrameHeight,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            lens.targetTexture=canvas;
            GetComponent<RawImage>().texture=canvas;
            Draw();
        }
        Transform studio;
        void TakeControl() {
            if(!manual) yaw+=idleOrbit;
            manual=true; released=Time.unscaledTime;
        }
        public void OnDrag(PointerEventData e)
        {
            e.eligibleForClick=false;
            TakeControl();
            float pixelHeight=GetComponent<RectTransform>().rect.height*GetComponentInParent<Canvas>().scaleFactor;
            if(e.button==PointerEventData.InputButton.Right) {
                // Express translation in unzoomed half-heights so swapping a part
                // preserves the region under inspection, regardless of resolution.
                if(zoom>1) framing+=e.delta*(2/Mathf.Max(1,pixelHeight*zoom));
            } else {
                float speed=410/Mathf.Max(1,pixelHeight);
                yaw+=e.delta.x*speed*.42f;
                pitch=Mathf.Clamp(pitch-e.delta.y*speed*.25f,-52,52);
            }
        }
        public void OnScroll(PointerEventData e) {
            TakeControl();
            zoomGoal=Mathf.Clamp(zoomGoal*Mathf.Pow(1.16f,e.scrollDelta.y),.86f,2.3f);
        }
        public void OnPointerClick(PointerEventData e) {
            if(e.button==PointerEventData.InputButton.Right) ResetAngle();
            else if(e.button==PointerEventData.InputButton.Left) Fire();
        }
        public void ResetAngle() {
            manual=false;
            yaw=gadget>=0?153:actor==null?72:154;
            pitch=0; zoomGoal=1; framing=Vector2.zero; released=Time.unscaledTime;
        }
        public void Fire() {
            float age=Time.unscaledTime-shotAt;
            if(actor!=null || gadget>=0 || age<(melee?(kind==2?.55f:.24f):Data.Weapons[id].Interval/(float)Data.Hz)) return;
            if(melee) {
                strikeStep=id==6?0:Time.unscaledTime-shotAt>.8f?1:strikeStep%3+1;
                strikeFrom=strikeRotation;
            } else if(!Data.Patterns[id].Alternate && age*Data.Hz>=Data.Patterns[id].SettleTicks) rounds=0;
            ++rounds;
            shotAt=released=Time.unscaledTime;
            PreviewSound?.Invoke();
            Draw();
        }
        void PreviewMotion(float age,ShotMotion shot) {
            if(melee) return;
            shot.Cycle(mechanism);
            flash.gameObject.SetActive(shot.Flash>.12f);
            flash.localPosition=Armory.Muzzle(id,variant,rounds);
            flash.localRotation=Quaternion.Euler(0,0,age*1240);
            flash.localScale=V.one*((kind==0?.35f:.56f)*shot.Flash);
            float flight=age-ShotMotion.EjectAt(id);
            shell.gameObject.SetActive(flight>=0 && flight<.43f);
            if(shell.gameObject.activeSelf) {
                shell.localPosition=Brass.Port(kind)+At(.99f,1.25f-flight*4.5f,-.26f)*flight;
                shell.localRotation=Quaternion.Euler(797*flight,609*flight,363*flight);
                shell.localScale=V.one*Mathf.Clamp01((.43f-flight)*14);
            }
        }
        float VisibleExtent(V direction) {
            var v=holder.InverseTransformDirection(direction);
            return Mathf.Abs(v.x)*extents.x+Mathf.Abs(v.y)*extents.y+Mathf.Abs(v.z)*extents.z;
        }
        void Draw()
        {
            if(!lens) return;
            float t=Time.unscaledTime;
            idleOrbit=manual?0:Mathf.Clamp01(t-released-2)*Mathf.Sin(t*.75f)*9;
            if(actor!=null) actor.Pose(dressed,Time.unscaledDeltaTime,t,true);
            float age=t-shotAt;
            var shot=rounds>0?ShotMotion.Sample(id,rounds-1,age,id==3?Mathf.Min(12,rounds-1):0):default;
            holder.localRotation=Quaternion.Euler(pitch+(actor==null?6:0),yaw+idleOrbit,actor==null?-4:0)
                *Quaternion.Euler(shot.Angles);
            if(melee && actor==null && gadget<0) {
                float phase=age/Strike.Duration(strikeStep,false);
                var rest=new Strike.Pose(V.zero,id==6?At(-32,10,6):At(-34,-12,9));
                var from=new Strike.Pose(V.zero,rest.Rotation*strikeFrom);
                strikeRotation=phase<1?Quaternion.Inverse(rest.Rotation)*Strike.Sample(strikeStep,phase,from,rest).Rotation:Quaternion.identity;
                holder.localRotation*=Quaternion.Slerp(Quaternion.identity,strikeRotation,.57f);
            }
            float fit=baseSize;
            if(actor==null && gadget<0) {
                holder.localPosition=holder.localRotation*shot.Grip*.53f;
                PreviewMotion(age,shot);
                // The tall and wide projections vary independently as the model turns.
                // At normal zoom even a fully tilted stock must fit in the frame.
                float height=VisibleExtent(lens.transform.up);
                float width=VisibleExtent(lens.transform.right);
                fit=Mathf.Max(fit,1.055f*Mathf.Max(height,width*canvas.height/canvas.width));
            }
            zoom=Mathf.Lerp(zoom,zoomGoal,1-Mathf.Exp(-16*Time.unscaledDeltaTime));
            lens.orthographicSize=fit/zoom;
            float limit=Mathf.Max(0,1-1/zoom);
            float side=limit*FrameWidth/FrameHeight;
            framing.x=Mathf.Clamp(framing.x,-side,side);
            framing.y=Mathf.Clamp(framing.y,-limit,limit);
            lens.transform.localPosition=station-fit*(lens.transform.right*framing.x+lens.transform.up*framing.y);
            if(ZoomHint!=null && hint!=(zoom>1.04f)) { hint=zoom>1.04f; ZoomHint(hint); }
            lens.Render();
        }
        void Update() { Draw(); }
        void OnDisable() { if(studio) studio.gameObject.SetActive(false); }
        void OnEnable() { if(studio) studio.gameObject.SetActive(true); }
        void OnDestroy()
        {
            actor?.Dispose();
            if(lens) lens.targetTexture=null;
            if(studio) Destroy(studio.gameObject);
            if(canvas) RenderTexture.ReleaseTemporary(canvas);
        }
    }

}
