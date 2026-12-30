# 陈sir Vs 羊问界

Windows 64 位第一人称合作射击，支持离线单人和 2–4 人在线组队。联机由独立的 C++20 服务器主持。重制版使用协议 4，服务端每秒更新 50 次。

[试玩与操作](docs/v3/play.md) · [重制路线与阶段记录](docs/v3/README.md) · [验收索引](docs/evidence/README.md) · [组队与连续对局检查](docs/evidence/v3-party.md) · [开发文档](docs/README.md)

## 3.6.0 一刀两断

宿三的三段剑气沿直线出手。第一刀从右上劈向左下，第二刀从左上劈向右下，第三刀双手竖劈。横移或转身时，已经挥出的剑气保持原来的方向。近战命中时手上的兵器短暂停住，仍能转动视角。打中羊毛、金属、护盾和甲壳时，声音和碎屑各有区别。

武士刀、重锤和七种枪械都增加了细节。战斗中按 **V** 检视，或在整备页放大查看刀身、护手、瞄具和枪机。六张地图更新了地面、光照和动态景物，角色、羊群与十五位首领也换上了新造型。

[查看本版更新](docs/v3/release-3.6.0.md) · [射击与连斩](docs/v3/play.md#射击与连斩)

## 首领挑战

羊春问界睁开金眼，**连续瞄准超过 3 秒就会被禁锢 5 秒**。开镜和腰射都算，移开准星即可重新计时。队友各算各的，被锁住也能转身开火。

十五位首领各有一招独门技能。踩着鼓点换格、合力打碎金冠，或是打断机械蚯蚯人让整张电网短路。首领血条下方显示本次招式和倒计时，完整应对方法收在「档案 → 首领」。战斗界面已精简，检视仍用 V。

「单人开战」或联机房间的「关卡与难度」里选 **首领挑战**，从六位问界首领、六位金属猪王和三种蚯蚯人中挑一位。可以旋转模型、选难度，和队友一起在 150 秒内挑战它。系统会选好主场，每场只出现首领和它召来的护卫。

想试试分裂战，选「蚯蚯人」。瞄准头部可打出暴击，集中射击身体中间的亮环能把 24 节长的首领打成两截。两边眩晕 1 秒后会各自追人，场上最多同时有四截。最后一截倒下才算击败。

六种金属猪会与原有羊群混编。普通及以上难度的常规敌人数量提高约 40%，休闲保留原有数量。「商城」现有 6 套人物皮肤、18 把强化武器和 6 件随身道具。正式版沿用原档案，独立预览版的进度单独保存。

[猪族和首领打法](docs/v3/play.md#首领挑战) · [商城与牧场币](docs/v3/play.md#商城与牧场币) · [专精与混搭](docs/v3/play.md#选择核心能力) · [各图路线](docs/v3/play.md#地图与移动) · [源码构建](#从源码构建)

## 开战

在 [GitHub 正式版](https://github.com/FUG525403823/angry-chen/releases/latest) 下载 **AngryChen-Setup.exe**。3.1.0 起的正式版玩家可在主菜单点「检查更新」，确认后自动安装并重启。3.0.3 玩家请先退出游戏，再选择原目录覆盖安装一次。推荐全队更新到 3.6.0。断网时仍可玩单人。

主菜单、暂停和结算的「意见反馈」会打开浏览器。请先确认草稿中的版本、地图、角色和难度，登录 GitHub 后提交。请勿在[公开反馈区](https://github.com/FUG525403823/angry-chen/issues)填写昵称、房码、IP、个人路径或完整日志。

从桌面或安装目录启动游戏，选「联机组队」。房主创建房间并复制四位房码，其他人粘贴加入。房主在房间左上角点「关卡与难度」，确认后全队重新准备。结算后可直接再开，或一起返回原房换关。房主退出后，其他人可以继续。点「单人开战」可离线选关。

玩家不用手动开服或配置网络。部署、更新与回滚见[联机服务维护](docs/v3/online.md)。

- **牧场速战** 先选四种核心能力之一。清完三批混编兽群，挑一张强化，再对付羊春问界。
- **角色** 初始角色陈sir擅长快速切枪与战术换弹。累计击杀 50 名敌人解锁梨桑，首次参与破盾解锁宿三，首次胜利解锁莉掩邱。四人能在同一局使用相同角色。
- **三幕远征** 三次地图投票组成八条路线，六战之间有五次强化选择。
- **自由作战** 六图各有清剿、防守、护送、收集撤离和无尽。可选休闲、普通、疯狂、地狱四档难度。
- **武器** 1 主武器，2 第二武器，3 无限备弹手枪。Q 或滚轮循环切换。宿三用武士刀时，面对冲撞按右键弹反，判定持续 0.24 秒，失败僵直 0.4 秒。
- **弹药** 每 5 只普通怪掉小包（休闲为 6 只），精英掉大包，队员可分别拾取。每图两座补给站，靠近按 E。弱点击杀、破盾与阶段奖励也可补充弹药。
- **整备** 每个角色独立保存武器改装、工具、契约、涂装和称号。拖动旋转，滚轮缩放，放大后按住右键平移。左键试射，右键单击复位。战斗中按 V 检视。
- **设置** 新档总音量为 1%。主菜单或 ESC 菜单可以静音、分轨调音、调整视野和灵敏度、重新绑定按键。「画面」可切换全屏、窗口和分辨率，默认全屏使用显示器原生分辨率。

羊族首领和猪王的蓝条是护盾，射击和近战可以直接削盾，也能组合使用下表中的两种方法。破盾后有 3 秒全身弱点时间。可提前翻阅「档案」中的首领攻略，或在战斗中按 ESC 查看。

| 地图 | 问界首领 | 破盾方法 |
|---|---|---|
| 疯狂牧场 | 羊春问界 | 打碎羊角，诱导冲撞草垛或电网 |
| 咩叫游乐园 | 彩帽问界 | 击碎旋转盾星，消灭鼓手护卫 |
| 烤全羊火山 | 熔岩问界 | 投掷冷却罐，破坏熔岩装甲 |
| 午夜大卖场 | 抢购问界 | 消灭能源护卫，投掷冷冻罐 |
| 巨型弹珠台 | 弹星问界 | 引撞弹射柱，击碎弹跳盾星 |
| 月背咩咩空间站 | 月蚀问界 | 破坏机械肩甲，击碎轨道盾星 |

## 目录

| 路径 | 内容 |
|---|---|
| 工作区外的安装包目录 | 仅放一份中文安装程序，位置由打包时指定 |
| client/Assets/Scripts/Boot/Remix/ | 客户端入口和按功能组织的脚本 |
| content/ | 地图、武器与两端共用参数 |
| server/src/remix/ | 房间、战斗判定和快照 |
| deploy/online/ | 联机入口、证书生成和服务单元 |
| tools/v3/ | 构建、内容生成、测试和安装程序 |
| docs/v3/ | 玩家说明、部署与阶段记录 |
| docs/evidence/ | 验证记录与真人反馈 |
| build/v3/ | 本地配置、打包工具与正式发行中间产物 |

## 从源码构建

在仓库根目录使用 Windows PowerShell。需要 Git、Node.js、CMake 3.28 以上、Visual Studio 2022 的 MSBuild 和 x64 C++ 组件，以及已激活的团结引擎 2022.3.62t16 与 Windows Mono 模块。若编辑器安装在其他位置，将环境变量 `AC_UNITY` 指向其可执行文件。按[联机服务维护](docs/v3/online.md)准备公开的服务地址和证书指纹，保存到 `build/v3/config/online.cfg`，或用 `-OnlineConfig` 指定文件。

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/v3/build.ps1 -Run blade360
```

默认从 Git HEAD 在工程外构建并校验。上面的命令将独立预览输出到 `%LOCALAPPDATA%\Temp\AngryChen\preview-blade360`，包含 `player/`、玩家说明和 SHA-256 清单。已有目录不会被覆盖。需要测试未提交代码时加 `-WorkingTree`。

若确实需要替换本机安装，先退出游戏和本地服务端，再以 `-InstallLocal` 代替 `-Run blade360`。此操作会沿用正式版档案。脚本核对 Windows 安装记录和桌面快捷方式，只替换安装清单中有变化的文件，随后用独立测试存档静音运行 4 秒单人战斗。启动失败时恢复原文件。正式发行使用 `-Release`。

[客户端入口](client/README.md) · [服务端入口](server/README.md) · [双端内容源](content/remix.json) · [打包脚本](tools/v3/build.ps1)

## 正式发行

已发布版本复查用 `node tools/v3/release.mjs quick $release $installed`。它核对签名包、已安装文件和 GitHub 最新附件摘要，只请求一次元数据。仅核对本机时加 `--offline`。构建、完整下载验证、签名与回滚见[发行维护](docs/v3/distribution.md)。

## 验证

日常只检查改动涉及的部分。预览构建已经执行内容同步、玩法断言、22 局代表性对局和四人 UDP 联测，无需重复。正式发行才运行旧工程编辑器自检。历史验收记录仅供查阅。

| 改动 | 最短验证路径 |
|---|---|
| 双端配置 | 修改 `content/remix.json`，运行 `node tools/v3/content.mjs` 重新生成 |
| 服务端玩法 | 在已有服务端构建目录运行 CTest，覆盖断言、原七种模式和 15 场首领挑战，可按场景单独复现 |
| 客户端预测与快照 | `./tools/p0-ci-offline-client.ps1` |
| 联机流程 | 使用下方的游戏目录执行 `./tools/v3/tests/smoke.ps1 -Server "$player/ac_server.exe"` |
| 商城 | `player.ps1 -Case Shop -Silent` 验证购买、切换、道具和结算，`party.ps1 -MixedRoles -Shop -Reconnect` 验证队友装备和重连 |
| 外观和手感 | 按改动选一个播放器场景，`Field` 进入指定地图短战，`Bosses` 逐角度取景，`Signature -Boss 0` 检查发呆与禁锢，`Inspect` 按角色录制检视 |
| 刀剑、连射与流派 | `player.ps1 -Case Strikes` 在转身时量测三刀剑气并验证重锤命中。`Volley` 检查整匣射击和换弹，`Powers -School 2 -Tool 1` 检查控场与冰爆 |
| 战斗性能 | 仅在性能有变化时用 `FrameTime`，默认采样 20 秒 |

例如在 Windows 上查看扩建后的游乐园，挑战牧场的蚯蚯人，或让四个本地窗口同房并断线重连。按需选用，检查完及时删除临时截图和录像。

```powershell
$player = Join-Path $env:LOCALAPPDATA 'Temp/AngryChen/preview-blade360/player'
$checks = Join-Path $env:TEMP ('ac-check-' + [guid]::NewGuid().ToString('N'))
./tools/v3/tests/player.ps1 -Player $player -Output "$checks/fair" -Case Field -Map 1 -Silent
./tools/v3/tests/player.ps1 -Player $player -Output "$checks/worm" -Case Challenge -Boss 12 -Difficulty 1 -Silent
./tools/v3/tests/party.ps1 -Player $player -Output "$checks/team" -Players 4 -Mode Endless -Map 5 -MixedRoles -Reconnect
```

## 旧版与工作区

- 旧客户端回归参数为 `-classic`，旧服务端使用 `--serve`。原有 [client/build.ps1](client/build.ps1) 和[运维手册](docs/运维手册.md) 记录独立客户端和旧版部署流程。
- 使用 `powershell.exe -NoProfile -File tools/clean-artifacts.ps1` 预览可再生成的产物，核对后加 `-Apply`。默认保留联机配置、历史归档、正式发行目录、存档和编辑器个人设置。
- 保留 `client/Library`、`client/.codely-cli`、`client/.codely.packages`。后两者用于编辑器本地包解析，重制版隔离构建会排除编辑器专用依赖。
- 旧 TypeScript 源码可从 Git 历史 `cea8adb^` 恢复，见 [v1 冻结资料](docs/evidence/v1-frozen-reference.md)。
