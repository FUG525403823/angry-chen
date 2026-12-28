namespace Ac.Remix
{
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
