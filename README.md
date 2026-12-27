# 陈sir Vs 羊问界

Windows 64 位第一人称合作射击，支持单人和 2–4 人局域网组队。团结引擎客户端与 C++20 权威服务端随包提供。重制版使用协议 4，服务端每秒更新 50 次。

[试玩与操作](docs/v3-start.md) · [重制路线与阶段记录](docs/v3.md) · [验收索引](docs/evidence/README.md) · [开发文档](docs/README.md)

## 开战

收到好友版安装包时，安装后从桌面启动，进「联机组队」保留「好友服」。一人创建房间并复制四位房码，其他人粘贴加入，到齐再准备。好友服的地址和本轮试玩凭据随私下分发的安装包提供，请勿公开上传。

普通版完整解压试玩包，双击 `angry-chen.exe`。单人模式自动启动本机服务端。局域网组队由一人先运行 `start-lan.cmd`，队员在「联机组队」填主机地址和房码。请在可信网络里使用同一版客户端，房码没有身份认证功能。

- **牧场速战** 先清三批羊，挑一张强化，再对付铁头领班。
- **三幕远征** 三次地图投票组成八条路线，六战之间有五次强化选择。
- **自由作战** 六图各有清剿、防守、护送、收集撤离和无尽。可选休闲、普通、疯狂、地狱四档难度。
- **整备** 手枪、步枪和霰弹枪各有原厂配置和三种改装。拖动旋转，滚轮缩放，放大后按住右键平移。左键试射，右键单击复位。战斗中按 V 检视。
- **设置** 新档总音量为 1%。主菜单或 ESC 菜单可以静音、分轨调音、调整视野和灵敏度、重新绑定按键。

| 地图 | 需要留意 |
|---|---|
| 疯狂牧场 | 草垛掩体和领班的护卫 |
| 咩叫游乐园 | 旋转木马与巡游列车 |
| 烤全羊火山 | 熔岩上涨与降温喷口 |
| 午夜大卖场 | 购物车道与冷冻区 |
| 巨型弹珠台 | 弹射柱、活动挡板和连击 |
| 月背咩咩空间站 | 低重力、气闸与激光 |

## 从源码构建

在仓库根目录使用 Windows PowerShell。需要 Git、Node.js、CMake 3.28 以上、Visual Studio 2022 的 MSBuild 和 x64 C++ 组件，以及已激活的团结引擎 2022.3.62t16 与 Windows Mono 模块。若编辑器安装在其他位置，将环境变量 `AC_UNITY` 指向其可执行文件。

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools/remix-build.ps1 -Run preview
```

脚本默认从 Git HEAD 生成隔离副本，检查两端数据、编译服务端、运行 CTest 和 UDP 联测、检查编辑器自检结果，再构建、打包并校验播放器。产物在 `build/v3/packages/preview/`，包含 `player/`、ZIP、SHA256 和逐文件的 `manifest.json`。重复构建用新编号。需要验证未提交代码时换一个编号并加 `-WorkingTree`，产物会标为本地版。

[客户端入口](client/README.md) · [服务端入口](server/README.md) · [双端内容源](content/remix.json) · [打包脚本](tools/remix-build.ps1)

## 验证

下面的示例沿用上一步的构建编号。播放器测试使用独立档案，单人音量最高 1%，四端测试静音。每轮选择未使用的输出目录。

```powershell
$run = 'build/v3/packages/preview'
$player = "$run/player"
& "$run/native/Release/ac_remix_trial.exe" --coverage
powershell -NoProfile -ExecutionPolicy Bypass -File tools/remix-smoke.ps1 -Server "$player/ac_server.exe" -NetworkReport "$run/network.csv"
powershell -NoProfile -ExecutionPolicy Bypass -File tools/remix-player.ps1 -Player $player -Output "$run/showroom" -Case Showroom
powershell -NoProfile -ExecutionPolicy Bypass -File tools/remix-player.ps1 -Player $player -Output "$run/weapons" -Case Arsenal
powershell -NoProfile -ExecutionPolicy Bypass -File tools/remix-player.ps1 -Player $player -Output "$run/frames" -Case Clip
powershell -NoProfile -ExecutionPolicy Bypass -File tools/remix-party.ps1 -Player $player -Output "$run/party" -Mode Tour -Route 7
powershell -NoProfile -ExecutionPolicy Bypass -File tools/remix-player.ps1 -Player $player -Output "$run/hour" -Case Soak -Seconds 3600
```

`Clip` 仅在显式选择时以 30 Hz 写入游戏内的静音画面序列。`Soak` 不采集截图。`Menus` 可搭配 `-Career` 和 `-RecoverBackup`，在新的输出目录里模拟主档损坏并校验备份恢复。

`--coverage` 按难度记录 624 局的胜利、撤离、战败和异常。只有异常会使覆盖检查失败。CTest 中的 `--routes` 和 `--matrix` 要求普通难度下全部胜利或撤离。真人反馈独立记录在[试玩表](docs/evidence/v3-playtest.md)。

更改 `content/remix.json` 后运行 `node tools/remix-content.mjs`，同步生成两端代码。提交前运行以下检查。

```powershell
node tools/remix-content.mjs --check
node tools/check-assets.mjs
node tools/check-docs.mjs
```

## 旧版与工作区

- 旧客户端回归参数为 `-classic`，旧服务端使用 `--serve`。原有 [client/build.ps1](client/build.ps1) 和[运维手册](docs/运维手册.md) 记录独立客户端和旧版部署流程。
- `build/`、`client/Build/`、`server/build/` 和 `client/Logs/` 保存本地产物。清理前先备份试玩包、日志与截图，再用 `powershell -NoProfile -File tools/clean-artifacts.ps1` 预览，确认范围后加 `-Apply`。
- 保留 `client/Library`、`client/.codely-cli`、`client/.codely.packages`。后两者用于编辑器本地包解析，重制版隔离构建会排除编辑器专用依赖。
- 旧 TypeScript 源码可从 Git 历史 `cea8adb^` 恢复，见 [v1 冻结资料](docs/evidence/v1-frozen-reference.md)。
