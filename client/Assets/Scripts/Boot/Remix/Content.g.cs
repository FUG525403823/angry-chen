// Generated from content/remix.json by node tools/remix-content.mjs.
namespace Ac.Remix {
internal static class Data {
    public const uint Content = 0xa3344a5fu;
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
        new MapData("咩叫游乐园", "小丑羊团长", "避开旋转木马和巡游列车，彩灯下的据点需要你。", 2, 24, new Obstacle[] {
            new Obstacle(5, 0, 1.65f, 1.65f, 5, 3),
            new Obstacle(-12, -6, 2, 1.3f, 2.75f, 4),
            new Obstacle(12, -6, 3, 1.35f, 2.55f, 4),
            new Obstacle(-13, 8, 3, 1.5f, 3, 4),
            new Obstacle(12, 8, 1.5f, 3, 3.5f, 5),
            new Obstacle(-6, 13, 1.4f, 1.4f, 2.25f, 5),
            new Obstacle(6, -14, 1.2f, 2, 2.3f, 5),
            new Obstacle(-17, -14, 1.5f, 1.5f, 2.5f, 5),
            new Obstacle(-19, 0, 1.35f, 2, 2.5f, 5),
            new Obstacle(18, 14, 2, 1.25f, 3, 4),
        }, new Point[] { new Point(0, -16), new Point(-4, -7), new Point(-6, 1), new Point(0, 8), new Point(0, 17) }, new Point[] { new Point(-6, 1), new Point(-16, -9), new Point(15, -12), new Point(-12, 14), new Point(15, 11) }),
        new MapData("烤全羊火山", "熔岩羊王", "亮红色的地缝会涨潮。靠近蓝色冷却喷口按 E，可暂时压住熔岩。", 3, 24, new Obstacle[] {
            new Obstacle(-13, -14, 2.5f, 2.5f, 3.3f, 6),
            new Obstacle(10, -14, 2.35f, 1.7f, 2.55f, 6),
            new Obstacle(-15, 4, 2, 3, 3.5f, 6),
            new Obstacle(-4, 1, 1.45f, 2.6f, 1.95f, 7),
            new Obstacle(9, 1, 2.5f, 2.45f, 3.3f, 7),
            new Obstacle(-10, 11, 2.7f, 2, 2.6f, 6),
            new Obstacle(6, 13, 1.75f, 2.75f, 2.5f, 6),
            new Obstacle(16, 13, 2.5f, 1.5f, 3, 7),
            new Obstacle(-20, -7, 1, 2, 2, 6),
            new Obstacle(17, -5, 1, 2, 3, 6),
        }, new Point[] { new Point(0, -16), new Point(-3, -8), new Point(1, 0), new Point(1, 9), new Point(0, 17) }, new Point[] { new Point(1, 0), new Point(-12, -6), new Point(12, -8), new Point(-15, 13), new Point(13, 8) }),
        new MapData("午夜大卖场", "购物狂羊", "当心中间两条购物车通道。蓝色冷冻地砖会让羊群和你一起打滑。", 1, 24, new Obstacle[] {
            new Obstacle(-10, 0, 1.38f, 5, 3.13f, 8),
            new Obstacle(10, 0, 1.38f, 5, 3.13f, 8),
            new Obstacle(-17, 0, 1.37f, 5, 3.13f, 8),
            new Obstacle(17, 0, 1.38f, 5, 3.13f, 8),
            new Obstacle(-15, -16, 4.3f, 1.4f, 1.55f, 9),
            new Obstacle(15, 16, 4.3f, 1.4f, 1.55f, 9),
            new Obstacle(13, -16, 3.4f, 1.4f, 1.55f, 9),
            new Obstacle(-13, 16, 3.4f, 1.4f, 1.55f, 9),
            new Obstacle(0, 3, 1.28f, 1.42f, 1.83f, 10),
            new Obstacle(0, -6, 1.25f, 1.58f, 1.8f, 10),
        }, new Point[] { new Point(0, -16), new Point(-5, -8), new Point(-4, 0), new Point(-4, 8), new Point(0, 17) }, new Point[] { new Point(-4, 0), new Point(-14, -10), new Point(13, -10), new Point(-13, 11), new Point(14, 11) }),
        new MapData("巨型弹珠台", "弹力羊球", "撞上弹射柱可借力突进，诱羊碰撞会连击加分。提防底边的两块挡板。", 2, 24, new Obstacle[] {
            new Obstacle(-10, -6, 1.32f, 1.32f, 1.5f, 11),
            new Obstacle(10, -6, 1.32f, 1.32f, 1.5f, 11),
            new Obstacle(-11, 7, 1.32f, 1.32f, 1.5f, 11),
            new Obstacle(11, 7, 1.32f, 1.32f, 1.5f, 11),
            new Obstacle(-4, 12, 1.27f, 1.27f, 1.5f, 11),
            new Obstacle(4, 12, 1.27f, 1.27f, 1.5f, 11),
            new Obstacle(-17, 0, 1.52f, 3.6f, 1.72f, 12),
            new Obstacle(17, 0, 1.52f, 3.6f, 1.72f, 12),
            new Obstacle(0, -4, 1.37f, 1.37f, 1.61f, 11),
        }, new Point[] { new Point(0, -16), new Point(5, -8), new Point(4, 0), new Point(2, 8), new Point(0, 18) }, new Point[] { new Point(0, 2), new Point(-14, -12), new Point(14, -12), new Point(-14, 14), new Point(14, 14) }),
        new MapData("月背咩咩空间站", "机械羊王", "闪避会短暂腾空。气闸亮起警示灯时，远离吸力区。", 3, 24, new Obstacle[] {
            new Obstacle(-10, -9, 2.7f, 1.36f, 2.15f, 13),
            new Obstacle(10, -9, 2.7f, 1.36f, 2.15f, 13),
            new Obstacle(-10, 9, 2.7f, 1.36f, 2.15f, 13),
            new Obstacle(10, 9, 2.7f, 1.36f, 2.15f, 13),
            new Obstacle(-5, 0, 1.36f, 2.1f, 3.16f, 14),
            new Obstacle(5, 0, 1.36f, 2.1f, 3.16f, 14),
            new Obstacle(-17, -13, 1.22f, 2, 2.4f, 14),
            new Obstacle(17, 13, 1.22f, 2, 2.4f, 14),
            new Obstacle(15, -14, 1.83f, 1.55f, 1.44f, 13),
            new Obstacle(-15, 14, 1.83f, 1.55f, 1.44f, 13),
        }, new Point[] { new Point(0, -16), new Point(-3, -8), new Point(0, 0), new Point(3, 8), new Point(0, 17) }, new Point[] { new Point(0, 0), new Point(-15, -5), new Point(15, -5), new Point(-15, 6), new Point(15, 6) }),
    };
    public static readonly string[][] Cards = {
        new[] { "准星过载", "弱点伤害倍率 +0.8", "精准猎手" },
        new[] { "踏风", "移动速度 +18% · 闪避冷却 -0.5 秒", "破阵冲锋" },
        new[] { "跳跃电弧", "命中时向附近 1 只羊传导伤害", "控场连锁" },
        new[] { "暖羊急救", "击杀回 3 生命 · 生命上限 +20", "援护工程" },
        new[] { "快装弹匣", "装填时间 -35% · 弹匣容量 +50%", "精准猎手" },
        new[] { "狂热追击", "怒气获取 +70% · 狂暴延长 3 秒", "破阵冲锋" },
        new[] { "灼热弹头", "子弹附加 2 秒灼烧", "控场连锁" },
        new[] { "破阵护盾", "每次闪避额外获取 12 点护盾", "援护工程" },
        new[] { "贯穿弹", "弹丸可贯穿 1 个额外目标", "精准猎手" },
        new[] { "寒霜战术", "命中减速 1.2 秒", "控场连锁" },
    };
}
}
