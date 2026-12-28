using UnityEngine;

namespace Ac.Remix
{
    // Input always carries the player's raw mouse angles. The server and
    // camera each apply the same kick once, without feeding it back as input.
    internal struct AimMotion
    {
        Vector2 preview;
        int pending, weapon;
        float age, previewCone;
        public Vector2 Offset { get; private set; }
        public float Cone { get; private set; }

        public void Predict(State state,Player p,int shot,bool aimed)
        {
            if(weapon!=p.Weapon) this=default;
            var gun=Data.Weapons[p.Weapon];
            float grip=(aimed?Data.AimRecoil:1)*(1-Data.BraceStep*p.Sustained);
            float side=Mathf.Sin((shot%32)*(Data.DriftDegrees*Mathf.Deg2Rad));
            float pitch=state.RecoilPitch;
            preview=new Vector2(Mathf.Clamp(state.RecoilYaw+gun.Drift*grip*side,-Data.DriftLimit,Data.DriftLimit),
                Mathf.Min(Data.PitchLimit,pitch+gun.Recoil*grip*(1-Data.RecoilTaper*pitch)));
            float scale=aimed?gun.AimScale:1;
            previewCone=Mathf.Min((gun.Spread+gun.MaxBloom)*scale,
                Mathf.Max(gun.Spread*scale,state.Spread)+gun.Bloom*scale);
            weapon=p.Weapon;
            pending=shot;
            age=0;
        }

        public void Step(State state,Player p,float dt)
        {
            if(p.Melee || p.Hp<=0 || state.Carrying || weapon!=p.Weapon) {
                this=default;
                weapon=p.Weapon;
                if(p.Melee || p.Hp<=0 || state.Carrying) return;
                Cone=state.Spread;
            }
            age+=dt;
            if(p.Shots>=pending || age>.16f) pending=0;
            Vector2 target=pending>0?preview:new Vector2(state.RecoilYaw,state.RecoilPitch);
            float degrees=pending>0?previewCone:state.Spread;
            float rate=target.y>Offset.y?78:46;
            Offset=Vector2.Lerp(Offset,target,1-Mathf.Exp(-rate*dt));
            Cone=Mathf.Lerp(Cone,degrees,1-Mathf.Exp(-38*dt));
            if(Offset.sqrMagnitude<.00001f) Offset=Vector2.zero;
        }
    }
}
