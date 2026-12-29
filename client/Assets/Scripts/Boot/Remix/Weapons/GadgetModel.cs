using UnityEngine;
using V=UnityEngine.Vector3;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal static class GadgetModel
    {
        const int Seal=0x10182c, Alloy=0x587193, White=0xdff4ff;
        public static readonly int[] Colors={0x61d4ff,0xff657c,0xffc135,0xca9dff,0x43f5c5,0xff8742};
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
            } else if(id==2) {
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
            } else if(id==3) {
                // A faceted crystal suspended inside two open crescents.
                for(int s=-1;s<=1;s+=2) {
                    var pole=V.up*(s*.527f);
                    for(int j=0;j<8;j++) {
                        var l=Radius(j*45,.272f);
                        var r=Radius((j+1)*45,.272f);
                        a.Tri(l,r,pole,l+r+pole,(j+(s+1)/2)%3==0?glow:j%2==0?0x633bbc:0x9864dd);
                        a.Beam(l,pole,.016f,.016f,Lit(White));
                    }
                    V Arc(int k) => At(s*(.346f+.162f*Mathf.Cos(k*.37f)),.534f*Mathf.Sin(k*.37f),-.022f);
                    for(int j=-3;j<3;j++) {
                        a.Beam(Arc(j),Arc(j+1),.112f,.116f,Ink,.016f);
                        a.Beam(Arc(j)+V.forward*.056f,Arc(j+1)+V.forward*.056f,.048f,.015f,glow);
                    }
                    for(int tip=-3;tip<=3;tip+=6) {
                        a.Round(Arc(tip),.081f,Gold);
                        a.Round(Arc(tip)+V.forward*.053f,.04f,Lit(White));
                    }
                    a.Tube(V.up*(s*.47f),V.up*(s*.59f),.094f,.032f,Gold,8);
                }
            } else if(id==4) {
                // Finned exchanger with a bright impeller and two coolant lines.
                a.Box(V.zero,At(.78f,.9f,.46f),Seal,.082f);
                for(int j=-4;j<=4;j++) a.Box(At(0,j*.099f,-.083f),At(.843f,.049f,.419f),Alloy,.014f);
                for(int s=-1;s<=1;s+=2) {
                    V p=At(s*.305f,.421f,0), q=At(s*.488f,.321f,0);
                    a.Tube(p,p+V.up*.149f,.086f,.086f,Alloy,12);
                    a.Tube(p+V.up*.148f,q,.06f,.06f,paint,12);
                    a.Tube(q,q+V.down*.663f,.067f,.067f,paint,12);
                    a.Round(q,.067f,paint);
                    a.Tube(q+V.down*.66f,At(s*.292f,-.483f,0),.071f,.071f,paint,12);
                    for(int j=-1;j<=1;j++) a.Box(At(s*.476f,j*.243f,0),At(.195f,.104f,.191f),Ink,.028f);
                }
                a.Tube(V.forward*.194f,V.forward*.27f,.431f,.432f,White,24);
                a.Tube(V.forward*.27f,V.forward*.31f,.385f,.382f,Ink,24);
                for(int i=0;i<7;i++) {
                    float t=i*360f/7;
                    V Fan(float angle,float r) => Quaternion.Euler(0,0,angle)*V.up*r+V.forward*.32f;
                    a.Quad(Fan(t,.08f),Fan(t+30,.338f),Fan(t+68,.33f),Fan(t+23,.08f),V.forward,glow);
                }
                a.Tube(V.forward*.312f,V.forward*.388f,.122f,.102f,Alloy,12);
                a.Tube(V.forward*.388f,V.forward*.407f,.081f,.079f,glow,12);
            } else {
                a.Round(V.zero,.392f,Seal,16);
                for(int j=-1;j<=1;j++) {
                    float y=j*.116f;
                    a.Tube(V.up*(y-.024f),V.up*(y+.024f),.416f,.416f,glow,24);
                }
                for(int s=-1;s<=1;s+=2) {
                    a.Tube(V.up*(s*.192f),V.up*(s*.392f),.431f,.303f,paint,12);
                    a.Tube(V.up*(s*.379f),V.up*(s*.458f),.288f,.241f,Alloy,12);
                    a.Tube(V.up*(s*.451f),V.up*(s*.478f),.214f,.211f,glow,12);
                }
                for(int j=0;j<6;j++) {
                    float angle=j*60;
                    var axis=Radius(angle,1);
                    a.Box(axis*.419f,At(.157f,.625f,.151f),Ink,.034f,0,angle);
                    for(int s=-1;s<=1;s+=2)
                        a.Box(axis*.488f+V.up*(s*.217f),At(.106f,.124f,.043f),paint,.009f,0,angle);
                    a.Tube(axis*.486f,axis*.53f,.124f,.113f,Alloy,8);
                    a.Tube(axis*.53f,axis*.553f,.09f,.068f,glow,8);
                    a.Round(axis*.548f,.044f,Lit(White));
                }
            }
        });
    }
}
