using UnityEngine;
using V = UnityEngine.Vector3;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    // Both perspectives sample the same timeline. Count down between authority
    // packets without running more than one packet ahead of the current shell.
    internal struct ReloadMotion
    {
        int reloadMax, previousReload;
        float reloadTicks, loading;
        public float Fraction {get;private set;}
        public float Tilt {get;private set;}
        static float Ease(float v) => Mathf.SmoothStep(0,1,Mathf.Clamp01(v));
        public bool Step(int g,int ticks,float dt)
        {
            bool started=ticks>previousReload;
            if(started) reloadTicks=reloadMax=ticks;
            else if(ticks==0) reloadTicks=0;
            else reloadTicks=Mathf.Clamp(reloadTicks-dt*Data.Hz,Mathf.Max(0,ticks-2.5f),ticks+1);
            previousReload=ticks;
            Fraction=ticks>0?1-reloadTicks/Mathf.Max(1,reloadMax):0;
            loading=Mathf.MoveTowards(loading,ticks>0?1:0,dt*8);
            Tilt=g==2?Ease(loading):Ease(Fraction/.24f)*Ease((1-Fraction)/.23f);
            return started;
        }
        public V MoveFeed(Transform magazine,int g,int mod,V rest,out Quaternion wrist)
        {
            // Transform the palm's grip point into the moving magazine's frame.
            // A longer pistol grip and a drum require different wrist offsets.
            if(previousReload==0) {
                magazine.gameObject.SetActive(g!=2);
                wrist=magazine.localRotation=Quaternion.identity;
                magazine.localPosition=V.zero;
                return rest;
            }
            float q=Fraction;
            bool drum=g==1 && mod==3;
            V hold=g==0?(mod==2?At(0,-.179f,-.065f):At(0,-.143f,-.054f)):
                g==1?(drum?At(-.037f,-.178f,.108f):At(0,-.136f,.12f)):At(0,-.052f,.111f);
            float grasp;
            if(g==2) {
                float outwards=1-Ease((q-.22f)/.54f);
                magazine.gameObject.SetActive(q>=.14f && q<.83f);
                magazine.localPosition=At(-.049f,-.083f,-.136f)*outwards;
                magazine.localRotation=Quaternion.Euler(-18*outwards,-12*outwards,0);
                grasp=Ease(q/.21f)*Ease((1-q)/.24f);
            } else {
                float outwards=Ease((q-.18f)/.26f)*Ease((.79f-q)/.24f);
                float turn=Mathf.Sin(Ease((q-.22f)/.5f)*Mathf.PI);
                V sweep=g==0?At(-.053f,-.219f,-.087f):At(-.057f,-.213f,.059f);
                magazine.localPosition=sweep*outwards+V.left*(turn*.033f);
                magazine.localRotation=Quaternion.Euler(outwards*6,turn*9,-outwards*11);
                grasp=Ease(q/.18f)*Ease((1-q)/.21f);
            }
            var rotation=magazine.localRotation*Quaternion.Euler(g==2?0:g==0?14:-12,0,drum?-28:-7);
            V contact=magazine.localPosition+magazine.localRotation*hold;
            wrist=Quaternion.Slerp(Quaternion.identity,rotation,grasp);
            var reach=V.Lerp(rest,contact,grasp);
            float clearance=4*grasp*(1-grasp);
            return reach+At(-.068f,-.064f,0)*clearance;
        }
    }
}
