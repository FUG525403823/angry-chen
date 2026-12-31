# 4.2.0 长街远战

## 联机

从桌面启动 4.2.0，选择「多人对战」。一人创建房间，好友从同一入口输入四位房码加入。可从两人开始，满员为八人。对战和合作使用不同的房间。完整操作见[玩家说明](play.md#多人对战)。

房间按每队人数显示本局地图尺寸。下表按东西宽度 × 南北长度列出场地边界。扩图后角色移速、跳跃高度、货箱尺寸和低道净高保持不变。

|地图|对战人数|4.1.0|4.2.0|
|---|---|---:|---:|
|风沙问界|1v1、2v2|46 × 48 米|69 × 72 米|
|风沙问界|3v3、4v4|60 × 72 米|120 × 144 米|
|咩叫小镇|1v1、2v2|44 × 48 米|66 × 72 米|
|咩叫小镇|3v3、4v4|54 × 66 米|108 × 132 米|

- **风沙问界**。中门分隔南北街巷，吊桥连接拱廊近道和三米高的 A 晒台。东长街适合远射，西地道通往 B 香料场，蹲过茶铺可以抄回中路。
- **咩叫小镇**。从公寓二层的阳台可以掩护 A 钟楼广场。在香蕉弯巷借木料和酒桶接近 B 喷泉庭院，再经酒坊、石拱巷转向钟楼。花园一侧可以从洗衣巷蹲行穿过。
- **读图**。A、B 仅用于报点。两队出生区设置方向牌，雷达按所处高度切换楼层。条纹表示坡道和楼梯，绿色表示低道。
- **公平职业战**。四个角色无需解锁。选择职业时可预览武器和技能。阵亡后保留剩余能量。商城强化、随身道具、工具、改装、契约、遗物与选卡不带入对战。
- **对战生涯**。Tab 计分板显示击杀、死亡、助攻、伤害和延迟。结算比较击杀、助攻和伤害评选 MVP。对战生涯按职业单独保存，提前离场不计入个人成绩。
- **全模式动作**。空格跳，左 Ctrl 蹲，空中收腿可以登上指定货箱。C 闪避。老地图不开放箱顶，地面危险仍然生效。可在设置里重新绑定这些按键。

## 对战规则

|参数|基准|
|---|---|
|每队人数|1、2、3、4|
|目标击杀|8、16、24、32|
|时长|5 分钟，平分时加时 30 秒，先领先者胜|
|重生|3 秒，满血满弹，保护 2 秒，主动攻击或施法解除|
|助攻|阵亡前 8 秒内累计有效伤害至少 20 点|
|生命|陈sir 150，梨桑 180，宿三 150，莉掩邱 135|
|武器|步枪单发 10，普通枪械爆头 1.5 倍，狙击枪 65 / 130|
|技能|初始 40 能量，未激活时每秒 4 点，职业奖励 8 点，效果 6 秒|
|护盾与扫描|临时护盾上限 30，扫描只保留最后一次探测位置，遮挡后不会跟踪|
|断线|自最后有效消息起保留 30 秒，阵亡离线玩家待重连后复活|

独立参数及大小地图位于 [remix.json](../../content/remix.json) 的 `versus` 和 `movement`。改动后运行 `node tools/v3/content.mjs` 同步服务器和客户端。协议为 4，内容标识见[联机服务维护](online.md)。

### 地形和画面检查

两图的 `core` 是大小版共用的街区，`large` 和 `small` 分别补充外围街巷及出生区。每个体块依次写入中心 X、中心 Z、半宽、半深、底高、中心顶高、X 坡度、Z 坡度和材质。地图的实际宽度和长度等于 `bounds` 中相应半边长乘以 `versus.scales` 的对应倍率，再乘 2。

生成器同步调整场地边界、建筑、出生点和报点坐标。全图的水平倍率为 2，小图为 1.5。坡道延长后按比例降低坡度，仍然连接原高度的楼层。货箱、酒桶、车辆、喷泉等保持原尺寸，叠箱保持上下层相对位置。生成器检查边界、重叠、坡道和双向出生净空，并把拱门与坡顶展开成两端共用的碰撞体。修改几何参数时应同步修改内容源，以便握手拒绝旧地图。

编辑器的 `models.court_top_faces` 检查真实网格，会同时检查邻接体块。复核时在不同画质下缓慢横移观察压顶、拱门接缝、货箱、桶盖和屋面。双客户端路线以服务器快照为准，核对跳箱落脚点、楼层高度和低道姿态。

运行 `./tools/p0-ci-offline-client.ps1` 可分别查看四套布局的尺寸、首对出生点直线距离和接敌时间。每套布局从同一对出生点出发，组合双方的输入频率与起跑时差，模拟 96 次相向冲刺。计时到双方距离小于 24 米且视线相通为止。这个指标用于比较路线长短，实战中远程武器可以更早开火。

## 验证步骤

在项目根目录运行。以下示例使用从已提交源码构建的隔离测试包，输出目录必须为空或尚未创建。脚本不操作已安装的游戏，不向正式服建房。实机测试会启动多个 Windows 播放器，建议使用独立桌面。

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/v3/build.ps1 -Run duel420
$root = "$env:LOCALAPPDATA/Temp/AngryChen/preview-duel420"
$player = "$root/player"
$server = "$player/ac_server.exe"
$checks = Join-Path $env:TEMP ("duel-check-" + [guid]::NewGuid().ToString("N"))
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/v3/tests/preview.ps1 -Folder $root
foreach ($map in 0,1) {
    foreach ($n in 2,4,6,8) {
        ./tools/v3/tests/versus.ps1 -Server $server -Players $n -Map $map -Full -Loss:($n -eq 8)
        ./tools/v3/tests/duel-player.ps1 -Player $player -Output "$checks/round-$map-$n" -Map $map -Players $n -Reconnect -Loss:($n -eq 8)
    }
    ./tools/v3/tests/duel-player.ps1 -Player $player -Output "$checks/travel-$map" -Map $map -Players 2 -Traversal
    ./tools/v3/tests/duel-player.ps1 -Player $player -Output "$checks/perf-$map" -Map $map -Players 8 -Timing
}
./tools/v3/tests/duel-player.ps1 -Player $player -Output "$checks/draw" -Map 1 -Players 2 -Draw
./tools/v3/tests/versus.ps1 -Server $server -Players 8 -Loss
./tools/v3/tests/versus.ps1 -Server $server -Players 8 -Expiry
python -B tools/v3/tests/duel-gateway.py $server --map 1 --full
foreach ($map in 0..5) {
    ./tools/v3/tests/player.ps1 -Player $player -Output "$checks/jump-$map" -Map $map -Case Movement -Silent
}
./tools/v3/tests/player.ps1 -Player $player -Output "$checks/menus" -Case Menus -Silent
./tools/v3/tests/player.ps1 -Player $player -Output "$checks/endless" -Case Endless -Waves 7 -PreferTactic -Silent
./tools/v3/tests/party.ps1 -Player $player -Output "$checks/party" -Players 4 -Mode Endless -MixedRoles -Shop -Reconnect
```

- `versus.ps1` 用实际客户端会话协议和普通操作。短测覆盖切换阵营、全员施法、跳蹲、断线恢复和房主交接。整局检查双方比分、每席统计、再次开战和离场判负。加 `-Expiry` 后在同一服务上并开四人合作房，实测房主掉线、29 秒原席重连、第二次断线超时判负和合作房主移交。网络扰动为每包延迟 18–71 毫秒、独立 10% 丢包及由延迟差产生的乱序。
- `duel-player.ps1` 默认每个席位启动一个完整播放器，从主菜单进入、连续对战两局并回读独立生涯。加 `-Images` 可采集首席画面。加 `-Loss` 后每个播放器独立模拟相同网络扰动，允许叠加指定席位的掉线测试。加 `-Draw` 后首局保持零击杀，实测完整的五分钟、三十秒加时和平局入档，第二局恢复正常交火。路线测试按服务器实际落脚点和客户端预测位置检查箱顶、楼板、坡道和低通道。
- `-Timing` 使用一个 1920×1080 高画质播放器和七个网络席位。七名远端角色均在视野内后连续采样 30 秒，要求同屏比例至少 95%、P95 ≤ 20 毫秒、P99 ≤ 33 毫秒。与八个独立渲染窗口的整局测试分开执行。
- 加密测试使用回环网关与临时凭据，依赖部署测试所需的 Python 环境。公网链路质量、真人平衡和不同硬件需另行试玩。正式包的验证另见[分发与回滚流程](distribution.md)。
