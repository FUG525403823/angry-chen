using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    // One head per living chain. Body pieces are lazy and retained by the
    // encounter pool. A cut only changes which head drives a range of links.
    internal sealed class WormRig
    {
        public readonly Transform Head;
        readonly Transform root,drill,left,right,dust;
        readonly int id;
        readonly Transform[] bones=new Transform[Data.WormLinks], cracks=new Transform[Data.WormLinks];
        readonly MeshRenderer[] skin=new MeshRenderer[Data.WormLinks];
        readonly V[] samples=new V[Data.WormLinks];
        readonly int[] styles=new int[Data.WormLinks], tones=new int[Data.WormLinks];
        readonly MaterialPropertyBlock tint=new MaterialPropertyBlock();
        readonly Mesh[] hulls=new Mesh[6];
        int last;
        public WormRig(Transform parent,int index)
        {
            id=index; root=parent;
            Head=Put(parent,Cached("Worm head "+id,a=>WormArt.Mask(a,id)));
            if(id==14) {
                dust=Put(parent,Cached("Burrow wake",a=>{
                    for(int j=0;j<14;j++) {
                        var p=Radius(137*j,.32f+.052f*j);
                        a.Ball(p,At(.241f,.18f+j%3*.12f,.22f),j%2==0?0x9b4935:0xe99641,7,4);
                    }
                    a.Ring(V.up*.04f,1.21f,.109f,Lit(0xffb231),18,true);
                }),default,false);
                dust.gameObject.SetActive(false);
            }
            if(id==13) drill=Put(Head,Cached("Helical bit",WormArt.Drill),At(0,-.13f,.738f));
            else {
                Transform Arm(int side) => Put(Head,Cached("Worm arms "+id+" "+side,a=>{
                    if(id==12) WormArt.Glove(a,side); else WormArt.Pincer(a,side);
                }),At(side*(id==12?.792f:.672f),-.185f,id==12?.02f:.441f));
                left=Arm(-1);right=Arm(1);
            }
            for(int i=0;i<hulls.Length;++i) {
                int n=i;
                hulls[i]=Cached("Worm shell "+id+" "+i,a=>WormArt.Segment(a,id,n%3,n>=3));
            }
        }
        void Shell(int j,int type,int wear,V? eye,bool buried)
        {
            if(!bones[j]) {
                bones[j]=Put(root,hulls[type]);
                skin[j]=bones[j].GetComponent<MeshRenderer>();
                styles[j]=type;
            }
            if(j>=last) bones[j].gameObject.SetActive(true);
            if(styles[j]!=type) {
                bones[j].GetComponent<MeshFilter>().sharedMesh=hulls[type];
                styles[j]=type;
            }
            int damage=wear==255?0:wear;
            if(damage>0 && !cracks[j])
                cracks[j]=Put(bones[j],Cached("Splintering joint",WormArt.Fracture),default,false);
            if(cracks[j]) {
                cracks[j].gameObject.SetActive(damage>0 && !buried);
                if(damage>0) cracks[j].localScale=V.one*(.99f+damage*.0012f);
            }
            int coverage=16;
            if(eye.HasValue) coverage=Mathf.RoundToInt(Mathf.SmoothStep(2,16,(V.Distance(samples[j],eye.Value)-.69f)/.94f));
            int tone=coverage+damage*17;
            if(tones[j]!=tone) {
                tones[j]=tone;
                var c=Color.Lerp(Color.white,new Color(2.3f,.34f,.24f),damage*.01f);
                c.a=coverage/16f; tint.SetColor("_BaseColor",c);
                skin[j].SetPropertyBlock(tint);
            }
        }
        static V Coil(int j,float t)
        {
            float k=j*.468f;
            return At(2.37f*Mathf.Sin(k),2.57f-j*.082f+.083f*Mathf.Sin(k*2+t*2),
                      1.96f*(Mathf.Cos(k)-1));
        }

        public void Drive(Sheep s,float t,bool guide,bool fresh,float blend,Herd snap,V? eye)
        {
            int length=guide?Data.WormLinks:s.Length;
            bool stun=s.Intent==Intent.Dizzy, cast=s.Intent==Intent.Cast;
            bool buried=s.Intent==Intent.Burrow;
            if(dust) {
                dust.gameObject.SetActive(buried);
                if(buried) dust.localRotation=Quaternion.Euler(0,t*187,0);
            }
            float lift=s.Intent==Intent.Leap?2.15f*Mathf.Sin(s.Timer*6*Mathf.Deg2Rad):0;
            float wave=stun?0:Mathf.Sin(4.9f*t+s.Id);
            Head.localPosition=guide?Coil(0,t):V.up*(buried?-.943f:1+lift+wave*.063f);
            Head.localRotation=Quaternion.Euler(stun?23:cast?-14:wave*5,guide?wave*6:0,stun?Mathf.Sin(t*6)*25:wave*4);
            if(drill) drill.localRotation=Quaternion.Euler(0,0,t*(s.Intent==Intent.Rush?1620:stun?0:446));
            else if(id==12) {
                float swing=guide?5:stun?-15:cast || lift>.1f?48:0;
                left.localRotation=Quaternion.Euler(-swing+wave*16,-8,-8);
                right.localRotation=Quaternion.Euler(-swing-wave*16,8,8);
            } else {
                float open=cast?26:8+wave*12;
                left.localRotation=Quaternion.Euler(0,-open,0);
                right.localRotation=Quaternion.Euler(0,open,0);
            }
            // Positions use world space during play, so rotating the head never
            // swings a sleeping tail or changes a rewind hitbox on a corner.
            samples[0]=guide?Head.localPosition:Head.position;
            for(int j=1;j<length;++j) {
                if(guide) samples[j]=Coil(j,t);
                else {
                    float h=buried?-.657f+.105f*Mathf.Sin(18*t-j):
                        Data.WormRadius+.028f*Mathf.Sin(6*t-j)+lift*Mathf.Max(0,1-j*.46f);
                    var next=XZ(snap.Links[s.First+j].At,h);
                    samples[j]=fresh || j>=last?next:V.Lerp(samples[j],next,blend);
                }
            }
            for(int j=1;j<length;++j) {
                int wear=guide?(j>=Data.MinLinks && j<=length-Data.MinLinks?0:255):snap.Links[s.First+j].Wear;
                int type=(wear==255?0:3)+(j==length-1?2:(s.First+j)%2);
                Shell(j,type,wear,eye,buried);
                V axis=samples[j-1]-samples[Mathf.Min(j+1,length-1)];
                Quaternion q=axis.sqrMagnitude>.0001f?Quaternion.LookRotation(axis,V.up):Quaternion.identity;
                if(guide) {bones[j].localPosition=samples[j]; bones[j].localRotation=q;}
                else bones[j].SetPositionAndRotation(samples[j],q);
                float size=j==length-1?.81f:j==length-2?.91f:1;
                bones[j].localScale=At(size,size,Mathf.Max(.97f,(samples[j-1]-samples[j]).magnitude*.92f));
            }
            for(int j=length;j<last;j++) if(bones[j]) bones[j].gameObject.SetActive(false);
            last=length;
        }
    }
}
