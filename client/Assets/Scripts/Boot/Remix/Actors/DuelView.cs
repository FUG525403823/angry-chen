using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        public bool ShowBoard=>session!=null && session.State.PvP && page==Page.Battle &&
            (Testing?proofBoard:HeldKey(Bind.Scores)>0);
        bool proofBoard=false;
        public V DuelPosition(int slot)=>slot==session.Slot?feet+V.up*predictedFeet:allies[slot].Root.position;
        void DrawDuel(State state,float dt)
        {
            var me=session.Me;
            combatLight.BeginSurvey(state.Players);
            float blend=session.Blend;
            for(int i=0;i<state.Players.Length;i++) {
                var remote=state.Players[i];var rig=allies[i];
                if(!remote.Present || remote.Hp<=0 || i==session.Slot) {
                    if(rig.Root.gameObject.activeSelf) rig.Hide();
                    continue;
                }
                // An offline player remains in the match and can still be hit.
                rig.Pose(remote,dt,Clock,false,state.Court,session.Previous(i),blend);
                rig.ClearSight(view.transform,remote.Side==me.Side);
                if(remote.Marked>0) combatLight.Track(XZ(remote.Contact,remote.ContactY),.33f);
            }
            session.Presented();
        }
        void DuelSurface(V point,bool own,bool primary)
        {
            var field=session.State.Court;
            if(Mathf.Abs(point.x)>field.Width+.02f || Mathf.Abs(point.z)>field.Depth+.02f) return;
            V normal=point.y<.01f?V.up:V.zero;
            if(normal==V.zero) foreach(var s in field.Solids) {
                float x=point.x-s.X,z=point.z-s.Z;
                float dx=Mathf.Abs(x)-s.W,dz=Mathf.Abs(z)-s.D;
                var high=s.Roof(point.x,point.z);
                if(dx>.017f || dz>.017f || point.y>high+.035f || point.y<s.Bottom-.035f) continue;
                if(Mathf.Abs(point.y-high)<.033f) normal=At(-s.Gx,1,-s.Gz).normalized;
                else if(Mathf.Abs(point.y-s.Bottom)<.033f) normal=V.down;
                else if(Mathf.Abs(dx)<.017f) normal=V.right*Mathf.Sign(x);
                else if(Mathf.Abs(dz)<.017f) normal=V.forward*Mathf.Sign(z);
                if(normal!=V.zero) break;
            }
            if(normal==V.zero) return;
            if(own) Particle(point+normal*.016f,normal,Trail.Mark);
            combatLight.Chip(point,normal,session.State.Map,primary,own);
        }
    }

    internal sealed partial class Overlay
    {
        public void ClearDuelDamage()
        {
            hitAt=-10;hitGroup=0;hitValue=hitFlags=0;
            reloadTotal=0;
        }
    }
}
