# 好友服维护

普通包继续提供本机单人和可信局域网直连。好友版另带一份 `friends.acinvite`。它只包含游戏入口与这一轮全员共用的试玩凭据。它能被安装包持有人读取，不能用于管理服务器。只发给一起试玩的人。四位房码用来在同一台服务器内选房，不承担身份验证。

## 运行结构

- Windows 64 位客户端读取同目录的邀请文件。「好友服」是私发包的默认入口，地址无需手填。显式传入服务器地址时优先使用直连。「局域网」仍可自填 IPv4 与端口。单人始终使用本机临时服务端。
- Linux 上运行独立的 `angry-chen-friends.service`，只对外监听 UDP 8789。Python 入口在本机启动同版 `ac_server --v3 --loopback --udp-port=0`，每个已获准的客户端使用独立的回环套接字。旧服务继续占用原来的 UDP 8788，无须重启。
- 使用 Windows CNG 与 Python cryptography 的 AES-256-GCM。每次建立连接，两端各提供 16 个随机字节，使用 HMAC-SHA256 校验握手并区分上下行密钥。每个方向用递增的包序号和 64 包接收窗口允许乱序、忽略重复。原游戏包上限 1200 字节，封装增加 40 字节。连接失败不会改用明文。没有个人账号或按玩家撤销的权限。
- 一次最多 64 个连接，未完成握手的条目 10 秒后清理，无新输入的已建立条目 36 秒后清理。游戏里的断线保留仍为 30 秒。服务重启会结束正在进行的房间。

## 安装与更新

服务器使用 Linux x86-64、systemd、Python 3 与系统包 python3-cryptography。构建需要 CMake 3.28 以上、支持 C++20 的编译器与 Ninja。在干净的源码快照下运行以下命令。

```sh
cmake -S server -B out -G Ninja -DCMAKE_BUILD_TYPE=Release -DAC_WERROR=ON
cmake --build out --parallel 2 --target ac_server ac_tests ac_test_harness ac_remix_trial
ctest --test-dir out --output-on-failure
/usr/bin/python3 -B -m unittest discover -s deploy -p 'test_friends.py'
```

首次部署时，在只有管理员能访问的目录中生成 32 个随机字节，用 Base64 存为单行。服务端将这一行放入 `/etc/angry-chen-remix/invite`，目录权限 0700，文件权限 0600。客户端邀请文件第一行是服务器 IPv4 加冒号与 8789，第二行是同一串 Base64。通过受保护的通道传输。不要把值写进命令参数、日志、源代码或公用构建产物。

将 `out/ac_server` 和 [friends.py](../deploy/friends.py) 分别以 0755、0644 安装到 `/opt/angry-chen-remix/`。将 [独立服务单元](../deploy/angry-chen-friends.service) 以 0644 安装到 `/etc/systemd/system/`。文件均由 root 持有。服务以独立动态用户运行，由 systemd 提供只读凭据。

```sh
systemctl daemon-reload
systemctl enable --now angry-chen-friends.service
systemctl status --no-pager angry-chen-friends.service
journalctl -u angry-chen-friends.service --no-pager -n 20
```

启动日志出现 `Friends ready UDP 8789` 后核对内容标识与包内 version.json。 Windows 上可用以下命令回归。请用新目录保存每次的截图与日志。真实账号不参与测试。

```powershell
$game = 'build/v3/friends/player'
./tools/remix-smoke.ps1 -Server "$game/ac_server.exe" -Invite "$game/friends.acinvite"
./tools/remix-party.ps1 -Player $game -Output build/v3/duo -Friends -Players 2 -Mode Endless -Map 5
./tools/remix-party.ps1 -Player $game -Output build/v3/quad -Friends -Players 4 -Mode Tour -Route 7
```

如需更新，先等玩家离开，备份当前程序与配置，在回环地址验证新版本，替换后只重启好友服。异常时恢复上一组对应的程序与配置。如私发包外泄，另生成凭据、重启并重新分发安装包。停止本轮试玩可运行 `systemctl disable --now angry-chen-friends.service`，不会影响旧服务。
