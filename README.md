# 陈sir Vs 羊问界

Windows 64 位第一人称合作射击，支持离线单人和 2–4 人在线组队。联机由独立的 C++20 服务器主持。重制版使用协议 4，服务端每秒更新 50 次。

[试玩与操作](docs/v3/play.md) · [重制路线与阶段记录](docs/v3/README.md) · [验收索引](docs/evidence/README.md) · [组队与连续对局检查](docs/evidence/v3-party.md) · [开发文档](docs/README.md)

## 开战

所有玩家安装同一个「陈sir Vs 羊问界-安装包.exe」。从桌面或安装目录启动游戏，选「联机组队」。房主创建房间并复制四位房码，其他人粘贴加入。房主在房间左上角点「关卡与难度」，确认后全队重新准备。结算后可直接再开，或一起返回原房换关。房主退出后，其他人可以继续。点「单人开战」可离线选关。

玩家不用手动开服或配置网络。部署、更新与回滚见[联机服务维护](docs/v3/online.md)。

- **牧场速战** 先清三批羊，挑一张强化，再对付铁头领班。
- **三幕远征** 三次地图投票组成八条路线，六战之间有五次强化选择。
- **自由作战** 六图各有清剿、防守、护送、收集撤离和无尽。可选休闲、普通、疯狂、地狱四档难度。
- **整备** 手枪、步枪和霰弹枪各有原厂配置和三种改装。拖动旋转，滚轮缩放，放大后按住右键平移。左键试射，右键单击复位。战斗中按 V 检视。
- **设置** 新档总音量为 1%。主菜单或 ESC 菜单可以静音、分轨调音、调整视野和灵敏度、重新绑定按键。「画面」可切换全屏、窗口和分辨率，默认全屏使用显示器原生分辨率。

| 地图 | 需要留意 |
|---|---|
| 疯狂牧场 | 草垛掩体和领班的护卫 |
| 咩叫游乐园 | 旋转木马与巡游列车 |
| 烤全羊火山 | 熔岩上涨与降温喷口 |
| 午夜大卖场 | 购物车道与冷冻区 |
| 巨型弹珠台 | 弹射柱、活动挡板和连击 |
| 月背咩咩空间站 | 低重力、气闸与激光 |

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
| build/v3/ | 本地配置、工具、编译副本、测试和归档，不用于分发 |

## 从源码构建

在仓库根目录使用 Windows PowerShell。需要 Git、Node.js、CMake 3.28 以上、Visual Studio 2022 的 MSBuild 和 x64 C++ 组件，以及已激活的团结引擎 2022.3.62t16 与 Windows Mono 模块。若编辑器安装在其他位置，将环境变量 `AC_UNITY` 指向其可执行文件。按[联机服务维护](docs/v3/online.md)准备公开的服务地址和证书指纹，保存到 `build/v3/config/online.cfg`，或用 `-OnlineConfig` 指定文件。

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools/v3/build.ps1 -Run preview
```

脚本默认从 Git HEAD 生成隔离副本，检查两端数据、编译服务端、运行 CTest 和 UDP 联测、检查编辑器自检结果，再构建并校验播放器。中间产物在 `build/v3/packages/preview/`，包含 `player/`、玩家说明和各文件的 SHA-256 清单 `manifest.json`。重复构建用新编号。需要验证未提交代码时换一个编号并加 `-WorkingTree`，产物会标为本地版。

[客户端入口](client/README.md) · [服务端入口](server/README.md) · [双端内容源](content/remix.json) · [打包脚本](tools/v3/build.ps1)

## 生成和验证安装包

安装工具位于 [tools/v3/installer](tools/v3/installer)。需要 Windows 64 位、Python 3.10 以上、Pillow、微软雅黑和 Inno Setup 6.7。示例使用本机的 ISCC.exe 路径。可修改 `$compiler` 指向其他安装路径。打包采用已提交的播放器、启动画面和该次联机回归的截图。在线回归会创建临时房间，结束后自动退出。

```powershell
$run = 'build/v3/packages/preview'
$screens = 'build/v3/checks/preview'
$compiler = 'build/v3/installer-tools/inno673/tools/ISCC.exe'
$setup = 'build/v3/installer/preview'
./tools/v3/tests/player.ps1 -Player "$run/player" -Output "$screens/menus" -Case Menus -Silent
./tools/v3/tests/party.ps1 -Player "$run/player" -Output "$screens/duo" -Online -Players 2 -Mode Endless -Map 5 -Circuit
python -X utf8 -B tools/v3/installer/build.py --package $run --screens $screens --compiler $compiler --output $setup
```

先用 `-Prepare` 把唯一的安装包复制到工作区外的专用目录，防止程序继承工作区的低完整性标签而无法创建临时文件。下例使用 F 盘，按实际情况选择其他可写磁盘。已有同名文件时校验摘要，遇到内容不同或混有其他文件的目录会停止。更新前先归档上一份。

```powershell
$release = 'F:\游戏\安装包'
./tools/v3/installer/verify.ps1 -Build $setup -Prepare -OutputDirectory $release
```

在资源管理器中打开这个目录，双击安装包，在向导中选择安装目录。保持 Windows 默认临时目录设置。完成后将 `$installed` 设为实际安装目录，联测并核对同一个安装包、游戏文件、依赖及快捷方式。

```powershell
$installed = 'F:\游戏\陈sir Vs 羊问界'
./tools/v3/tests/party.ps1 -Player $installed -Output "$screens/change" -Online -Players 3 -Mode Endless -HostLeaves
./tools/v3/installer/verify.ps1 -Build $setup -Installation $installed -Publish -OutputDirectory $release
```

桌面和开始菜单快捷方式按当前用户创建。受限环境如果不能注册应用，可从安装目录的游戏图标进入，卸载入口在「游戏说明」中。安装包未进行代码签名，服务器证书仅用于联机连接。详见 [Windows 安装与联机验证](docs/evidence/v3-windows.md)。

## 验证

下面的示例沿用上一步的构建编号。播放器测试使用独立档案，单人音量最高 1%，四端测试静音。每轮选择未使用的输出目录。请使用脚本启动测试，脚本在所有测试窗口退出后恢复并核对引擎保存的显示参数。

```powershell
$run = 'build/v3/packages/preview'
$player = "$run/player"
& "$run/native/Release/ac_remix_trial.exe" --coverage
powershell -NoProfile -ExecutionPolicy Bypass -File tools/v3/tests/smoke.ps1 -Server "$player/ac_server.exe" -NetworkReport "$run/network.csv"
powershell -NoProfile -ExecutionPolicy Bypass -File tools/v3/tests/player.ps1 -Player $player -Output "$run/display" -Case Display -Silent
powershell -NoProfile -ExecutionPolicy Bypass -File tools/v3/tests/player.ps1 -Player $player -Output "$run/showroom" -Case Showroom
powershell -NoProfile -ExecutionPolicy Bypass -File tools/v3/tests/player.ps1 -Player $player -Output "$run/weapons" -Case Arsenal
powershell -NoProfile -ExecutionPolicy Bypass -File tools/v3/tests/player.ps1 -Player $player -Output "$run/frames" -Case Clip
powershell -NoProfile -ExecutionPolicy Bypass -File tools/v3/tests/party.ps1 -Player $player -Output "$run/party" -Mode Tour -Route 7
powershell -NoProfile -ExecutionPolicy Bypass -File tools/v3/tests/player.ps1 -Player $player -Output "$run/hour" -Case Soak -Seconds 3600
```

`Clip` 仅在显式选择时以 30 Hz 写入游戏内的静音画面序列。`Soak` 不采集截图。`Menus` 可搭配 `-Career` 和 `-RecoverBackup`，在新的输出目录里模拟主档损坏并校验备份恢复。

`--coverage` 按难度记录 624 局的胜利、撤离、战败和异常。只有异常会使覆盖检查失败。CTest 中的 `--routes` 和 `--matrix` 要求普通难度下全部胜利或撤离。真人反馈独立记录在[试玩表](docs/evidence/v3-playtest.md)。

更改 `content/remix.json` 后运行 `node tools/v3/content.mjs`，同步生成两端代码。提交前运行以下检查。

```powershell
node tools/v3/content.mjs --check
node tools/check-assets.mjs
node tools/check-docs.mjs
```

## 旧版与工作区

- 旧客户端回归参数为 `-classic`，旧服务端使用 `--serve`。原有 [client/build.ps1](client/build.ps1) 和[运维手册](docs/运维手册.md) 记录独立客户端和旧版部署流程。
- `build/`、`client/Build/`、`server/build/` 和 `client/Logs/` 保存本地产物。清理前先备份试玩包、日志与截图，再用 `powershell -NoProfile -File tools/clean-artifacts.ps1` 预览，确认范围后加 `-Apply`。
- 保留 `client/Library`、`client/.codely-cli`、`client/.codely.packages`。后两者用于编辑器本地包解析，重制版隔离构建会排除编辑器专用依赖。
- 旧 TypeScript 源码可从 Git 历史 `cea8adb^` 恢复，见 [v1 冻结资料](docs/evidence/v1-frozen-reference.md)。
