namespace Ac.Remix
{
    // Keep the low seven bits of 3.2 saves. Bits 7/8 extend suit/gadget and
    // bits 9..11 select the second series on already upgraded slots.
    internal readonly struct FieldKit
    {
        public readonly int Packed;
        public FieldKit(int packed) { Packed=packed; }
        public FieldKit(int suit,int upgrades,int gadget,int second=0) :
            this((suit&3)|(upgrades<<2)|((gadget&3)<<5)|((suit&4)<<5)|((gadget&4)<<6)|(second<<9)) {}
        public int Suit => (Packed&3)|((Packed>>5)&4);
        public int Upgrades => (Packed>>2)&7;
        public int Gadget => ((Packed>>5)&3)|((Packed>>6)&4);
        public int Second => (Packed>>9)&7;
        public bool Valid => (uint)Packed<4096 && Suit<=Data.SuitNames.Length &&
            Gadget<=Data.GadgetNames.Length && (Second&~Upgrades)==0;
        public bool Upgraded(int slot) => (Upgrades&(1<<slot))!=0;
        public int Variant(int slot) => !Upgraded(slot)?0:(Second&(1<<slot))!=0?2:1;
        public int UpgradeId(int role,int slot) =>
            Data.Loadouts[role,slot]+(Variant(slot)-1)*Data.Weapons.Length;
        public Gun Weapon(int role,int slot) => Upgraded(slot)?
            Data.Upgrades[UpgradeId(role,slot)]:Data.Weapons[Data.Loadouts[role,slot]];
    }

    internal readonly struct KickStep
    {
        public readonly float Side, Rise;
        public KickStep(float side,float rise) { Side=side; Rise=rise; }
    }
    internal readonly struct GunPattern
    {
        public readonly float AimKick, PitchCap, SpreadX, SpreadY;
        public readonly int SettleTicks;
        public readonly bool Alternate;
        public readonly KickStep[] Kicks;
        public GunPattern(float aimKick,float pitchCap,float spreadX,float spreadY,int settleTicks,bool alternate,KickStep[] kicks)
        {
            AimKick=aimKick; PitchCap=pitchCap; SpreadX=spreadX; SpreadY=spreadY; Kicks=kicks;
            SettleTicks=settleTicks; Alternate=alternate;
        }
        public KickStep Predict(Gun gun,int step,bool aimed,int sustained,float yaw,float pitch,float stability=1f)
        {
            float grip=stability*(aimed?AimKick:1)*(1-Data.BraceStep*sustained);
            var impulse=Kicks[step];
            float side=yaw+gun.Drift*grip*impulse.Side;
            float rise=pitch+gun.Recoil*grip*impulse.Rise*(1-Data.RecoilTaper*pitch);
            return new KickStep(System.Math.Max(-Data.DriftLimit,System.Math.Min(Data.DriftLimit,side)),
                                System.Math.Min(PitchCap,rise));
        }
    }

    internal readonly struct Gun
    {
        public readonly string Name;
        public readonly int Clip, Reserve, Interval, Reload, Damage, Pellets;
        public readonly float Spread, Range, AimScale, Recoil, Drift, Bloom, MaxBloom;
        public Gun(string name, int clip, int reserve, int interval, int reload, int damage,
                   int pellets, float spread, float range, float aimScale, float recoil, float drift,
                   float bloom, float maxBloom)
        {
            Name = name; Clip = clip; Reserve = reserve; Interval = interval; Reload = reload;
            Damage = damage; Pellets = pellets; Spread = spread; Range = range;
            AimScale = aimScale; Recoil = recoil; Drift = drift; Bloom = bloom; MaxBloom = maxBloom;
        }
    }
}
