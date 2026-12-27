# Windows 更新与反馈维护

## 玩家端

3.0.3 需要最后一次手动覆盖安装。3.1.0 的主菜单会异步启动同目录的 ac_update.exe。检查只访问项目 [GitHub Releases](https://github.com/FUG525403823/angry-chen/releases) 的 latest/download/angry-chen.manifest。下载超时、没有可用版本或验证失败时，玩家仍可离线游戏。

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

第一条命令通过临时测试密钥验证签名、篡改、目录穿越、损坏及回滚，CI 无需访问发布密钥。最后一条命令用真正的发行签名和安装包，在全新隔离目录先模拟启动失败，再执行成功升级并启动 Windows 播放器。验收会暂存并恢复 Windows 显示首选项。正式发布后，运行安装目录下的 ac_update.exe check，并用 player.ps1 的 -Case Menus -ReleaseCheck 复核游戏内显示。
