using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    // Spent cases use world space: turning or walking cannot pull them along.
    // There are no rigid bodies, collision callbacks or gameplay consequences.
    internal sealed class Brass
    {
        const int Size=18;
        struct Case
        {
            public Transform View;
            public V Speed, Spin;
            public float Life,Radius;
            public bool Landed;
        }
        readonly Case[] cases=new Case[Size];
        readonly Mesh[] types=new Mesh[3];
        readonly AudioRig rig;
        int cursor;
        public int Count { get; private set; }
        public Brass(Transform parent,AudioRig audio)
        {
            rig=audio;
            for(int i=0;i<types.Length;i++) {
                int gun=i;
                types[i]=Model(gun);
            }
            for(int i=0;i<Size;i++) {
                var t=Put(parent,types[0],default,false);
                t.GetComponent<MeshRenderer>().sharedMaterial=Resources.Load<Material>("RemixGear");
                t.gameObject.SetActive(false);cases[i].View=t;
            }
        }
        public static Mesh Model(int gun) => Cached("Spent shell "+gun,a=>{
                float r=gun==2?.013f:.0076f;
                float length=gun==0?.025f:gun==1?.048f:.065f;
                V p=V.back*length*.5f;
                V q=V.forward*length*.5f;
                const int gold=0x2ffbd56, rim=0x2ffe291;
                a.Tube(p,q,r,gun==1?r*.72f:r,gun==2?0xeb4938:gold,12);
                a.Tube(p,p+V.forward*(gun==2?.014f:.005f),r*1.07f,r*1.07f,gold,14);
                a.Tube(p-V.forward*.002f,p,r*1.23f,r*1.23f,rim,14);
                a.Tube(p-V.forward*.0024f,p-V.forward*.002f,r*.58f,r*.56f,0x2a97848,10);
                a.Tube(p-V.forward*.00265f,p-V.forward*.0024f,r*.18f,r*.21f,0x2412b22,9);
                float neck=gun==1?.72f:1;
                a.Tube(q,q+V.forward*.0012f,r*.83f*neck,r*.82f*neck,Ink,16);
                a.Tube(q-V.forward*.002f,q,r*neck,r*neck,rim,16);
            });
        public static V Port(int gun) =>
            gun==0?At(.031f,.047f,.037f):gun==1?At(.052f,.018f,.082f):At(.059f,.019f,.011f);
        public void Clear()
        {
            foreach(var c in cases) c.View.gameObject.SetActive(false);
            cursor=0;Count=0;
        }
        public void Eject(Transform hand,int gun)
        {
            ref var c=ref cases[cursor++%Size];
            c.View.GetComponent<MeshFilter>().sharedMesh=types[gun];
            c.View.gameObject.SetActive(true);
            c.View.SetPositionAndRotation(hand.TransformPoint(Port(gun)),hand.rotation);
            float seed=Mathf.Sin(++Count*23.311f);
            c.Spin=At(410+seed*290,750+seed*260,430);
            c.Landed=false;c.Radius=gun==2?.014f:.008f;
            c.View.localScale=V.one;
            c.Speed=hand.TransformDirection(At(1.53f+seed*.21f,2.12f+seed*.25f,-.34f+.23f*seed));
            c.Life=1.43f;
            if(gun==2) rig.Play(14,hand.position,true,.51f);
        }
        public void Step(float dt)
        {
            for(int i=0;i<Size;i++) {
                ref var c=ref cases[i];
                if(!c.View.gameObject.activeSelf) continue;
                c.Life-=dt;
                if(c.Life<=0) {c.View.gameObject.SetActive(false);continue;}
                c.Speed.y-=dt*9.81f;
                var pos=c.View.position+c.Speed*dt;
                if(pos.y<c.Radius) {
                    if(!c.Landed) rig.Play(10,pos,false,.095f);
                    c.Landed=true;
                    pos.y=c.Radius; c.Speed=At(c.Speed.x*.61f,-c.Speed.y*.3f,c.Speed.z*.59f);
                    c.Spin*=.49f;
                    if(c.Speed.y<.24f) {
                        var axis=c.View.forward;axis.y=0;
                        if(axis.sqrMagnitude>.01f) c.View.rotation=Quaternion.LookRotation(axis);
                        c.Speed=c.Spin=V.zero;
                    }
                }
                c.View.position=pos;
                c.View.Rotate(c.Spin*dt,Space.World);
                c.View.localScale=V.one*Mathf.Min(1,c.Life*5);
            }
        }
    }
}
