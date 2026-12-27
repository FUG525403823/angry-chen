namespace Ac.Remix
{
    internal readonly struct Gun
    {
        public readonly string Name;
        public readonly int Clip, Reserve, Interval, Reload, Damage, Pellets;
        public readonly float Spread, Range;
        public Gun(string name, int clip, int reserve, int interval, int reload, int damage,
                   int pellets, float spread, float range)
        {
            Name = name; Clip = clip; Reserve = reserve; Interval = interval; Reload = reload;
            Damage = damage; Pellets = pellets; Spread = spread; Range = range;
        }
    }
}
