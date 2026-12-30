using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Flock
    {
        V push;
        Quaternion stance=Quaternion.identity;
        void CloseStance(float radius,V? eye)
        {
            V gap=eye.HasValue?eye.Value-Root.position:V.zero;
            gap.y=0;
            float distance=gap.magnitude;
            float amount=eye.HasValue?Mathf.SmoothStep(1,0,(distance-radius-.37f)/1.88f):0;
            if(amount==0 && depth.localScale.z==1) return;
            // Keep the lateral silhouette when the player circles the target.
            var basis=amount>0 && distance>.01f?
                Quaternion.Inverse(Root.rotation)*Quaternion.LookRotation(gap):Quaternion.identity;
            depth.localRotation=basis;
            depth.localScale=At(1-.14f*amount,1-.08f*amount,1-.54f*amount);
            puppet.localRotation=stance=Quaternion.Inverse(basis);
        }
        float flinch,weight,fallTime;
        public bool Retiring => fallTime>0;

        public V VisibleContact(Transform camera,V point,bool melee,bool own)
        {
            V eye=camera.position;
            // The mesh has a muzzle in front of the collision cylinder.
            // Bring sparks out to the visible skin, but never through the eye.
            if(worm!=null) return point;
            if(boss!=null) {
                // Preserve the projected crosshair for a rifle. A melee spark
                // follows the near face as the boss braces for contact.
                if(melee) {
                    point=V.Lerp(body.position,head.position,.74f);
                    if(own) {
                        var aim=eye+camera.forward*V.Distance(eye,point);
                        point+=V.ClampMagnitude(aim-point,.73f)*.77f;
                    }
                }
                V axis=(eye-point).normalized;
                float depthScale=depth.localScale.z;
                float faceReach=boss.Shape.HeadRadius*depthScale;
                float lead=Mathf.Max(V.Dot(head.position-point,axis)+faceReach*1.15f,
                    V.Dot(body.position-point,axis)+boss.Shape.Radius*depthScale);
                return point+axis*Mathf.Clamp(lead+.09f,0,Mathf.Max(0,V.Distance(eye,point)-.54f));
            }
            float scale=Root.localScale.x;
            var center=head.position;
            if(melee) point=V.Lerp(point,center,.57f);
            var normal=(eye-point).normalized;
            float front=V.Dot(center-point,normal)+(kind>=Breed.Copper?.73f:.55f)*scale;
            float distance=V.Distance(eye,point);
            float margin=melee?.36f:.18f;
            float offset=Mathf.Max(front,V.Dot(body.position-point,normal)+.78f*scale);
            return point+normal*Mathf.Clamp(offset+.044f,0,Mathf.Max(0,distance-margin));
        }

        void ResetReaction()
        {
            flinch=weight=fallTime=0;
            puppet.localPosition=V.zero;
            puppet.localRotation=stance=Quaternion.identity;
            puppet.localScale=V.one;
            shadow.localScale=V.one;
        }

        // Apply the recoil to the art rig. The authoritative root, rush path,
        // weak points, collision and locomotion interpolation stay independent.
        public void Stumble(V direction,float strength)
        {
            push=Root.InverseTransformDirection(direction);
            push.y=0;
            push.Normalize();
            weight=Mathf.Clamp(strength,.36f,1.5f)*(kind==Breed.Boss?.16f:kind==Breed.Tank?.63f:1);
            flinch=1;
        }

        void Recoil(float dt)
        {
            if(flinch<=0) return;
            flinch=Mathf.MoveTowards(flinch,0,dt*6.8f);
            float u=1-flinch;
            float r=weight*flinch*Mathf.Sin(5.6f*u);
            puppet.localPosition=push*(.18f*r)+V.up*(.046f*r);
            puppet.localRotation=stance*Quaternion.Euler(13*push.z*r,2*r,-13*push.x*r);
            puppet.localScale=At(1+.052f*r,1-.084f*r,1+.052f*r);
        }

        public void Retire(float delay,V direction)
        {
            if(kind==Breed.Boss || Retiring) return;
            fallTime=.146f+delay;
            push=Root.InverseTransformDirection(direction).normalized;
            cue.gameObject.SetActive(false);
            dizzy.gameObject.SetActive(false);
        }
        // A lethal melee hit can reach the snapshot before the animation
        // reaches contact. Keep its final pose, then fold it into the burst.
        public bool Departing(float dt)
        {
            if(!Retiring) return false;
            fallTime-=dt;
            if(fallTime<=0) return false;
            float t=Mathf.Clamp01(1-fallTime/.146f);
            if(t<=0) return true;
            float k=Mathf.SmoothStep(0,1,(t-.16f)/.84f);
            puppet.localPosition=V.up*(.66f*k+.18f*Mathf.Sin(t*Mathf.PI))+push*(t*.42f);
            puppet.localRotation=Quaternion.Euler(38*push.z*t,0,-(33*push.x+9)*t);
            puppet.localScale=At(1+t*.25f,1-.34f*t,1+t*.25f)*(1-k);
            shadow.localScale=V.one*(1-k);
            return true;
        }
    }
}
