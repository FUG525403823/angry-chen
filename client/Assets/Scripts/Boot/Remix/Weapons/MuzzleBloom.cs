using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    // A short jet in barrel coordinates. The bench can orbit it, teammates can
    // see the side ports, and the shooter sees a broken crown around the bore.
    internal sealed class MuzzleBloom
    {
        readonly FlareBatch batch;
        readonly bool local;
        readonly Transform bore;
        static readonly int FlashId=Shader.PropertyToID("_RemixFlash");
        bool visible;
        public MuzzleBloom(Transform muzzle,bool firstPerson=false) {
            bore=muzzle;local=firstPerson;
            batch=new FlareBatch(muzzle,"Propellant",52,-9);
            if(local) Shader.SetGlobalVector(FlashId,Vector4.zero);
        }
        public void Dispose() { Hide();batch.Dispose(); }
        public void Hide() {
            if(!visible) return;
            visible=false;
            if(local) Shader.SetGlobalVector(FlashId,Vector4.zero);
            batch.Hide();
        }
        public void Draw(int id,int shot,float flash,float focus,float scale=1)
        {
            if(flash<.055f || !bore.gameObject.activeInHierarchy) {Hide();return;}
            bool buck=id==2 || id==4;
            float width=id==0?.071f:id==8?.064f:id==1?.088f:id==3?.117f:id==7?.107f:id==4?.155f:.14f;
            float length=id==0?.175f:id==8?.142f:id==1?.238f:id==3?.296f:id==7?.43f:id==4?.23f:.33f;
            int tongues=buck?8:id==8?3:id==7?4:id==3?6:5;
            int warm=id==7?0xffad42:id==8?0xffb139:id==4?0xff4220:id==3?0xff6921:0xff8224;
            float power=Mathf.Clamp01(flash)*(1-.52f*focus);
            if(local) {
                V p=bore.position;
                Shader.SetGlobalVector(FlashId,new Vector4(p.x,p.y,p.z,power*width*9.4f));
            }
            visible=true;
            float span=scale*(.42f+.58f*Mathf.Clamp01(flash))*(1-.5f*focus);
            float w=width*span,l=length*span;
            V tip=V.forward*l;
            V x=V.right*w,y=V.up*w;
            batch.Begin();
            batch.Spot(tip*.2f,x*2.32f,y*2.32f,warm,.51f*power,.38f);
            batch.Spot(tip*.22f,x,y,0xffd673,power,.59f);
            if(buck || id==3) {
                float u=1.61f-.63f*power;
                batch.Spot(tip*.41f,x*u,y*u,0xffcd56,.38f*power,.28f,FlareBatch.Shape.Ring);
            }
            for(int k=0;k<3;k++) {
                var dir=Quaternion.AngleAxis(k*60,V.forward)*V.right;
                batch.Slash(V.zero,tip,dir*w*.69f,warm,.89f*power,FlareBatch.Shape.Plume,.32f);
                batch.Slash(V.zero,tip*.81f,dir*w*.37f,0xfffbe4,power,FlareBatch.Shape.Plume,.55f);
            }
            float offset=(shot%37)*2.39996f;
            for(int k=0;k<tongues;k++) {
                float f=Mathf.Repeat(k*.618034f+shot*.37231f,1);
                float a=offset+(k+.17f*f)*2*Mathf.PI/tongues;
                V lateral=x*Mathf.Cos(a)+y*Mathf.Sin(a);
                V across=y*Mathf.Cos(a)-x*Mathf.Sin(a);
                V end=lateral*(.73f+.8f*f)+tip*(.21f+.48f*f);
                V start=tip*.033f;
                batch.Slash(start,end,across*(.18f+.21f*f),warm,power,FlareBatch.Shape.Plume,.27f);
                batch.Slash(start,end*.72f,across*.127f,0xffeb93,power,FlareBatch.Shape.Plume,.56f);
                batch.Slash(end*1.14f,end*(1.29f+.32f*f),across*.033f,0xffd452,power);
            }
            if(id==7 || id==3 || id==1) {
                for(int side=-1;side<=1;side+=2) {
                    V port=x*side*(id==7?2.36f:id==3?1.69f:1.27f);
                    V hole=V.back*.036f+V.right*(side*.023f);
                    batch.Slash(hole,hole+port,y*.47f,warm,power,FlareBatch.Shape.Plume,.18f);
                    batch.Slash(hole,hole+port*.82f,y*.126f,0xffebbd,power,FlareBatch.Shape.Plume,.58f);
                }
            }
            batch.Spot(tip*.09f,x*.59f,y*.59f,0xffffe8,power,.4f);
            batch.End();
        }
    }
}
