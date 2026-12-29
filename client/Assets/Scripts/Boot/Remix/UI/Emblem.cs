using UnityEngine;
using UnityEngine.UI;

namespace Ac.Remix
{
    internal enum Icon
    {
        Heart, Shield, Med, Dash, Rage, Snow, Crate, Pistol, Rifle, Scatter, Crosshair, Star,
        Sheep, Crown, Truck, Exit, Down, Space, Clock, Gear, Play, Team, Map, Book, Bolt,
        ShieldBreak, Stack, Spark, Warning, Horns, Tick, Skull, Target, Reload, Speaker, Flag, Wave, Blade, Hammer, Scope,
        Shop, Coin, Suit, Cat, Wings, Lock, Stag, Hat, Diver, Prism, Pulse, Eye, Magnet, Dance
    }

    // Single-draw vector pictograms. Coordinates are in a 100-unit square, Y down.
    internal sealed class Emblem : MaskableGraphic
    {
        Icon icon;
        VertexHelper mesh;
        float scale;
        Color32 fill;
        public Icon Shape {
            get => icon;
            set { if(icon==value) return; icon=value; SetVerticesDirty(); }
        }
        Vector3 P(float x,float y) => new Vector3((x-50)*scale,(50-y)*scale);
        void Q(Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            int i=mesh.currentVertCount;
            mesh.AddVert(a,fill,Vector2.zero); mesh.AddVert(b,fill,Vector2.zero);
            mesh.AddVert(c,fill,Vector2.zero); mesh.AddVert(d,fill,Vector2.zero);
            mesh.AddTriangle(i,i+1,i+2);
            if(c!=d) mesh.AddTriangle(i,i+2,i+3);
        }
        void B(float x,float y,float w,float h,float skew=0)
            => Q(P(x+skew,y),P(x+w+skew,y),P(x+w,y+h),P(x,y+h));
        void T(float x,float y,float a,float b,float u,float v)
            => Q(P(x,y),P(a,b),P(u,v),P(u,v));
        void L(float x,float y,float a,float b,float w)
        {
            var start=P(x,y); var end=P(a,b);
            var n=Vector3.Cross((end-start).normalized,Vector3.forward)*(scale*w*.5f);
            Q(start-n,start+n,end+n,end-n);
        }
        void O(float x,float y,float r,float w=99,int n=30,float start=0,float angle=360)
        {
            var c=P(x,y);
            float a=r*scale,b=Mathf.Max(0,(r-w)*scale);
            var u=Ray(start);
            for(int i=1;i<=n;i++) {
                var v=Ray(start+angle*i/n);
                Q(c+u*a,c+v*a,c+v*b,c+u*b); u=v;
            }
        }
        static Vector3 Ray(float degrees)
        {
            float t=degrees*Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(t),Mathf.Cos(t));
        }
        void Star(int tips,float r,float inner)
        {
            for(int i=0;i<tips;++i) {
                var a=Ray((i-.5f)*360/tips)*inner*scale;
                var b=Ray(i*360f/tips)*r*scale;
                var c=Ray((i+.5f)*360/tips)*inner*scale;
                Q(Vector3.zero,a,b,c);
            }
        }
        protected override void OnPopulateMesh(VertexHelper helper)
        {
            mesh=helper; mesh.Clear(); fill=color;
            scale=Mathf.Min(rectTransform.rect.width,rectTransform.rect.height)*.01f;
            var ink=(Color32)Overlay.Dark;
            switch(icon)
            {
                case Icon.Eye:
                    for(int i=0;i<2;i++) {
                        float sign=i==0?-1:1;
                        for(int j=0;j<12;j++) {
                            float a=j*Mathf.PI/12,b=(j+1)*Mathf.PI/12;
                            L(7+j*7.15f,50+sign*27*Mathf.Sin(a),7+(j+1)*7.15f,50+sign*27*Mathf.Sin(b),8);
                        }
                    }
                    O(50,50,15);break;
                case Icon.Magnet:
                    O(50,54,34,17,24,90,180);
                    B(16,31,17,24);B(67,31,17,24);B(16,13,17,12);B(67,13,17,12);break;
                case Icon.Dance:
                    B(14,14,32,32);B(54,54,32,32);B(54,14,32,8);B(78,14,8,32);
                    B(14,54,8,32);B(14,78,32,8);break;
                case Icon.Shop:
                    // An open handle keeps the silhouette legible even on a dark button.
                    O(50,32,24,10,20,270,180);
                    Q(P(16,30),P(84,30),P(90,91),P(10,91));
                    fill=color==Overlay.Dark?(Color32)Overlay.Aqua:ink;
                    L(31,55,48,71,9); L(43,71,70,47,9);break;
                case Icon.Coin:
                    O(50,50,47,7,12); O(50,50,36,40,12);
                    fill=ink; Star(5,28,12);break;
                case Icon.Suit:
                    Q(P(28,11),P(46,24),P(53,24),P(72,11));
                    B(25,21,50,67); L(7,45,32,23,18); L(93,45,68,23,18);
                    fill=ink; Star(5,18,8);break;
                case Icon.Cat:
                    T(8,16,48,42,14,60);T(92,16,52,42,86,60);O(50,58,35,40,8);
                    fill=ink;L(26,51,42,59,8);L(74,51,58,59,8);T(45,70,55,70,50,76);break;
                case Icon.Stag:
                    for(int s=-1;s<=1;s+=2) {
                        L(50+s*8,52,50+s*34,25,8); L(50+s*34,28,50+s*36,8,7);
                        L(50+s*19,40,50+s*14,15,7);
                        T(50+s*14,52,50+s*42,46,50+s*14,69);
                    }
                    Q(P(29,45),P(71,45),P(59,90),P(41,90));
                    fill=ink;O(41,60,4);O(59,60,4);T(43,78,57,78,50,85);break;
                case Icon.Hat:
                    Q(P(24,55),P(31,17),P(69,17),P(76,55));
                    B(9,53,82,14);T(6,37,29,61,9,67);T(94,37,71,61,91,67);
                    T(23,74,77,74,57,94);fill=ink;B(25,41,50,7);break;
                case Icon.Diver:
                    O(50,48,38);B(5,38,90,24);B(18,79,64,11);
                    fill=ink;O(50,49,27);fill=color;O(50,49,21,4);
                    L(35,46,48,33,5);L(45,51,59,37,5);break;
                case Icon.Prism:
                    Q(P(50,6),P(79,47),P(50,94),P(21,47));
                    L(16,32,6,48,6);L(6,46,16,64,6);L(84,32,94,48,6);L(94,46,84,64,6);
                    fill=ink;T(50,21,68,47,50,78);break;
                case Icon.Pulse:
                    O(50,50,12,15,6);O(50,50,27,7,12);
                    for(int i=0;i<4;i++) O(50,50,44,7,8,i*90+9,72);
                    break;
                case Icon.Wings:
                    for(int i=0;i<3;i++) {
                        B(6+i*7,20+i*15,35-i*7,10,6);
                        B(59,20+i*15,35-i*7,10,-6);
                    }
                    T(33,66,50,88,67,66); O(50,44,14);break;
                case Icon.Lock:
                    B(18,41,64,46); O(50,41,26,11,16,270,180);
                    fill=ink;O(50,60,8);B(46,61,8,15);break;
                case Icon.Scope:
                    // A clear lens. The mask and scale are a single UI mesh behind all alerts.
                    O(50,50,290,250,128);
                    fill=new Color32(9,14,31,245);
                    O(50,50,41.6f,1.6f,128);
                    O(50,50,39.4f,.25f,128);
                    for(int side=-1;side<=1;side+=2) {
                        L(50+3*side,50,50+40*side,50,.23f);
                        L(50,50+3*side,50,50+40*side,.23f);
                        L(50+29*side,50,50+40*side,50,.87f);
                        L(50,50+29*side,50,50+40*side,.87f);
                        for(int i=1;i<7;++i) {
                            float tick=50+4*side*i, size=i%3==0?1.5f:.7f;
                            L(tick,50-size,tick,50+size,.21f);
                            L(50-size,tick,50+size,tick,.21f);
                        }
                    }
                    fill=new Color32(83,240,239,245);
                    O(50,50,40.7f,.31f,128);
                    O(50,50,2.2f,.3f,24);
                    break;
                case Icon.Heart:
                    O(31,35,22); O(69,35,22); T(13,47,87,47,50,89); B(31,33,38,19); break;
                case Icon.Med:
                    B(36,9,28,82); B(9,36,82,28); break;
                case Icon.Shield: case Icon.ShieldBreak:
                    T(8,23,50,5,92,23); B(9,22,82,29);
                    Q(P(9,50),P(91,50),P(81,72),P(19,72)); T(19,72,81,72,50,96);
                    fill=ink;
                    if(icon==Icon.Shield) {
                        Q(P(50,19),P(78,30),P(75,58),P(50,81));
                    } else {
                        B(26,37,14,64,21);B(42,0,17,59,24);
                    }
                    break;
                case Icon.Dash:
                    B(33,15,23,35,-23); B(70,15,23,35,-23);
                    B(10,50,23,35,23); B(47,50,23,35,23);
                    break;
                case Icon.Rage: case Icon.Bolt:
                    B(11,5,40,53,28);T(36,43,91,43,27,99);
                    if(icon==Icon.Rage) { T(3,90,6,64,28,64); T(77,34,95,15,94,34); }
                    break;
                case Icon.Snow:
                    for(int i=0;i<6;++i) {
                        var d=Ray(i*60); var u=Ray(i*60+90);
                        Vector3 At(float a,float b)=> (d*a+u*b)*scale;
                        Q(At(0,-5),At(0,5),At(48,5),At(48,-5));
                        Q(At(14,0),At(29,0),At(40,14),At(29,14));
                        Q(At(14,0),At(29,0),At(40,-14),At(29,-14));
                    }
                    break;
                case Icon.Crate:
                    B(5,20,90,19); B(10,44,80,41);
                    fill=ink; B(40,37,20,20); B(24,55,6,19); B(70,55,6,19); break;
                case Icon.Blade:
                    L(15,86,36,65,12); L(21,54,47,80,7);
                    Q(P(31,62),P(72,17),P(93,7),P(42,72)); break;
                case Icon.Hammer:
                    L(16,85,62,39,12); L(40,15,85,60,30);
                    L(29,5,48,24,39); L(76,51,95,70,39); break;
                case Icon.Pistol:
                    B(6,19,78,26,5); B(11,40,52,10); B(3,48,24,35,9);
                    B(38,50,23,10); B(55,42,7,15); B(17,14,13,8); B(81,22,14,15);
                    fill=ink; B(16,23,6,16,4); B(27,23,6,16,4); break;
                case Icon.Rifle:
                    B(2,40,20,22,3); B(15,39,41,14); B(25,33,34,22); B(31,26,17,9);
                    B(62,37,21,13); B(78,39,20,6); B(93,36,6,12);
                    B(21,52,11,20,6);B(49,50,15,24,-6); B(76,29,6,9);break;
                case Icon.Scatter:
                    B(0,48,26,19,6); B(20,37,30,17);B(38,35,60,8); B(59,47,32,7);
                    B(54,42,25,15); B(12,40,12,10); B(36,30,7,7);break;
                case Icon.Star: Star(5,49,24); break;
                case Icon.Spark: Star(4,48,14); break;
                case Icon.Sheep: case Icon.Horns:
                    O(22,47,20,10); O(78,47,20,10);
                    O(35,31,15); O(64,31,15); O(50,24,16);
                    Q(P(21,36),P(79,36),P(68,80),P(32,80)); O(50,69,21);
                    fill=ink;L(29,45,45,53,9); L(55,53,71,45,9); B(42,70,16,7); break;
                case Icon.Crown:
                    Q(P(7,24),P(50,51),P(93,24),P(81,72)); T(7,24,81,72,19,72);
                    T(25,60,50,9,75,60); B(19,78,62,10); O(8,22,7);O(92,22,7); O(50,10,7); break;
                case Icon.Truck:
                    B(4,19,52,49); B(60,35,23,33); T(83,35,97,57,83,57); B(80,55,17,13);
                    O(24,73,13);O(76,73,13);fill=ink; O(24,73,5);O(76,73,5);B(65,41,13,12);break;
                case Icon.Exit:
                    B(6,12,46,11); B(6,77,46,11); B(6,12,12,68);
                    B(32,43,40,14); T(62,22,95,50,62,78);break;
                case Icon.Down:
                    T(3,30,50,83,97,30); fill=ink; T(11,22,89,22,50,48);break;
                case Icon.Space: B(3,54,94,9);B(3,37,9,18);B(88,37,9,18);break;
                case Icon.Clock:
                    O(50,54,37,10); B(35,2,30,10); B(44,26,11,29);L(48,52,68,66,9);break;
                case Icon.Gear:
                    O(50,50,37,21); for(int i=0;i<8;i++) {
                        var a=Ray(i*45);var b=Ray(i*45+90)*9;
                        Q((a*32-b)*scale,(a*32+b)*scale,(a*47+b)*scale,(a*47-b)*scale);
                    }break;
                case Icon.Play: T(24,11,87,50,24,89); break;
                case Icon.Team: O(38,31,18); O(73,33,14);
                    Q(P(3,82),P(8,58),P(34,50),P(61,60)); T(3,82,61,60,67,82);
                    Q(P(63,55),P(77,51),P(94,61),P(98,82));T(63,55,98,82,74,82);break;
                case Icon.Map:
                    for(int j=0;j<3;j++) {
                        float x=7+j*30, y=j==1?15:26;
                        Q(P(x,y),P(x+25,41-y),P(x+25,102-y),P(x,y+61));
                    } break;
                case Icon.Book:
                    Q(P(6,14),P(46,23),P(46,89),P(6,80));Q(P(54,23),P(94,14),P(94,80),P(54,89));break;
                case Icon.Wave:
                    for(int row=0;row<3;row++) {
                        float y=20+row*27;
                        for(int k=0;k<12;k++) {
                            float a=k*Mathf.PI/6, b=a+Mathf.PI/6;
                            float h=y-9*Mathf.Sin(a), next=y-9*Mathf.Sin(b);
                            Q(P(2+8*k,h-7),P(10+8*k,next-7),P(10+8*k,next+7),P(2+8*k,h+7));
                        }
                    }
                    break;
                case Icon.Stack:
                    for(int j=0;j<3;j++) { B(15+j*26,34,18,39); T(15+j*26,34,24+j*26,14,33+j*26,34); B(15+j*26,77,18,7); }
                    break;
                case Icon.Warning: T(50,5,98,88,2,88);fill=ink;B(44,32,12,27);B(44,66,12,11);break;
                case Icon.Tick: L(10,50,39,78,16);L(31,78,89,20,16);break;
                case Icon.Skull:
                    O(50,44,39);B(29,66,42,24);fill=ink;
                    O(33,49,10);O(67,49,10);B(40,78,6,14);B(54,78,6,14);break;
                case Icon.Reload: O(50,50,36,12,26,70,290);T(38,1,38,31,70,16); break;
                case Icon.Speaker: B(6,33,18,34);T(12,50,49,11,49,89); O(38,50,36,9,18,50,80);O(38,50,57,8,18,50,80);break;
                case Icon.Flag: B(16,7,10,87);B(26,10,37,35);B(60,24,29,34);break;
                default: O(50,50,34,9);B(45,1,10,31);B(45,68,10,31); B(1,45,31,10);B(68,45,31,10);
                    if(icon==Icon.Target) O(50,50,8);break;
            }
            mesh=null;
        }
    }

    internal sealed partial class Overlay
    {
        static Emblem Mark(Transform parent,Icon icon,float x,float y,float size,Color color)
        {
            var e=Rect(parent,icon.ToString(),x,y,size,size).gameObject.AddComponent<Emblem>();
            e.raycastTarget=false; e.color=color; e.Shape=icon; return e;
        }
    }
}
