// Generated from content/remix.json by node tools/remix-content.mjs.
namespace Ac.Remix {
internal static class Data {
    public const uint Content = 0xb5d25da8u;
    public const int Protocol = 4;
    public const int Hz = 50;
    public const int DashTicks = 10;
    public const int DashCooldown = 100;
    public const int DashMeters = 4;
    public const float Walk = 6.4f;
    public const float Sprint = 9.1f;
    public static readonly Gun[] Weapons = {
        new Gun("闪电 · 手枪", 12, -1, 9, 49, 39, 1, 0, 54),
        new Gun("风暴 · 步枪", 30, 180, 5, 72, 23, 1, 0.75f, 48),
        new Gun("雷鸣 · 霰弹", 6, 42, 29, 21, 18, 9, 6, 22),
    };
    public static readonly MapData[] Maps = {
        new MapData("疯狂牧场", "铁头领班", "引诱冲锋撞上草垛或电网，趁眩晕集中火力。", 1, 24, new Obstacle[] {
            new Obstacle(-11, -9, 3, 1.3f, 2.5f, 0),
            new Obstacle(10, -8, 1.4f, 3, 2.15f, 0),
            new Obstacle(16, 3, 2, 2, 3, 1),
            new Obstacle(-16, 5, 2, 3.4f, 3.8f, 1),
            new Obstacle(-6, 9, 2.7f, 1.3f, 2.1f, 0),
            new Obstacle(8, 11, 2.8f, 1.2f, 2.6f, 0),
            new Obstacle(-4, -3, 1.2f, 1.2f, 1.25f, 0),
            new Obstacle(5, 2, 1.4f, 1.4f, 1.5f, 0),
            new Obstacle(-18, -14, 0.35f, 3, 1.5f, 2),
            new Obstacle(18, 13, 0.35f, 3, 1.5f, 2),
        }, new Point[] { new Point(0, -16), new Point(5, -8), new Point(0, 0), new Point(-1, 8), new Point(0, 17) }, new Point[] { new Point(0, 0), new Point(-15, -5), new Point(15, -12), new Point(-13, 14), new Point(14, 13) }),
    };
    public static readonly string[][] Cards = {
        new[] { "准星过载", "弱点伤害倍率 +0.8", "精准猎手" },
        new[] { "踏风", "移动速度 +18% · 闪避冷却 -0.5 秒", "破阵冲锋" },
        new[] { "跳跃电弧", "命中时向附近 1 只羊传导伤害", "控场连锁" },
        new[] { "暖羊急救", "击杀回 3 生命 · 生命上限 +20", "援护工程" },
        new[] { "快装弹匣", "装填时间 -35% · 弹匣容量 +50%", "精准猎手" },
        new[] { "狂热追击", "怒气获取 +70% · 狂暴延长 3 秒", "破阵冲锋" },
    };
}
}
