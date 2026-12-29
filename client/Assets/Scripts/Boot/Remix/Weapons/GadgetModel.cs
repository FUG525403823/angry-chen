using UnityEngine;
using V=UnityEngine.Vector3;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal static class GadgetModel
    {
        const int Seal=0x10182c, Alloy=0x587193, White=0xdff4ff;
        public static readonly int[] Colors={0x61d4ff,0xff657c,0xffc135};
        public static Mesh Make(int id) => Cached("Gadget "+id,a=>{
            int paint=Colors[id], glow=Lit(paint);
            if(id==0) {
                a.Box(V.zero,At(.78f,.928f,.415f),Ink,.111f);
                a.Box(At(0,0,-.196f),At(.606f,.744f,.16f),Alloy,.055f);
                a.Box(At(0,0,-.281f),At(.458f,.478f,.036f),Seal,.018f);
                for(int j=0;j<4;j++) a.Box(At(0,.136f-.092f*j,-.304f),At(.358f,.036f,.033f),glow);
                for(int s=-1;s<=1;s+=2) {
                    for(int j=0;j<2;j++) {
                        V pad=At(s*.299f,(j==0?1:-1)*.369f,0);
                        a.Box(pad,At(.288f,.336f,.504f),paint,.068f);
                        a.Box(pad+V.forward*.243f,At(.193f,.229f,.067f),Seal,.033f);
                    }
                    a.Box(At(s*.407f,0,0),At(.087f,.381f,.308f),Alloy,.021f);
                    a.Box(At(s*.452f,0,0),At(.021f,.282f,.133f),glow,.009f);
                }
                a.Tube(V.forward*.164f,V.forward*.278f,.398f,.378f,Seal,8);
                a.Tube(V.forward*.277f,V.forward*.31f,.36f,.36f,White,8);
                a.Tube(V.forward*.31f,V.forward*.346f,.332f,.322f,0x1a4685,8);
                for(int s=-1;s<=1;s+=2) {
                    V top=At(0,.215f,.355f), side=At(s*.191f,.13f,.355f);
                    V lower=At(s*.159f,-.098f,.355f);
                    a.Beam(top,side,.036f,.038f,glow);
                    a.Beam(side,lower,.036f,.038f,glow);
                    a.Beam(lower,At(0,-.223f,.355f),.036f,.038f,glow);
                }
                a.Star(V.forward*.361f,.128f,Lit(White),4);
            } else if(id==1) {
                void Band(float y,float end,float r,int color) => a.Tube(V.up*y,V.up*end,r,r,color,18);
                Band(-.572f,.236f,.274f,White);
                Band(-.564f,-.463f,.297f,Seal);
                Band(-.448f,-.392f,.285f,paint);
                Band(-.365f,.154f,.277f,paint);
                Band(.171f,.25f,.289f,Alloy);
                Band(.25f,.348f,.201f,Seal);
                Band(.348f,.423f,.139f,Alloy);
                a.Box(At(0,.488f,.068f),At(.316f,.209f,.463f),paint,.043f);
                a.Tube(At(0,.484f,.287f),At(0,.484f,.357f),.084f,.086f,White);
                a.Tube(At(0,.484f,.358f),At(0,.484f,.361f),.046f,.046f,Seal);
                for(int s=-1;s<=1;s+=2) {
                    var center=At(0,-.105f,s*.28f);
                    a.Box(center,At(.115f,.347f,.044f),Lit(White),.01f);
                    a.Box(center,At(.342f,.117f,.042f),Lit(White),.01f);
                    a.Box(At(s*.276f,-.107f,0),At(.026f,.416f,.094f),Ink,.012f);
                }
            } else {
                a.Box(V.zero,At(.634f,1.053f,.521f),Seal,.084f);
                a.Box(V.zero,At(.628f,.774f,.546f),paint,.065f);
                for(int s=-1;s<=1;s+=2) {
                    a.Box(At(0,s*.431f,0),At(.73f,.159f,.641f),Ink,.044f);
                    a.Box(At(0,s*.398f,.316f),At(.378f,.041f,.019f),glow,.009f);
                    a.Box(At(s*.337f,0,0),At(.078f,.686f,.351f),Alloy,.024f);
                    for(int j=0;j<4;j++) a.Box(At(s*.377f,-.226f+.143f*j,0),At(.059f,.094f,.187f),glow,.013f);
                    var pin=At(s*.169f,.5f,0);
                    a.Tube(pin,pin+V.up*.121f,.092f,.092f,Gold,10);
                    a.Tube(pin+V.up*.08f,pin+V.up*.125f,.099f,.099f,White,10);
                }
                for(int s=-1;s<=1;s+=2) {
                    a.Box(At(0,0,s*.263f),At(.447f,.576f,.068f),Seal,.034f);
                    a.Tri(At(.063f,.242f,s*.303f),At(-.158f,-.043f,s*.303f),At(.041f,-.043f,s*.303f),s*V.forward,glow);
                    a.Tri(At(-.065f,-.253f,s*.303f),At(.155f,.051f,s*.303f),At(-.043f,.051f,s*.303f),s*V.forward,glow);
                }
            }
        });
    }
}
