# Windows 更新与反馈维护

## 日常复查

已发布的版本默认走快速复查。将 `$release` 指向保留的签名目录，里面有 angry-chen.manifest 和 AngryChen-Setup.exe。`$installed` 指向含「游戏文件」和「游戏说明」的安装根目录。即使工作区已经切到下个预览版本，也可验证原来的正式版。

```powershell
node tools/v3/release.mjs quick $release $installed
```

本机会重新验签，计算安装包和清单内每个已安装文件的 SHA-256。联网只请求一次 GitHub 最新正式版元数据，限时 8 秒，核对版本、两项附件的上传状态、大小和 SHA-256。不会下载大包、启动客户端或覆盖任何文件。缺少安装目录参数时只核对签名包和线上元数据。

只需检查本机时加 `--offline`。离线结果不代表 GitHub 可用。联网遇到超时、缺失摘要、版本或文件不符会明确失败。先确认是否选错本机版本，必要时再完整回读。快速复查不能证明下载地址可达、安装或重启成功。

|场景|验证范围|
|---|---|
|只改商城、美术或玩法|执行相关的本机玩法检查。无需重新下载已验收的正式包。|
|复查已发布版本|运行一次 quick。核对同一安装目录时可用 --offline。|
|构建新的正式包|执行发行验收，签名、安装、损坏拒绝、取消、回滚和重启检查均保留。发布后在 GitHub 运行一次完整公开回读。|
|修改更新器、下载地址、签名或安装流程|在对应本机测试外，另做一次隔离的真实网络升级。|

## 玩家端

3.1.0 起主菜单会异步启动同目录的 ac_update.exe，检查项目 [GitHub Releases](https://github.com/FUG525403823/angry-chen/releases) 的 latest/download/angry-chen.manifest。3.2.0 起，常规地址连接失败且尚未写入数据时，更新器会尝试同一仓库的 GitHub 公开附件 API。两条路径共用签名、版本和文件校验。断网仍可单人游戏。

合并源码、构建本机预览版不会自动发布。只有已公开为 Latest 的正式版才会进入更新检查。3.0.3 和与正式版同号的 3.2.0 预览版请使用正式包覆盖安装。今后的预览构建在主菜单和更新页标有「预览」。

3.4.0 正式版的更新器在同一次确认内最多尝试下载五次安装包，直连与 GitHub 公开附件 API 交替使用。连接中断后按已写入的字节数请求余下部分，核对起止位置和签名清单中的总长度。服务器忽略范围并返回完整包时，从零开始重下。清单始终从头读取，取消或退出后不保留半包。最终大小、哈希和安装目录校验不变。旧版更新器需先完成一次升级才具有此能力。

独立预览包保持 `player` 目录名。4.2.0 独立预览首次运行会从正式版档案或备份导入进度，写入游戏数据目录下的 `preview-4.2.0/career-v1.json`。后续不与正式档案同步。对战生涯单独写入同目录的 `versus-v1.json`。预览版读取原有设置作默认值，保存时使用独立的版本前缀。引擎自身的窗口位置等偏好仍由 Windows 播放器管理。

独立预览构建还会在 `player` 外编译「启动对战预览.exe」，其校验值位于 `manifest.json` 的 `launcher` 字段。启动器只接受私有、回环及本地链路 IPv4 地址。选择 127.0.0.1 时仅监听回环。正式安装包沿用原启动入口，签名发布和自动更新流程不包含这个启动器。

主菜单、ESC 和结算的「意见反馈」打开[公开 Issues](https://github.com/FUG525403823/angry-chen/issues) 的新建页。浏览器负责登录和提交。反馈类别是标题前缀，维护者可按标题检索并回复。草稿只使用游戏版本和内置地图、角色、难度名称。游戏不会读取日志、上传附件、提交 Issue 或携带令牌。

## 完整安装包更新

- [版本定义](../../client/Assets/Scripts/Boot/Remix/Profile/Edition.cs) 由客户端和 Windows 更新程序共用。版本使用三段数字。正式资产固定为 AngryChen-Setup.exe 和 angry-chen.manifest。
- [清单](../../tools/v3/updater/Manifest.cs) 首行是 RSA-3072 PKCS#1 v1.5、SHA-256 的 Base64 签名，以单个 LF 分隔。签名覆盖之后的全部 UTF-8 JSON 原始字节。签名校验通过后才解析版本、提交、包大小、更新说明、安装包和每个安装文件的 SHA-256。只接受内置仓库对应版本的附件，只自动安装更高版本。
- 玩家确认后，游戏将更新程序复制到安装根目录下独立的 .ac-update-临时目录，重新确认版本与清单摘要。下载时显示进度。更新程序锁定已验证的安装包，通过 /ACSTAGE=1 将两个目录解压到 next。该模式不创建快捷方式、卸载程序或注册项。多出文件、缺文件、目录跳转或内容不符都会中止。
- 客户端只在主菜单同意安装，关闭前通过管道再次确认。更新器等待旧进程退出，在同卷移动「游戏文件」和「游戏说明」到 original，替换后复核清单并启动新程序。新程序初始化主菜单后写入版本回执。回执错误、启动失败或超时触发回滚。备份未恢复完成时保留 original 并提示位置。
- 本地档案和键位在安装目录外。保留卸载程序、快捷方式和额外配置。上次安装的 managed-files.txt 用于清理新版已撤掉的旧文件。确认启动后清理备份，下次启动清理已结束的临时目录。重启过程中发生断电时，请先保留 original 并用完整安装包恢复。

## 签名与验证

正式构建机使用当前 Windows 账户的 DPAPI 保护签名材料，私钥不在工作区。仓库中的 [public.xml](../../tools/v3/updater/public.xml) 只含验签公钥。后续发布沿用该身份。原账户或密钥丢失时，已安装的客户端无法信任新密钥，需要单独安排密钥迁移。

从仓库根目录以 Windows PowerShell 运行。以下路径都要指向此次构建的独立目录。签名前先按 [安装验证脚本](../../tools/v3/installer/verify.ps1) 核对安装结果。用于实际运行的发行副本放在工作区外的普通目录。签名脚本要求版本、提交、包和安装清单一致。更新说明最多 7 行、520 字符。

```powershell
./tools/v3/updater/test.ps1
./tools/v3/updater/sign.ps1 -Build $installerBuild -Notes $releaseNotes -Output $release
./tools/v3/updater/test.ps1 -Release $release -Output $isolatedInstall
```

第一条命令通过临时测试密钥验证签名、篡改、目录穿越、损坏及回滚，CI 无需访问发布密钥。最后一条命令用真正的发行签名和安装包，在全新隔离目录先模拟启动失败，再执行成功升级并启动 Windows 播放器。验收会暂存并恢复 Windows 显示首选项。

## 4.2.0 正式构建与验收

请使用有签名身份的构建机，保留原账户及密钥。以下示例沿用[构建环境](../../README.md#从源码构建)，另需 Pillow、Python cryptography 和 Inno Setup 6.7。将 `$previous` 指向上次打包后保留的目录，里面有 installed.json 和对应的「游戏文件」「游戏说明」。也可以按 installed.json 从仍在使用的正式版复制这些文件。`$priorSigned` 放上一版的签名清单和同名英文安装包。输出目录每次换新。

```powershell
$name = 'release420'
$package = "build/v3/packages/$name"
$checks = "E:/dev/angry-chen/4.2.0/checks420"
$installerBuild = "build/v3/installer/$name"
$acceptance = 'E:/dev/angry-chen/4.2.0/release420'
$release = "$acceptance/signed"
$compiler = 'build/v3/installer-tools/inno673/tools/ISCC.exe'
$previous = 'E:/dev/angry-chen/4.2.0/previous'
$priorSigned = 'E:/dev/angry-chen/4.1.0/accept/signed'
$releaseNotes = 'docs/v3/release-4.2.0.md'

./tools/v3/build.ps1 -Run $name -Release
./tools/v3/tests/player.ps1 -Player "$package/player" -Output "$checks/menus" -Case Menus -Silent
./tools/v3/tests/player.ps1 -Player "$package/player" -Output "$checks/shop" -Case Shop -Silent
./tools/v3/tests/player.ps1 -Player "$package/player" -Output "$checks/gaze" -Case Signature -Boss 0 -Difficulty 1 -Silent
foreach ($role in 0..3) {
    ./tools/v3/tests/player.ps1 -Player "$package/player" -Output "$checks/skill$role" -Case Skills -Role $role -Silent
}
./tools/v3/tests/player.ps1 -Player "$package/player" -Output "$checks/tactic" -Case Endless -Role 1 -Map 0 -Difficulty 0 -Waves 7 -PreferTactic -Silent
python -X utf8 -B tools/v3/tests/loopback.py "$package/player" "$checks/duo" --players 2 --map 5 --shop
python -X utf8 -B tools/v3/tests/loopback.py "$package/player" "$checks/duel" --duel --players 8 --map 0
python -X utf8 -B tools/v3/installer/build.py --package $package --screens $checks --compiler $compiler --output $installerBuild
./tools/v3/installer/accept.ps1 -Build $installerBuild -Output $acceptance -Previous $previous
./tools/v3/updater/sign.ps1 -Build $installerBuild -Notes $releaseNotes -Output $release
./tools/v3/updater/test.ps1 -Release $release -Output "$acceptance/signed-recovery"
./tools/v3/tests/update-flow.ps1 -Package $package -Release $release -Output "$acceptance/offline-update"
node tools/v3/release.mjs check $release
```

每项检查通过后再进行下一项。构建只使用 HEAD 的完整快照，版本写入隔离工程。正式构建缺少独立依赖审计时会失败，签名工具拒绝预览版和未提交的本地版。安装测试在新目录内使用 /ACLOCAL=1，检查新装、重复安装及对旧文件覆盖，保护当前账户的安装注册信息。双进程验证只修改隔离的旧版副本，降低版本号、驱动界面和模拟下载。新版本使用已签名的真实安装包，验证断网期间仍可进入单人战斗、取消、传输篡改、新版本启动失败后回退并重新打开旧版，以及成功安装后的重启回执、文件及快捷方式。

## 公开发布

先确认远端 main 指向该提交，CI 成功，且已完成[公网联测](online.md#现有服务升级)。4.2.0 使用协议 4，内容标识已变为 `f3c556c8`，需在空闲时切换联机服务并复测。执行 `node tools/v3/release.mjs stage $release`。它校验发布公钥、标签版本、提交、说明和安装程序摘要，原子推送源码标签与一个只含两份资产的临时无父提交。暂存使用 Git 原始字节，主分支与工作区索引不包含二进制文件。记录输出的 transport 提交号。

[发布工作流](../../.github/workflows/release.yml)只从源码标签运行。它确认标签和 main 的提交及对应 CI，再次验签，创建 GitHub 草稿，逐个上传、下载并逐字节比较，最后公开为最新正式版。发布密钥始终留在 Windows 构建机。若连接中断，检查相同标签的草稿后重跑任务。脚本只接管同版本、同说明且名称一致的草稿，会忽略已上传且回读正确的附件，拒绝修改已发布版本。

发布完成后，独立的只读任务 `public-downloads` 在 GitHub 上匿名访问玩家使用的两个公开下载地址，校验签名、源码提交、版本、说明和完整安装包。若任务失败，单独重跑这个任务，避免重新发布。对仍使用旧工作流的标签，可在对应标签的工作区运行 `node tools/v3/release.mjs public $release` 完整回读。

在构建机用前面的独立安装副本完成一次快速复查。若本次改了更新界面，使用 `player.ps1 -Case Menus -ReleaseCheck` 复核游戏内显示，这一步已经调用更新器。

```powershell
$installed = "$acceptance/clean 安装"
node tools/v3/release.mjs quick $release $installed
```

新版本发布后，需要验证原版客户端升级时，保留上一版的签名目录（清单和安装程序）以及安装目录。以下命令仅复制签名清单内的文件，原版客户端和更新器均不重编。先用 `-BootOnly` 验证启动和退出，再运行完整联网测试。请在独立测试桌面运行并关闭其他游戏窗口。测试期间会暂时静音、使用窗口模式，退出后恢复偏好。

```powershell
./tools/v3/tests/previous-live.ps1 -Previous $previous -PreviousRelease $priorSigned -Output "$acceptance/prior" -BootOnly
./tools/v3/tests/previous-live.ps1 -Previous $previous -PreviousRelease $priorSigned -Output "$acceptance/live-update" -Release $release
```

联网测试沿用旧更新器的检查、下载、验签、安装和启动程序。测试脚本代替玩家操作，通过标准输入发送安装确认，检查真实的启动回执、全部受管文件和额外设置。它会下载一次完整安装包。上面的离线双进程测试另行覆盖确认界面与回滚。若只保留了当前构建，可用 `update-flow.ps1 -Live` 检查临时降版副本的网络路径，记录时注明使用了模拟旧版。

确认正式附件可用后，使用先前记录的 `$transport` 确认临时分支仍是同一提交，再清理临时引用。源码标签和 Releases 附件保留。

```powershell
$ref = 'refs/heads/release-assets/v4.2.0'
git push "--force-with-lease=${ref}:$transport" origin ":${ref}"
git ls-remote origin refs/heads/main refs/tags/v4.2.0 $ref
```
