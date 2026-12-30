// Generated from content/remix.json by node tools/v3/content.mjs.
namespace Ac.Remix {
internal static class Data {
    public const uint Content = 0x559d76e3u;
    public const int Protocol = 4;
    public const int Hz = 50;
    public const int DashTicks = 10;
    public const int DashCooldown = 100;
    public const int DashMeters = 4;
    public const float Walk = 6.4f;
    public const float Sprint = 9.1f;
    public const int ParryTicks = 12;
    public const int ParryCooldown = 45;
    public const int StaggerTicks = 20;
    public const int GazeTicks = 150;
    public const int BindTicks = 250;
    public const float JumpSpeed = 6.5f;
    public const float Gravity = 20;
    public const float Tuck = 0.31f;
    public const float StepUp = 0.26f;
    public const float StandHeight = 1.8f;
    public const float LowHeight = 1.19f;
    public const float StandEye = 1.55f;
    public const float LowEye = 0.99f;
    public const float CrouchScale = 0.5f;
    public const int LandingTicks = 8;
    public const float PlayerRadius = 0.38f;
    public const float TravelStep = 0.15f;
    public const float AllyPush = 2.4f;
    public const float SupplyWidth = 0.61f;
    public const float SupplyDepth = 0.41f;
    public const float SupplyHeight = 1.55f;
    public const float WoolRadius = 0.64f;
    public const float RamRadius = 0.77f;
    public const float RunnerRadius = 0.52f;
    public const float TankRadius = 0.93f;
    public const float TrainHalf = 2.2f;
    public const float TrainRadius = 0.83f;
    public const float CarouselHalf = 5.8f;
    public const float CarouselRadius = 0.46f;
    public const float TrolleyHalf = 0.57f;
    public const float TrolleyRadius = 0.82f;
    public const float IceSpeed = 0.46f;
    public const float PaddleLength = 7.4f;
    public const float PaddleRadius = 0.52f;
    public const float BumperRange = 2.06f;
    public const float CacheRadius = 0.76f;
    public const float CartRadius = 0.91f;
    public const float CartOffset = 0.41f;
    public const float BraceStep = 0.0625f;
    public const float RecoilTaper = 0.074f;
    public const float PitchLimit = 6.3f;
    public const float DriftLimit = 1.85f;
    public const float Offstage = 5;
    public const float CarouselX = 5;
    public const float CarouselZ = 0;
    public const float CarouselDegrees = 0.84f;
    public const float PaddleX = 12;
    public const float PaddleZ = -15;
    public const float PaddleAngle = 72;
    public const float PaddleArc = 31;
    public const float PaddleRate = 0.052f;
    public const float TrainZ = -10;
    public const float TrainSpeed = 0.27f;
    public const int TrainPeriod = 500;
    public const float CartLane = 5;
    public const float CartSpeed = 0.223f;
    public const int CartPeriod = 540;
    public const int CartOffsetTicks = 270;
    public const float BoostX = 30;
    public const float BoostLength = 22;
    public const float BoostWidth = 2;
    public static readonly string[] Difficulties = { "休闲", "普通", "疯狂", "地狱" };
    public static readonly Gun[] Weapons = {
        new Gun("闪电 · 手枪", 12, -1, 9, 46, 20, 1, 0.57f, 54, 0.32f, 1.82f, 0.34f, 0.74f, 1.78f),
        new Gun("风暴 · 步枪", 30, 180, 5, 65, 30, 1, 0.7f, 48, 0.34f, 1.16f, 0.56f, 0.48f, 2.72f),
        new Gun("雷鸣 · 霰弹", 6, 42, 29, 19, 18, 9, 5.45f, 22, 0.76f, 3.65f, 0.16f, 0.87f, 1.1f),
        new Gun("压阵 · 重机枪", 75, 300, 5, 111, 32, 1, 2.12f, 52, 0.54f, 1.94f, 0.81f, 0.39f, 1.22f),
        new Gun("掠火 · 短管霰弹枪", 4, 36, 21, 18, 16, 8, 9.65f, 17, 0.86f, 4.84f, 1.18f, 1.1f, 1.45f),
        new Gun("归刃 · 武士刀", 0, -1, 15, 0, 108, 1, 62, 2.76f, 1, 0, 0, 0, 0),
        new Gun("破阵 · 重锤", 0, -1, 37, 0, 212, 1, 180, 3.42f, 1, 0, 0, 0, 0),
        new Gun("长夜 · 狙击枪", 8, 64, 24, 81, 98, 1, 3.6f, 86, 0.054f, 4.28f, 0.14f, 0.98f, 1.48f),
        new Gun("萤光 · 冲锋枪", 40, 240, 3, 56, 18, 1, 1.48f, 33, 0.56f, 0.64f, 0.68f, 0.46f, 3.32f),
    };
    public const int StartingCoins = 600;
    public const int GadgetUses = 2;
    public const int GadgetCooldown = 600;
    public const int PulseMeters = 6;
    public static readonly string[] SuitNames = { "极地飞行员", "赤焰武将", "霓虹夜猫", "森野巡守", "落日游侠", "深海探灯" };
    public static readonly string[] SuitDetails = { "冰蓝飞行服、护目镜与折翼背包", "朱红叠甲、金角战盔与双旗背饰", "紫黑机能服、发光猫耳与环形电源", "苔绿猎装、枝角头冠与羽箭筒", "宽檐毡帽、红领巾与旅行铺盖", "黄铜潜水盔、探照灯与双气瓶" };
    public static readonly int[] SuitPrices = { 180, 240, 220, 180, 210, 220 };
    public static readonly int[] WeaponPrices = { 150, 280, 240, 280, 240, 280, 240, 280, 240, 150, 260, 240, 260, 240, 260, 240, 260, 240 };
    public static readonly string[] GadgetNames = { "护盾发生器", "急救喷雾", "技能电池", "相位棱镜", "冷却泵", "震荡核心" };
    public static readonly int[] GadgetPrices = { 120, 100, 140, 140, 120, 140 };
    public static readonly int[] GadgetAmounts = { 45, 50, 60, 3, 12, 100 };
    public static readonly Gun[] Upgrades = {
        new Gun("流火 · 手枪", 15, -1, 9, 46, 24, 1, 0.57f, 54, 0.32f, 1.82f, 0.34f, 0.74f, 1.78f),
        new Gun("逐日 · 步枪", 36, 180, 5, 65, 36, 1, 0.7f, 48, 0.34f, 1.16f, 0.56f, 0.48f, 2.72f),
        new Gun("裂空 · 霰弹", 8, 42, 29, 19, 21, 9, 5.45f, 22, 0.76f, 3.65f, 0.16f, 0.87f, 1.1f),
        new Gun("铁幕 · 重机枪", 90, 300, 5, 111, 38, 1, 2.12f, 52, 0.54f, 1.94f, 0.81f, 0.39f, 1.22f),
        new Gun("双星 · 短管霰弹枪", 5, 36, 21, 18, 19, 8, 9.65f, 17, 0.86f, 4.84f, 1.18f, 1.1f, 1.45f),
        new Gun("斩月 · 武士刀", 0, -1, 15, 0, 130, 1, 62, 3.15f, 1, 0, 0, 0, 0),
        new Gun("山崩 · 重锤", 0, -1, 37, 0, 254, 1, 180, 3.9f, 1, 0, 0, 0, 0),
        new Gun("破晓 · 狙击枪", 10, 64, 24, 81, 118, 1, 3.6f, 86, 0.054f, 4.28f, 0.14f, 0.98f, 1.48f),
        new Gun("极光 · 冲锋枪", 48, 240, 3, 56, 22, 1, 1.48f, 33, 0.56f, 0.64f, 0.68f, 0.46f, 3.32f),
        new Gun("潮汐 · 手枪", 21, -1, 9, 46, 22, 1, 0.57f, 54, 0.32f, 1.82f, 0.34f, 0.74f, 1.78f),
        new Gun("长河 · 步枪", 48, 180, 5, 65, 33, 1, 0.7f, 48, 0.34f, 1.16f, 0.56f, 0.48f, 2.72f),
        new Gun("风卷 · 霰弹", 11, 42, 29, 19, 20, 9, 5.45f, 22, 0.76f, 3.65f, 0.16f, 0.87f, 1.1f),
        new Gun("鲸群 · 重机枪", 120, 300, 5, 111, 35, 1, 2.12f, 52, 0.54f, 1.94f, 0.81f, 0.39f, 1.22f),
        new Gun("叠浪 · 短管霰弹枪", 7, 36, 21, 18, 18, 8, 9.65f, 17, 0.86f, 4.84f, 1.18f, 1.1f, 1.45f),
        new Gun("青岚 · 武士刀", 0, -1, 15, 0, 118, 1, 62, 3.65f, 1, 0, 0, 0, 0),
        new Gun("涌泉 · 重锤", 0, -1, 37, 0, 232, 1, 180, 4.5f, 1, 0, 0, 0, 0),
        new Gun("星轨 · 狙击枪", 14, 64, 24, 81, 107, 1, 3.6f, 86, 0.054f, 4.28f, 0.14f, 0.98f, 1.48f),
        new Gun("骤雨 · 冲锋枪", 64, 240, 3, 56, 20, 1, 1.48f, 33, 0.56f, 0.64f, 0.68f, 0.46f, 3.32f),
    };
    public static readonly GunPattern[] Patterns = {
        new GunPattern(0.61f, 3.2f, 0.84f, 1, 12, false, new KickStep[] { new KickStep(0.62f, 1), new KickStep(-0.86f, 1.08f), new KickStep(1, 1.14f), new KickStep(-0.52f, 0.96f) }),
        new GunPattern(0.69f, 5.6f, 0.71f, 1, 18, false, new KickStep[] { new KickStep(0.1f, 1), new KickStep(0.17f, 0.88f), new KickStep(0.24f, 0.97f), new KickStep(0.69f, 1.12f), new KickStep(1, 1.19f), new KickStep(0.67f, 1.11f), new KickStep(-0.31f, 1.06f), new KickStep(-0.89f, 1.15f), new KickStep(-1, 1.03f), new KickStep(-0.81f, 0.96f), new KickStep(-0.33f, 1.02f), new KickStep(0.45f, 1.14f) }),
        new GunPattern(0.78f, 5.1f, 1, 1, 22, false, new KickStep[] { new KickStep(-0.8f, 1) }),
        new GunPattern(0.84f, 5.8f, 1, 0.86f, 20, false, new KickStep[] { new KickStep(-1, 1), new KickStep(0.55f, 1.14f), new KickStep(-0.92f, 1.02f), new KickStep(0.46f, 1.08f), new KickStep(0.79f, 0.94f), new KickStep(-0.37f, 0.88f), new KickStep(0.86f, 0.93f), new KickStep(-0.45f, 0.84f) }),
        new GunPattern(0.81f, 6.3f, 1, 0.43f, 19, true, new KickStep[] { new KickStep(1, 1), new KickStep(-1, 1) }),
        default,
        default,
        new GunPattern(0.58f, 5.5f, 1, 1, 23, false, new KickStep[] { new KickStep(0.66f, 1) }),
        new GunPattern(0.74f, 3.05f, 1, 0.58f, 11, false, new KickStep[] { new KickStep(-0.53f, 1), new KickStep(-0.94f, 0.84f), new KickStep(-0.88f, 0.79f), new KickStep(0.46f, 1.13f), new KickStep(0.87f, 0.76f), new KickStep(1, 0.82f), new KickStep(0.88f, 0.83f), new KickStep(-0.49f, 1.04f), new KickStep(-0.92f, 0.74f), new KickStep(-0.78f, 0.95f) }),
    };
    public static readonly string[][] Roles = {
        new[] { "陈sir", "男", "全能突击", "快速切枪", "保留弹药换弹更快，适合切换武器应对突袭。", "初始角色" },
        new[] { "梨桑", "男", "重装压制", "稳固火线", "生命 135，备弹增加 25%，移动略慢。\n持续开火时枪口逐渐稳定。", "累计击杀 50 个敌人" },
        new[] { "宿三", "男", "近战反击", "冲撞弹反", "三段连斩，重锤震地。近战击杀回复 5 点生命。", "首次参与成功破盾" },
        new[] { "莉掩邱", "女", "精准狙击", "弱点标记", "生命 80，弱点伤害为 2.2 倍。\n瞄准命中会标记敌人，部位伤害更高。", "首次胜利" },
    };
    public static readonly int[,] Loadouts = { {0, 1, 2}, {0, 3, 4}, {0, 5, 6}, {0, 7, 8} };
    public const int MaxHerd = 52;
    public const int PackRows = 26;
    public const int WormLinks = 24;
    public const float WormSpacing = 1.05f;
    public const float WormRadius = 0.72f;
    public const int MinLinks = 4;
    public const int MaxChains = 4;
    public const int CutPercent = 4;
    public const int SplitStun = 50;
    public const int ChallengeSeconds = 150;
    public const int ChallengeHealth = 9200;
    public const int BossCount = 15;
    public const int PigCount = 6;
    public static readonly string[][] Pigs = {
        new[] { "猪全铜", "红铜头盔 · 结队冲锋", "横向闪避，或用武士刀迎面弹反。" },
        new[] { "猪全银", "流银爪刃 · 绕后扑击", "转身用霰弹拦截第二次飞扑。" },
        new[] { "猪全金", "金甲号手 · 群体鼓舞", "号角提速周围敌人的攻击，先解决它。" },
        new[] { "猪全铂", "白金肩盾 · 正面防御", "正面伤害减半，绕到背后或打腹部。" },
        new[] { "猪全钯", "钯制背炮 · 腐蚀弹", "远离紫色落点，贴近压制炮火。" },
        new[] { "猪全铱", "尖刺重甲 · 跃起砸地", "从落点圆圈闪开，趁它落地时集火。" },
    };
    public static readonly float[] PigSizes = { 0.69f, 0.54f, 0.71f, 0.92f, 0.67f, 0.84f };
    public static readonly int[] BossHome = { 0, 1, 2, 3, 4, 5, 0, 1, 2, 3, 4, 5, 0, 5, 2 };
    public static readonly string[] BossNames = { "羊春问界", "彩帽问界", "熔岩问界", "抢购问界", "弹星问界", "月蚀问界", "银牙猪王", "金冠猪王", "熔铱猪王", "磁钯猪王", "镜铑猪王", "星铂猪王", "蚯蚯人", "机械蚯蚯人", "深渊蚯蚯人" };
    internal readonly struct CastTime {
        public readonly int Lead, Beat, Count, Tint;
        public readonly string Name, Cue, Guide;
        public int Length => Lead+Beat*Count;
        public CastTime(string name,string cue,string guide,int tint,int lead,int beat,int count) {
            Name=name; Cue=cue; Guide=guide; Tint=tint; Lead=lead; Beat=beat; Count=count;
        }
    }
    public static readonly CastTime[] Casts = {
        new CastTime("发呆大赛", "移开准星", "连续瞄准超过 3 秒会被禁锢 5 秒。准星移开就清零，禁锢时仍能攻击。", 0xffd24a, 0, 400, 1),
        new CastTime("节拍舞池", "踩青格", "粉色格在鼓点上爆开，下一拍安全区互换。踩青格或退出舞池。", 0xff72ba, 25, 54, 4),
        new CastTime("熔潮回涌", "穿过火环", "熔岩从中心向外涌出，再从外缘折返。可闪避穿过两道火线。", 0xff8434, 54, 92, 2),
        new CastTime("限时抢购", "取金券", "冲进任意金券圈补 12 点护盾。倒计时结束时，没拿到券的人会受伤。", 0xffd347, 0, 220, 1),
        new CastTime("超级弹珠", "避开弹道", "发光弹珠在方框内反弹。看准前方的虚线，穿过两颗球之间的空隙。", 0xfc75f7, 55, 235, 1),
        new CastTime("月蚀光刃", "借掩体", "光刃环绕月核扫过，半血后变为双刃。躲在掩体后，或跟随光刃移动。", 0xa993ff, 63, 215, 1),
        new CastTime("银牙合剪", "穿过缺口", "两柄巨镰从左右相向剪过。沿青色缺口移动，留意第二次交叉。", 0xade6ff, 33, 91, 2),
        new CastTime("金冠敕令", "集火破冠", "在皇冠充满前合力攻击猪王或护盾。打断可让它眩晕，否则全队受冲击。", 0xffc435, 0, 205, 1),
        new CastTime("炉心过载", "持续移动", "停驻会让脚下过热喷火。持续移动可以降温，别在原地开镜太久。", 0xff6743, 18, 287, 1),
        new CastTime("双极反转", "远离蓝极", "蓝色负极吸入，红色正极推开。蓝极放电后两极互换，横向闪避可摆脱吸引。", 0x59e4ff, 22, 100, 2),
        new CastTime("碎镜星阵", "躲开镜线", "五面棱镜依次接通，外框、五角星和交叉线轮流闪光。离开亮线。", 0x74f4ed, 20, 72, 3),
        new CastTime("星轨坍缩", "星落离心", "星体沿轨道向中心盘旋。绕过星体，最后一步远离中心的坠落区。", 0x69ccff, 51, 208, 1),
        new CastTime("木头人", "红灯停步", "绿灯可移动，红灯亮起时停步。奔跑或闪避会惊动地下的巨口。", 0xffab43, 28, 118, 2),
        new CastTime("断路电网", "断节解网", "纵横电网交替通电，站进网格空隙。打断任一环节可立即短路。", 0x4decff, 20, 77, 3),
        new CastTime("深渊吞世", "挣脱漩涡", "向漩涡外跑，巨口合拢时留在齿圈外。第二次撕咬范围更大。", 0xbff658, 26, 118, 2),
    };
    public static readonly string[][] BossGuides = {
        new[] { "击碎发光羊角", "引它冲向草垛或电网", "头部两侧的金色羊角", "直线冲撞，半血后追加落点爆破。", "背靠草垛，红线锁定后横向闪避。", "贴近侧面连斩羊角，冲撞临身时迎面弹反。" },
        new[] { "击碎旋转盾星", "击败两只鼓手护卫", "身边绕圈的金色盾星", "冲撞前在目标周围布下五枚彩弹。", "护卫头顶带鼓形标记，每只都能削去半盾。", "站在盾星经过的位置挥锤，留意脚下彩弹。" },
        new[] { "投掷冷却罐", "打碎熔岩装甲", "身侧两块发光装甲", "冲撞前放出六道向外扩散的熔岩。", "拾起蓝罐，沿抛物线投中首领或附近地面。", "沿火焰间隙靠近，挥锤击碎侧甲。" },
        new[] { "消灭能源护卫", "投掷冷冻罐", "带电池标记的两名护卫", "冲锋时推出三排购物车，冰面会打滑。", "蓝罐落地小范围爆开，未命中可再取。", "先击倒身边的护卫，避开冰面迎击。" },
        new[] { "诱导撞击弹射柱", "击碎弹跳盾星", "围绕首领上下弹跳的两颗星", "冲撞碰壁可折返一次，留意二次冲击。", "让首领和弹射柱对齐，锁定后横移。", "挥锤扫过低处盾星，贴近柱子时留出退路。" },
        new[] { "拆除机械肩甲", "击毁轨道盾星", "机械肩部与外圈轨道上的星", "冲刺路径会留下七道延迟脉冲。", "肩甲和盾星可以各拆一个，避开两侧气闸。", "从侧面锤击肩部，弹反后立即离开脉冲区。" },
        new[] { "打碎双镰獠牙", "引它撞上墙壁", "面颊两侧的银色镰牙", "双镰横扫后连续冲锋，半血后连冲三次。", "横移让开红线，每次转向都会重新蓄力。", "贴着侧面斩牙，闪过横扫后再弹反。" },
        new[] { "击碎皇冠宝石", "消灭两只黄金护卫", "皇冠左右的红色宝石", "旋转砸地并抛出金币，半血追加反向弹幕。", "站在金币射线的间隙，优先击倒护卫。", "用锤击打头顶宝石，别在脚下停留。" },
        new[] { "投掷冷却罐", "打碎双熔炉", "背部冒火的两个炉口", "喷吐扇形熔岩，冲锋留下火路，半血追加落石。", "沿喷流缝隙靠近，投罐时避开掩体。", "冲锋结束后从侧后方锤击炉口。" },
        new[] { "打碎磁力核心", "消灭能源护卫", "双臂外侧的磁力线圈", "吸附周围玩家再推出购物车，半血爆发碎片。", "吸引时横移到货架后，远离车道。", "躲过冲撞后从侧面连续攻击磁环。" },
        new[] { "击碎镜面装甲", "引它撞击弹射柱", "肩部两面棱镜", "镜像同时发起冲锋，半血增加一次折返。", "认准带王冠标记的真身，避开虚像的轨迹。", "贴近侧甲砸镜，及时避开反弹路线。" },
        new[] { "拆除机械肩甲", "击毁轨道核心", "两侧肩甲和环绕的蓝色核心", "重力场聚拢目标，轨道轰炸后悬浮突进。", "避开蓝圈中心，半血后当心第二轮落点。", "利用低重力绕后，迎面弹反后斩肩。" },
        new[] { "攻击头部可避免分裂", "打断亮环让两截眩晕", "橙色鼻尖与发光环节", "蛇形追击、甩尾和跳扑，分裂后分别追人。", "从尾端侧面切入，跳扑前离开红圈。", "瞄准环节挥刀，断裂后追砍新头。" },
        new[] { "直击钻头根部", "打断蓝色电环", "钻头底座与蓝色关节", "钻头突进，电弧沿身体传导，激光封锁直线。", "侧移离开射线，电环亮起时远离躯干。", "弹反钻头后斩击头部，避开带电关节。" },
        new[] { "瞄准张开的巨口", "打断绿色毒囊环", "环形口器与发光毒囊", "钻地伏击后破土冲击，喷出成片毒液。", "观察地面的移动尘迹，离开破土范围。", "破土后靠近环节，毒液落地前闪开。" },
    };
    internal readonly struct BossShape {
        public readonly float Radius, Center, HalfHeight, FaceZ, FaceY, HeadRadius, MountX, MountY, MountZ, Orbit, PartRadius;
        public BossShape(float radius, float center, float halfHeight, float faceZ, float faceY, float headRadius, float mountX, float mountY, float mountZ, float orbit, float partRadius) {
            Radius=radius; Center=center; HalfHeight=halfHeight; FaceZ=faceZ; FaceY=faceY; HeadRadius=headRadius; MountX=mountX; MountY=mountY; MountZ=mountZ; Orbit=orbit; PartRadius=partRadius;
        }
    }
    public static readonly BossShape[] BossShapes = {
        new BossShape(1.68f, 1.76f, 1.26f, 1.42f, 2.03f, 0.98f, 1.78f, 2.49f, 2.16f, 3.14f, 0.63f),
        new BossShape(1.34f, 2.12f, 1.54f, 1.05f, 2.77f, 0.88f, 0, 0, 0, 3.08f, 0.67f),
        new BossShape(1.81f, 1.96f, 1.56f, 1.39f, 2.16f, 1.02f, 1.96f, 2.19f, 1.12f, 3.25f, 0.68f),
        new BossShape(1.76f, 1.83f, 1.34f, 1.46f, 2.09f, 1.03f, 0, 0, 0, 3.2f, 0.67f),
        new BossShape(1.59f, 1.96f, 1.54f, 1.29f, 2.03f, 0.8f, 0, 0, 0, 3.18f, 0.68f),
        new BossShape(1.62f, 2.15f, 1.21f, 1.2f, 2.31f, 0.9f, 2.08f, 2.71f, 1.73f, 3.33f, 0.66f),
        new BossShape(1.58f, 1.61f, 1.36f, 1.53f, 1.85f, 0.91f, 1.52f, 1.65f, 1.67f, 3, 0.61f),
        new BossShape(1.58f, 1.76f, 1.55f, 1.37f, 2.02f, 0.92f, 0.97f, 3.08f, 1.04f, 3, 0.62f),
        new BossShape(1.74f, 1.89f, 1.56f, 1.42f, 2.04f, 1.02f, 1.19f, 2.55f, -0.87f, 3, 0.68f),
        new BossShape(1.6f, 1.72f, 1.46f, 1.41f, 1.87f, 0.95f, 1.72f, 1.74f, 0.45f, 3, 0.62f),
        new BossShape(1.53f, 1.7f, 1.39f, 1.38f, 1.85f, 0.89f, 1.41f, 2.06f, 0.74f, 3, 0.61f),
        new BossShape(1.62f, 1.98f, 1.45f, 1.42f, 2.16f, 0.91f, 1.7f, 2.44f, 0.54f, 3.2f, 0.65f),
        new BossShape(0.8f, 1, 0.95f, 0.44f, 1.14f, 0.67f, 0, 0, 0, 1, 0.65f),
        new BossShape(0.8f, 1, 0.95f, 0.5f, 1.06f, 0.65f, 0, 0, 0, 1, 0.65f),
        new BossShape(0.8f, 1, 0.96f, 0.48f, 1.08f, 0.7f, 0, 0, 0, 1, 0.65f),
    };
    public static readonly MapData[] Maps = {
        new MapData("疯狂牧场", "羊春问界", "穿过双门谷仓绕到背后，借草垛和电网截停冲撞。", 1, 36, new Obstacle[] {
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
            new Obstacle(-6.22f, 28, 0.28f, 4.2f, 5.8f, 15),
            new Obstacle(6.22f, 28, 0.28f, 4.2f, 5.8f, 15),
            new Obstacle(-4.7f, 24, 1.6f, 0.2f, 5.8f, 15),
            new Obstacle(4.7f, 24, 1.6f, 0.2f, 5.8f, 15),
            new Obstacle(-4.7f, 32, 1.6f, 0.2f, 5.8f, 15),
            new Obstacle(4.7f, 32, 1.6f, 0.2f, 5.8f, 15),
            new Obstacle(-11, 28, 1.84f, 1.84f, 10, 16),
            new Obstacle(17, 28, 2.35f, 2.35f, 9, 16),
            new Obstacle(-27, -8, 2.35f, 2.35f, 9, 16),
            new Obstacle(-28, -20, 0.17f, 4, 1.45f, 17),
            new Obstacle(-24, -25, 4.2f, 0.16f, 1.45f, 17),
            new Obstacle(-17, -23, 0.15f, 2, 1.45f, 17),
            new Obstacle(-24, 14, 4, 1, 2.4f, 0),
            new Obstacle(-19, 20, 1.3f, 3, 2, 0),
            new Obstacle(-27, 24, 3, 1, 2.3f, 0),
            new Obstacle(-24, 30, 1, 1, 1.6f, 0),
            new Obstacle(14, -21, 3, 1.4f, 2.5f, 0),
            new Obstacle(25, -5, 1.8f, 3, 3.4f, 1),
            new Obstacle(24, 16, 2.3f, 1.2f, 2.2f, 0),
            new Obstacle(26, -25, 0.35f, 4, 1.5f, 2),
        }, new Point[] { new Point(0, -24), new Point(3, -12), new Point(0, 0), new Point(-1, 14), new Point(0, 29) }, new Point[] { new Point(0, 0), new Point(-24, -19), new Point(24, -14), new Point(-22, 19), new Point(0, 29) }, new Point[] { new Point(-14, -19), new Point(20, 10) }, new string[] { "击碎发光羊角", "引它冲向草垛或电网", "头部两侧的金色羊角", "直线冲撞，半血后追加落点爆破。", "背靠草垛，红线锁定后横向闪避。", "贴近侧面连斩羊角，冲撞临身时迎面弹反。" }, new Point(0, -24), new Point(0, 20), new Point[] { new Point(0, -25), new Point(-23, -20), new Point(23, -19), new Point(-23, 0), new Point(-24, 21), new Point(0, 0), new Point(0, 29), new Point(24, 21) }, new string[] { "牧场大门", "牲畜围栏", "麦田小径", "风车坡", "草垛迷宫", "牧场中央", "谷仓", "水塔田埂" }, new GroundArea[] {  }),
        new MapData("咩叫游乐园", "彩帽问界", "穿过售票处前往摩天轮广场，注意巡游列车和旋转木马。", 2, 36, new Obstacle[] {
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
            new Obstacle(-27, -23, 2.5f, 1.8f, 3.1f, 4),
            new Obstacle(-19, -27, 2.6f, 1.6f, 2.9f, 4),
            new Obstacle(15, -23, 2.7f, 1.7f, 2.9f, 4),
            new Obstacle(26, -18, 1.5f, 3, 3, 5),
            new Obstacle(26, 3, 2, 2, 3, 5),
            new Obstacle(-26, 1, 1.5f, 3, 2.6f, 5),
            new Obstacle(-22, 14, 2.8f, 1.5f, 3.1f, 4),
            new Obstacle(-26, 26, 2, 2, 2, 5),
            new Obstacle(10, 19, 2.1f, 1.5f, 2.8f, 4),
            new Obstacle(-14, 31, 1.1f, 1, 3.2f, 18),
            new Obstacle(-2, 31, 1.1f, 1, 3.2f, 18),
            new Obstacle(24, 23, 3, 2, 3, 4),
            new Obstacle(12, 30, 2, 1, 1.9f, 5),
        }, new Point[] { new Point(0, -25), new Point(-3, -13), new Point(-5, 0), new Point(1, 13), new Point(8, 27) }, new Point[] { new Point(-5, 0), new Point(-24, -15), new Point(22, -23), new Point(-22, 21), new Point(14, 24) }, new Point[] { new Point(-18, -22), new Point(20, 9) }, new string[] { "击碎旋转盾星", "击败两只鼓手护卫", "身边绕圈的金色盾星", "冲撞前在目标周围布下五枚彩弹。", "护卫头顶带鼓形标记，每只都能削去半盾。", "站在盾星经过的位置挥锤，留意脚下彩弹。" }, new Point(0, -25), new Point(0, 21), new Point[] { new Point(0, -26), new Point(-24, -18), new Point(20, -11), new Point(1, 1), new Point(-24, 6), new Point(-12, 21), new Point(15, 24) }, new string[] { "彩灯入口", "西售票处", "巡游大道", "旋转木马", "礼物街", "摩天轮广场", "马戏舞台" }, new GroundArea[] {  }),
        new MapData("烤全羊火山", "熔岩问界", "熔岩上涨时走带蓝色灯带的桥，或到冷却泵房与北塔压制热潮。", 3, 48, new Obstacle[] {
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
            new Obstacle(-29, -33, 3.2f, 2.2f, 4.3f, 6),
            new Obstacle(-35, -21, 2.1f, 4, 4, 6),
            new Obstacle(-18, -31, 2.2f, 2.2f, 6.4f, 19),
            new Obstacle(-25, -20, 2.8f, 1.6f, 2.2f, 7),
            new Obstacle(-36, -11, 2.4f, 2.4f, 7, 19),
            new Obstacle(-26, 2, 3, 2.1f, 3.7f, 7),
            new Obstacle(-36, 6, 3.1f, 2.1f, 5.6f, 6),
            new Obstacle(-30, 16, 2.5f, 3, 4, 6),
            new Obstacle(-17, 20, 2.5f, 1.8f, 3.2f, 7),
            new Obstacle(-26, 37, 3.6f, 1.9f, 3, 6),
            new Obstacle(-11, 29, 2.6f, 3, 4.2f, 6),
            new Obstacle(11, 30, 3.1f, 2.2f, 5, 6),
            new Obstacle(22, 28, 2.3f, 2.3f, 7.8f, 19),
            new Obstacle(35, 33, 3.4f, 2, 3.4f, 7),
            new Obstacle(37, 17, 2, 2, 5.9f, 19),
            new Obstacle(29, 3, 3.5f, 1.7f, 3, 7),
            new Obstacle(36, -11, 2, 2, 6, 6),
            new Obstacle(24, -17, 3, 1.8f, 2.4f, 7),
            new Obstacle(17, -30, 2.1f, 3, 4, 6),
            new Obstacle(31, -31, 2.2f, 2.2f, 7, 19),
            new Obstacle(9, -37, 1.7f, 1.6f, 2, 7),
        }, new Point[] { new Point(0, -32), new Point(-3, -17), new Point(1, 0), new Point(1, 16), new Point(-2, 35) }, new Point[] { new Point(1, 0), new Point(-29, -14), new Point(24, -24), new Point(-20, 26), new Point(30, 24) }, new Point[] { new Point(-22, -24), new Point(26, 12) }, new string[] { "投掷冷却罐", "打碎熔岩装甲", "身侧两块发光装甲", "冲撞前放出六道向外扩散的熔岩。", "拾起蓝罐，沿抛物线投中首领或附近地面。", "沿火焰间隙靠近，挥锤击碎侧甲。" }, new Point(0, -32), new Point(0, 25), new Point[] { new Point(0, -33), new Point(-30, -26), new Point(-30, -9), new Point(-20, 0), new Point(0, 0), new Point(21, 0), new Point(29, -25), new Point(30, 24), new Point(-2, 35), new Point(-28, 30) }, new string[] { "矿车驿站", "玄武岩矿场", "冷却泵房", "西吊桥", "火山心脏", "熔岩河东桥", "南冶炼场", "北冷却塔", "火山口", "熔洞" }, new GroundArea[] { new GroundArea(0, -8, 10, 1.6f), new GroundArea(0, 8, 10, 1.6f), new GroundArea(-38, -22, 6, 2.1f), new GroundArea(-14, -22, 9, 2.1f), new GroundArea(14, -22, 9, 2.1f), new GroundArea(38, -22, 6, 2.1f), new GroundArea(-38, 22, 6, 2.1f), new GroundArea(-14, 22, 9, 2.1f), new GroundArea(14, 22, 9, 2.1f), new GroundArea(38, 22, 6, 2.1f) }),
        new MapData("午夜大卖场", "抢购问界", "沿卸货通道绕到仓库后方，穿越冷库时预留刹车距离。", 1, 48, new Obstacle[] {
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
            new Obstacle(-13, -31, 1.4f, 3.6f, 1.7f, 20),
            new Obstacle(-21, -31, 1.4f, 3.6f, 1.7f, 20),
            new Obstacle(13, -31, 1.4f, 3.6f, 1.7f, 20),
            new Obstacle(21, -31, 1.4f, 3.6f, 1.7f, 20),
            new Obstacle(-31, -33, 1.3f, 1.6f, 1.8f, 10),
            new Obstacle(-34, -24, 1.3f, 1.6f, 1.8f, 10),
            new Obstacle(-26, -16, 1.3f, 1.6f, 1.8f, 10),
            new Obstacle(-30, -7, 3.8f, 1.4f, 1.55f, 9),
            new Obstacle(-35, 7, 1.38f, 5, 3.13f, 8),
            new Obstacle(-27, 7, 1.38f, 5, 3.13f, 8),
            new Obstacle(-31, 18, 3, 1.6f, 3.6f, 21),
            new Obstacle(-36, 30, 2.3f, 3.1f, 4.1f, 21),
            new Obstacle(-18, 27, 2.6f, 2.6f, 4, 21),
            new Obstacle(-25, 37, 3.5f, 1.7f, 3, 21),
            new Obstacle(-11, 38, 1.9f, 2.4f, 3.1f, 21),
            new Obstacle(15, 32, 2.2f, 2.2f, 3.1f, 21),
            new Obstacle(34, 35, 3.4f, 1.7f, 3.4f, 21),
            new Obstacle(32, 20, 1.38f, 5, 3.13f, 8),
            new Obstacle(27, 13, 3.8f, 1.4f, 1.55f, 9),
            new Obstacle(34, -4, 4.2f, 1.4f, 1.55f, 9),
            new Obstacle(25, -6, 1.38f, 5, 3.13f, 8),
            new Obstacle(35, -21, 1.38f, 5, 3.13f, 8),
            new Obstacle(27, -32, 1.38f, 5, 3.13f, 8),
            new Obstacle(14, -23, 1.3f, 1.6f, 1.8f, 10),
        }, new Point[] { new Point(0, -34), new Point(-4, -17), new Point(-4, 0), new Point(-4, 18), new Point(0, 36) }, new Point[] { new Point(-4, 0), new Point(-26, -23), new Point(29, -22), new Point(-27, 25), new Point(27, 34) }, new Point[] { new Point(-22, -14), new Point(23, 25) }, new string[] { "消灭能源护卫", "投掷冷冻罐", "带电池标记的两名护卫", "冲锋时推出三排购物车，冰面会打滑。", "蓝罐落地小范围爆开，未命中可再取。", "先击倒身边的护卫，避开冰面迎击。" }, new Point(0, -34), new Point(0, 27), new Point[] { new Point(0, -34), new Point(-29, -25), new Point(29, -22), new Point(-13, 0), new Point(3, 0), new Point(31, 5), new Point(-28, 26), new Point(0, 37), new Point(27, 30) }, new string[] { "收银大厅", "生鲜区", "家电卖场", "零食走廊", "购物车道", "冷库", "货运仓", "卸货通道", "分拣区" }, new GroundArea[] { new GroundArea(-13, -10, 5, 3), new GroundArea(-13, 10, 5, 3), new GroundArea(13, -10, 5, 3), new GroundArea(13, 10, 5, 3), new GroundArea(32, 5, 9, 6) }),
        new MapData("巨型弹珠台", "弹星问界", "沿两侧箭头加速穿行，诱导首领冲向连锁弹射柱。", 2, 36, new Obstacle[] {
            new Obstacle(-10, -6, 1.32f, 1.32f, 1.5f, 11),
            new Obstacle(10, -6, 1.32f, 1.32f, 1.5f, 11),
            new Obstacle(-11, 7, 1.32f, 1.32f, 1.5f, 11),
            new Obstacle(11, 7, 1.32f, 1.32f, 1.5f, 11),
            new Obstacle(-4, 12, 1.27f, 1.27f, 1.5f, 11),
            new Obstacle(4, 12, 1.27f, 1.27f, 1.5f, 11),
            new Obstacle(-17, 0, 1.52f, 3.6f, 1.72f, 12),
            new Obstacle(17, 0, 1.52f, 3.6f, 1.72f, 12),
            new Obstacle(0, -4, 1.37f, 1.37f, 1.61f, 11),
            new Obstacle(-23, -12, 1.36f, 1.36f, 1.64f, 11),
            new Obstacle(23, -12, 1.36f, 1.36f, 1.64f, 11),
            new Obstacle(-22, 11, 1.36f, 1.36f, 1.64f, 11),
            new Obstacle(22, 11, 1.36f, 1.36f, 1.64f, 11),
            new Obstacle(-15, 22, 1.36f, 1.36f, 1.64f, 11),
            new Obstacle(15, 22, 1.36f, 1.36f, 1.64f, 11),
            new Obstacle(-8, -24, 1.36f, 1.36f, 1.64f, 11),
            new Obstacle(8, -24, 1.36f, 1.36f, 1.64f, 11),
            new Obstacle(-7, 28, 1.36f, 1.36f, 1.64f, 11),
            new Obstacle(7, 28, 1.36f, 1.36f, 1.64f, 11),
            new Obstacle(-26, 0, 1, 3.6f, 1.72f, 12),
            new Obstacle(26, 0, 1, 3.6f, 1.72f, 12),
        }, new Point[] { new Point(0, -25), new Point(4, -13), new Point(4, 0), new Point(0, 11), new Point(0, 26) }, new Point[] { new Point(0, 2), new Point(-25, -20), new Point(25, -20), new Point(-25, 21), new Point(25, 21) }, new Point[] { new Point(-19, -15), new Point(20, 15) }, new string[] { "诱导撞击弹射柱", "击碎弹跳盾星", "围绕首领上下弹跳的两颗星", "冲撞碰壁可折返一次，留意二次冲击。", "让首领和弹射柱对齐，锁定后横移。", "挥锤扫过低处盾星，贴近柱子时留出退路。" }, new Point(0, -25), new Point(0, 22), new Point[] { new Point(0, -26), new Point(-30, 0), new Point(30, 0), new Point(0, 2), new Point(-20, 23), new Point(20, 23), new Point(0, 29) }, new string[] { "发射区", "蓝色加速道", "粉色加速道", "中央竞技场", "西连锁区", "东连锁区", "大奖台" }, new GroundArea[] {  }),
        new MapData("月背咩咩空间站", "月蚀问界", "气闸按东西交替开启，进入紫色低重力区闪避可获得更强推进。", 3, 48, new Obstacle[] {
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
            new Obstacle(-14, -29, 3, 2.1f, 2.7f, 13),
            new Obstacle(-25, -32, 2.7f, 2.4f, 4.2f, 13),
            new Obstacle(-37, -23, 2.2f, 4.2f, 3.7f, 13),
            new Obstacle(-23, -14, 2.5f, 1.6f, 2.2f, 13),
            new Obstacle(-31, -9, 2.1f, 1.3f, 2.7f, 13),
            new Obstacle(14, -32, 2, 2.8f, 3.3f, 13),
            new Obstacle(30, -30, 1.1f, 2, 3.3f, 14),
            new Obstacle(39, -16, 1.1f, 2, 3.3f, 14),
            new Obstacle(27, -10, 1.1f, 2, 3.3f, 14),
            new Obstacle(19, 1, 1.1f, 2, 3.3f, 14),
            new Obstacle(-19, 1, 1.1f, 2, 3.3f, 14),
            new Obstacle(-32, 11, 2.3f, 1.9f, 2.9f, 13),
            new Obstacle(-35, 26, 2.3f, 3, 3.1f, 13),
            new Obstacle(-23, 31, 2.1f, 2.2f, 4.2f, 13),
            new Obstacle(-12, 26, 1.1f, 2, 2.8f, 14),
            new Obstacle(13, 26, 1.1f, 2, 2.8f, 14),
            new Obstacle(32, 14, 2.3f, 1.7f, 3.4f, 13),
            new Obstacle(38, 30, 1.1f, 2, 3.2f, 14),
            new Obstacle(23, 36, 1.1f, 2, 3.2f, 14),
            new Obstacle(6, 39, 2, 1.5f, 2.5f, 13),
            new Obstacle(-8, 39, 2, 1.5f, 2.5f, 13),
        }, new Point[] { new Point(0, -33), new Point(-3, -17), new Point(0, 0), new Point(3, 17), new Point(0, 34) }, new Point[] { new Point(0, 0), new Point(-27, -20), new Point(31, -14), new Point(-30, 30), new Point(24, 26) }, new Point[] { new Point(-23, 20), new Point(22, -22) }, new string[] { "拆除机械肩甲", "击毁轨道盾星", "机械肩部与外圈轨道上的星", "冲刺路径会留下七道延迟脉冲。", "肩甲和盾星可以各拆一个，避开两侧气闸。", "从侧面锤击肩部，弹反后立即离开脉冲区。" }, new Point(0, -33), new Point(0, 26), new Point[] { new Point(0, -32), new Point(-27, -20), new Point(31, -14), new Point(0, 0), new Point(-42, 0), new Point(42, 0), new Point(0, 31), new Point(24, 26), new Point(-30, 30) }, new string[] { "对接甲板", "货运舱", "东实验舱", "核心反应堆", "西气闸", "东气闸", "低重力试验区", "生物实验舱", "备用货舱" }, new GroundArea[] { new GroundArea(0, 30, 10, 7), new GroundArea(31, -17, 6, 6) }),
    };
    public static readonly string[][] Cards = {
        new[] { "准星过载", "弱点伤害倍率 +0.8", "精准猎手" },
        new[] { "踏风", "移动速度 +18% · 闪避冷却 -0.5 秒", "破阵冲锋" },
        new[] { "跳跃电弧", "命中时向附近 1 个敌人传导伤害", "控场连锁" },
        new[] { "暖羊急救", "击杀回 3 生命 · 生命上限 +20", "援护工程" },
        new[] { "快装弹匣", "装填时间 -35% · 弹匣容量 +50%", "精准猎手" },
        new[] { "狂热追击", "每秒自然回能提高 70% · 技能延长 3 秒", "破阵冲锋" },
        new[] { "灼热弹头", "子弹附加 2 秒灼烧", "控场连锁" },
        new[] { "破阵护盾", "每次闪避额外获取 12 点护盾", "援护工程" },
        new[] { "贯穿弹", "弹丸可贯穿 1 个额外目标", "精准猎手" },
        new[] { "寒霜战术", "命中减速 1.2 秒", "控场连锁" },
        new[] { "头等舱", "满弹匣第一发伤害 +80%", "精准猎手" },
        new[] { "好戏加时", "技能期间击杀延长 0.4 秒 · 每次最多延长 4 秒", "破阵冲锋" },
        new[] { "爆米花", "击杀时灼烧周围 4 米内敌人", "控场连锁" },
        new[] { "争分夺秒", "救援缩短至 2 秒 · 救起附加 25 盾", "援护工程" },
        new[] { "点名", "瞄准时伤害 +30% · 散布减半", "精准猎手" },
        new[] { "冲撞许可", "闪避撞飞普通敌人，造成 60 伤害", "破阵冲锋" },
        new[] { "共振", "第 4 发命中时自动标记目标 2 秒", "控场连锁" },
        new[] { "最后防线", "每场首次致命伤锁血并免伤 2 秒", "援护工程" },
        new[] { "弹道回收", "每 4 次命中向当前弹匣返还 1 发", "精准猎手" },
        new[] { "快切反击", "换枪后首发伤害 +65%", "破阵冲锋" },
        new[] { "超导", "对燃烧或减速的敌人增伤 35%", "控场连锁" },
        new[] { "战地补给", "工具为附近队友补弹，宿三获 12 盾", "援护工程" },
        new[] { "疾风充能", "角色技能未激活时，闪避获得 10 能量", "破阵冲锋" },
        new[] { "防爆背心", "受到的伤害降低 20%", "援护工程" },
    };
    public static readonly string[][] Skills = {
        new[] { "交叉火力", "立即补满全部弹匣，射击加快。\n切枪自动装满，交替用不同武器开火时，\n首发伤害提高 60%。", "交替用不同武器命中" },
        new[] { "移动壁垒", "为自己和 7 米内队友增加 18 点护盾，\n每 2 秒补盾并推开近敌。\n自身后坐力和散布减半。", "使用工具或连续瞄准 1.5 秒" },
        new[] { "断空斩", "向前斩出 14 米直线剑气，造成 420 伤害。\n近战加快，第三刀、反击和重锤\n会再斩出一道 145 伤害的剑气。", "弹反成功、第三刀或重锤中心命中" },
        new[] { "鹰眼点名", "每 2 秒为全队标记正面至多 3 个强敌。\n瞄准移动不减速，伤害提高 35%，\n可额外贯穿 2 个敌人。", "瞄准命中弱点或 10 米外目标" },
    };
    public static readonly string[][] Tactics = {
        new[] { "破军", "武器伤害提高 22%，包括近战和对护盾的攻击。" },
        new[] { "回流", "开场获得 18 点护盾，之后每 5 秒再获得 18 点。" },
        new[] { "整备", "立即重置工具冷却，本波使用工具的冷却时间减半。" },
        new[] { "蓄势", "开场充满角色技能能量，本波每次技能额外持续 2 秒。" },
        new[] { "铁壁", "护盾和生命受到的伤害降低 25%，可与防爆背心叠加。" },
        new[] { "轻身", "闪避冷却缩短 40%，每次闪避回复 6 点生命。" },
    };
    public static readonly string[][] Mods = {
        new[] { "重弹", "伤害 +35% · 射速降低" },
        new[] { "长匣", "容量 +8 · 装填时间 +20%" },
        new[] { "速拔套筒", "切入手枪立即就绪，弹匣 -2" },
        new[] { "高速机匣", "射击间隔 -20% · 伤害 -12%" },
        new[] { "精准枪管", "散布降低 75% · 容量 -5" },
        new[] { "鼓形弹匣", "容量 +20 · 装填时间 +35%" },
        new[] { "收束器", "散布降低 40% · 击退减半" },
        new[] { "破门器", "击退翻倍 · 散布增加 20%" },
        new[] { "轻型弹仓", "装填时间 -35% · 容量 -1" },
        new[] { "速射枪机", "间隔 -20% · 伤害 -12%" },
        new[] { "支架", "散布降低 75% · 容量 -5" },
        new[] { "备用弹链", "容量 +20 · 装填时间 +35%" },
        new[] { "集束短管", "散布降低 40% · 击退减半" },
        new[] { "破门弹", "击退翻倍 · 散布增加 20%" },
        new[] { "弹簧装填", "装填时间 -35% · 容量 -1" },
        new[] { "轻刃", "攻速提升 · 伤害 -10%" },
        new[] { "长锋", "斩击距离 +0.8 米" },
        new[] { "汲血", "近战击杀再回复 4 点生命" },
        new[] { "裂地", "震击范围 +0.9 米" },
        new[] { "沉锋", "伤害 +35% · 间隔 +20%" },
        new[] { "回旋", "攻击间隔 -22%" },
        new[] { "轻栓", "间隔 -20% · 伤害 -12%" },
        new[] { "穿甲镜", "部位伤害 +40% · 容量 -1" },
        new[] { "加长匣", "容量 +4 · 装填时间 +35%" },
        new[] { "补偿器", "散布 -55%" },
        new[] { "热弹", "伤害 +18% · 散布 +25%" },
        new[] { "双排匣", "容量 +12 · 装填时间 +15%" },
    };
    public static readonly string[][] Relics = {
        new[] { "金铃", "击杀额外回复 2 点生命" },
        new[] { "溜冰鞋", "移速 +12%" },
        new[] { "幸运星", "弱点倍率 +0.5" },
        new[] { "铝制饭盒", "生命上限 +18" },
        new[] { "引雷针", "命中额外传导 1 次" },
        new[] { "应急手册", "工具冷却缩短 25%" },
    };
    public static readonly string[][] Contracts = {
        new[] { "轻装上阵", "无额外风险，标准积分" },
        new[] { "玻璃大炮", "生命上限 -30 · 伤害 +20%" },
        new[] { "节省弹药", "主武器与第二武器初始备弹减半", "绷带紧缺", "近战击杀回血减半并向下取整，含汲血改装" },
        new[] { "单程冲刺", "闪避冷却增加 1 秒" },
        new[] { "逆风", "移速 -15%" },
        new[] { "战地封锁", "工具冷却延长 50%" },
        new[] { "烫手机匣", "装填时间延长 50%", "沉重兵刃", "近战攻击间隔 +15% · 手枪装填时间 +50%" },
    };
    public static readonly string[][] Tools = {
        new[] { "急救", "治疗 7 米内的队友 38 生命" },
        new[] { "冰爆", "冻结 7 米内普通敌人 5 秒并造成 45 伤害" },
        new[] { "补给", "7 米内全员获得 28 护盾与备弹" },
    };
    public static readonly string[][] Elites = {
        new[] { "疾走", "移速与生命提升" },
        new[] { "熔核", "倒下后引爆地面" },
        new[] { "铁甲", "非弱点伤害减半" },
        new[] { "磁力", "靠近时将玩家拉向自己" },
        new[] { "鼓舞", "周期性治疗邻近怪物" },
        new[] { "雷暴", "脚下出现延时雷击" },
    };
    public static readonly int[] Recommended = { 0, 3, 1, 0 };
    public static readonly int[] Thresholds = { 1, 3, 5 };
    public static readonly int[] CardSchool = { 0, 1, 2, 3, 0, 1, 2, 3, 0, 2, 0, 1, 2, 3, 0, 1, 2, 3, 0, 1, 2, 3, 1, 3 };
    public const int OpeningSeconds = 25;
    public const int MinorCards = 2;
    public const int EnergyStart = 40;
    public const int EnergyPerSecond = 4;
    public const int StyleBonus = 8;
    public const int StyleTicks = 200;
    public const int SkillTicks = 400;
    public const int SkillPeriod = 100;
    public const int BraceTicks = 75;
    public const int GuardMeters = 7;
    public const int GuardShield = 18;
    public const int SlashMeters = 14;
    public const int SlashDamage = 420;
    public const int EchoDamage = 145;
    public const int ScopeMeters = 10;
    public const int ScanMeters = 38;
    public const int HuntTicks = 150;
    public const int HuntPercent = 35;
    public const int HuntMasterPercent = 70;
    public const int ShatterPercent = 35;
    public const int MarkTicks = 100;
    public const int HunterShield = 6;
    public const int SurgeTicks = 100;
    public const int ShockMeters = 3;
    public const int ShockDamage = 40;
    public const int SurgeShield = 8;
    public const int ShockMasterMeters = 5;
    public const int EchoDelay = 20;
    public const int DashRefund = 40;
    public const int FrostPeriod = 150;
    public const int FrostMeters = 4;
    public const int ChillTicks = 75;
    public const int EmberTicks = 100;
    public const int SpreadMeters = 3;
    public const int BurstDamage = 45;
    public const int BurstMeters = 3;
    public const int AidMeters = 7;
    public const int AidShield = 20;
    public const int AidHeal = 15;
    public const int ToolDiscount = 15;
    public const int EmergencyTicks = 1500;
    public static readonly string[][] Schools = {
        new[] { "精准猎手", "猎杀本能", "命中弱点或可破坏部位后，\n3 秒内下一击伤害 +35%。", "弱点击杀返还 1 发弹药，近战获得 6 盾", "弱点命中自动标记目标 2 秒", "追击伤害提高至 +70%，破盾伤害 +35%" },
        new[] { "破阵冲锋", "动能爆发", "闪避后 2 秒内首次命中，\n对周围 3 米普通敌人造成\n40 伤害并击退。", "闪避额外获得 8 盾", "冲击波命中多个敌人，闪避冷却缩短 0.8 秒", "冲击扩大至 5 米，0.4 秒后再次震荡" },
        new[] { "控场连锁", "元素共鸣", "每 3 秒首次命中释放\n4 米冰霜冲击，普通敌人\n减速 1.5 秒。", "冰霜冲击附加 2 秒灼烧", "冰火向 3 米内的其他目标扩散", "冰火交汇引爆 3 米范围，造成 45 伤害" },
        new[] { "援护工程", "战术屏障", "使用工具时，为自己和\n7 米内队友提供 20 点护盾。", "工具冷却缩短 15%", "战术屏障同时回复 15 点生命", "护盾耗尽触发紧急团队屏障，冷却 30 秒" },
    };
    public const int PvKillsPerPlayer=8;
    public const int PvMatchSeconds=300;
    public const int PvExtraSeconds=30;
    public const int PvRespawnSeconds=3;
    public const int PvSafetySeconds=2;
    public const int PvAssistSeconds=8;
    public const int PvAssistDamage=20;
    public const int PvGuardLimit=30;
    public const int PvGuardAmount=15;
    public const int PvGuardSeconds=4;
    public const int PvSlash=57;
    public const int PvEcho=19;
    public const int PvMarkTicks=80;
    public const int PvSkillDuration=300;
    public static readonly int[] PvHealth={150,180,150,135};
    public static readonly int[] PvDamage={17,10,8,10,7,39,82,65,6};
    public static readonly float[] PvFalloffStart={20,32,6,28,4,2,1.8f,65,14};
    public static readonly float[] PvFalloffMin={0.58f,0.8f,0.24f,0.71f,0.18f,0.88f,0.68f,0.94f,0.54f};
    public static readonly float[] PvHeadshot={1.5f,1.5f,1.5f,1.5f,1.5f,1,1,2,1.5f};
    public enum Surface { Plaster, Crate, Gate, Wall, Slab, Incline, Wood, Step, Railing, Van, Barrel, Column, Tile, Planter, Crawl, Roof, Stone }
    public static readonly Court[] Courts={
        new Court(0,"风沙问界","长街压制 · 驿站交叉火力 · 货道包抄",28,36,new Solid[]{
            new Solid(0,0,6,3.2f,2.65f,3,0,0,Surface.Slab),
            new Solid(0,0,0.65f,1.35f,0,2.65f,0,0,Surface.Column),
            new Solid(0,0,0.88f,1.04f,3,4.3f,0,0,Surface.Crate),
            new Solid(4.8f,0,1.2f,3.2f,0,2.65f,0,0,Surface.Wall),
            new Solid(-4.8f,0,1.2f,3.2f,0,2.65f,0,0,Surface.Wall),
            new Solid(2.8f,-3,0.92f,0.2f,0,2.65f,0,0,Surface.Gate),
            new Solid(-2.8f,3,0.92f,0.2f,0,2.65f,0,0,Surface.Gate),
            new Solid(0.1f,-3,1.75f,0.2f,3,4.12f,0,0,Surface.Railing),
            new Solid(-0.1f,3,1.75f,0.2f,3,4.12f,0,0,Surface.Railing),
            new Solid(-4.4f,-3,1.6f,0.2f,3,4.12f,0,0,Surface.Railing),
            new Solid(4.4f,3,1.6f,0.2f,3,4.12f,0,0,Surface.Railing),
            new Solid(9.5f,0,3.5f,2.1f,0,1.5f,-0.42857143f,0,Surface.Incline),
            new Solid(-9.5f,0,3.5f,2.1f,0,1.5f,0.42857143f,0,Surface.Incline),
            new Solid(-3,-8,2.15f,0.84f,0,1.3f,0,0,Surface.Crate),
            new Solid(3,8,2.15f,0.84f,0,1.3f,0,0,Surface.Crate),
            new Solid(-4.1f,-8,1,0.84f,1.3f,2.6f,0,0,Surface.Crate),
            new Solid(4.1f,8,1,0.84f,1.3f,2.6f,0,0,Surface.Crate),
            new Solid(4.5f,-8.75f,1.3f,2.2f,0,3.6f,0,0,Surface.Plaster),
            new Solid(-4.5f,8.75f,1.3f,2.2f,0,3.6f,0,0,Surface.Plaster),
            new Solid(0,-15,6.2f,0.76f,0,3.65f,0,0,Surface.Wall),
            new Solid(0,15,6.2f,0.76f,0,3.65f,0,0,Surface.Wall),
            new Solid(4.6f,-13.75f,1.15f,0.55f,0,1.24f,0,0,Surface.Crate),
            new Solid(-4.6f,13.75f,1.15f,0.55f,0,1.24f,0,0,Surface.Crate),
            new Solid(-10.4f,-10.6f,1.4f,2.5f,0,2.6f,0,0,Surface.Wood),
            new Solid(10.4f,10.6f,1.4f,2.5f,0,2.6f,0,0,Surface.Wood),
            new Solid(-12.7f,-11.6f,0.9f,1,0,1.28f,0,0,Surface.Crate),
            new Solid(12.7f,11.6f,0.9f,1,0,1.28f,0,0,Surface.Crate),
            new Solid(-8.9f,-16.4f,0.9f,1.7f,0,1.3f,0,0,Surface.Crate),
            new Solid(8.9f,16.4f,0.9f,1.7f,0,1.3f,0,0,Surface.Crate),
            new Solid(12.3f,-12.1f,1.4f,4.3f,0,5.1f,0,0,Surface.Plaster),
            new Solid(-12.3f,12.1f,1.4f,4.3f,0,5.1f,0,0,Surface.Plaster),
            new Solid(9.6f,-11.9f,1.3f,0.45f,2.85f,4.1f,0,0,Surface.Gate),
            new Solid(-9.6f,11.9f,1.3f,0.45f,2.85f,4.1f,0,0,Surface.Gate),
            new Solid(8,-11.9f,0.3f,0.45f,0,4.1f,0,0,Surface.Column),
            new Solid(-8,11.9f,0.3f,0.45f,0,4.1f,0,0,Surface.Column),
            new Solid(15.7f,-5.4f,1.4f,0.6f,1.32f,2.8f,0,0,Surface.Crawl),
            new Solid(-15.7f,5.4f,1.4f,0.6f,1.32f,2.8f,0,0,Surface.Crawl),
            new Solid(14,-5.4f,0.4f,0.6f,0,2.8f,0,0,Surface.Column),
            new Solid(-14,5.4f,0.4f,0.6f,0,2.8f,0,0,Surface.Column),
            new Solid(17.45f,-5.4f,0.35f,0.6f,0,2.8f,0,0,Surface.Column),
            new Solid(-17.45f,5.4f,0.35f,0.6f,0,2.8f,0,0,Surface.Column),
            new Solid(-15.4f,-4,1.4f,1,0,1.25f,0,0,Surface.Crate),
            new Solid(15.4f,4,1.4f,1,0,1.25f,0,0,Surface.Crate),
            new Solid(0,-26,8.8f,1.3f,0,5.4f,0,0,Surface.Plaster),
            new Solid(0,26,8.8f,1.3f,0,5.4f,0,0,Surface.Plaster),
            new Solid(12,-26,0.82f,2.9f,0,2.75f,0,0,Surface.Wall),
            new Solid(-12,26,0.82f,2.9f,0,2.75f,0,0,Surface.Wall),
            new Solid(-12.8f,-22,3,0.7f,0,1.3f,0,0,Surface.Crate),
            new Solid(12.8f,22,3,0.7f,0,1.3f,0,0,Surface.Crate),
            new Solid(19.5f,-22,1.35f,4.6f,0,6.65f,0,0,Surface.Plaster),
            new Solid(-19.5f,22,1.35f,4.6f,0,6.65f,0,0,Surface.Plaster),
            new Solid(22.7f,-24,1.86f,0.7f,0,2.55f,0,0,Surface.Gate),
            new Solid(-22.7f,24,1.86f,0.7f,0,2.55f,0,0,Surface.Gate),
            new Solid(18.6f,-9,0.8f,5.6f,0,5.6f,0,0,Surface.Plaster),
            new Solid(-18.6f,9,0.8f,5.6f,0,5.6f,0,0,Surface.Plaster),
            new Solid(18.6f,5,0.8f,3.7f,0,3.3f,0,0,Surface.Wall),
            new Solid(-18.6f,-5,0.8f,3.7f,0,3.3f,0,0,Surface.Wall),
            new Solid(18.6f,12.4f,0.8f,2.3f,0,3.3f,0,0,Surface.Wall),
            new Solid(-18.6f,-12.4f,0.8f,2.3f,0,3.3f,0,0,Surface.Wall),
            new Solid(25.95f,5.7f,1.05f,2.27f,0,1.63f,0,0,Surface.Van),
            new Solid(-25.95f,-5.7f,1.05f,2.27f,0,1.63f,0,0,Surface.Van),
            new Solid(21.4f,15.8f,1.31f,1.1f,0,1.3f,0,0,Surface.Crate),
            new Solid(-21.4f,-15.8f,1.31f,1.1f,0,1.3f,0,0,Surface.Crate),
            new Solid(26.4f,-13,1.2f,2.5f,0,2.64f,0,0,Surface.Wood),
            new Solid(-26.4f,13,1.2f,2.5f,0,2.64f,0,0,Surface.Wood)
        },new Point[]{new Point(-5.4f,-31),new Point(-1.8f,-32),new Point(1.8f,-32),new Point(5.4f,-31),new Point(-12,-32),new Point(12,-32),new Point(-4,-20),new Point(4,-20)},new Zone[]{
            new Zone("中央驿站",0,0),
            new Zone("西长街",-23,1),
            new Zone("东长街",23,-1),
            new Zone("山坡栈道",11,0),
            new Zone("山坡栈道",-11,0),
            new Zone("集装货场",-11,-13),
            new Zone("集装货场",11,13),
            new Zone("蓝门",9,-14),
            new Zone("蓝门",-9,14),
            new Zone("沙丘营地",0,-29),
            new Zone("风车营地",0,29)
        }),
        new Court(0,"风沙问界","长街压制 · 驿站交叉火力 · 货道包抄",18,22,new Solid[]{
            new Solid(0,0,6,3.2f,2.65f,3,0,0,Surface.Slab),
            new Solid(0,0,0.65f,1.35f,0,2.65f,0,0,Surface.Column),
            new Solid(0,0,0.88f,1.04f,3,4.3f,0,0,Surface.Crate),
            new Solid(4.8f,0,1.2f,3.2f,0,2.65f,0,0,Surface.Wall),
            new Solid(-4.8f,0,1.2f,3.2f,0,2.65f,0,0,Surface.Wall),
            new Solid(2.8f,-3,0.92f,0.2f,0,2.65f,0,0,Surface.Gate),
            new Solid(-2.8f,3,0.92f,0.2f,0,2.65f,0,0,Surface.Gate),
            new Solid(0.1f,-3,1.75f,0.2f,3,4.12f,0,0,Surface.Railing),
            new Solid(-0.1f,3,1.75f,0.2f,3,4.12f,0,0,Surface.Railing),
            new Solid(-4.4f,-3,1.6f,0.2f,3,4.12f,0,0,Surface.Railing),
            new Solid(4.4f,3,1.6f,0.2f,3,4.12f,0,0,Surface.Railing),
            new Solid(9.5f,0,3.5f,2.1f,0,1.5f,-0.42857143f,0,Surface.Incline),
            new Solid(-9.5f,0,3.5f,2.1f,0,1.5f,0.42857143f,0,Surface.Incline),
            new Solid(-3,-8,2.15f,0.84f,0,1.3f,0,0,Surface.Crate),
            new Solid(3,8,2.15f,0.84f,0,1.3f,0,0,Surface.Crate),
            new Solid(-4.1f,-8,1,0.84f,1.3f,2.6f,0,0,Surface.Crate),
            new Solid(4.1f,8,1,0.84f,1.3f,2.6f,0,0,Surface.Crate),
            new Solid(4.5f,-8.75f,1.3f,2.2f,0,3.6f,0,0,Surface.Plaster),
            new Solid(-4.5f,8.75f,1.3f,2.2f,0,3.6f,0,0,Surface.Plaster),
            new Solid(0,-15,6.2f,0.76f,0,3.65f,0,0,Surface.Wall),
            new Solid(0,15,6.2f,0.76f,0,3.65f,0,0,Surface.Wall),
            new Solid(4.6f,-13.75f,1.15f,0.55f,0,1.24f,0,0,Surface.Crate),
            new Solid(-4.6f,13.75f,1.15f,0.55f,0,1.24f,0,0,Surface.Crate),
            new Solid(-10.4f,-10.6f,1.4f,2.5f,0,2.6f,0,0,Surface.Wood),
            new Solid(10.4f,10.6f,1.4f,2.5f,0,2.6f,0,0,Surface.Wood),
            new Solid(-12.7f,-11.6f,0.9f,1,0,1.28f,0,0,Surface.Crate),
            new Solid(12.7f,11.6f,0.9f,1,0,1.28f,0,0,Surface.Crate),
            new Solid(-8.9f,-16.4f,0.9f,1.7f,0,1.3f,0,0,Surface.Crate),
            new Solid(8.9f,16.4f,0.9f,1.7f,0,1.3f,0,0,Surface.Crate),
            new Solid(12.3f,-12.1f,1.4f,4.3f,0,5.1f,0,0,Surface.Plaster),
            new Solid(-12.3f,12.1f,1.4f,4.3f,0,5.1f,0,0,Surface.Plaster),
            new Solid(9.6f,-11.9f,1.3f,0.45f,2.85f,4.1f,0,0,Surface.Gate),
            new Solid(-9.6f,11.9f,1.3f,0.45f,2.85f,4.1f,0,0,Surface.Gate),
            new Solid(8,-11.9f,0.3f,0.45f,0,4.1f,0,0,Surface.Column),
            new Solid(-8,11.9f,0.3f,0.45f,0,4.1f,0,0,Surface.Column),
            new Solid(15.7f,-5.4f,1.4f,0.6f,1.32f,2.8f,0,0,Surface.Crawl),
            new Solid(-15.7f,5.4f,1.4f,0.6f,1.32f,2.8f,0,0,Surface.Crawl),
            new Solid(14,-5.4f,0.4f,0.6f,0,2.8f,0,0,Surface.Column),
            new Solid(-14,5.4f,0.4f,0.6f,0,2.8f,0,0,Surface.Column),
            new Solid(17.45f,-5.4f,0.35f,0.6f,0,2.8f,0,0,Surface.Column),
            new Solid(-17.45f,5.4f,0.35f,0.6f,0,2.8f,0,0,Surface.Column),
            new Solid(-15.4f,-4,1.4f,1,0,1.25f,0,0,Surface.Crate),
            new Solid(15.4f,4,1.4f,1,0,1.25f,0,0,Surface.Crate)
        },new Point[]{new Point(-3.8f,-19),new Point(3.8f,-19),new Point(-1,-20),new Point(1,-20),new Point(-15,-19),new Point(15,-19),new Point(-2.2f,-12.5f),new Point(2.2f,-12.5f)},new Zone[]{
            new Zone("中央驿站",0,0),
            new Zone("西长街",-23,1),
            new Zone("东长街",23,-1),
            new Zone("山坡栈道",11,0),
            new Zone("山坡栈道",-11,0),
            new Zone("集装货场",-11,-13),
            new Zone("集装货场",11,13),
            new Zone("蓝门",9,-14),
            new Zone("蓝门",-9,14),
            new Zone("沙丘营地",0,-29),
            new Zone("风车营地",0,29)
        }),
        new Court(1,"咩叫小镇","弯巷近战 · 公寓阳台 · 钟楼争夺",25,32,new Solid[]{
            new Solid(0,0,1.7f,1.7f,0,1.12f,0,0,Surface.Stone),
            new Solid(0,0,0.8f,0.8f,1.12f,8.6f,0,0,Surface.Column),
            new Solid(10,0,4,6,2.62f,3,0,0,Surface.Slab),
            new Solid(10,0,4.4f,6.3f,6.05f,6.45f,0,0,Surface.Roof),
            new Solid(5.05f,0,0.95f,2.5f,2.66f,3,0,0,Surface.Wood),
            new Solid(4.22f,0,0.12f,2.5f,3,3.94f,0,0,Surface.Railing),
            new Solid(10,-0.8f,0.2f,2.1f,0,2.62f,0,0,Surface.Wall),
            new Solid(8.9f,0.3f,0.2f,1.95f,3,6.05f,0,0,Surface.Wall),
            new Solid(13.8f,0,0.2f,6,0,6.05f,0,0,Surface.Plaster),
            new Solid(6.2f,-4.05f,0.2f,1.95f,0,6.05f,0,0,Surface.Plaster),
            new Solid(6.2f,4.05f,0.2f,1.95f,0,6.05f,0,0,Surface.Plaster),
            new Solid(6.2f,0,0.2f,2.1f,0,1.08f,0,0,Surface.Stone),
            new Solid(6.2f,0,0.2f,2.1f,2.21f,2.62f,0,0,Surface.Wall),
            new Solid(7.4f,-5.82f,1.4f,0.18f,0,6.05f,0,0,Surface.Plaster),
            new Solid(12.7f,-5.82f,1.3f,0.18f,3,6.05f,0,0,Surface.Plaster),
            new Solid(8,5.82f,2,0.18f,0,6.05f,0,0,Surface.Plaster),
            new Solid(13.43f,5.82f,0.57f,0.18f,0,6.05f,0,0,Surface.Wall),
            new Solid(11.43f,5.82f,1.43f,0.18f,5.4f,6.05f,0,0,Surface.Wall),
            new Solid(11.4f,9,1.35f,3,0,1.5f,0,-0.5f,Surface.Incline),
            new Solid(10.1f,-9,1.27f,3,0,1.5f,0,0.5f,Surface.Step),
            new Solid(-8,-1.2f,2.6f,5.4f,0,5.9f,0,0,Surface.Plaster),
            new Solid(-13.6f,-3.6f,3,1.1f,0,2.33f,0,0,Surface.Wall),
            new Solid(-12.2f,3.1f,1.65f,1.25f,0,1.22f,0,0,Surface.Barrel),
            new Solid(-17,1.25f,2,0.74f,0,3.3f,0,0,Surface.Stone),
            new Solid(-17.8f,6.8f,1.2f,1.65f,0,1.28f,0,0,Surface.Planter),
            new Solid(-10.1f,8,2.5f,0.55f,0,3.9f,0,0,Surface.Gate),
            new Solid(-11.75f,12,0.62f,3.55f,0,3.6f,0,0,Surface.Plaster),
            new Solid(-8.45f,-10.2f,3.76f,0.54f,0,3.1f,0,0,Surface.Stone),
            new Solid(-11.7f,-12,0.51f,1.35f,0,2.95f,0,0,Surface.Stone),
            new Solid(-7.3f,-12,1,1.25f,0,1.3f,0,0,Surface.Barrel),
            new Solid(-4.5f,-11.9f,0.4f,1.2f,0,2.55f,0,0,Surface.Column),
            new Solid(-9,-12,2.3f,1.5f,2.54f,2.92f,0,0,Surface.Wood),
            new Solid(-14.4f,-8,1.08f,2.28f,0,1.32f,0,0,Surface.Barrel),
            new Solid(15.55f,2.5f,1.52f,0.48f,1.38f,2.85f,0,0,Surface.Crawl),
            new Solid(17.3f,2.5f,0.3f,0.48f,0,2.85f,0,0,Surface.Column),
            new Solid(15.7f,-6,1.5f,1.3f,0,1.3f,0,0,Surface.Planter),
            new Solid(8.32f,10.1f,0.6f,0.6f,0,3.5f,0,0,Surface.Column),
            new Solid(15.2f,10.1f,0.6f,0.6f,0,3.5f,0,0,Surface.Column),
            new Solid(11.76f,10.1f,4.06f,0.6f,3.48f,3.95f,0,0,Surface.Tile),
            new Solid(0,-13.7f,5.62f,0.81f,0,3.65f,0,0,Surface.Stone),
            new Solid(0,13.7f,5.62f,0.81f,0,3.65f,0,0,Surface.Stone),
            new Solid(-3.1f,-6.3f,1.33f,0.84f,0,1.23f,0,0,Surface.Planter),
            new Solid(3.1f,6.3f,1.33f,0.84f,0,1.23f,0,0,Surface.Planter),
            new Solid(2.1f,-9.6f,1.74f,0.62f,0,2.55f,0,0,Surface.Wall),
            new Solid(-2.1f,9.6f,1.74f,0.62f,0,2.55f,0,0,Surface.Wall),
            new Solid(6.8f,-10.8f,0.5f,0.5f,0,3.12f,0,0,Surface.Column),
            new Solid(-6.8f,10.8f,0.5f,0.5f,0,3.12f,0,0,Surface.Column),
            new Solid(0,-23,8.18f,1.11f,0,5.95f,0,0,Surface.Plaster),
            new Solid(0,23,8.18f,1.11f,0,5.95f,0,0,Surface.Plaster),
            new Solid(11.9f,-22.2f,0.93f,2.44f,0,3.5f,0,0,Surface.Wall),
            new Solid(-11.9f,22.2f,0.93f,2.44f,0,3.5f,0,0,Surface.Wall),
            new Solid(-11,-21.4f,1.56f,0.91f,0,1.3f,0,0,Surface.Crate),
            new Solid(11,21.4f,1.56f,0.91f,0,1.3f,0,0,Surface.Crate),
            new Solid(18.65f,-16.5f,1.29f,3.2f,0,6.7f,0,0,Surface.Plaster),
            new Solid(-18.65f,16.5f,1.29f,3.2f,0,6.7f,0,0,Surface.Plaster),
            new Solid(22.35f,-13.95f,2.55f,0.56f,0,1.82f,0,0,Surface.Stone),
            new Solid(-22.35f,13.95f,2.55f,0.56f,0,1.82f,0,0,Surface.Stone),
            new Solid(-21.3f,-7.5f,2.1f,2.74f,0,2.82f,0,0,Surface.Wall),
            new Solid(21.3f,7.5f,2.1f,2.74f,0,2.82f,0,0,Surface.Wall),
            new Solid(20.2f,-1.1f,0.86f,3.93f,0,1.18f,0,0,Surface.Planter),
            new Solid(-20.2f,1.1f,0.86f,3.93f,0,1.18f,0,0,Surface.Planter),
            new Solid(23,7.14f,1.56f,2.54f,0,1.3f,0,0,Surface.Planter),
            new Solid(-23,-7.14f,1.56f,2.54f,0,1.3f,0,0,Surface.Planter)
        },new Point[]{new Point(-5,-29),new Point(-1.6f,-28),new Point(1.6f,-28),new Point(5,-29),new Point(-14,-28),new Point(14,-28),new Point(-3,-17),new Point(3,-17)},new Zone[]{
            new Zone("钟楼广场",0,0),
            new Zone("香蕉弯巷",-16,4),
            new Zone("香蕉弯巷",-18,-7),
            new Zone("钟楼公寓",10,0),
            new Zone("葡萄酒庄",-10,-13),
            new Zone("教堂庭院",11,13),
            new Zone("花园小径",22,-2),
            new Zone("橙瓦门廊",0,-25),
            new Zone("蓝藤门廊",0,25)
        }),
        new Court(1,"咩叫小镇","弯巷近战 · 公寓阳台 · 钟楼争夺",19,20,new Solid[]{
            new Solid(0,0,1.7f,1.7f,0,1.12f,0,0,Surface.Stone),
            new Solid(0,0,0.8f,0.8f,1.12f,8.6f,0,0,Surface.Column),
            new Solid(10,0,4,6,2.62f,3,0,0,Surface.Slab),
            new Solid(10,0,4.4f,6.3f,6.05f,6.45f,0,0,Surface.Roof),
            new Solid(5.05f,0,0.95f,2.5f,2.66f,3,0,0,Surface.Wood),
            new Solid(4.22f,0,0.12f,2.5f,3,3.94f,0,0,Surface.Railing),
            new Solid(10,-0.8f,0.2f,2.1f,0,2.62f,0,0,Surface.Wall),
            new Solid(8.9f,0.3f,0.2f,1.95f,3,6.05f,0,0,Surface.Wall),
            new Solid(13.8f,0,0.2f,6,0,6.05f,0,0,Surface.Plaster),
            new Solid(6.2f,-4.05f,0.2f,1.95f,0,6.05f,0,0,Surface.Plaster),
            new Solid(6.2f,4.05f,0.2f,1.95f,0,6.05f,0,0,Surface.Plaster),
            new Solid(6.2f,0,0.2f,2.1f,0,1.08f,0,0,Surface.Stone),
            new Solid(6.2f,0,0.2f,2.1f,2.21f,2.62f,0,0,Surface.Wall),
            new Solid(7.4f,-5.82f,1.4f,0.18f,0,6.05f,0,0,Surface.Plaster),
            new Solid(12.7f,-5.82f,1.3f,0.18f,3,6.05f,0,0,Surface.Plaster),
            new Solid(8,5.82f,2,0.18f,0,6.05f,0,0,Surface.Plaster),
            new Solid(13.43f,5.82f,0.57f,0.18f,0,6.05f,0,0,Surface.Wall),
            new Solid(11.43f,5.82f,1.43f,0.18f,5.4f,6.05f,0,0,Surface.Wall),
            new Solid(11.4f,9,1.35f,3,0,1.5f,0,-0.5f,Surface.Incline),
            new Solid(10.1f,-9,1.27f,3,0,1.5f,0,0.5f,Surface.Step),
            new Solid(-8,-1.2f,2.6f,5.4f,0,5.9f,0,0,Surface.Plaster),
            new Solid(-13.6f,-3.6f,3,1.1f,0,2.33f,0,0,Surface.Wall),
            new Solid(-12.2f,3.1f,1.65f,1.25f,0,1.22f,0,0,Surface.Barrel),
            new Solid(-17,1.25f,2,0.74f,0,3.3f,0,0,Surface.Stone),
            new Solid(-17.8f,6.8f,1.2f,1.65f,0,1.28f,0,0,Surface.Planter),
            new Solid(-10.1f,8,2.5f,0.55f,0,3.9f,0,0,Surface.Gate),
            new Solid(-11.75f,12,0.62f,3.55f,0,3.6f,0,0,Surface.Plaster),
            new Solid(-8.45f,-10.2f,3.76f,0.54f,0,3.1f,0,0,Surface.Stone),
            new Solid(-11.7f,-12,0.51f,1.35f,0,2.95f,0,0,Surface.Stone),
            new Solid(-7.3f,-12,1,1.25f,0,1.3f,0,0,Surface.Barrel),
            new Solid(-4.5f,-11.9f,0.4f,1.2f,0,2.55f,0,0,Surface.Column),
            new Solid(-9,-12,2.3f,1.5f,2.54f,2.92f,0,0,Surface.Wood),
            new Solid(-14.4f,-8,1.08f,2.28f,0,1.32f,0,0,Surface.Barrel),
            new Solid(15.55f,2.5f,1.52f,0.48f,1.38f,2.85f,0,0,Surface.Crawl),
            new Solid(17.3f,2.5f,0.3f,0.48f,0,2.85f,0,0,Surface.Column),
            new Solid(15.7f,-6,1.5f,1.3f,0,1.3f,0,0,Surface.Planter),
            new Solid(8.32f,10.1f,0.6f,0.6f,0,3.5f,0,0,Surface.Column),
            new Solid(15.2f,10.1f,0.6f,0.6f,0,3.5f,0,0,Surface.Column),
            new Solid(11.76f,10.1f,4.06f,0.6f,3.48f,3.95f,0,0,Surface.Tile),
            new Solid(0,-13.7f,5.62f,0.81f,0,3.65f,0,0,Surface.Stone),
            new Solid(0,13.7f,5.62f,0.81f,0,3.65f,0,0,Surface.Stone),
            new Solid(-3.1f,-6.3f,1.33f,0.84f,0,1.23f,0,0,Surface.Planter),
            new Solid(3.1f,6.3f,1.33f,0.84f,0,1.23f,0,0,Surface.Planter),
            new Solid(2.1f,-9.6f,1.74f,0.62f,0,2.55f,0,0,Surface.Wall),
            new Solid(-2.1f,9.6f,1.74f,0.62f,0,2.55f,0,0,Surface.Wall),
            new Solid(6.8f,-10.8f,0.5f,0.5f,0,3.12f,0,0,Surface.Column),
            new Solid(-6.8f,10.8f,0.5f,0.5f,0,3.12f,0,0,Surface.Column)
        },new Point[]{new Point(-3.5f,-17),new Point(3.5f,-17),new Point(-1,-18),new Point(1,-18),new Point(-15,-17),new Point(15,-17),new Point(-2,-11.6f),new Point(4.8f,-11.6f)},new Zone[]{
            new Zone("钟楼广场",0,0),
            new Zone("香蕉弯巷",-16,4),
            new Zone("香蕉弯巷",-18,-7),
            new Zone("钟楼公寓",10,0),
            new Zone("葡萄酒庄",-10,-13),
            new Zone("教堂庭院",11,13),
            new Zone("花园小径",22,-2),
            new Zone("橙瓦门廊",0,-25),
            new Zone("蓝藤门廊",0,25)
        })
    };
}
}
