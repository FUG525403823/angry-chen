# 联机服务维护

所有人用同一个 Windows 安装包。普通玩家只需[四位房码](play.md)。没有账号、邀请码或单独的服务器版本。房码用于选房，任何知道房码的玩家都能在开战前加入。房主正常退出时，现有队员接手，战斗继续。房主突然掉线时，战斗也会继续。服务器为掉线玩家保留座位 30 秒，超时后再转交房主。如果这时已经结算，队友可以先点「再来一局」，等掉线玩家回来准备或座位释放后再开战。

## 4.2.0 联机要求

4.2.0「长街远战」沿用协议 4。两张竞技地图的大小版本均已扩展，内容标识由 4.1.0 的 `613cca3a` 改为 `f3c556c8`。服务器与所有客户端须使用同一版本，合作与对战玩家都需更新。两种房间共用连接服务和四位房码。握手中的模式 8 创建对战房，模式 0–7 沿用合作协议。进入错误房型会得到单独提示，旧内容会提示更新。

- 合作房最多 4 人。对战房最多 8 人，按人数少的一方优先分配，平局先红队。主动换队、互换和选图需取消准备，职业每队上限为 2。重新分队或更改地图后所有人重新准备。
- 对战每秒模拟 50 次，每秒发送 25 次战斗状态。名单和外观共用修订号，变更时连续补发，重连时随欢迎包发送，平时定期刷新。公网封装预留 40 字节，完整单包上限 1200 字节。
- 客户端上报插值后展示的时刻。服务器最多回溯 10 帧的位置、脚底高度和蹲姿，重生后清空历史并递增生命序号。命中在同一帧收集完毕后统一结算。详情见 [4.2.0 验证步骤](versus.md)。
- 对战中失联约 2 秒后停止操作并移交在线房主，角色仍可受击。自最后有效消息起 30 秒内原席可恢复，期间阵亡需在恢复连接且复活倒计时结束后再入场。一队无人留席时判负。
- 独立预览可用同包启动器在可信局域网开服。连接使用 UDP 8788 明文直连，正式线上仍只走下文的固定证书网关。启动器不会修改防火墙。仅本机测试可选择 127.0.0.1，测试脚本使用回环地址和临时端口。
- 发布时同步升级游戏和服务端。先核对磁盘、房间是否已清空和旧版服务、配置及安装包备份。若需回退，同时恢复前一版客户端与服务端，保留所有用户档案和设置。

## 合作房间与重开

- 建房后由房主在房间内提交玩法、地图和难度。三项一起生效，服务器递增阶段编号，清空所有准备标记。相同设置不重复清除准备。固定关和投票关在大厅不接受指定地图。
- 结算时每个玩家都要确认。全体同意再开则直接进入下一局，任何一人要求回房就返回原房间。留在房间的玩家保留席位、房码、连接、输入序号及配装。玩家退房后创建或加入新房间，按新房的时间记录输入。
- 客户端日志仅在联机状态变化时记下阶段、局数、帧、确认序号、恢复状态和离线席位掩码。掩码从低位到高位对应四个席位。故障反馈请勿上传含个人路径或房码的完整日志。
- 3.1.0 使用协议 4，内容标识为 `6af3a807`。角色、弹反、补给和首领部件扩展了快照，旧内容标识在入房时会收到版本不同提示。所有人使用同一份新安装包。

- 3.2.0 正式版使用协议 4，内容标识为 `c95aa422`。快照包含后坐序号、散布预测、各席的皮肤和强化武器，以及本人的道具次数和冷却。早期预览版（包括 `ccb5efaf`）和 3.1.0 均需更新。
- 3.3.0 商城预览使用协议 4，内容标识为 `665e27f1`。仅配装指令的参数和玩家快照的配装字段扩展为小端 16 位。普通指令仍占 20 字节，配装指令占 21 字节。低 7 位保留旧档含义，第 7、8 位分别扩展皮肤和道具，第 9–11 位选择已强化槽的第二系列。握手会拒绝不同内容标识的客户端。预览版测试使用同包的本机服务端，勿替换旧版公网服。
- 3.4.0 正式版使用协议 4，内容标识为 `f37a04fb`。首领挑战为模式 7，建房和选关时目的地为首领编号 0–14，服务器按编号匹配主场。`Configure` 和 `Kit` 指令均为 21 字节，其余指令仍为 20 字节。联机前全队统一升级。
- 3.5.0 正式版使用协议 4，内容标识为 `231e5efa`。首领战的快照末尾新增施法时刻。施法期间同步位置、朝向、危险范围、蓄力和各席标记。发呆大赛会单独发送当前玩家的瞄准进度，并在技能结束后继续同步四人的剩余禁锢时间。不同内容标识不能混用。
- 3.6.0 沿用协议 4 和内容标识 `231e5efa`。剑气、受击停顿和流派特效由客户端根据已有事件绘制。命中、范围和伤害仍由服务端判定。已运行 3.5.0 正式版的服务可直接接入 3.6.0 客户端，无需重启或重新部署。
- 兽群快照按帧拆成最多两页，每页最多 26 个敌人。只有同帧所有页到齐才切换显示。重连后由完整快照恢复存活的各截、关节位置和生命值。不要混用预览版和正式版服务器。
- 商城沿用本机档案。购买、余额和角色解锁由客户端保存，联机没有云端库存或跨设备同步。只能在未准备的大厅提交装备编号。服务器使用内置属性计算伤害、补给、道具次数和冷却，不接受客户端指定数值。

## 3.7.0 联机要求

沿用协议 4，内容标识改为 `90509500`。服务端统一计算角色能量、技能脉冲和下一波的三个选项。快照保留低 24 位永久卡数据，高位记录当波战术，写入图鉴前先去掉高位。旧内容标识的客户端和服务器无法混用，组队前请全员升级。联测需覆盖选卡后的状态同步、重开与断线恢复。

## 结构

- mygo 上的 [angry-chen-online.service](../../deploy/online/angry-chen-online.service) 同时监听 TCP 与 UDP 8789。[入口程序](../../deploy/online/gateway.py) 启动 `ac_server --v3 --loopback --udp-port=0`。外部只访问入口，战斗、票选、结算和重连仍由 C++ 服务器处理。独立的旧项目服务不参与此流程。
- 客户端读取游戏目录中的 `online.cfg`。第一行为服务器 IPv4 加冒号和端口，第二行为服务器证书 DER 的 SHA-256 摘要（Base64）。两行都是公开连接参数。不要将部署机地址、服务器私钥或真实配置提交到 Git。
- 每次连接先以 TLS 验证固定证书、名称和有效期。客户端用 TCP 接收 16 字节连接标识及两个独立的随机 AES-256-GCM 密钥。UDP 数据包沿用 1200 字节上限，封装额外 40 字节。两个方向独立计数，64 包接收窗口允许乱序并忽略重复。重连会获取新密钥。认证失败时关闭连接，绝不回退到明文。
- 入口最多保留 24 个进行中的 TLS 握手和 96 个会话（包含重连和待激活会话）。握手最多 5 秒，未使用的会话保留 10 秒，无输入的活跃会话保留 36 秒。每个来源地址 10 秒内最多开始 24 次握手。客户端无需持有任何长期密钥。
- 单人游戏在本机独立运行。开发机可显式使用 `-acserver 127.0.0.1:8788` 直连自己的测试进程。该调试路径没有传输加密，仅用于可信网络。旧配置文件和环境变量不会改变正常联机入口。

## 服务端构建

Linux x86-64 需要 systemd、Python 3、系统包 python3-cryptography、CMake 3.28 以上、支持 C++20 的编译器与 Ninja。先从干净的源码快照执行验证。

```sh
cmake -S server -B out -G Ninja -DCMAKE_BUILD_TYPE=Release -DAC_WERROR=ON
cmake --build out --parallel 2 --target ac_server ac_tests ac_remix_trial
ctest --test-dir out --output-on-failure
/usr/bin/python3 -B -m unittest discover -s deploy/online -p 'test_*.py'
/usr/bin/python3 -B deploy/online/probe.py --server out/ac_server
```

## 首次部署

只在新部署时生成身份。用管理员权限从仓库根目录运行下面的命令。生成器在目标已存在时会停止，现有服务更新时保留证书和私钥。

```sh
set -eu
install -d -m 0700 /etc/angry-chen-remix
install -d -m 0755 /opt/angry-chen-remix
src="$(pwd)/deploy/online"
(cd /etc/angry-chen-remix && /usr/bin/python3 -I -B "$src/identity.py")
install -m 0644 /etc/angry-chen-remix/server.crt /opt/angry-chen-remix/
install -m 0755 out/ac_server /opt/angry-chen-remix/
install -m 0644 "$src/gateway.py" /opt/angry-chen-remix/
install -m 0644 "$src/angry-chen-online.service" /etc/systemd/system/
systemctl daemon-reload
systemctl enable --now angry-chen-online.service
systemctl status --no-pager angry-chen-online.service
journalctl -u angry-chen-online.service --no-pager -n 10
```

生成器输出证书指纹，服务私钥留在服务器，由 systemd 提供给动态用户。查看证书过期时间使用 `openssl x509 -in /opt/angry-chen-remix/server.crt -noout -dates`。证书有三年有效期，换证时需要同步更新随包指纹。

客户端配置放在构建机的 `build/v3/config/online.cfg`，使用 ASCII 或 UTF-8 编码。通过已验证的 SSH 连接从服务器取指纹，命令只读取公开证书。勿复制 server.key。

```sh
openssl x509 -in /opt/angry-chen-remix/server.crt -outform DER | openssl dgst -sha256 -binary | openssl base64 -A
```

## 联机验证与维护

启动日志应有 `Online ready TCP+UDP 8789`，内容标识与游戏文件中的 version.json 一致。验证命令中的 game 为含游戏程序和 online.cfg 的目录。每次测试使用新的输出路径。

```powershell
$link = Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) '陈sir Vs 羊问界.lnk'
$game = (New-Object -ComObject WScript.Shell).CreateShortcut($link).WorkingDirectory
$checks = Join-Path $env:TEMP ('ac-online-' + [guid]::NewGuid().ToString('N'))
foreach ($map in 0,1) {
    ./tools/v3/tests/duel-player.ps1 -Player $game -Output "$checks/duel-$map" -Players 8 -Map $map -Online -Reconnect
}
./tools/v3/tests/smoke.ps1 -Server "$game/ac_server.exe" -OnlineConfig "$game/online.cfg" -HostTimeout
./tools/v3/tests/party.ps1 -Player $game -Output "$checks/duo" -Online -Players 2 -Mode Endless -Map 5 -Circuit
./tools/v3/tests/party.ps1 -Player $game -Output "$checks/change" -Online -Players 3 -Mode Endless -HostLeaves
./tools/v3/tests/party.ps1 -Player $game -Output "$checks/quad" -Online -Players 4 -Mode Tour -Route 7
./tools/v3/tests/party.ps1 -Player $game -Output "$checks/shop" -Online -Players 4 -MixedRoles -Shop -Reconnect -Mode Endless
```

`-Circuit` 用两个独立播放器在同一进程生命周期内打完四局，依次检查同房重开、回房重选、退房重建和再次加入。每一端都检查配装与战绩读回。测试档案、房码与日志放在独立临时目录。只在客户端与线上服务端内容标识相同时执行上述公网检查。检查完成后清理临时输出。

默认回归先验证四人连接和双人五局，再让两人同时中断收发 2.45 秒，检查原席位恢复、重新确认及第六局撤离。最后四个席位挑战羊春问界，分别检查移开准星、腰射瞄准、开镜瞄准和全程避开，以及禁锢时开枪与解锁后移动。`-Shop` 使用独立档案在联机大厅购买商品，核对队友装备、换局补满和断线重连后的道具余量。

开发机需要同机多人调试时，在游戏目录运行 `.\ac_server.exe --v3 --loopback --udp-port=8788`。在同一目录另开 PowerShell，执行 `& ".\陈sir Vs 羊问界.exe" -acserver 127.0.0.1:8788 -screen-fullscreen 0`，每名玩家启动一个窗口。所有人选择「联机组队」，用四位房码加入。退出客户端后可用 Ctrl+C 关闭测试服务端。

`-HostTimeout` 在这些检查后另开一个双人房。开战后房主停止收发，队友继续射击、投票撤离并请求再开。测试检查超时后队友接管原房间，无需重连即可开始第二局并再次撤离。省略 `-OnlineConfig` 时使用本机回环服。

重启服务会中断所有房间。更新前确认没有正在进行的游戏，先在回环地址验证，再备份当前程序和单元，替换对应文件，重启 angry-chen-online.service。更新失败时恢复备份并重启同一单元。服务端协议或内容更新后，也要让玩家统一更新客户端。

## 现有服务升级

在发布机运行 `python -B tools/v3/server-stage.py`。若临时磁盘不足，确认远端 `/dev/shm` 允许执行、内存充足后可加 `--tmpfs`。脚本向 mygo 的独立临时目录传送 HEAD 中的服务端、测试资料和运维脚本，复核压缩包摘要，编译并跑 CTest、网关与部署测试，再让两个本机客户端通过 TLS 和加密 UDP 加入同一房间。此步骤不会修改线上服务。记录输出的 40 位提交号和临时目录。

登录 mygo，在该目录下运行以下命令。预检会核对候选文件摘要、版本、服务单元和网关，再用临时身份完成入房探测。先核对 `revision` 与发布提交一致。确认连接数为零后才执行第二条。

```sh
/usr/bin/python3 -B deploy/online/rollout.py --commit "$(cat revision)"
/usr/bin/python3 -B deploy/online/rollout.py --commit "$(cat revision)" --apply
```

切换时独占部署锁，识别网关的 TCP 和 UDP 监听，统计握手与会话套接字。连续检查四次空闲后备份旧程序、单元、网关和公开证书，逐个比对摘要。临时程序写入完成后在替换前再查一次。发现新连接、监听缺失或进程变化时停止。私钥、线上地址和原始配置保持原位。记录本次备份目录及新旧文件 SHA-256。

重启后检查双监听和双人入房，失败即恢复旧二进制并重启。成功后还要从 Windows 安装副本按上节进行公网验证，另加 `-Online -Players 4 -MixedRoles -Mode Endless -Map 0 -Waves 5` 覆盖四角色连续两局首领战。再以 `-Online -Players 4 -MixedRoles -Mode Challenge -Boss 12 -Difficulty 1 -Reconnect` 测试蚯蚯人分裂、原席重连与重开。若公网验证失败，先让测试客户端退出，等待会话自然释放。在相同临时目录运行下列命令，`$backup` 取切换时输出的确切备份目录。

```sh
/usr/bin/python3 -B deploy/online/rollout.py --restore "$backup"
/usr/bin/python3 -B deploy/online/rollout.py --restore "$backup" --apply
```

恢复也会核对摘要、检查空闲并再次备份。若还有其他玩家在线，等待他们结束后再操作。
