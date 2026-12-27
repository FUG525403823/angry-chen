# 陈sir Vs 羊问界 · C++ 权威服务器

重制逻辑在 [src/remix](src/remix)，协议 4，模拟频率 50 Hz。客户端统一连接[在线服务](../docs/v3/online.md)，战斗由服务端判定。单人模式自动启动本机的 `ac_server.exe --v3 --solo`。开发联测仅在本机使用 `--v3 --loopback --udp-port=0`。

[构建与回放](../README.md#从源码构建) · [操作与联机](../docs/v3/play.md) · [重制记录](../docs/v3/README.md) · [确定性回放工具](tools/remix_trial.cpp)

## 旧版服务端资料

下文记录早期服务的设计和部署。旧入口为 `--serve`，版号和协议说明仅适用于其对应的历史版本。

**历史发布版号为 `0.1.0`（`--version` → `ac_server 0.1.0 protocol=1 tick=50ms`）；协议版本：`1`**（独立于语义化版本）。
版号由构建注入 `AC_SERVER_VERSION`（见 §18、`server/CMakeLists.txt`）。

本目录是 v2 重构后的**服务端工程根**。它与 `client/`（Unity 客户端）**完全分离**，两者只通过 [ADR-009](../docs/00-共识/ADR/ADR-009-UDP传输与协议重构.md) 冻结的 UDP 协议通信，不共享源码。

| 入口                                 | 位置                                                         |
| ------------------------------------ | ------------------------------------------------------------ |
| 线性制作计划（S01 → S15）            | [docs/plans-v2/server/](../docs/plans-v2/server/)            |
| 计划索引、跨链依赖与推荐执行顺序     | [docs/plans-v2/README.md](../docs/plans-v2/README.md)        |
| 技术前提（语言/版本/依赖白名单）     | [docs/03-技术选型-v2.md](../docs/03-技术选型-v2.md)          |
| 协议与传输契约                       | [ADR-009](../docs/00-共识/ADR/ADR-009-UDP传输与协议重构.md)  |
| 跨语言确定性契约                     | [ADR-010](../docs/00-共识/ADR/ADR-010-跨语言确定性与对拍.md) |
| 旧 TypeScript 服务器（已移出） | git 历史 `cea8adb^` 的 `packages/server/`（仓库外旧备份已于 2026-11-05 删除） |

文中的 `packages/**` 均为历史 v1 路径，指 git 历史 `cea8adb^` 中的冻结实现；仓库外旧备份目录 `D:\projects\tmp\angry-chen-bak` 已于 2026-11-05 删除，恢复方式见 [`docs/evidence/v1-frozen-reference.md`](../docs/evidence/v1-frozen-reference.md)。本仓库当前不包含这些目录。

## 1. 构建与测试（S01 冻结的三条命令）

第一条是**唯一入口**（用 vswhere 定位 VS 自带的 cmake + ninja，配置失败才回退 mingw g++ 直编）：

```powershell
powershell -NoProfile -File server/build.ps1 -Config Release
```

第二条是它内部的 CMake 分支（绝对路径随 VS 安装位置变化，本机为 D:\tools\Visualstudio\software）：

```powershell
& 'D:\tools\Visualstudio\software\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe' -S server -B server/build -G Ninja -DCMAKE_BUILD_TYPE=Release
& 'D:\tools\Visualstudio\software\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe' --build server/build
ctest --test-dir server/build --output-on-failure
```

> `AC_WERROR` 默认 `ON`；CI 显式再加 `-DAC_WERROR=ON`（[ci.yml](../.github/workflows/ci.yml)），本地不必传。

第三条是 mingw g++ 直编兜底（不依赖 cmake）：

```powershell
# 源文件清单随步骤增长：除 main.cpp 外全部编进来，避免逐个手抄（S13 起 main.cpp 依赖 version/metrics/persist）。
$src = Get-ChildItem -Recurse server/src -Filter *.cpp | Where-Object { $_.Name -ne 'main.cpp' } | ForEach-Object FullName
g++ -std=c++20 -O2 -ffp-contract=off -fno-fast-math -Wall -Wextra -Werror -Iserver/src $src server/src/main.cpp -o server/build/ac_server.exe
```

> 该行只编 `ac_server.exe`（与 S01 §5.3 字面量一致）。测试程序要**另起一条命令**，不要把 `server/src/main.cpp` 带进去（双 `main()` 链接失败）：

```powershell
$src = Get-ChildItem -Recurse server/src -Filter *.cpp | Where-Object { $_.Name -ne 'main.cpp' } | ForEach-Object FullName
g++ -std=c++20 -O2 -ffp-contract=off -fno-fast-math -Wall -Wextra -Werror -Iserver/src -Iserver/tests -o server/build/ac_tests_fallback.exe server/tests/*.cpp $src -lws2_32
```

> 兜底版 fixture 走相对路径（见 §4），必须在仓库根运行；S04 起需要 `-lws2_32`（WinSock2）；S13 起 `main.cpp` 不再自足（还要 metrics/persist/http/report 等编译单元），所以两条命令都用 `Get-ChildItem` 收全 `server/src/**/*.cpp`，不要手抄子目录清单（S08–S12 的手抄清单已缺 ai/combat/waves/room/security/replication，实测链接失败，见 §14.2）。

| 产物 | 路径 | 说明 |
| --- | --- | --- |
| `ac_server.exe` | `server/build/ac_server.exe` | ServerProcess 入口（`--version` / `--help` / `--selftest-log`） |
| `ac_tests.exe` | `server/build/ac_tests.exe` | 自研断言框架的全部用例；`--filter=<子串>` 只跑匹配用例 |
| `libac_core.a` | `server/build/libac_core.a` | `ac_core` 静态库（后续 `sim/net/ai/combat/room/persist` 都并进它） |
| ctest 用例 | 名 `unit` | `add_test(NAME unit COMMAND ac_tests)` |

后续计划的测试文件只需 `#include "tiny_test.hpp"` 并写 `AC_TEST(...)`，统一由 `ac_tests` 执行；**不得**另建第二套断言宏或第二个构建入口。CMake 用 `tests/*.cpp` 的 glob（`CONFIGURE_DEPENDS`）全量纳入 `ac_tests`，所以**新增测试文件不用改任何清单，也不要把测试 `.cpp` `#include` 进 `main_test.cpp`**（入口 `main()` 只在 `main_test.cpp`，重复纳入会撞符号）。

## 2. 结构化日志（S01 §5.4 冻结）

`server/src/core/log.hpp` 提供 `ac::log::write(Level, evt, fields)`、纯序列化 `ac::log::formatLine(epochMs, ...)`，
sink 切换 `useStderr()` / `useStdout()` / `useFile(path)` / `close()`（默认 stderr）。

- 字段顺序固定 `ts,level,evt,tick,room,<附加键按插入序>`；把 `tick` / `room` 当普通字段传入即可，序列化时自动提到第 4、5 位。
- `ts` 是定长 UTC ISO8601 毫秒（`YYYY-MM-DDTHH:MM:SS.mmmZ`，纯整数换算，不用 libc 时区接口）；double 用 `%.17g`，非有限值输出 `null`。
- 字符串转义：双引号写成 `\"`、反斜杠写成 `\\`、控制字符写成大写十六进制 `\u00XX`（例：换行 → `\u000A`）。
- 单行 ≤ 4096 字节：从第一个放不下的字段起其后字段全部丢弃（不留空洞），并在末尾追加 `"truncated":true`。
- [工程约定](../docs/00-共识/工程约定.md) §7 里 v1 的日志形状写法 `{ts, level, room, tick, evt}` 以本份 §5.4 的 `ts,level,evt,tick,room` 为准（§1 已把 §7 的 v1 细则降级为参考）。

## 3. 确定性内核（S02 §5 冻结）

`server/src/core/` 下五个**纯头文件**（全部 `inline`，无 `.cpp`）构成跨语言逐位可复现的运算底座：

| 头文件 | 内容 | 冻结点 |
| --- | --- | --- |
| `math.hpp` | `Vec3`（24B）/`Aabb`（48B）、`addScaled`/`length(Sq)`/`normalize`/`clamp01`/`wrapAngle`、`forwardFromYaw`/`rightFromYaw`/`yawPitchToDirection`、AABB 相交与包含、§5.5 时间常量 | `rightFromYaw = (cos yaw, 0, -sin yaw)` 是**镜像基**，禁止翻转；角度一律走查表 |
| `rng.hpp` | mulberry32 与 `ai`/`spawn`/`fx` 三流派生、`nextU32`/`nextDouble`/`rngInt`/`rngRange` | 位级锚点写在 `tests/rng_test.cpp`；模拟只读 `ai`/`spawn`，`fx` 只归表现层 |
| `quantize.hpp` | 位置（cm/`int16`）、角度（角度单位/`uint16`）、输入轴（`int8`）、血量比例（`uint8`）四组量化与反量化 | 舍入恒为 `floor(x + 0.5)`；非有限输入归 0（与 `wrapAngle` 同规则） |
| `hash.hpp` | CRC32C（反射多项式 `0x82F63B78`）：单次 `crc32c` 与分段 `crc32cExtend` | fixture 与角度表校验的唯一散列 |
| `trig_table.hpp` | `kSinQ30[65536]`、`kAtanUnits[1025]`、`kAsinUnits[1025]` 与 `sinUnits`/`cosUnits`/`radiansFromUnits`/`angleUnitsFromVector`/`angleUnitsFromRatio` | **生成物，禁止手改**（生成链见下） |

角度表生成链（第一步与客户端链共用，C02 §5.6 读同一份 JSON）：

```powershell
node tools/export-trig-table.mjs        # 写 docs/evidence/fixtures/trig-table.json（--check 只校验不写盘）
node server/tools/gen-trig-table.mjs    # 读该 JSON 生成 server/src/core/trig_table.hpp
```

采样规则、CRC32C 实现与三个冻结值集中在 `tools/lib/trig-table.mjs`，上面两个脚本都从它取——**两侧脚本比对的是同一组冻结 CRC，重新生成时任何采样口径漂移都会直接失败且不写盘**（S02 §8 的对策）。三个 CRC32C 是跨语言一致性的机器门禁（`server/build/ac_tests.exe --filter=trig` 复算）：`sin` `0x8BD9F737`、`atanUnits` `0x197C3A8D`、`asinUnits` `0xAD2BD35E`。

- **与 v1 的受控差异有两类**，对拍前必须对齐：
  1. **区间**：`wrapAngle` 按 S02 §5.1 归一到 `(-PI, PI]`，所以 `wrapAngle(-PI)` 返回 `+PI`（v1 `math.ts` 是 `[-PI, PI]`，返回 `-PI`）。量化后两者相同（都落 32768 单位），但把返回值当角度继续做浮点运算时会分叉。
  2. **角度消费函数走查表**：`forwardFromYaw`/`rightFromYaw`/`yawPitchToDirection`/`quantizeAngle` 先把输入折到 65536 角度单位，和**未打补丁**的 v1 `Math.sin/cos` 最大偏差约 `4.8e-5`。S07 对拍的 v1 侧必须按 [ADR-010](../docs/00-共识/ADR/ADR-010-跨语言确定性与对拍.md) §3 换成同一批整数表（S02 §5.4 已写明"两侧表内容逐字相同是逐位一致的前提"）。
- `wrapAngle` 只用 `+ - * /` 与 `floor`（不用 `std::fmod` 这类库函数，ADR-010 §2 的运算子集）；在 `|rad| <= 64` 上与 v1 的 JS `%` 逐位一致（1280 万采样零差异），并保留 v1 在负的 `2*PI` 整数倍上返回 `-0` 的符号位。`|rad|` 很大（≳100）时两者可能差 1 ulp，而 v1 唯一的模拟侧调用点是命令解码（`packages/server/src/command.ts:47`，输入是客户端 yaw/pitch，量级 ≤ PI），碰不到该区间。
- `angleUnitsFromRatio` 的精确规则（**C02 必须逐字复现**）：`r <= -1` → 49152、`r >= 1` → 16384、非有限输入 → 0；否则取 `i = clamp(floor(|r| * 1024 + 0.5), 0, 1024)` 对应的 `kAsinUnits[i]`，`r < 0` 时返回 `(65536 - u) & 0xFFFF`。误差带（实测，逐步细化到 0.0002）：`|r| <= 0.5` ≤ 6 单位、`<= 0.9` ≤ 12、`<= 0.99` ≤ 36、`<= 0.999` ≤ 104、`|r| < 1` 最坏 326（`r = 0.999512`）——**S02 §5.4 的"同量级（≤6 单位）"只对 `|r| <= 0.5` 成立**，要收紧须先按 §8 改契约（2049 点 + 两侧同一插值规则）。`angleUnitsFromVector` 相对 `atan2` 的上界 6 单位则实测成立（最坏 5）。
- 测试可以用 `std::sin`/`std::cos`/`std::atan2`/`std::asin` 当预言机（§6 的扫描只覆盖 `server/src/core`）；`server/src/**` 一律禁止超越函数调用（ADR-010 §2）。
- **需回写计划的字面差异（三处，实现按"保留既有冻结契约"处理）**：
  1. §7 DoD 要求 `server/src/core/**` 无 `.cpp`，但 `src/core/` 保留 S01 交付的 `log.cpp`：S01 §5.1 把日志归入 `core/` 并要求"头文件与实现同目录"，`ac_core` 静态库也至少需要一个实现文件（S02 的五个头文件本身是纯头文件）。日志不属于本份的确定性内核，未改动。
  2. `ac_tests` 的组成由 S01 §5.3 的 `ac_core + server/tests/main_test.cpp` 改为 `tests/*.cpp` 的 glob：后续每份计划都新增测试文件，逐个改冻结的构建清单会造成 15 次改动；`main()` 仍只在 `main_test.cpp`。**S06/S10 等计划里"注册进 `main_test.cpp`"一律按本文件的 glob 约定理解，不要把测试 `.cpp` `#include` 进去。**
  3. `quantize*` 对非有限输入（NaN/Inf）返回 0 是新增的防御规则（§5.3 未定义）——整数转换 NaN 是未定义行为，所以按 `wrapAngle` 的同一条规则归 0，并有 `quantize_non_finite_inputs` 用例钉住。

## 4. 二进制协议与编解码（S03 §5 冻结）

`server/src/net/` 把 ADR-009 的包头与载荷落成字节。**fixture 是双端唯一的字节真相**：客户端链的协议解码必须解同一批 `.hex` 并逐字节复现。

| 文件 | 内容 |
| --- | --- |
| `wire.hpp` | 小端定长读写（u8/i8/u16/i16/u32/i32/字节切片）、`PacketHeader`/`ReliableExt`/`FragmentHeader`、`payloadOffset = 8 + 12×reliable + 4×moreFragments`（可靠扩展头恒在前） |
| `codec.hpp` | `DecodeFailure`（9 值，数值与 C02 §5.7 的枚举同序）、`DecodeResult<T>`/`EncodeResult`、命令/快照/事件/握手/MatchState 的结构与入口 |
| `codec.cpp` | 全部 encode/decode 实现：只返回值、绝不抛异常、绝不越界 |

- 读取纪律：`ByteReader` 越界只置 `isTruncated` 并返回 0，**不推进游标**；判据只有该标志，调用方不得信任半读出来的值。写入纪律：`ByteWriter` 容量不足只置 `isOverflow`，只写到容量边界。
- 帧尾严格消费：快照/事件/MatchState 解码后必须正好用尽载荷，多余字节按 `kBadLength` 拒收；任何长度不足一律失败，不"补 0 继续"。
- 编码入口先校验包头自洽（版本、类型、flags 与 §5.1 的通道映射一致，分片包必须置 `moreFragments`），不一致直接 `isOk=false`；`encodeSnapshot` 另要求记录按 `EntityId` 升序唯一、单帧记录 ≤128、事件 ≤64、总长 ≤2048（超出由 S04 分片）。
- 差分判据（§5.3）：基线不存在该 id、或该 id 的 15 字节记录与基线不同 → 进实体块；**移除列表由编码器自行推导**（"基线存在且本帧不再存在"，升序），调用方不传移除列表。
- `eventId` 幂等键：`EventIdTracker` 单调去重，重复或倒退**静默丢弃**并累加 `duplicateCount`；`kDuplicateEventId` 只留给选择拒收的调用方（S04 通道层）。
- fixture 格式：`#` 注释；`# expect: key=value`（值用 `0x` 前缀大写十六进制，**键名一律小写**）；其余行是大写十六进制、单空格分组、按行序拼接。§6 的字符门禁只允许 `[0-9A-F #a-z=_,.:()-]`，所以注释与 expect 行里不能出现大写字母、`+` 或中文。
- 握手令牌：`reconnectToken` 的值是 u32（S04 §5.5：`salt ^ clientNonce`），**线上是 8 位小写十六进制 ASCII**（ADR-009「握手时序」+ C03 §5.5）；解码遇到大写或非十六进制字符按 `kBadValue` 拒收。所以 Hello 载荷 12 字节、Resume 载荷 8 字节。
- KeepAlive 更严：ADR-009 只说“每 500ms 一次、`flags.ackOnly` 时无载荷”，本实现要求 flags **恰好** `reliable|ackOnly`（0x5）且载荷 0 字节（§5.1 的类型映射），多置一位即 `kBadValue`。
- `ac_tests` 通过编译期宏 `AC_FIXTURE_DIR` 拿 fixture 绝对路径（CMake 注入；直编兜底时回退到相对路径 `server/tests/fixtures`，需在仓库根运行）。S07 起另有 `AC_EVIDENCE_FIXTURE_DIR` 指向仓库根的 `docs/evidence/fixtures`（跨语言对拍向量，不在 `server/` 下），兜底同样回退到仓库根相对路径。

### 4.1 fixture 清单（10 个，`server/tests/fixtures/`）

| 文件 | 字节 | 内容 | 往返 |
| --- | --- | --- | --- |
| `hello.hex` | 20 | Hello（type 1，不可靠，session 0）：nonce=`0x11223344`、token=`"00000000"`（8 位小写十六进制 ASCII） | ✅ |
| `hello_ack.hex` | 28 | HelloAck（type 2，可靠）：session=`0x123`、serverTick=100、salt=`0xDEADBEEF` | ✅ |
| `resume.hex` | 28 | Resume（type 3，可靠）：token=`"11223344"`=0x11223344（8 位小写十六进制 ASCII） | ✅ |
| `keepalive.hex` | 20 | KeepAlive（type 7，`reliable|ackOnly`，载荷 0） | ✅ |
| `command.hex` | 34 | Command（type 4，可靠）：moveX=127、yaw=`0x4000`(π/2)、buttons=`0x09`(fire|reload)、switchTo=1、seq=7、clientTick=12345 | ✅ |
| `snapshot_full.hex` | 40 | 全量快照（type 5，不可靠）：tick=100、1 个 player(id 3) 位于 (1.50, 0, −2.00)、yaw=π/2、hpRatio=128/255 | ✅ |
| `snapshot_diff.hex` | 27 | 差加快照：baselineTick=99、count=0、removedCount=1(id 3) | ✅（需基线） |
| `event_hit.hex` | 43 | 事件帧（type 6，可靠）：eventId=1、playerHit(命中点 1.20/1.00/−2.50)、value=25、flags=headshot|killed | ✅ |
| `fragment.hex` | 14 | 分片包（type 9，`moreFragments`）：fragId=7、index 0/2、2 字节不透明切片 | ✅ |
| `truncated_command.hex` | 12 | `command.hex` 的前 12 字节：解码必须返回 `kTruncated` | ✗（截断用例） |

### 4.2 计划文本纠正（已回写）与待裁决项

1. **`event_hit.hex` 的字节数与计划文本不一致（37 → 43）**：S03 §5.5 写 37 字节、`playerHit` 条目按 v1 的 12 字节（不含命中点）拼；但同一份计划 §5.4 与 §7 DoD 明确 `playerHit` = `type`+载荷 14 字节（含 `hitX/hitY/hitZ`），[ADR-009](../docs/00-共识/ADR/ADR-009-UDP传输与协议重构.md) L108 冻结点也是 18 字节，C02 §5.2 同。按"§5.4 + ADR 高于 §5.5 的示例字节"实现为 **43 字节**（条目 18 字节）。这是本份唯一改动的计划示例字节，**已回写 S03 §5.5 该行**。

> 收口：已回写 —— S03 §5.5 的 `event_hit.hex` 行已是 43 字节（`playerHit` 条目 18 字节、含命中点）；依据：`docs/plans-v2/server/S03-二进制协议与编解码.md:116`、ADR-009 L108 的 18 字节冻结点。
2. **`hello.hex` 16 → 20、`resume.hex` 24 → 28（已回写 S03 §5.5）**：令牌的线上形是 **8 位小写十六进制 ASCII**（ADR-009「握手时序」、C03 §5.5 逐字相同；S04 §5.5 只写字段类型 u32，不与之冲突），计划 §5.5 的示例按 4 字节原始 u32 拼是错的。回写后 Hello 载荷 12 字节、Resume 载荷 8 字节，解码遇到大写/非十六进制字符按 `kBadValue` 拒收。

> 收口：已回写 —— S03 §5.5 的 `hello.hex` 记 20 字节（`:109`）、`resume.hex` 记 28 字节（`:111`），令牌形是 8 位小写十六进制 ASCII；依据：上述两行 + `server/src/net/codec.cpp:80-100`（`writeToken`/`readToken`）。
3. **§6 的 `git -C D:\projects\tmp\angry-chen-bak status --short` 取不到"空"**：备份仓库没有 `.git`（`git status` 报 `fatal: not a git repository`）。改用 mtime 取证：`packages/**` 全量最新改动 2026-09-23 14:23（v1 运行期数据），`packages/shared/src` 最新 2026-09-22 17:26，都早于本份工作；v1 的 `protocol.ts` 只被只读读取。

> 收口：按实现修正 —— 备份仓库确实没有 `.git`（本轮复检 `Test-Path D:\projects\tmp\angry-chen-bak\.git` → `False`），mtime 取证口径成立；依据：本机实测 + 本节第 3 条。
4. **`# expect:` 的值语法计划未定义**（已回写 §5.5 表头）：本份统一为 `0x` 前缀大写十六进制 + 小写键名（同时满足 §6 的字符门禁）。C02 的 fixture 读取器按同一规则解析即可（键名比对大小写不敏感）。

> 收口：已回写 —— S03 §5.5 表头已写进 `# expect:` 的键=值语法（`0x` 前缀大写十六进制 + 小写键名）；依据：`docs/plans-v2/server/S03-二进制协议与编解码.md:104`。
5. **待裁决：ADR-009 的分片头在场条件写成「`moreFragments=1` **或** `fragCount>1`」**（L49），但末分片通常不置 `moreFragments`，按字面实现则末分片无法携带 `fragId/fragIndex`，S04 无法重组。本实现与 S03 §5.1 的 `payloadOffset` 公式一致，只认 `moreFragments`；**按工程约定 §8 应先改 ADR**。

> 收口：见 §19.5 B1 —— ADR-009 的分片头在场条件已按实现改写为「只有 `type = 9` 一种条件，末片同样带 4 字节分片头」；依据：`docs/00-共识/ADR/ADR-009-UDP传输与协议重构.md:49-57`、§19.5 B1。
6. **判断项（已用测试兜住，未改结构）**：事件「类型 → 字节/字段」的知识在 `decodeEventEntry` 的 switch、`writeEventEntry` 的 `if constexpr`、`eventPayloadWithTypeBytes` 与测试断言里各出现一次（§5.4 要求逐字段显式，故未做元表）；`eventTypeOf` 直接取 variant 下标当线号，因此 `codec_event_entry_bytes_all_types` 额外钉住「每个载荷类型 ↔ 线号」的对应，重排 `EventData` 会立刻变红。

> 收口：按实现修正 —— 未引入元表，类型→字节/字段仍分写三处，由用例钉住「载荷类型 ↔ 线号」；依据：`server/src/net/codec.cpp:105`（`decodeEventEntry`）、`:197`（`writeEventEntry`）、`:284`（`eventPayloadWithTypeBytes`）、`server/tests/codec_test.cpp:786`（`codec_event_entry_bytes_all_types`）。
7. 顺带修正 S01 的两个用例名：`log_oversized_evt_truncated` → `log_overlong_evt_truncated`、`test_filter_matching` → `test_filter_selection`。原因：`--filter` 是**全局子串**匹配，前者的 `sized` 污染 `--filter=size`、后者的 `matching` 污染 `--filter=match`（S03 §6 与 S10 都按固定条数校验）。**后续计划命名用例时必须避开 `codec`/`hex`/`fuzz`/`size`/`wire`/`match` 这些已占用的门禁子串。**

> 收口：按实现修正 —— 两处改名已落地、旧名 0 命中：`server/tests/main_test.cpp:280`（`log_overlong_evt_truncated`）、`:350`（`test_filter_selection`）；依据：本轮 grep（`AC_TEST(log_oversized_evt_truncated`/`test_filter_matching` 无命中）。

## 5. 传输子层（S04 §5 冻结）

`server/src/net/` 在编解码之上提供可自证的 UDP 传输：握手、每通道序号与 ack 位图、RTO 重传、分片重组、心跳、断线判定与宽限期重连。生产侧走真实套接字，测试侧走内存总线（同一批常量、同一套时序）。

| 文件 | 内容 |
| --- | --- |
| `udp_socket.hpp/.cpp` | 非阻塞 UDP 缝：`bind`/`sendTo`/`recvFrom`/`poll`/`close`，WinSock2 与 POSIX 双实现，错误码先映射到 `SocketError` 再判断 |
| `reliability.hpp/.cpp` | `ReliableState`（ack 位图）、RTO 表与重传时间线、重传表、失联判定 |
| `fragment.hpp/.cpp` | 分片发送（≤8 片、每片载荷 ≤1176B）与按 `(session, fragId)` 重组、60 tick 超时回收（计划 §5.4 写的 `channelType` 上不了线，见 §5.3.3） |
| `handshake.hpp/.cpp` | 会话短 ID 分配与校验、Hello/HelloAck/Resume/Disconnect 状态机、重连令牌 `salt ^ clientNonce` |
| `keepalive.hpp/.cpp` | 500ms 心跳、3s 断线判定、30s 宽限期计时、出站预算常量 |
| `memory_transport.hpp` | 测试用内存总线：丢包率、单向延迟与抖动、乱序、`pump(nowMs, onDeliver)` |

### 5.1 传输常量表（客户端链必须逐字对照实现）

| 常量 | 值 | 定义处 |
| --- | --- | --- |
| `kInitialRtoMs` | 200 | `reliability.hpp` |
| `kRtoBackoff` | 1.5（仅文档意义，表由整数递推得出） | `reliability.hpp` |
| `kMaxRtoMs` | 1000 | `reliability.hpp` |
| `kMaxRetransmits` | 5（第 6 次重传之前判失联） | `reliability.hpp` |
| `kRtoTableMs` | `{200,300,450,675,1000}` | `reliability.hpp` |
| `kKeepAliveMs` | 500 | `keepalive.hpp` |
| `kDisconnectMs` | 3000 | `keepalive.hpp` |
| `kGraceMs` | 30000 | `keepalive.hpp` |
| `kMaxFragmentPayload` | 1176（= 1200 − 8 − 12 − 4） | `fragment.hpp` |
| `kFragmentTimeoutTicks` | 60（3s） | `fragment.hpp` |
| `kOutboundBacklogBytes` | 65536 | `keepalive.hpp` |
| `kSnapshotBudgetBytes` | 1228（= `wire.hpp kSteadySnapshotBytes`） | `keepalive.hpp` |
| `kClientBandwidthBytesPerSec` | 40960 | `keepalive.hpp` |
| `kSessions` | 256（含宽限期会话；计划 §5.1 逐字用此名） | `handshake.hpp` |
| `kHelloDedupMs` | 5000（同一 `clientNonce` 的 Hello 重发去重窗口） | `handshake.hpp` |
| `kMaxPacketBytes` / `kMaxFragments` / `kMaxLogicalMessageBytes` | 1200 / 8 / 9408 | S03 的 `wire.hpp`（此处不重复定义） |

### 5.2 行为要点（与客户端逐条对齐）

- **ack 位图**（§5.3 逐字）：收到 `msgId = m` 时 `k = m - ackBase`；`k >= 1` 时 `ackBits = (k >= 32 ? 0 : ackBits << k) | (1 << (k-1))` 且 `ackBase = m`；否则 `d = ackBase - m`（1..32）置位 `1 << (d-1)`。bit i 表示 `msgId == ackBase - 1 - i` 已收到；重复或窗口外的 id 直接丢弃、不计错误。
  - ⚠️ 公式的副产物：**首次收包会把不存在的 `msgId 0` 记进 ackBits**（因为初始 `ackBase = 0`）。两端都会算出同一个位图，所以这不是 bug，**不要单方面"修正"**，否则线上字节不一致。
- **重传时间线**：发送时刻 0 → 第 1..5 次重传在 200 / 500 / 950 / 1625 / 2625ms（等待 `kRtoTableMs` 逐项）；第 5 次之后**再等一个表尾 1000ms**（t = 3625ms）才判失联，不产生第 6 次重传 → 进入宽限期 + `Disconnect(reason=3)`。判失联时点计划未冻结，见 §5.3.5。
- **序号与去重是两套**：`seq` 是包头字段、每通道一条发送/接收序号（`ChannelSeq`，u16 回绕，Snapshot 用它丢弃过期包）；`msgId` 只管去重与 ack。两者互不干涉。
- **分片**：逻辑消息 >1176B 才切；5000B → 5 片（1176×4 = 4704 < 5000）。`fragCount > 8`、`fragIndex >= fragCount`、同一组片数前后不一致 → `kBadValue` 并丢弃整组；60 tick 未收齐 → 丢弃整组并累加 `Reassembler::timedOutCount()`（`kFragmentTimeout` 不是 `DecodeFailure` 的取值；迟到切片会开启新组）。
- **握手**：`Hello`（`session = 0`、不可靠）→ 分配会话 ID + 派生 `salt` + 回 `HelloAck`；`salt` 由会话层独立计数器派生（**不消费 ai/spawn/fx 任何 RNG 流**）。令牌 `reconnectToken = salt ^ clientNonce`，线上是 8 位小写十六进制 ASCII（见 §4）。`Resume` 仅在宽限期内有效，成功后服务器补一次 `baselineTick = 0` 的全量快照。
- **会话与宽限期**：`Alloc → Connected →（3s 无任何合法包）→ GracePeriod →（+30s）→ Released`；释放后 ID 可复用、旧令牌失效，令牌不符/超期一律 `Disconnect(reason=2)`。非 `Hello` 包要求 `session != 0` 且在册（**宽限期也算在册**），否则丢弃并计 `kBadSession`（S03 的 `DecodeFailure::kBadSession` 就是给这里用的）；校验结果用 `SessionValidation::isGracePeriod` 告诉调用方，是否按 C03 §5.3「Zombie 收到本会话任何包即回 Connected」复活由调用方决定。
- **名额**：在册会话打满 `kSessions` 时按 §8 风险表**先驱逐最早进入宽限期的会话**；一个宽限期会话都没有（全在 `Connected`）才算真打满，回 `Disconnect(reason=6)`（§5.5 无专门取值，见 §5.3.4）。
- **Hello 去重**：客户端按 §5.5 以 1s × 5 次重发 Hello，服务器对同一 `clientNonce` 在 `kHelloDedupMs` 内复用同一会话并重发同一个 `HelloAck`（幂等），不占新名额。
- **心跳**：每 500ms 一个 `flags = reliable|ackOnly`、载荷 0 的包；`ackOnly` 包携带 ack 字段但**不进重传表**。

### 5.3 需回写计划/ADR 的差异（S04）

1. **§5.3 伪代码在 `k >= 33` 时移位越界**：`ackBits = (k >= 32 ? 0 : ackBits << k)` 只护住了左移，`1u << (k - 1)` 在 `k >= 33` 时是未定义行为。本实现在 `k >= 33` 时把位图显式清零（`k == 32` 仍与伪代码一致：`0x80000000`），`reliability_ack_bitmap_advance` 钉住。**建议回写 §5.3 伪代码**，客户端必须与之一致。

> 收口：按实现修正 —— `k >= 33` 时显式清零位图（`k == 32` 仍为 `0x80000000`），用例钉住；依据：`server/src/net/reliability.cpp:19-22`、`server/tests/transport_test.cpp:131`（`reliability_ack_bitmap_advance`）。
> 收口：已回写 —— S04 §5.3 的伪代码已按实现改成 `k >= 33u` 清零形式（原句保留在同一代码块内并标注「已按实现修正」）；依据：`docs/plans-v2/server/S04-UDP传输与可靠性子层.md:69-71`、`server/src/net/reliability.cpp:19-22`、`server/tests/transport_test.cpp:131`。
2. **沿用 S03 记录的 ADR-009 L49 歧义**：分片头在场条件写的是「`moreFragments=1` 或 `fragCount>1`」，实现只认 `moreFragments`（`payloadOffset` 同）。

> 收口：见 §19.5 B1 —— 同 §4.2-5：ADR-009 已改成「分片包一律带分片头、`moreFragments` 语义 = 本包是分片」，`type 9` 不置该位即 `kBadValue`；依据：ADR-009:49-57、`server/src/net/codec.cpp`（`type 9` 校验）。
3. **§5.4 的重组键含 `channelType`，线上拿不到**：分片包头 `type` 恒为 9（`kFragment`），原通道身份不上线（末分片还不置 `moreFragments`，见上条），所以重组只能按 `(session, fragId)` 分组，计划里的 `channelType` 无法从分片还原。**需裁决**：要么规定 `fragId` 在会话内全局唯一（本实现如此：快照/事件共用同一命名空间），要么在分片头加通道字段（要改 ADR + 两端编解码）。C03 必须与裁决一致。

> 收口：已裁决（按实现，C4 批次）—— 重组键 = `(session, fragId)`：`fragId` 会话内全局唯一（快照/事件共用命名空间），不给分片头加通道字段；`FragmentKey` 的 `type` 保留但线上恒为 `kFragment`；依据：`docs/00-共识/ADR/ADR-009-UDP传输与协议重构.md` 的分片头裁定段、`server/src/net/fragment.hpp:27-39`、`server/src/net/fragment.cpp:25`、S04 §5.4。
4. **§5.5 未规定的三处**：`Hello` 带非 0 令牌时的语义（本实现记账但不使用，重连只走 `Resume`）；在册会话打满时的 reason（本实现取 6 `rateLimited`，且先按 §8 驱逐宽限期会话）；令牌的线上形是 8 位小写十六进制 ASCII（ADR-009 + C03 §5.5 已冻结，S04 §5.5 的表格只写 u32 类型，应补一句指向 ADR）。

> 收口：按实现修正 —— 三处都在代码里有唯一写点/口径：Hello 带非 0 令牌只记账不用（`server/src/net/handshake.cpp:147`）、名额打满取 reason=6 `kRateLimited` 且先驱逐宽限期会话（`server/src/net/handshake.hpp:19`、`handshake.cpp:155`）、令牌线上形是 8 位小写十六进制 ASCII（`server/src/net/codec.cpp:80-100`）；依据：上述路径 + §4.2-2。
5. **判失联时点未冻结**：§5.3 只说“累计 5 次重传仍无 ack 即判失联”，没写第 5 次之后是否再等一个 `kRtoTableMs` 尾项。本实现在 t = 3625ms 判（五连等 200/300/450/675/1000 之后再等 1000），另一种读法是 t = 2625ms 立即判。C03 同样沉默，**需裁决**。

> 收口：已裁决（按实现回写，C4 批次）—— 判失联时点 = t = 3625ms（RTO 表 200/300/450/675/1000 逐项等待，第 5 次之后再等表尾 1000ms），不产生第 6 次重传；依据：`docs/plans-v2/server/S04-UDP传输与可靠性子层.md:74-76`、`server/src/net/reliability.cpp:75-84`、`server/tests/transport_test.cpp:208`。
6. **宽限期会话的包校验**：§5.2 只要求 `session != 0` 且在册，本实现据此让宽限期会话通过校验（不计 `kBadSession`），把“是否复活”留给调用方（C03 §5.3 的 Zombie 语义）。若计划要求“宽限期一律丢弃”，需回写 §5.2。

> 收口：按实现修正 —— 宽限期会话算在册并放行校验，「是否复活」留给调用方，用例两端都钉住；依据：README §5.2 行为要点、`server/tests/transport_test.cpp:921`（`inGrace.isGracePeriod`）、`:933`（Resume 后为 false）。
7. **用例名冲突修正（7 个，含 3 个 S03/S02 用例）**：`hex_fragment` → `hex_split_message`、`size_single_packet_needs_fragments` → `size_single_packet_needs_slices`、`size_full_single_entity_snapshot_is_40` → `size_full_single_record_snapshot_is_40`、`match_truncated_and_trailing_rejected` → `match_truncated_and_extra_bytes_rejected`、`math_aabb_overlaps_and_contains` → `math_aabb_overlaps_and_covers`、`transport_handshake_allocates_session` → `transport_handshake_assigns_session`、`transport_loss_triggers_retransmit` → `transport_loss_causes_resend`。原因同 §4.2.7：`--filter` 是**全局子串**匹配，会污染 `--filter=fragment` / `alloc`（S05）/ `entity`（S05）/ `ai`（S09）/ `trig`（S02、S09）的固定条数门禁。**已占用门禁子串全表**（命名新用例前先对照）：`ai alloc codec combat entity fixture fragment fuzz grace grid hex http malicious match matchstate math memory pose quantize reliability replication rewind rng schedule security size step store threshold transport trig waves wire world`。

> 收口：按实现修正 —— 7 处改名全部落地、旧名 0 命中：`server/tests/codec_test.cpp:938/1150/1354`、`server/tests/math_test.cpp:135`、`server/tests/transport_test.cpp:640/708`；依据：本轮 grep（旧名 `hex_fragment`/`size_single_packet_needs_fragments`/`size_full_single_entity_snapshot_is_40`/`match_truncated_and_trailing_rejected`/`math_aabb_overlaps_and_contains`/`transport_handshake_allocates_session`/`transport_loss_triggers_retransmit` 均无命中）。
8. **遗留项（本份未动）**：S02 的 `rng_ai_stream_bits` 含 `ai`，会让 S09 §6 的 `--filter=ai` 从 `TESTS 22/22` 变 23 条——名字本身没错（它就是 ai 流），**S09 立项时要先改名或改门禁**（S09 处置：不改名，改门禁 —— 见 §10.1-8）；另 S09 §7 第 9 条写的 `--filter=fixture` 在本套测试里是 `TESTS 0/0`（疑为 `--filter=codec` 之误，codec 恰为 14/14），S09 落地前需澄清。

> 收口：见 §10.1-8 与 §8.5 —— `--filter=ai` 的既有污染按「改门禁」收口（本批用例一律 `ai_` 起头）；`--filter=fixture` 的 `TESTS 0/0` 疑云已由向量交付消解（本轮实测 `--filter=fixture` = `TESTS 19/19`）；依据：§10.2-4、§8.5、本机实测 `server/build/ac_tests.exe --filter=fixture`。
9. **`udp_socket_loopback_roundtrip` 不在 §6 的五组内**：那五组按固定条数（8/5/4/4/2）校验，套接字缝的真实回环收发单独一条用例覆盖（真 UDP、非阻塞、`poll` 超时）。POSIX 分支本机（Windows）跑不到，只在 WinSock2 分支上验证过。

> 收口：按实现修正 —— 真实回环收发确有独立用例且不在五组固定条数内；依据：`server/tests/transport_test.cpp:972`（`udp_socket_loopback_roundtrip`）。POSIX 分支仍只在本机（Windows/WinSock2）验证过，属已登记的环境边界。

## 6. 模拟数据布局（S05 §5 冻结）

`server/src/sim/` 是纯数据层（只依赖标准库与 `core/**`，不引 `net/**`；S09 起 `entity_table.hpp` 为承载 §9 冻结的 `Entity::knock`/`Entity::ai` 而包含两份**纯数据**头 `combat/knockback.hpp`、`ai/sheep_state.hpp`，二者自身都不引 `sim/**`，因此不构成包含环 —— 见 §10.1-13），热路径零堆分配：
`World` 由 `createWorld(seed)` 一次性定长预分配（实测 `sizeof(World) = 1010824` 字节 ≈ 987 KiB，S09 扩容后，容量界 <1 MiB），此后每 tick 只在已分配的数组上做计数与写入；`Entity` 960 字节、`PoseHistory` 7688 字节、`SpatialGrid` 3652 字节、`Event` 48 字节（取证行见 §17 表格）。

### 6.1 World 字段表（类型、顺序、容量不得改）

| 字段 | 类型 | 容量 / 语义 |
| --- | --- | --- |
| `seed` | u32 | 三条 RNG 流的派生源（`createRng(seed, kAi/kSpawn/kFx)`） |
| `tick` | u32 | 0 基；`stepWorld` 阶段 0 先 `++tick`（`timeMs` 见下一行） |
| `entities` | `Entity[1024]` | 下标 = `EntityId - 1`，**永不搬移**（跨 tick 持有的指针/引用仍有效） |
| `activeIds` | u16[1024] + `activeCount` | **严格升序**；下游只准沿它遍历（唯一遍历入口） |
| `freeIds` | u16[1024] + `freeCount` | 空闲栈，LIFO：最近释放的先复用 |
| `highWater` | u16 | 历史最大 `EntityId`；`activeCount + freeCount == highWater` 恒成立 |
| `rng` | `{ai, spawn, fx}` | 三条独立流，禁止跨流借数（ADR-010） |
| `stats` | `{aliveSheep, eventsDropped}` | 前者每 tick 重算，后者只累加、不随 tick 清零 |
| `poseHistory` | 见 §6.3 | 回滚命中用的姿态环 |
| `grid` | 见 §6.4 | 每 tick 重建的派生结构（不是权威状态） |
| `events` | `Event[256]` + `eventCount` | 每 tick 开头清零；满 256 丢**新**事件并 `++eventsDropped` |
| `timeMs` | u32 | S06 §5.1 阶段 0 **追加在末尾**：tick 的毫秒镜像（`+= dtMs`，恒等于 `tick * 50`）；S12 的模拟漂移口径读它 |
| `eventCursor` | u16 | S06 §5.1 阶段 0 **追加在末尾**：事件遍历游标，阶段 0 清零（S12 发事件时消费） |

`eventCount` 的线上形是 u8（编码上限 255，S05 §5.1 原文），但**单帧事件预算是 ≤64**（ADR-009 / S03 §5.4），超出部分走 `EventChannel` 可靠通道补发 —— 256 是本进程的缓冲容量，不是每帧发送量。
`Event` 目前只固定 S03 §5.4 冻结的条目头：`eventId` u32（从 1 起单调递增、全局唯一、幂等去重键）+ `type` u8（1..10，ADR-009）；各类型载荷（`subjectId`/`targetId`/`value`/`flags`/`hitX..` 等，字段名以 S03 字段表为准）由 S06 起**追加**在末尾。

### 6.2 实体表不变量（100k 次 spawn/despawn 压测后仍成立）

1. `activeCount + freeCount == highWater`；
2. `activeIds` 严格升序且无重复；`freeIds[0..freeCount)` 无重复；每个 id 恰好属于二者之一；
3. 分配：`freeCount > 0` 取栈顶，否则 `++highWater`；池与栈都空 → `SpawnResult{isOk=false, reason=kEntityPoolExhausted}` 且**不改任何状态**；
4. 释放：只置 `active = false` 并入栈；**字段在分配时整体重置**（复用的槽不会留下上一轮的 `vel / aliveMs / idle`）；
5. `Entity` 96 字节：`id` u16 + `active` bool + `kind` u8 = 4，+4 填充，`pos` 24、`vel` 24、`yaw` 8、`pitch` 8、`hp`/`maxHp`/`armor` 各 4、`state` 1、`team` 1、`ownerId` 2、`aliveMs` 4、`idle` 1、尾部填充 3 ⇒ 96；分配后 `maxHp = hp`；
6. id 不保证递增（复用是 LIFO），所以 `activeIds` 才是排序视图，`activeIndexOf` 走二分。

### 6.3 姿态环（§5.3）

20 槽 × 8 玩家 × 48 字节（5 double + u16 id + 对齐）= **7680 字节**，只记 `kind == player`（计划 §7 写的 `static_assert(sizeof(PoseHistory)) == 7680` 在本份的冻结签名下不可实现：环必须自带 `newestTick`/`writeCount`，`samplePoseAgo` 才拿得到时间基准，故断言落在槽位区 `sizeof(PoseHistory::slots) == 7680`；实测 `sizeof(PoseHistory) = 7688`，见 §6.5）；
`recordPoseHistory` 在每 tick 末尾写 `slots[tick % 20]`（并重写整槽，避免上一圈残留）。
`samplePoseAgo(const PoseHistory& h, uint32_t ms, uint16_t id, SampledPose& out)`（`ms` 与 §5.3 的签名同型）：`ms > 200` → `isOk = false`（`clamped = true` 仅诊断，**不回滚**）；
否则在 `newestTick - ms/50` 与它的前一个 tick 之间按 `alpha = 1 - (ms % 50) / 50` 插值，
`alpha ∈ {0, 1}` 时直接返回端点（`ms = 0` 因此逐位等于最新槽位，无插值误差）；
历史不足时夹到最老槽（`isOk` 仍为 true），只有该实体在两槽都无记录时才 `found = false`。
插值只用 `+ - * /`（ADR-010）。

### 6.4 空间网格（§5.4）

**3m 单元格、27×27 = 729 格**，`cellStart[730]` + `cellItems[1024]`；每 tick 两趟计数排序按 `activeIds`
升序重建，因此**每格内 `EntityId` 升序**；`kind == projectile` 不入网格；越界坐标按
`clamp(floor((x + 40) / 3), 0, 26)` 夹到边界格（查询只会多访问、不会漏配对）；
`forEachNeighbor` 的访问顺序是 `cz` 升序 → `cx` 升序 → 格内下标升序（确定性契约）。

> **格边长是逐位契约，不是可调实现参数**：v1 `sim.ts` 用 `createSpatialGrid(SHEEP_AI.neighborRadiusM, …)`
> 建格，即 `cellSizeM = 3.0`、`cols = ceil(2 × 40 / 3) = 27`。格划分决定 `resolveEntitySeparation`
> 的**配对次序**，而每次推挤都是 `pos ±= …` 的读改写，次序不同会改变浮点累加结果。
> 本批对拍向量先按 4m/20×20（400 格）实现，`sheep-grunt-ai-600t`（t269）与 `sheep-king-phases-900t`（t438）
> 出现 ~1e-3 的位置偏差；改成 3m/27×27 后两侧逐位一致。所以 `kSpatialCellMeters` 直接取
> `config::kSheepAi.neighborRadiusM` 并加 `static_assert`（`sim/spatial_grid.hpp`）。
> 若遥测显示单次邻居查询经常超过 64 个实体，**不能**随手改格边长——先评估对拍影响（S05 §8 风险项）。

### 6.5 计划文本纠正与已声明偏差（S05）

1. §7 的 `static_assert(sizeof(PoseHistory)) == 7680` 在上一条的冻结签名下不可实现 → 断言改成 `sizeof(PoseHistory::slots) == 7680`（见 §6.3）。
2. §5.1/§5.2/§9 的行内草图写 `{ok, id}` / `ok = false`，与工程约定 §6「布尔用 `is`/`has`/`can` 前缀」冲突 → 实现取名 `SpawnResult::isOk`、`SampledPose::isOk`（语义与取值同草图）；失败原因另立 `SpawnFailure{kNone, kEntityPoolExhausted}`，取值名沿用 §5.2。
3. §5.1 未定义 `Event` 的条目字段 → 本份只落 S03 §5.4 的条目头（`eventId` u32 + `type` u8），类型载荷留给 S06 起追加（容量 256 与每 tick 清零语义不变）。
4. §5.1「线上单帧事件数由 `u8 eventCount` 编码（硬上限 255）」与 ADR-009 / S03 §5.4 的「单帧事件 ≤64，超出走 `EventChannel`」并列时易误读 → 两者关系写在 §6.1（256 是缓冲容量，64 是每帧发送预算）。
5. `recordPoseHistory(PoseHistory&, const World&)` 与 `buildSpatialGrid(World&)` 的实现放在 `world.cpp`（两个头文件只前置声明 `World`），避免头文件互相包含；签名与 §5.3/§5.4 一字不差。
6. 计划 §4/§7 的 `- [ ]` 复选框按 S01–S04 的既有约定**不勾选**（计划文本冻结、不回收写），完成情况以 §17 表格的实测行为准。
7. CONTEXT §2 的词条把 `stepWorld` 称作"纯函数入口"，而 §5.1 要求全部可变状态都住在 `World` 里、§5.6 又禁止热路径分配 → 实现取**原地推进 `void stepWorld(World&)`**（返回新世界会与零分配约束冲突）；`stepWorld` 这个名字/签名在本份计划里并未出现，**需裁决**的是 CONTEXT 用词（"纯"指"唯一入口 + 无外部副作用"，还是指函数式无副作用）。→ **S06 已裁决**：签名冻为 `bool stepWorld(World&, const Command*, uint32_t, uint32_t)`（原地推进 + 非法 dt 返回 false），CONTEXT 用词按"唯一入口 + 无外部副作用"理解，见 §7。

## 7. 模拟步进（S06 §5 冻结）

权威 tick 入口是 `sim/step.hpp` 的 `bool stepWorld(World&, const Command*, uint32_t commandCount, uint32_t dtMs)`：
`dtMs != 50` 时返回 `false` 且**世界不变**（校验在阶段 0 之前，禁止变长 dt）。`server/src/sim/step.cpp` 的 13 个阶段
与 S06 §5.1 逐条同序，阶段只允许在末尾追加：

| # | 阶段 | 状态 |
| --- | --- | --- |
| 0 | 头部：`++tick`、`timeMs += dtMs`、清事件缓冲与 `eventCursor` | 已实现 |
| 1 | `applyCommands`（按玩家 `EntityId` 升序，见 §7.1） | 已实现 |
| 2 | `collectPlayerIds`（升序、跳过 `idle`，写进调用方栈数组，不分配） | 已实现 |
| 3 | `buildSpatialGrid` | 复用 S05 |
| 4 / 5 | `updateAiIntents` / `applyAiIntents` | 已实现（S09，`ai/sheep_brain.cpp`；两趟意图表按 §9 冻结签名） |
| 6 | `applyKnockback` | 已实现（S09，`combat/knockback.cpp`；S06 的占位签名补上 `dtMs`，与 v1 `sim.ts:71` 同序） |
| 7 | 逐实体 `integrateState(dtMs / 1000.0)` + `aliveMs += dtMs` | 已实现（救援夹取见 §7.5 第 3 条） |
| 8 | `collideStatic`（谷仓推离 → 栅栏夹取，见 §7.2） | 已实现 |
| 9 | 重建网格 + `separateEntities`，每趟分离后重跑 `collideStatic` | 已实现（1 趟） |
| 10 | `resolveCombat` | 已实现（S08，`combat/resolve.cpp`；签名不变） |
| 11 | `resolveSheepAttacks` / `resolveEliteFire` / `advanceProjectiles` / `updateKings` | 已实现（S09：前三者在 `ai/sheep_attack.cpp`（占位签名补上 `playerIds`/`playerCount`），`updateKings` 在 `ai/king_phases.cpp`） |
| 12 | `updateWorldStats`（`stats.aliveSheep`） | 复用 S05 |
| 13 | `recordPoseHistory` | S05 §5.3 的"每 tick 末尾"，追加在末尾（见 §7.5 第 2 条） |

### 7.1 命令与玩家游标（§5.2）

`Command` 是**内存侧**命令，字段顺序 = S03 §5.2 的线上载荷顺序：
`{moveX, moveY, yaw, pitch, buttons, switchTo, seq, clientTick}`；线上 i8 轴除 127、u16 角度单位过 `radiansFromUnits`
才是这里的样子（状态与对拍一律 `double` 弧度）。`commands[k]` 属于**第 k 个升序玩家实体**（游标包含 `idle` 玩家，
否则后面的玩家会串位、拿到别人的命令），命令不够的玩家走 §5.2 的"缺命令 → 速度归零、位置不动"分支；
`collectPlayerIds` 另给下游一份**跳过 `idle`** 的升序列表 —— S08 §5 的"命令游标与阶段 1 一致"按此实现。

`applyCommandToState` 是 S06 §5.2 代码块的逐字落地（运算顺序禁止改写）：`yaw`/`pitch` 先写进状态，
方向向量只经 `quantizeAngle` + `sinUnits`/`cosUnits`（本份不新建任何角度表、不出现超越函数），
`magSq > 1.0` 才归一化，最后 `vel = 方向 × 速度`，`vel.y` 恒 0。

### 7.2 静态碰撞与分离（§5.5）

`collideStatic(state, arena, radius)`：**先**谷仓推离（`pos.y >= 5` 跳过；半径外扩后的 AABB 内部才处理，按
`min(pushLeft, pushRight) <= min(pushBack, pushForward)` 选 x 面或 z 面，并清零该轴速度），**后**边界夹取
（`limit = halfSize - thickness / 2 - radius = 39.35`，x、z 各自夹取并清零该轴速度）。

`separateEntities(world)`：单趟，遍历顺序**逐字对齐 v1 `resolveEntitySeparation`**——按格升序 → 格内实体升序
→ 先同格 `j > i`，再该实体的**东/北/东北/西北**四个邻格（每个无序对恰好处理一次），
预筛 `(2 × 0.5)^2 = 1.0`，重叠时先把距离归一化（`inverse = 1 / distance`，`nx = dx * inverse`，`nz = dz * inverse`）
再双方各推 `(minDistance - distance) / 2`（半径按 `kind` 取 §5.4 表，`distance < 1e-6` 时按 `(+1, 0)` 推）。
**次序与归一化形式都是逐位契约**：先 `dx / d` 还是 `dx * (1 / d)` 可能差 1 ULP，配对次序改变则浮点累加次序改变——
本批由 `sheep-grunt-ai-600t`（t269 的 1 ULP 位置差）与 `sheep-king-phases-900t`（t438）抓到，
见 §6.4 与 `docs/evidence/fixtures/README.md` §6。**推离总量守恒**：一次配对只搬动这两个实体，且位移等大反向。
投射物不入网格（S05 §6.4），所以分离只作用于玩家/羊/掉落物。

### 7.3 `localStep` 契约（§5.6，客户端预测复用）

`LocalStepResult localStep(World&, const Command*, uint32_t commandCount, uint32_t dtMs, EntityId)`：只推进一个玩家
一个 tick，等价于权威 tick 的子集"命令应用 → 积分 → 静态碰撞"，只消费 `commands[0]`；不读 `ai`/`spawn` 流、
不写事件池、不触碰其他实体与统计量（**不记姿态环**）；位姿写回实体并推进 `tick` / `timeMs`。
`dtMs != 50`、命令缓冲为空或 id 不是活动玩家 → `{isOk=false, 当前 tick, 当前 timeMs}` 且世界不变。
一致性由用例钉住：同一初始世界 + 同一命令序列下，240 tick 的 `pos.x/y/z` 与 `yaw` 在 `localStep` 与 `stepWorld`
之间 `bit_cast<uint64_t>` 全等（`step_local_step_equals_authority`）。

### 7.4 玩家与场地常量（§5.4）

`server/src/config/player.hpp` 集中玩家/实体/按钮位域/分离参数/固定步长；场地形状（80m、栅栏 3 × 0.5、
谷仓 [-4,4] × [0,5] × [-4,4]、4 个出生点）的**唯一真值仍在 `sim/arena.hpp`**（S05），
`config::kArenaConfig` 与 `config::kKindRadiusM` 只引用它并用 `static_assert` 锚定。

### 7.5 计划文本纠正与已声明偏差（S06）

1. §3 要求 `config/player.hpp` 抄 v1 `arena.ts`，但 S05 的 `sim/arena.hpp` 已是该表的唯一来源 → 本份**不复制数值**，只引用 + `static_assert` 锚点（两处真值迟早漂移，跨语言对拍时是致命的）。

> 收口：按实现修正 —— `config/player.hpp` 只引用 `sim/arena.hpp` 并用 `static_assert` 锚定，不复制数值；依据：`server/src/config/player.hpp:3/9/38/82-104/108-117`。
2. §5.1 的阶段表没列 S05 §5.3 的"每 tick 末尾 `recordPoseHistory`"；不记的话 S11 的回滚命中永远拿不到历史 → 作为第 13 步**追加在末尾**（0–12 的顺序一字不差）。

> 收口：按实现修正 —— `recordPoseHistory` 已作为第 13 步追加在末尾，0–12 顺序未动；依据：`server/src/sim/step.cpp:138-139`、`server/src/sim/world.cpp:61`。
3. §5.1 阶段 7 末尾的"对正在救援的玩家 `clampHorizontalSpeed(1.5)`"需要救援状态机，而救援态由 S08 定义（S03 §5.4 的 `kindFlags` 只有 `downed` 位，没有"正在救援"）→ 本份只落地 `clampHorizontalSpeed` 本身并有用例覆盖，调用点等 S08 接入。

> 收口：见 §10.2-1 —— 调用点已由 S09 补齐（按住交互 + 2.0m 内有倒地队友 → 限速 1.5 m/s，与 v1 `sim.ts:109-115` 同序）；依据：`server/src/sim/step.cpp:62-65`、用例 `server/tests/step_test.cpp:187`（`step_clamps_reviver_speed_when_holding_interact`）。
4. §5.5 的谷仓推离没写速度语义，但 §6 第 5 条要求 400 tick 后 `vel.z == 0` → 推离时清零该轴速度（与边界夹取同一语义）。

> 收口：按实现修正 —— 谷仓推离时把该轴速度清零；依据：`server/src/sim/collision.cpp:10/30/46/49`。
5. §5.6 的 `struct LocalStepResult { bool ok; ... }` 与工程约定 §6 的布尔前缀规则冲突 → 字段名取 `isOk`（与 S05 的 `SpawnResult::isOk` 一致）。

> 收口：按实现修正 —— 字段名就是 `isOk`；依据：`server/src/sim/local_step.hpp:13`、赋值 `server/src/sim/local_step.cpp:21`。
6. §6 第 4/6 条的"`pos.z == 4.5` / 间距 `== 0.8`"只有一部分能逐位成立：实测步行 20 tick 与 `yaw = 90°` 的 `pos.x` 恰好是 `4.5`，冲刺 20 tick 累加到 `6.3000000000000025`、分离后间距 `0.80000000000000071` → 这两条用 `1e-12` 容差断言并把实测值打成证据行（`stepSprintZ=` / `stepSeparation=`）。运算顺序按 §5.2 逐字复刻，不做"凑整"优化。

> 收口：按实现修正 —— 两条 1e-12 容差断言 + 实测证据行都在用例里；依据：`server/tests/step_test.cpp:112`（`pos.z ≈ 6.3`）、`:282`（间距 `0.8`）、证据行 `:111`（`stepSprintZ=`）与 `:281`（`stepSeparation=`）。
7. §5.1 阶段 1 的"按玩家 EntityId 升序"与阶段 2 的"跳过 `idle`"并列时，命令游标归属易误读 → 阶段 1 的游标**包含 `idle` 玩家**，阶段 2 才过滤（见 §7.1）。

> 收口：按实现修正 —— 阶段 1 的游标对全部玩家（含 idle）自增，阶段 2 才跳过 idle；依据：`server/src/sim/step.cpp:44-49`（`applyCommands` 只筛 `kind`）、`:71-79`（`collectPlayerIds` 加 `entity.idle` 过滤）、注释 `:100`。
8. **待裁决**：S10 §5 的草图写 `stepWorld(world, commands, 50)`（3 参），与 S06 §9 冻结的 4 参签名不一致 → 本份以 S06 §9 为准（`commandCount` 显式传入，`applyCommands` 才拿得到"缺命令"分支）。需要回写 S10 那行文字。

> 收口：见 §19.5 B3 —— 以 S06 §9 的 4 参签名为准（`commandCount` 显式传入），S10 那行文字已回写；依据：§19.5 B3、`server/src/sim/step.cpp:88` 的 `stepWorld(World&, const Command*, uint32_t, uint32_t)`。
9. §5.1 的 13 个空实现阶段签名一次冻结，能查到下游冻结的就逐字照抄：`updateAiIntents`（`(World&, uint32_t dtMs, const EntityId*, uint32_t, const SpatialGrid&)`）与 `applyAiIntents` 按 S09 §9，`resolveCombat` 按 S08 §9（`CombatContext*` 前置声明），`int resolveSheepAttacks(World&, const EntityId*, uint32_t)` / `int advanceProjectiles(World&, uint32_t dtMs, ...)` / `int updateKing(World&, Entity&, uint32_t dtMs)` 按 S09 §9（返回值 = 落地条数，本份恒 0）。S09 §9 只钉住 `int resolveEliteFire(...)` 与 `advanceProjectiles` 的前缀，本份就**只实现被钉住的部分**（`resolveEliteFire(World&)`、`advanceProjectiles(World&, uint32_t)`），不替下游猜参数。

> 收口：按实现修正 —— 13 个阶段签名一次冻结，下游参数按各自 §9 补齐；依据：`server/src/sim/step.hpp:35-45`、`server/src/sim/step.cpp:82-86/127-133`。
10. 阶段 11 的 `updateKing(World&, Entity&, uint32_t)` 需要一个羊王实体，而羊王由 S09 创建 → 本份冻结签名但**不设调用点**（其余四个阶段都按冻结签名调用）。

> 收口：按实现修正 —— 羊王由 S09 创建后调用点已到位：`updateKings` 遍历存活羊王逐个走冻结签名；依据：`server/src/sim/step.cpp:127-133`、`server/src/ai/king_phases.cpp:86-87`。
11. §5.1 的阶段 7/8 没限定实体种类（只有阶段 2 明写「跳过 `idle`」）→ 本份让**全部活动实体**走积分与静态碰撞（投射物/掉落物的半径也在 §5.4 表里）；这带来一个 spec 未定义的行为：飞出场地或谷仓的投射物会被夹到边界而不是飞出去，若 S08/S09 要求「出界即回收」，需要在 S08/S09 里覆盖本行为（**需裁决**）。

> 收口：见 §19.5 B5 —— 投射物不参与静态碰撞（与 v1 一致、也不入网格），出界/进谷仓的回收由阶段 11 的 `advanceProjectiles` 负责；依据：§19.5 B5、`server/src/sim/step.cpp:27-33`、`server/src/ai/sheep_attack.cpp:181-185`。
12. §3 写"（注册进 `main_test.cpp`）"，但 S01 起 `ac_tests` 用 `tests/*.cpp` 的 `CONFIGURE_DEPENDS` glob、`main()` 只在 `main_test.cpp`（§1、§4.2 第 2 条）→ 本份照旧只新增 `server/tests/step_test.cpp`，不改任何清单、也不 `#include` 进 `main_test.cpp`。

> 收口：按实现修正 —— 只新增 `server/tests/step_test.cpp`，清单靠 CMake glob（`CONFIGURE_DEPENDS`），未改任何清单、也未 `#include` 进 `main_test.cpp`；依据：`server/CMakeLists.txt:63`。
13. 计划 §4/§7 的 `- [ ]` 复选框同样**不勾选**（S01–S05 既有约定），完成情况以 §17 表格的实测行为准。

> 收口：按实现修正 —— S06 的 `- [ ]` 至今未勾选，完成状态以 §17 实测为准；依据：`docs/plans-v2/server/S06-模拟内核玩家移动与碰撞.md:34-40/135-138` 仍全为 `- [ ]`。

## 8. 跨语言对拍（S07 §5 冻结）

对拍向量的唯一真值是**冻结的 v1 实现**（`D:\projects\tmp\angry-chen-bak`，**全程只读**）：`tools/export-fixtures.mjs` 在可写派生副本（默认 `D:\projects\tmp\angry-chen-fixture`，缺失时从只读源复制、排除 `node_modules`/`.git`）上把 v1 的 `Math.sin/cos/atan2/asin` 换成 `docs/evidence/fixtures/trig-table.json` 的共享整数表，导出**对拍向量**——种子 + 初态 `setup` + 命令脚本 `script` + `configHash` + 少量**关键帧**（全量投影）+ **逐帧哈希链**（每 tick 全量投影的 FNV-1a-64，盘上 8 B/tick）+ 快照组；`server/tests/fixture_io.cpp` + `fixture_test.cpp` **重算**同一命令脚本、走同一 tick 循环逐位复现，**首个**差异以 `DIFF <fixture> tick=<n> field=<path> expected=<hex> actual=<hex>` 报出。口径与体积门的裁决见 §8.5；清单/初态表/判读流程在 [`docs/evidence/fixtures/README.md`](../docs/evidence/fixtures/README.md)。

| 命令（工作目录 = 仓库根） | 作用 |
| --- | --- |
| `node tools/export-fixtures.mjs` | 写盘（自动派生副本；`--root`/`--out` 可覆盖） |
| `node tools/export-fixtures.mjs --check` | 幂等校验：与盘上逐字节比较，不写盘 |
| `node tools/export-fixtures.mjs --list` | 清单：`name bytes sha256`，并打印 `configHash` 覆盖组与体积门 |
| `server/build/ac_tests.exe --filter=fixture` | C++ 侧逐 tick 逐字段逐位复现（S07 §6） |

清单、世界初态约定、再生成与判读流程、以及尚未交付场景的所有者表都在 [`docs/evidence/fixtures/README.md`](../docs/evidence/fixtures/README.md)。

### 8.1 覆盖范围与链序冲突（**已裁决**：见 §8.5）

§5.3 列了 14 个场景，其中 10 个（连射/霰弹/倒地救援、四种羊形 AI、羊王、波次导演、快照 round-trip、三流归属）依赖 **S08/S09/S12** 才存在的能力；§5.6 的 `configHash` 还覆盖「武器表与散布常量、战斗常数、羊形参数/AI 参数/状态转移表/命中盒、波次规则」这些 C++ 侧此刻并不存在的常量表 → 任何 14 场景的 `configHash` 都不可能通过。本份只交付**移动类 4 份**（§5.3 前 4 行）与完整管线（导出脚本、schema 读取、`configHash` 重算、逐位比较、DIFF 报告、自检），其余 10 份随各自拥有其行为的计划一起导出：**导出时刻就有消费者，才能验证一份向量到底在测什么**，避免把没人验证过的语义猜测冻成真值。→ **已裁决（§8.5）**：S08/S09/S12 的能力都已就位，14 份全部交付。

### 8.2 实测（`--filter=fixture` = 6/6）

- 4 份向量（`still-60t` 60 tick、`straight-line-240t` 240 tick、`barn-collision-400t` 400 tick、`fence-bounds-400t` 400 tick）**逐 tick 逐字段逐位一致**：1100 tick × 4 实体 × 9 字段 + 事件条数 + `rngState` 三流；`configHash = 41ffb3e9` 两侧相同。
- 自检（§6 DoD）：把最后一个 tick 的 `entities[0].pos.z` 改动 1 ULP → 报出 `DIFF fence-bounds-400t tick=400 field=entities[0].pos.z expected=0x4043acccccccccce actual=0x4043accccccccccd`；改 `configHash` → 报出 `field=configHash` 且 `comparedTicks=0`（**不跑 tick**）。
- 移动类向量的事件恒 0、三流抽取次数恒 0、`flags` 恒 0 → 与 S06 的"纯移动"内核语义一致（也说明这批向量没有偷偷消费 RNG）。

### 8.3 计划文本纠正与已声明偏差（S07，十五条）

1. 场景数 14 → 4（见 8.1，**需裁决**）；`--filter=fixture` 相应是 `TESTS 6/6`（4 份向量 + 2 条自检）而不是 §6 的 14/14。
2. §5.1 的示例把 `expected` 写成单对象，但 §5.4 要求"每个 tick 都必须有期望投影，禁止抽样跳过" → 本份把它放进每个 tick 项里（`ticks[i].expected.{entities,events,rngState}`），字段与含义不变；**ADR-010 §6 的 schema 描述需要回写**（ADR 文件与客户端链并行维护，本份不直接改）。
3. §5.1 的 `commands[]` 比 v1 `Command` 多一个 `id`：v1 用**槽位**语义（第 k 条命令给升序第 k 名玩家），写盘时记录 id 供 C++ 侧校验槽位映射。
4. 事件只比较**条数**：C++ 的 `World::Event` 目前只有 S05 冻结的条目头（`eventId`/`type`），载荷由 S08/S09 追加；本批向量 events 恒 0（条数比较等价于全等），载荷比较随 S08/S09 补齐。
5. `flags` 位表：C++ 侧（`fixture_io.hpp` 的 `kFlag*`）今天只有 bit5 `idle` 有来源（`entity.idle`）；导出侧（`export-fixtures.mjs` 的 `FLAGS`）按 v1 语义映射 bit0 `downed`/bit1 `rageMode`/bit2 `reloading`/bit5 `idle`，bit3 `charging`/bit4 `fading` 只出现在 v1 的快照位表（`net.ts`）→ 本批 `flags` 恒 0，各位的映射随 S08/S09/S12 补齐。
6. C++ 的生成走显式 `SpawnParams.hp/armor`（S05 §5.2），v1 的 `spawnEntity` 则从 `entity.baseStats[kind]` 取 → 对拍用例显式传 `kKindBaseStats`。这条差异本身是真实的跨语言语义差：**S08 起的每条生成路径都必须显式给基础属性**，否则初态就不一致（第一 tick 就会以 `entities[i].hp expected=100 actual=0` 失败）。
7. `config/player.hpp` 追加 `kMoveAxisLimit`/`kPitchLimitRad`/`kKindBaseStats`（§5.6 的 hash 要覆盖输入域与四类基础属性；羊形/投射物/掉落物的 hp/armor 抄 v1 `entity.ts`，S09 若另有数值须先改契约）。
8. `sim/arena.hpp` 第 10 个生成点的 z 由 `0.0` 改为 `-0.0`：v1 的字面量是 `{ x: -38, z: -0 }`，而 §5.4 规定 `-0.0` 与 `0.0` **不等** → `configHash`（`%.17g` 文本）会区分两者。**这是对拍机制抓到的第一处真实漂移**（此前只被 `== 0.0` 的数值断言掩盖）；**S05 §5.4 的表需要回写**（计划文本冻结、不回收写，本份只改代码并把纠正记在这里）。
9. 体积门冲突（**需裁决**）：§5.5/ADR-010 的体积门是"14 份 < 2 MB"，但按 §5.1 冻结的"每 tick 全量投影 + `%.17g`"写法，4 份移动向量已占 1 446 500 B（69%）。更麻烦的是 §6 的取证命令 `Get-ChildItem docs/evidence/fixtures -Recurse -File | Measure-Object Length -Sum` 是**目录口径**：实测 2 163 463 B（含 S02 的 `trig-table.json` 709 640 B 与本目录 `README.md`），即今天就已经超门限 66 311 B——而它数的对象（目录内所有文件）与 §5.5 说的"14 份 fixture"并不是一回事。要么把浮点格式放宽为最短往返表示（仍无损，但不再是 §5.1 的冻结格式），要么按里程碑分档抬高门限，或把口径从"目录内所有文件"改回"对拍向量文件"。
10. `--filter=fixture` 的汇总行：§5.4 的示例写作 `fixtures: N/14 passed, 1 failed`，本份按仓库冻结的输出契约交回框架自己的 `TESTS p/t`（`tiny_test.hpp`）+ 每用例一行 `fixture <name> ticks=<n> ...`——不另写一个只有这个测试文件才认识的汇总格式。
11. §4 写"注册进 `main_test.cpp`"：S01 起 `ac_tests` 用 `tests/*.cpp` 的 `CONFIGURE_DEPENDS` glob、`main()` 只在 `main_test.cpp` → 本份照旧只新增 `tests/fixture_io.{hpp,cpp}` 与 `tests/fixture_test.cpp`，不改任何清单；向量目录由新宏 `AC_EVIDENCE_FIXTURE_DIR` 注入（直编兜底回退到仓库根相对路径）。
12. 比较器在被冻结字段之外还查 4 个内部不变量：`commands[i].id`（校验槽位映射）、`entities.count`、`world.tick`、`world.timeMs`。它们失败时 `field=` 会是 schema 之外的路径——这是**刻意的**（§5.1 冻结的是字段与比较顺序，没有禁止多查），但确实是 §5.1 之外的额外形状。
13. §5.2 的"计数包装 + 重放推导"本批**没有被任何向量执行**：移动路径零 RNG 抽取（4 份都是 `draws=ai:0,spawn:0,fx:0`），首个真实消费者是 S08/S09 把 spawn/fx 流拉进来的场景。今天验证到的是"初值派生 + 每 tick 读 `World::rng.<stream>.a`"这一层（`mulberry32` 的抽取序列本身由 S02 的 `rng_*` 用例覆盖）。
14. §4 的"用共享整数表替换 v1 的 `Math.sin/cos/atan2/asin`"实现为**进程内替换**（`patchMath`，在 import v1 之前打补丁），不往任何磁盘写补丁 → §7 的"补丁只打在可写派生副本上"以更强的形式成立（两侧磁盘都不动）。副作用是替换面覆盖 v1 的全部调用点（不止移动路径），这正是对拍要的：C++ 侧同样只走整数表。
15. 导出脚本的基线纪律做成可判定：默认拒绝 `--root` 指向只读源；启动时逐文件比对派生副本与只读源（`packages/shared/src`，不一致直接失败，除非显式 `--allow-patched-copy`）；结束时比对只读源的 (文件数, 总字节, 最新 mtime) 指纹，被写入即报错；`--list` 缺文件由"打印 missing"改为**失败**；体积门移到写盘**之前**（门失败时不留下超限生成物）；CRC32C 与角度表常量改为 import `tools/lib/trig-table.mjs` 的唯一实现。

### 8.4 本次回写：战斗类 3 份向量交付（4 → 7 份，`--filter=fixture` = 9/9）

- **新交付**：`rifle-burst-hit-120t`（206 114 B）、`shotgun-spread-60t`（85 188 B）、`downed-revive-140t`（212 927 B）；清单 / SHA256 / 命令流见 `docs/evidence/fixtures/README.md` §1，`configHash = 19a978ea` 未变。
- **驱动扩展**（`tools/export-fixtures.mjs`）：场景可带 `setup(world)` 建世界初态（生成羊群、覆盖玩家初态）；命令槽位只发给**玩家**（羊群不再占用槽位）；新增 `--only <name[,name]>` 只渲染子集（体积门按本次选中的批次判定）。C++ 侧同一张表在 `fixture_test.cpp::applyScenarioSetup`，生成原语复用 `waves::spawnSheepAt`（与 v1 `ai/director.ts` 的 `spawnEntity`+`applySheepKind`+`graze` 同形）。
- **两处 schema 加宽（都不放松比较）**：① `entities[].hp` 由整数改 **double**——v1 的护甲吸收会写出 `96.8`，整数读取器会拒绝整份向量；比较改走 `diff.doubleField`（逐位，比原来的整数截断更严，既有 4 份的整数 hp 逐字节不变）。② `flags` 补 bit0 `downed` / bit1 `rageMode` / bit2 `reloading`：`entityFlagsOf(entity, world.timeMs)`，bit3/bit4 两侧都不产出。
- **RNG 覆盖收口**：`rifle-burst-hit-120t` 放了一只 35m 视野外的吃草羊（每 2500ms 抽 2 次 `ai` 流）→ 实测 `draws=ai:6,spawn:0,fx:0`，§8.3-13 记的"§5.2 的计数包装 + 重放推导没有被任何向量执行"到此结束；`spawn`/`fx` 仍为 0，原因见 `docs/evidence/fixtures/README.md` §5 的 `rng-streams-600t` 行。
- **仍未交付的 7 份卡在冻结的体积门，不是能力缺口**：C++ 侧的羊形 AI / 冲锋 / 问号弹 / 羊王三阶段 / 波次导演 / 倒地救援都已就位（`--filter=ai` 36/36、`--filter=waves` 16/16）。已交付 7 份 = 1 950 729 B，余量 146 423 B；实测记录长度 950.2 B/tick ⇒ **最小**的剩余场景（`sheep-ram-charge-300t`：300 tick × 5 实体 + 空命令）≈285 051 B 已超余量。另有两处非体积卡点：`wave-director-1to5-1200t` 需要把导演接进 tick 循环（OQ-11），`snapshot-roundtrip-240t` 需要冻结 schema 里不存在的快照字段组。逐条见 `docs/evidence/fixtures/README.md` §5（**需裁决**：§5.5 / ADR-010 §8 的体积门）。→ **已在 §8.5 裁决**：体积门改为「单份 ≤ 64 KB、单批 ≤ 512 KB」（旧 2 MB 门作废），两处非体积卡点（OQ-11 的导演驱动约定、快照字段组）也一并落地。

### 8.5 本次回写：对拍向量口径（14 份全交付，`--filter=fixture` = 19/19）

- **口径变更（ADR-010 §8）**：fixture 不再存「每 tick 全量投影」，改存「怎么跑」——种子 + 初态 `setup`（玩家覆盖项 + 羊形同形表）+ 命令脚本 `script`（按 tick 的 RLE，只记录实际发出的玩家命令）+ `configHash` + **关键帧**（少数 tick 的全量投影）+ **逐帧哈希链**（每 tick 全量投影算 FNV-1a-64 再串链，盘上 8 B/tick）+ **快照组**（`encodeHash` 对量化后的 15 字节记录块、`decodeHash` 对解码后字段投影）。两侧都**重算**同一份 `%.17g` 投影文本再逐位比较，所以逐位强度不降；事件同时从「只比条数」升级为逐字段（`x`/`y`/`z`/`value`）。**唯一损失**：非关键帧只留 8 字节摘要，字段级定位要重跑调试出口（`--trace-text` 与 `AC_FIXTURE_PTEXT`）。
- **体积门**：单份 ≤ 65 536 B、单批 14 份 ≤ 524 288 B；旧「14 份 < 2 MB」**作废**（旧口径 ~950 B/tick，14 份必然 > 6 MB）。实测 **272 291 B / 最大单份 56 505 B**（`wave-director-1to5-1200t`）；`--check` 打印 `check ok：14/14 与盘上逐字节一致`。
- **全 14 份交付**：4 份移动类 + 3 份战斗类（§8.4）+ 7 份新向量（`sheep-grunt-ai-600t`、`sheep-ram-charge-300t`、`sheep-elite-bolt-300t`、`sheep-king-phases-900t`、`wave-director-1to5-1200t`、`snapshot-roundtrip-240t`、`rng-streams-600t`）。用例名 `fixture_*` 与文件名不重名；`--filter=fixture` 19/19 = 14 场景 + `fixture_fnv_self_test` + 4 个反例自检（改投影/改脚本/改链节点/改 `configHash`）。
- **两处前置约定落地**：① `snapshot-roundtrip-240t` 冻结了快照字段组（`records`/`encodeHash`/`decodeHash`，tick 1/60/120/180/240）；② `wave-director-1to5-1200t` 冻结「外部每 tick 驱动导演」——`DirectorState` 在 `stepWorld` **之外**，两侧循环都是 `stepWorld(...)` → `updateDirector(...)`（首帧前先 `planWave`），`director.startWave = 1`（S09 §5.4 / S10 §5.7 的回写）。
- **本批向量抓到并修掉的 C++ 实现缺陷（4 处，全部改实现，不动期望值）**：
  1. `resetFlockNeighbors` 没恢复 `FlockNeighbors::capacity`（被 `resetWorld` 的 memset 清零）→ 邻居列表恒空、羊群聚集完全失效（`server/src/ai/sheep_state.hpp`）。
  2. 空间网格格边长 4 m / 20×20，v1 是 `createSpatialGrid(SHEEP_AI.neighborRadiusM)` = **3 m / 27×27** → 分离配对次序不同，位置差 ~1e-3（`server/src/sim/spatial_grid.hpp`，见 §6.4）。
  3. 分离遍历按「格对」分组、归一化用 `dx / d`，v1 是「按实体 a：同格 `j>i` → 东/北/东北/西北」且先取 `1/d` 再乘 → 1 ULP 级位置差（`server/src/sim/collision.cpp`，见 §7.2）。
  4. 快照哈希从 `kSnapshotHeadBytes`（22 B，到 `baselineTick` 为止）起算，漏了 1 字节记录数 → 记录块整体错位（`server/tests/fixture_test.cpp`；报文格式本身未动）。
- **仍存在的能力缺口（已记入 `docs/evidence/fixtures/README.md` §6，体积不再是理由）**：`wave-director-1to5-1200t` 1200 tick 内只走到 **wave 1**（预算 18/18）；`sheep-elite-bolt-300t` 的问号弹只在 ≤ ~21 m 命中（v1 `advanceProjectiles` 把 `aliveMs` 加两次，属冻结语义，按原样记录）；`rng-streams-600t` 的 `fx` 流抽取次数为 0。

> 收口（B 部分 B2 收尾）：本节「事件逐字段（`x`/`y`/`z`/`value`）」的字段集现在**多一项** —— 带种类的模拟事件（目前只有 `sheepKilled`）在投影文本行尾追加 `,kind`、在 `keyframes[].events[]` 里追加 `"kind"`（值 = S03 §5.4 的羊种类枚举 / S08），14 份向量已按此**重导**（5 份 `hashChain` 变化、合计仍是 272 291 B，`--check` 14/14、全量 `TESTS 502/502`）。口径、实现位置与实测见 §11 第 11 条的 B2 收尾段与 `docs/evidence/fixtures/README.md` §7.2。

## 9. 战斗（S08 §5 冻结）

- 配置：`config/weapons.hpp`（三把枪整表 + 散布/后坐/弹道标量）、`config/combat.hpp`（命中部位、伤害与护甲吸收、怒气、救援、羊命中盒）。`configHashText` 自本批起多出七组（`weapons` / `weapon.rules` / `shot` / `damage` / `rage` / `revive` / `sheepHit`），C++ 与导出脚本逐字节一致，4 份向量已按新哈希重新导出。
- 武器状态机：`combat/weapon.{hpp,cpp}` 逐行照 v1 `combat/weapon.ts`（弹匣/备弹/换弹/切枪/首次射击间隔）；`isAuto` 对应 v1 的 `auto`（`auto` 是 C++ 关键字，仅此一处改名）。
- 弹道：`combat/raycast.{hpp,cpp}` + `combat/resolve.cpp` 的 `traceRay` 与 v1 同序（谷仓 AABB → 升序 `activeIds` → 玩家按 `poseHistory.found` 回滚、羊按局部盒），角度只走 ADR-009 整数表；slab 用显式状态结构，不再有 v1 的模块级全局。
- 结算：`resolveCombat` 四阶段（全实体 `updateWeapon` → 命令游标：切枪/换弹/怒气/开火 → 全实体 `updateRage` → `updateRevives`）；命中写 6 类事件，载荷是帧内米制坐标 + 伤害和；`eventId` 仍留 0（S12 分配）。
- 布局：`Entity` 96 → 232 B、`Event` 48 B、`World` 265 352 B（§6.1 表已同步）；战斗热路径零堆分配、不读 `rng.fx`。
- 证据：`--filter=combat` 45/45、`--filter=fixture` 6/6、全量 `TESTS 207/207`、`ctest` 1/1、1000 tick 射击 0 次分配。

### 9.1 计划文本纠正与已声明偏差（S08）

1. §5.2 把俯仰上限与输入域并列写 `kPitchLimitRad = 1.5533`：v1 `combat/resolve.ts:47` 的 `PITCH_LIMIT_RAD = 1.5533` 是**结算侧夹取**，输入域仍是 `Math.PI/2` → 本份取 `config::kAimPitchLimitRad = 1.5533`，输入夹取沿用 S06 的 `kPitchLimitRad`。
2. §6 的 `--filter=fixture` 写 14/14：S07 §8.3 已裁为 4 份向量（S08 后 6/6 = 4 向量 + 2 自检）。§5.7 的 3 份战斗向量（`rifle-burst-hit-120t` / `shotgun-spread-60t` / `downed-revive-140t`）需要「会移动的羊」→ 依赖 S09 的 AI 意图，**改挂 S09**（`docs/evidence/fixtures/README.md` 归属列已改）。
3. §5.1 的 `WeaponDef.auto` 在 C++ 里是 `isAuto`（`auto` 是关键字），字段序与语义不变。
4. `Event` 32 → 48 B、`Entity` 96 → 232 B → §6.1 的容量界从 `<128 KiB` 抬到 `<288 KiB`。
5. `SpawnParams.hp/armor` 是 double，且 `maxHp` 取 **kind 基础值**（v1 `world.ts:231`），只有 `hp` 被参数覆盖；3 参便捷重载自本批起按 v1 填 `hp/armor`（此前留 0，会让救援/怒气用例拿到 0 血实体）。
6. 玩家胶囊上「头部」只有顶端半球能达成（线段顶 1.3 + 半径 0.4 = 1.7，头部阈值 0.85×1.7 = 1.445）→ 用例改为瞄 1.55 打端盖，修正了「平射即爆头」的写法。
7. §5.6 的事件载荷用帧内米制坐标（与 v1 `sim/events.ts` 一致），不是量化后的线上坐标。

### 9.2 两轴评审的发现与处置（S08，Standards + Spec 并行评审）

**本次已修**：`Event`/`Entity` 尺寸与 `configHash` 换新导致的历史叙述 —— §6.2 第 5 条与 §6.1 行内仍写「`Entity` 96 字节 / `hp`·`maxHp`·`armor` 各 4 / `maxHp = hp`」「`Event` 只固定条目头」，均以本节的 232/48 B 与 §12 证据行为准（历史行不回收改写）。

**已声明但未做（已知缺口，登记在案，不隐藏）**：
1. **救援者限速未接**（计划 §5.7 的 `kReviverMaxSpeed = 1.5`）：v1 `sim.ts:109-115` 在阶段 1 对「按住 interact 且附近有倒地队友」的救援者调 `clampHorizontalSpeed(1.5)`；本份只在 `resolve.cpp` 判定里**排除**速度 > 1.5 的救援者，`step.cpp` 的 `applyCommands` 没有这个 clamp → 边走边按交互救不起人（与 v1 不一致）。README §7.5-3 的原计划就是「调用点等 S08 接入」，本批未接入，**顺延到 S09 第一件事**。→ **S09 已闭环**：`step.cpp` 阶段 1 现按 v1 `sim.ts:109-115` 调 `clampHorizontalSpeed(state, kReviveSpeedClampMps)`，用例 `step_clamps_reviver_speed_when_holding_interact` 钉住四档（限速 / 不按交互 / 队友未倒地 / 队友 3m 超距），见 §10.2。
2. **回滚通路无覆盖**（计划 §5.7 的 200ms）：`CombatContext` 在权威步进里恒为 `nullptr`（`step.cpp`），`resolve.cpp` 的回滚分支因此是死路；`combat_test.cpp` 也没有 `rewindMs = 0/100/200` 的用例。回滚的真正消费方是 S11 的回溯命中验证。
3. **§6 的三条场景只部分落地**：步枪「按住 10 tick = 6 发」无用例；霰弹「8 弹丸共 96 伤害」被弱化为 `hits ∈ [1,8]` 且 `damage ∈ [12·hits, 24·hits]`；「连射 20 发后 0.25」实测为 3 发，「每 tick −0.3°」因一步夹到 0 而不可观测（`kSpreadDecayPerSecondDeg ≥ 2` 即可过）。
4. **§6-4 的 160.5m 口径**：用例改为传 `maxDist = 4.0` 打 7.4m 目标，验的是入参上限而不是场地对角线之外的羊。
5. **§6-1 的计数**：计划写 `TESTS 26/26`，实测 `TESTS 45/45`（多出的用例是本次修的谷仓遮挡/胶囊端盖/零分配等边界）。
6. **弹丸步长与抖动盐无守卫**：`13/29/0x9e3/0x51f` 是 v1 `resolve.ts` 的内联字面量（未导出），导出脚本只能抄一份进 `shot=` 组 → v1 改这四个值对拍不会红；C++ 侧自身抄错仍被冻结的 `configHash` 拦住。用例 `combat_jitter_matches_v1_vectors` 传的是自己的字面量，不引用 `kJitterYawSalt`。
7. **判断项（未改，留待统一裁决）**：`bool downed` / `bool hit` / `bool interactHeld` 未用 `is`/`has` 前缀（工程约定 §6，S05 曾据此把 `ok` 改名 `isOk`）；`raycast.cpp` 用 `std::fabs`（ADR-010 §2 的允许项写「`abs` 用位运算实现」）；`s08` 是 `export-fixtures.mjs` 的模块级可变全局（S07 §8.3-14 曾以消除模块级全局为卖点）。

## 10. 羊群 AI 与波次导演（S09 §5 冻结）

- 配置：`config/sheep.hpp`（四羊形整表、`SHEEP_AI` 全字段、13 行状态转移表、局部常量、攻击档案）、`config/waves.hpp`（波次上限与间歇、人数缩放、每 tick 生成上限、出生点约束，以及 `waveBaseBudget`/`waveBudget`/`sheepSpeedMultiplier`/`firstWaveFor`/`isBossWave`/`kindAllowedAt`）。`configHashText` 自本批起多出七组（`sheep` / `sheep.ai` / `sheep.states` / `sheep.local` / `sheep.attack` / `waves` / `waves.scaling`），C++ 与导出脚本逐字节一致（`configHash = 19a978ea`），4 份向量已按新哈希重新导出。
- AI 模块（全部逐行照 v1 `packages/shared/src/ai/*.ts`）：`ai/steering.{hpp,cpp}`（`seek`/`arrive`/`normalize`/`separation`/`obstacleAvoid`）、`ai/flocking.{hpp,cpp}`（按 `(distanceSq, EntityId)` 有界插入的 12 邻居 + 分离/对齐/凝聚加权 + `0.5` 混合比）、`ai/targeting.{hpp,cpp}`（8 槽仇恨、每 tick `×0.98`、命中 `+20` 无上限、遮挡可见性、`score = aggro + 1/(1+d)` 与 `×1.5` 换目标阈值）、`ai/sheep_brain.{hpp,cpp}`（13 态转移表、四羊形行为分支、`updateAiIntents`/`applyAiIntents` 两趟结构）、`ai/sheep_attack.{hpp,cpp}`（撕咬 1.4+0.5+0.4、冲锋 0.5+0.4+0.15、精英问号弹、投射物推进与销毁）、`ai/king_phases.{hpp,cpp}`（`>0.66`/`>0.33` 三阶段 + 4 只咩咩兵召唤）。
- 波次：`waves/director.{hpp,cpp}` 逐行照 v1 `ai/director.ts`（预算平面数组按 `grunt→ram→elite→king` 的 `cursor` 消耗、每 tick ≤8 个、出生点随机起点 + 只收 ≥15m 的点且 ≤3 个、±1.5m 抖动、清波与第 10 波结算）。`DirectorState` 是外部状态（§9 冻结签名），**未**接进 `stepWorld`（见 §10.1-3）。
- 接线：`sim/step.cpp` 阶段 4/5 调 `ai::updateAiIntents`/`applyAiIntents`，阶段 11 调 `resolveEliteFire` → `advanceProjectiles` → `updateKings`；`combat/knockback.{hpp,cpp}` 的 `applyKnockback` 落在**阶段 6**（紧跟阶段 4/5 的 AI 意图之后，与 v1 `sim.ts:69-71` 同序）。阶段 1 另按 v1 `sim.ts:109-115` 补上 S08 §9.2-1 的救援者限速。`Entity` 追加 `knock{}` 与 `ai{}`，尺寸 232 → **960 B**、`World` → **1 010 824 B**。
- 证据：`--filter=ai` 31/31（只算本批：`--filter=ai_` 30/30，见 §10.1-8）、`--filter=waves` 16/16、`--filter=fixture` 6/6、全量 `TESTS 253/253`、`ctest` 1/1、600 tick × 60 羊 + 4 玩家 0 次堆分配、同种子 600 tick 两次运行逐位一致、`fx` 流零抽取。详见 §17 表格。

### 10.1 计划文本纠正与已声明偏差（S09）

1. **§5.7 的朝向写法不 wrap**：v1 的补丁把 `Math.atan2(dx, dz)` 换成 `angleUnitsFromVector` + `radiansFromUnits`（导出脚本的 `patchMath` 就是 `Math.atan2 = (y, x) => trig.radiansFromUnits(trig.angleUnitsFromVector(y, x))`，`tools/export-fixtures.mjs:268`），而 `radiansFromUnits` **不做** `wrapAngle`（只有 `dequantizeAngle` 才 wrap）。羊的 `yaw` 因此落在 `[0, 2π)`；照 §5.7 的字面（用 `dequantizeAngle`）会在 `dx < 0` 时得到负角、与 v1 的位型不同。

> 收口：按实现修正 —— 方向角走 `angleUnitsFromVector → radiansFromUnits`、**不做** `wrapAngle`，与 v1 的 `patchMath` 口径一致；依据：`server/src/ai/sheep_brain.cpp:17-19`（`yawFromDelta`）、`:297`（写 `entity.yaw`）、`server/src/ai/sheep_attack.cpp:162-163`。
2. **§5.5 的 840ms 羊王攻击冷却不存在**：v1 `kingPhases.ts:29` 导出的 `kingAttackCooldownMs` **从未被调用**（羊王撕咬走 `SHEEP_AI.attackCooldownMs = 1200`）。C++ 侧保留 `kingSpeedMultiplier`/`kingAttackCooldownMs` 作为 v1 模块面的 1:1 端口（`ai/king_phases.hpp`），但行为路径与 v1 一样**内联** `kingPhase3SpeedMultiplier`，840ms 分支不可达；用例只钉数值。

> 收口：按实现修正 —— `kingAttackCooldownMs` 只作为 v1 模块面的 1:1 端口存在，行为路径内联 `kingPhase3SpeedMultiplier`；依据：`server/src/ai/king_phases.cpp:24`（行为路径）、`:27`（840ms 端口，全仓无其他调用点）、`server/src/ai/sheep_brain.cpp:70`。
3. **导演未接 tick 循环**：§9 把 `DirectorState&` 冻结为外部状态，v1 也把它留在比赛控制器里；波次间歇与"下一波何时开"属于 S10 → 本批 `updateDirector` 只被用例调用，`stepWorld` 里没有它。连带后果：`docs/evidence/fixtures/README.md` §5 中属于 S09 的 5 份 AI 场景向量**未导出**（见下一条）。**需裁决**（已登记为 `docs/02-需求分析.md` 的 **OQ-11**）：§4 要求「接进 `step.cpp`」，§9 却把 `DirectorState` 冻结为外部状态，而 S06 §5.1 冻死的 `stepWorld(World&, const Command*, uint32_t, uint32_t)` 没有它的入口、§5.3 的 20s/5s 波间时钟也没有推进者 → 要么把 `DirectorState` 放进 `World` 并追加阶段（要动 S06/S09 的计划文本），要么由 S10 的比赛控制器在 `stepWorld` 之外持有并调用。

> 收口：见 §19.5 B2 / OQ-11 —— `DirectorState` 保持在 `stepWorld` 之外、由房间持有并驱动；依据：§19.5 B2、`docs/02-需求分析.md:257`（OQ-11 已裁决为第二方案）、`server/src/room/room.cpp:87`、`server/src/waves/director.cpp:133-180`。
4. **5 份场景向量未导出**：`docs/evidence/fixtures/README.md` §5 把 `sheep-grunt-ai-600t`/`sheep-ram-charge-300t`/`sheep-elite-bolt-300t`/`sheep-king-phases-900t`/`wave-director-1to5-1200t` 挂在 S09；本批只交付了**共享 `configHash` 覆盖**（这才是 §7 DoD 的"AI 数值与 v1 基线漂移"守卫）。要跑羊群，导出器的场景集需要新增"生成羊 + 空命令"的驱动；`wave-director-1to5-1200t` 另外依赖上一条的接线。

> 收口：见 §8.5 —— 14 份向量现已全部交付（`docs/evidence/fixtures/` 实测 14 份对拍 json + `trig-table.json`），`--filter=fixture` = `TESTS 19/19`；依据：§8.5、OQ-11（§19.5 B2）、本机实测。
5. **§7 的 grep 门禁按字面不可满足**：`Select-String` 默认**大小写不敏感**，而 `exp` 是 `constexpr` 的子串 → 该命令在 `server/src/ai`+`server/src/waves` 恒定命中 5 行（全是 `constexpr`）。等价的、可执行的门禁是 `Select-String -CaseSensitive -Pattern "unordered_map","std::sin","std::cos","atan2","asin","\bpow\b"` 与 `"\bexp\s*\("`，实测**均 0 命中**；注释里也不留 `atan2`/`asin` 字面量。

> 收口：按实现修正 —— 等价的大小写敏感门禁本轮复跑 0 命中；依据：`Select-String -CaseSensitive -Pattern "unordered_map","std::sin","std::cos","atan2","asin","\bpow\b"` 与 `"\bexp\s*\("` 扫 `server/src/ai`+`server/src/waves` → 两组均 0 命中。
6. **死羊分支不可达**：v1 `sim.ts:149` 在阶段 4 对 `state === dead` 的羊 `continue`（不进意图表），阶段 5 的"1500ms 回收"分支因此永远进不去；S08 起击杀即 `despawnEntity`，`dead` 态也到不了。C++ 逐字端口这两处（含 stage 5 的死分支），用例断言的也是"只累加 `timerMs`、不改速度、不回收"。

> 收口：按实现修正 —— 死羊分支逐字端口但不可达（S08 起击杀即 despawn）；依据：`server/src/ai/sheep_brain.cpp:88`（意图表跳过 `kDead`）、`:269/286`（应用阶段跳过）、`:290`（`deadFadeMs` 回收分支，`server/src/config/sheep.hpp` 的 `deadFadeMs`）。
7. **`--filter=fixture` 是 6/6 而不是计划写的 14/14**（与 S08 §9.1-2 同因：S07 §8.3 已把向量裁到 4 份）。

> 收口：见 §8.5 —— `--filter=fixture` 现为 `TESTS 19/19`（本节记的 6/6 是 S09 当时值，S07 §8.3 先把向量裁到 4 份、§8.5 再全量交付）；依据：§8.5、本机实测 `server/build/ac_tests.exe --filter=fixture`。
8. **`--filter=ai` 含 2 条既有污染**：`rng_ai_stream_bits`（名字里有 `ai_`）与 `fixture_tampered_hash_fails_before_ticks`（`f-ai-ls`）→ 31 = 本批 29 + 2；按 S05 §5.3-8 的遗留项**改门禁**收口：本批 29 条一律以 `ai_` 起头，`--filter=ai_` = 30 = 29 + `rng_ai_stream_bits`；两条既有用例名本身正确，故不改名。`--filter=waves` 无污染（16 = 16）。

> 收口：见 §10.2-4 —— 按「改门禁」收口：本批用例一律 `ai_` 前缀，两条既有用例名保留；依据：§10.2-4、本轮实测 `--filter=ai_` = `TESTS 30/30`、`--filter=ai` = `TESTS 36/36`（S09 当时为 30/30 与 31/31，后续批次继续追加）。
9. **实体/世界扩容**：`Entity` 232 → 960 B（+击退状态 +羊 AI 状态；§10.2-3 删掉 `ai.sheepKind` 镜像后由 968 回落）、`World` → 1 010 824 B → §6 行内尺寸已同步为 S09 值，`world_test.cpp` 的容量界改成 <1 MiB；§6.2 第 5 条的"96 字节"是 S05 的历史推导，按既有约定**不回收改写**。

> 收口：按实现修正 —— §6 行内尺寸已同步为 S09 值，容量界由用例钉住；依据：`server/README.md:211`（`Entity` 960 B、`World` 1 010 824 B）、§17 的 `worldBytes=1010824 entityBytes=960` 取证行、`server/tests/world_test.cpp` 的 `< 1 MiB` 断言。
10. **羊的默认阵营是敌对方**：v1 `world.ts` 的 `spawnEntity` 会按 kind 填 `team`（羊 = 1），S05 的 3 参便捷重载此前留 0 → 羊与玩家同队、`FRIENDLY_FIRE=false` 下**打不掉血**。本批在 `config/player.hpp` 加 `kDefaultTeamByKind` 并让 `spawnEntity` 用它（用例 `ai_spawn_teams_make_sheep_hostile` 钉住）。

> 收口：按实现修正 —— `kDefaultTeamByKind` 已由 `spawnEntity` 采用；依据：`server/src/config/player.hpp:75`、`server/src/sim/world.hpp:130`、用例 `ai_spawn_teams_make_sheep_hostile`（本轮全量跑绿）。
11. **`updateKing` 双签名**：S06 冻结的是 `int updateKing(World&, Entity&, uint32_t)`（声明在 `sim/step.hpp`），S09 §9 要求实现落在 `ai/` → 实现放 `ai/king_phases.cpp`，另有一个同名转发函数保持冻结签名可用。

> 收口：按实现修正 —— 双签名都在 `server/src/ai/king_phases.cpp`：S09 实现 + `:86-87` 的冻结签名转发，声明见 `server/src/sim/step.hpp:43`。
12. **`kSheepAttackProfile` 复用 S08 的 `WeaponDef`**（`pellets = 1`、`falloffStartM = 1e9`、`headshotMultiplier = 1`）；AI 只用它的 `damage` 字段（8/22/14/30），散布/弹匣等字段不参与羊的攻击结算（v1 同样如此）。

> 收口：按实现修正 —— `kSheepAttackProfile` 复用 `WeaponDef` 并与 `kSheep[].damage` 编译期对齐，AI 只读 `damage`；依据：`server/src/config/sheep.hpp:184/191-192`、`server/src/ai/sheep_attack.cpp:31`。
13. **`sim/` 的两处纯数据包含**：`sim/entity_table.hpp` 为承载 §9 冻结的 `Entity::knock{}` 与 `Entity::ai{}` 而包含 `combat/knockback.hpp`、`ai/sheep_state.hpp`，与 §6 开头「不引 `ai/**`」的字面冲突；两份头都不引 `sim/**`（`ai/sheep_state.hpp` 只引 `config/sheep.hpp`，`knockback.hpp` 是纯 POD），因此**无包含环**，按局部豁免处理（§6 开头已回写）。

> 收口：已回写 —— §6 开头已写明两处纯数据包含、且二者自身不引 `sim/**`（无包含环）；依据：`server/README.md:210`、`server/src/sim/entity_table.hpp:7-10`。
14. **命名按 CONTEXT / 工程约定 §6 回改**（两轴评审后）：①`questionBolt`（CONTEXT §1）—— `kBoltLifeMs`/`kBoltRadiusM`/`kBoltSpawnHeightM` → `kQuestionBolt*`、`spawnBolt` → `spawnQuestionBolt`；②布尔前缀（工程约定 §6）—— `DirectorState::finished`/`waveStartPending` → `isFinished`/`isWaveStartPending`，`DirectorTick::waveStarted`/`waveCleared`/`matchEnded` → `isWaveStart`/`isWaveClear`/`isMatchEnd`；③`kRescueSpeedClampMps` → `kReviveSpeedClampMps`（CONTEXT §1「救援 = `revive`」，S08 的旧名一并回改）。**保留**：`SHEEP_AI` 的 `eliteBoltRangeM`/`eliteBoltCooldownMs`/`boltSpeedMps` 是 §5.2 冻结的 v1 字段名（`configHashText` 的 `sheep.ai` 组逐字对齐），不改。

> 收口：按实现修正 —— 三处命名回改已落地、旧名 0 命中：`questionBolt` 系（`server/src/ai/sheep_attack.cpp:71/173`、`server/src/config/sheep.hpp` 的 `kQuestionBolt*`）、布尔前缀（`server/src/waves/director.hpp:24-25`）、`kReviveSpeedClampMps`（`server/src/sim/step.cpp:65`）；依据：本轮 grep（`kBoltLifeMs`/`spawnBolt`/`kRescueSpeedClampMps`/`ai.sheepKind` 均无命中）。
15. **删掉 `ai.sheepKind` 镜像字段**：v1 把羊形存在 `entity.ai.sheepKind`，而 S08 已把同一份状态放在 `Entity::sheepKind`（命中盒/攻击档案查询用）→ 本批让 `applySheepKind`/`sheepKindOf` 统一读写 `Entity::sheepKind`，删掉从不被读的 `ai.sheepKind`（评审的 Speculative Generality 项）；副作用是 `sizeof(Entity)` 968 → 960（§6 行内与 §12 已同步）。

> 收口：按实现修正 —— `SheepAiState` 里已无 `sheepKind`，统一读写 `Entity::sheepKind`；依据：`server/src/ai/sheep_state.hpp:52-63`、`server/src/ai/sheep_brain.cpp:36/42`、`server/src/sim/entity_table.hpp`（`Entity::sheepKind`）、`server/README.md:211`（960 B）。
16. **两趟意图表用模块级静态池**：§9 冻结的 `updateAiIntents(World&, …)` / `applyAiIntents(World&)` 之间要传 `SheepIntent[kMaxEntities]`，v1 `sim.ts` 用的也是模块级 `intentPool`/`intentIds` → C++ 同样落成 `ai/sheep_brain.cpp` 匿名命名空间里的定长静态池（约 34 KiB，无堆分配）。与 §5.1「全部可变状态都住在 `World` 里」的字面冲突：世界仍自洽（池每个 tick 全量重写、不跨 tick 读），但**同一进程内两个 `World` 不能交错步进**（与 v1 同限制）；若 S12 要求并行多世界，需把池搬进 `World`（追加字段，不动阶段顺序）。

> 收口：按实现修正 —— 两趟意图表的模块级静态池在匿名命名空间里，每 tick 全量重写；依据：`server/src/ai/sheep_brain.cpp:254-256`（`g_intents`/`g_intentIds`/`g_intentCount`）。"同一进程内两个 `World` 不能交错步进"仍成立（S12 未要求并行多世界）。
17. **`absoluteValue` 合并**：`sheep_brain.cpp` 与 `sheep_attack.cpp` 各有一份本地绝对值（评审的 Duplicated Code 项）→ 合并到 `ai/steering.hpp` 的 `inline constexpr double absoluteValue(double)`（ADR-010 §2 的位运算口径，不引浮点库）。

> 收口：按实现修正 —— 两份本地绝对值已合并到唯一实现；依据：`server/src/ai/steering.hpp:11`、调用点 `server/src/ai/sheep_attack.cpp:182-183`、`server/src/ai/sheep_brain.cpp:191`。

### 10.2 两轴评审的发现与处置（S09，Standards + Spec 并行评审）

**本次已修（发现 → 处置）**：
1. **救援者限速未接**（S08 §9.2-1 的顺延项，Spec 轴问「是否有该做的没做」）：`step.cpp` 阶段 1 现按 v1 `sim.ts:109-115` 补上 `clampHorizontalSpeed(state, kReviveSpeedClampMps)`，条件是「非倒地 + 本 tick 命令按了交互 + 救援距离（2.0m）内有倒地队友」；用例 `step_clamps_reviver_speed_when_holding_interact` 钉四档（限速 1.5 / 不按交互 / 队友未倒地 / 队友 3m 超距）。
2. **命名与死状态**（Standards 轴）：见 §10.1-14、§10.1-15、§10.1-17（`questionBolt`、布尔前缀、`kReviveSpeedClampMps`、删 `ai.sheepKind`、合并 `absoluteValue`）。
3. **文档事实错误**：§10 原写「`applyKnockback` 接在阶段 4 之前」，实际是**阶段 6**（v1 `sim.ts:71`，紧跟 `applyAiIntents`）→ 已改；§7 的阶段表 4/5/6/10/11 四行原写「空实现」→ 已改为各脚本文件的实际归属。
4. **按 §5.3-8 收口门禁**：`--filter=ai_` = 30/30（本批 29 + `rng_ai_stream_bits`），`--filter=ai` = 31/31（再多一条 `f-ai-ls` 污染）；两条既有用例名本身正确，不改名。

**已声明但未做 / 判断项（登记在案，不隐藏）**：
1. **5 份 AI 场景向量未导出**（§10.1-4）：本批的跨语言守卫只有共享 `configHash`（数值表逐字节一致），AI 的**行为**没有位级对拍 —— 要补需给导出器加「生成羊 + 空命令」的场景驱动，属 S07/S09 之间的接口缺口。
2. **导演未进 tick**（§10.1-3）：已登记为 `docs/02-需求分析.md` 的 **OQ-11**。
3. **判断项（未改）**：`ai::damagePlayer`（`sheep_attack.cpp`）与 `combat::applyHit`（`resolve.cpp`）的「护甲 → 血量 → 倒地 → 事件」序列重复（v1 也是两份实现，逐行端口保留）；`FlockNeighbors`/`TargetState` 的固定容量与 `setSheepState(Entity&, int32_t)` 的 int 形参（Data Clumps / Primitive Obsession，二者都是 §9 冻结签名或 v1 形状）；`addNeighbor`、`SheepAiState::summoned` 只被测试或只被写（v1 模块面保留）。

## 11. 房间、会话与对局流程（S10 §5 冻结）

**交付物**（`server/src/room/` 六个模块 + 1 份用例；职责按计划 §3 的文件表）：

| 文件 | 职责 |
|---|---|
| `phase.{hpp,cpp}` | `MatchPhase{kLobby,kLoading,kPlaying,kIntermission,kEnded}`（码 0–4）、名字表、`canMatchTransition`（5×5 位掩码表：7 组合法 / 18 组非法，含 5 组同态）与 `applyMatchTransition`（非法转移记 `counters.deniedTransitions` 并返回 false；**同态按 v1 幂等返回 true**，见 §11.1-2） |
| `session.{hpp,cpp}` | `Session{id,pid,name[13],nameBytes,token,ready,weapon,weaponApplied,kills,roomCode[5],joinedAtMs,disconnectedAtMs,command}`；`setSessionName`（v1 `sanitizeName` 逐位端口：控制字符与 `<>&"'` 剔除 → 首尾空白裁剪 → 允许集 `[0-9A-Za-z_]` + CJK 3400–4DBF/4E00–9FFF/F900–FAFF → 1–12 字节，越界整名拒绝） |
| `stats.{hpp,cpp}` | `PlayerStats`/`PlayerRecord`（`kMaxPlayersPerRoom = 4`）/`MatchCounters`/`PlayerResult`/`MatchResultRecord`；§5.6 的事件→统计五映射、`accuracyOf`/`survivalMsOf`、`matchId = roomCode + '-' + startedAtMs` |
| `match_controller.{hpp,cpp}` | 时长常量（`kLoadingMs=1500`、`kIntermissionMs=20000`、`kIntermissionSkipMinMs=5000`、`kMatchStateIntervalMs=1000`、`kGracePeriodMs=30000`、`kReconnectMinHpRatio=0.5`、`kEmptyRoomReclaimMs=60000`、`kTickCatchUpLimit=5`）；`tryStartMatch`（host → 已结束则重置 → lobby → 全员 ready）、loading 倒计时 → `wave=1` + 全体补给、波间到期或「已过 5000ms 且全员 ready」跳过、清波、结束判定（无已连接玩家 / 全员倒地 → 羊群；第 10 波清空 → 玩家）、`buildMatchResult`、§5.8 的 MatchState 组装与补发判定 |
| `room.{hpp,cpp}` | `Room{code,world,seed,sessions[4],capacity,commands[4],match,director,phase,wave,intermissionMs,matchStateTimerMs,emptySinceMs,lastUpdateMs,stateSignature,matchState,accumulatorMs,unicastCount,immediateCount}`；`RoomDeps{user,sendMatchState,replicate}` 三个缝；`updateRoom` 按 §5.7 六步顺序（超时 → 阶段推进 → **仅 playing** 装配命令并 `stepWorld` → 结束判定 → `replicate` 快照缝 → MatchState 单播） |
| `rooms.{hpp,cpp}` | `RoomRegistry{rooms[kMaxRooms=64],count,codeRng,worldSeed,reclaimedCount,createFailureCount}`；房间码（31 字符表、长度 4、保留码 `0000`、冲突重试 32 次）、`createRoom`/`destroyRoom`/`findRoom`、`join`（**先判保留码再判格式**）、`reconnect`（**只按 token**）、`leave`/`disconnect`/`reclaimIdle`/`findGraceSession` |

**冻结契约要点**：阶段码与转移表、四个时长、房间码表与容量（每房 4 人 / 全服 64 房）、`Session` 字段、宽限期 30s（= 600 tick）、结算结构与 `matchId` 口径、§5.8 的单播节拍与立即补发触发条件。`hostId` **不上线**（客户端按 pid 最小者视为主机，§5.8）。

**S12 的三个接入点**：①`RoomDeps::sendMatchState(void*, const Room&, Session&, const net::MatchState&)` 收到的是**已组装好的** `net::MatchState` —— 编码、`type 10` 可靠单播与重传属 S12，房间只决定「哪些 tick、发给谁」并计数；②`RoomDeps::replicate(void*, Room&)` 是 §5.7-5「广播快照与事件」的缝（今天没有 World→`SnapshotFrame` 投影器）；③`Session::token` 由握手层分配（房间只按 token 匹配宽限期会话，新加入一律清掉连线带来的令牌 —— v1 的 `O08`）。

**运行命令（可直接复制）**：

```powershell
powershell -NoProfile -File server/build.ps1 -Config Release
server/build/ac_tests.exe --filter=match        # TESTS 53/53（本批 44 + S03 的 9 条含 match 的 codec 用例）
server/build/ac_tests.exe --filter=match_       # TESTS 42/42（只算 match_* 前缀；仍含 S03 的 7 条）
server/build/ac_tests.exe --filter=matchstate   # TESTS 9/9（§5.8 往返、节拍与立即补发）
server/build/ac_tests.exe --filter=room         # TESTS 8/8（注册表与三个缝）
server/build/ac_tests.exe                       # TESTS 297/297
```

用例只用 `server/src/net/memory_transport.hpp` 的内存适配器驱动，**不监听任何真实端口**。

### 11.1 计划文本纠正与已声明偏差（S10）

1. **§6-2 的 `--filter=match` 计数口径**：`--filter` 是**全局子串**匹配，53/53 = 本批 44（`match_*` 35 + `matchstate_*` 9）+ S03 的 9 条含 `match` 的 codec 用例（其中 7 条以 `match_` 开头）；计划写的 `TESTS 26/26` 与实际不符，DoD 的「≥26」由本批 44 条独立满足，`--filter=match_` = 42/42。

> 收口：按实现修正 —— 子串匹配口径成立；本机实测 `--filter=match` = `TESTS 55/55`（S10 当时是 53/53 = 本批 44 + S03 的 9 条，其后批次又新增 2 条含 `match` 的用例）；依据：本机实测 `server/build/ac_tests.exe --filter=match`、§5.3-7 的已占用门禁子串全表。
2. **§5.1「同态也返回 false」与 v1 不符（文档事实错误）**：v1 `match/controller.ts:111` 是 `if (room.phase === next) return true;`（幂等成功、不记警告），本批逐字端口；`canMatchTransition` 表里 5 组同态仍是非法（用例钉 7 合法 / 18 非法），但 `applyMatchTransition(same)` 返回 true。

> 收口：按实现修正 —— `applyMatchTransition` 对同态（`room.phase == next`）在任何转移表查询之前返回 true 且不记 `deniedTransitions`，转移表仍钉 7 合法 / 18 非法；依据：`server/src/room/match_controller.cpp:55-60`、`server/tests/match_flow_test.cpp:162`（`match_phase_transition_table_is_frozen`）。
3. **§5.2 的「`elapsedMs` = 真实毫秒增量」改为固定 50ms 切片**：房间用 `accumulatorMs` 把两次 `updateRoom` 的真实间隔切成整数个 50ms tick（每房每 tick 最多追 `kTickCatchUpLimit = 5` 片，余量留给下一次），`updateMatch` 每片收 `kStepDtMs`。收益：阶段时钟与 `stepWorld` 的 dt 同源、可复现；代价：阶段时钟落后真实时钟 < 50ms，网络间隔异常时补片有上限（v1 用真实 elapsed 推阶段、固定 dt 推世界，两者会漂移）。

> 收口：见 §19.5 B4 —— 保持 50ms 相位时钟（不引入可变步长/插值）：房间用 `accumulatorMs` 切片、每 tick 最多追 5 片；依据：§19.5 B4、`server/src/room/room.cpp:434-440`、`server/src/room/match_controller.hpp:32`。
4. **`hostId` 每次成员变化后按最小 pid 重算**：v1 只在建房时设一次，房主离开后房间再也不会开局（死锁）；§5.8 已明确「客户端把 pid 最小者视为主机」→ 服务端的 `hostId` 与客户端视图保持一致。

> 收口：按实现修正 —— 每 tick 按最小 pid 重算 `hostId`；依据：`server/src/room/room.cpp:19-28`、`server/tests/match_flow_test.cpp:314`。
5. **世界只在 `playing` 步进**（§5.7-3 就是这么写的；v1 每个 tick 都步进）：`lobby/loading/intermission/ended` 阶段 `world.tick` 不增长，`commands` 只在 `playing` 装配与消费。

> 收口：按实现修正 —— `stepWorld` 只在 playing 分支被调用；依据：`server/src/room/room.cpp:401`、`server/tests/match_flow_test.cpp:501`（`match_commands_are_stepped_only_in_playing`）。
6. **`matchStateTimerMs` 每 tick 加 50ms**（v1 每次 `updateRoom` 调用加真实 elapsed）：语义差异同第 3 条。

> 收口：见 §19.5 B4 —— 与第 3 条同源：`matchStateTimerMs` 每片 +`kStepDtMs`（50ms）；依据：§19.5 B4、`server/src/room/room.cpp:412-414`。
7. **量化口径**：`hpRatio`/`reviveRatio255` 走 `ac::quantizeRatio`（255 档，ADR-009），`reloadLeft10Ms`/`rageLeft100Ms` 按 §5.8 的「**向下取整**」实现（v1 用 `round`），`rage`（0–100）沿用 v1 的 `round(ratio*100)`。

> 收口：按实现修正 —— `hpRatio`/`reviveRatio255` 走 `ac::quantizeRatio`，`reloadLeft10Ms`/`rageLeft100Ms` 走 `floorUnits`（向下取整），`rage` 走百分位量化；依据：`server/src/room/room.cpp:351-362`、`server/tests/match_flow_test.cpp:932`（`matchstate_quantized_fields_follow_hud_rules`）。
8. **§5.6 的 `matchEnded.flags = durationMs` 无法表示**：S05 冻结的 `sim::Event::flags` 是 **u8**，毫秒放不下 → 时长只存在于 `MatchRuntime.startedAtMs/endedAtMs`（`buildMatchResult` 现算），事件里 `flags = 0`。要让线上事件带时长需先改 S05 的事件结构（§11.2 未做项 3）。

> 收口：已裁决（B 方案）—— flags 保持 u8，matchEnded 不经线载荷带时长；时长由 MatchRuntime.startedAtMs/endedAtMs（快照/结算路径：结算记录 MatchResultRecord.durationMs）提供；依据：用户裁定 + `server/src/sim/world.hpp:23-36`（`flags` 是 `uint8_t`、`sizeof(Event) == 48`）、`server/src/room/match_controller.cpp:190-215/217-242`、`docs/plans-v2/server/S10-房间会话与对局流程.md:107`。

> 待办（C4 第三批）：两种选择的代价已核清 —— (A) 把 `flags` 拓到 u16：要改 S05 §5.1 冻结的事件字段表与 `world.hpp:36` 的 `static_assert(sizeof(Event) == 48u)`，每个事件类型的线载荷随之变（`codec_event_entry_bytes_all_types` 钉住类型↔线号与逐字段字节），14 份跨语言对拍向量必须重导（§8.5）；(B) 不动 `flags`，把 `durationMs` 放到别的字段/载体：事件结构不动，但线上 `matchEnded` 事件永远不带时长，只能从快照或结算路径（`MatchRuntime.startedAtMs/endedAtMs` 已在用）补。需要谁裁决：S05 事件布局是冻结项（计划 §5.1 + ADR-009 的线格式），须由计划侧/用户裁定后才实施；本批不改实现。

> 收口：已裁决（B 方案）—— 不做 (A)：`flags` 保持 u8、`sizeof(Event) == 48u` 与 14 份对拍向量都不动；线上 `matchEnded` 的 `durationMs` 由房间侧在填条目时留 0（`sim::Event::flags` 无时长可带），时长走 `MatchRuntime.startedAtMs/endedAtMs`；依据：用户裁定 + 本节第 8 条收口、`server/src/room/event_map.cpp`（`matchEnded` 的 `durationMs = flags`）。

9. **§5.7-5 的「广播快照与事件」只留缝**：`replicate` 每 tick 调一次，真正的编码/事件通道（`eventId` 幂等）属 S12；今天没有 World→`SnapshotFrame` 投影器。

> 收口：见 §13.1-10 —— 缝已接线：S14 的 `Runtime::onReplicate` 每 tick 经 `RoomDeps::replicate` 编码并发送快照；依据：`server/src/server/runtime.cpp:85/465-525`、§13.1-10。
10. **§5.8 的编码与可靠通道属 S12**：见本节 `sendMatchState` 说明；房间侧只保证「内容边界」（`count ≤ 4`、name 1–12 字节、量化档位）都可编码，`roomJoin` 对空昵称兜底为 `player`。

> 收口：见 §13.1-1/§13.1-10 —— MatchState 的编码与可靠单播已由运行循环落地（`onSendMatchState` → `encodeMatchState` → 发 UDP）；依据：`server/src/server/runtime.cpp:527-553`、§14.1-1。
11. **立即补发的实现方式**：不在 mutator 里同步广播（v1 在 `roomJoin/roomLeave/roomDisconnect` 里直接发），而是在 `updateRoom` 里比对「本 tick 组装的签名 vs 上次已播签名」（phase/wave/波间档/人数/pid/ready/weapon/HP 档/弹药/怒气/倒地与救援档）→ 变化即补发。后果：mutation 与补发之间最多隔一次 `updateRoom`（0 tick 的 `updateRoom` 也会补发）；`roomSetReady` 例外 —— 它立刻发一次并同步刷新签名，避免下一次重复。

> 收口：按实现修正 —— 立即补发靠比对签名（0 tick 的 `updateRoom` 也补发；`roomSetReady` 例外，立刻发并刷新签名）；依据：`server/src/room/room.cpp:369-371/452-453`、`server/tests/match_flow_test.cpp:837-882`。
12. **签名是 32 位哈希**：碰撞只会漏一次补发，下一次 1000ms 节拍必然整帧覆盖；`hostId`/昵称/统计不进签名。

> 收口：按实现修正 —— 签名是 32 位（`uint32_t stateSignature`），碰撞只漏一次补发、下一次 1000ms 节拍整帧覆盖；依据：`server/src/room/room.cpp:452-453`。
13. **§6-6 的「连续建房 200 次」受 `kMaxRooms = 64` 限制**：用例建 200 次、撞到 64 上限就回收一间，断言「长度 4 / 全在 31 字符表内 / 不为 `0000` / 同时并存的房间码互不重复」；`createFailureCount` 只统计「32 次冲突重试仍失败」，容量满不计入。

> 收口：按实现修正 —— 用例建 200 次、撞 `kMaxRooms = 64` 上限即回收，`createFailureCount` 只统计 32 次冲突重试仍失败；依据：`server/tests/match_flow_test.cpp:234`（`match_room_code_alphabet_uniqueness_and_retry`）、`server/src/room/rooms.cpp:31/70-84`。
14. **`Session::kills` 是 v1 遗留字段**：v1 `room.ts` 也只写 0 / 照抄、从不累加 → 线上 MatchState 的 `kills` 恒 0（v1 同），真正的击杀数在 `PlayerStats::kills`（结算用）。要让 HUD 显示击杀得先改 ADR-009 的字段来源（§11.2 未做项 4）。

> 收口：已裁决（本批落地）—— `MatchState.kills` 改读真实击杀：`buildMatchState` 按 `pid` 取战绩记录的 `PlayerStats::kills`（`noteKill` 累加），无战绩记录时才回落到 `Session::kills`；线格式与 u16 位宽不变，`Session::kills` 保留为 v1 遗留字段（不再被 HUD 读）；依据：用户裁定 + `server/src/room/room.cpp:352-356`、`server/tests/match_flow_test.cpp`（`matchstate_kills_follow_real_kill_stats`）、ADR-009 的「`kills` 字段来源」段。

> 待办（C4 第三批）：改动面已核清 —— `Session::kills`（`server/src/room/session.hpp:21`）今天只有置 0（`room.cpp:190`）与照抄（`room.cpp:216`）两个写点、一个读点（`room.cpp:352` → `MatchState.kills`），全仓无累加点；真正的击杀数在 `noteKill` 累加的 `PlayerStats::kills`（`stats.cpp:25-26`，调用点 `match_controller.cpp:338`），只在结算时被抄进 `PlayerResult`（`match_controller.cpp:232`）。要接线须新增「`Session::kills` ← `PlayerStats::kills`」的写点，或把 `room.cpp:352` 的来源从会话改成结算记录 —— 两者都动 ADR-009 冻结的 `MatchState` 字段来源与客户端 HUD 的读数约定，需用户/ADR 侧裁决；本批不改实现。

> 收口：已裁决 —— 取「改读来源」这条路（改动面最小）：不动 `Session::kills` 的写点、不动线格式，只把 `room.cpp:352` 的读数从会话字段换成 `playerRecordFor(room, pid)->stats.kills`；依据：用户裁定 + `server/src/room/room.cpp:352-356`、ADR-009 的「`kills` 字段来源」段。

15. **昵称剔除集的口径**：v1 只剔除 `<>&"'`，剩下的 `/` 不在允许集 → `<b>alpha</b>` 净化后是 `balpha/b`，**整名被拒**（不是 `balphab`）；用例按此钉住。

> 收口：按实现修正 —— 剔除集只含 `<>&"'`，其余越界字符使整名被拒（`<b>alpha</b>` → `balpha/b` 整名拒收）；依据：`server/src/room/session.cpp:89-121`、`server/tests/match_flow_test.cpp:365`（`match_nickname_sanitizer_rules`）。
16. **`tiny_test.hpp` 的用例容量 256 → 512**：`kMaxCases` 是框架容量上限，超限会**静默丢用例**（S10 新增 44 条后 S03/S09 的用例被挤出并只在 stderr 打警告）；抬到 512 后 `AC_TEST` 宏契约与「每例一行 + 末行 TESTS x/y」输出契约不变。

> 收口：按实现修正 —— `kMaxCases = 512`，超限仍打 stderr 警告；依据：`server/tests/tiny_test.hpp:24/78-80`。
17. **§6-13 的 `--filter=fixture` 是 6/6 而不是 `TESTS 14/14`**（同 S08 §9.1-2 / S09 §10.1-7：S07 §8.3 已把向量裁到 4 份 + 2 条自检）。

> 收口：见 §8.5 —— 该行的 `6/6` 已被后续批次取代：14 份向量全交付后本机实测 `--filter=fixture` = `TESTS 19/19`；依据：§8.4/§8.5、本机实测。
18. **§3 交付物表里的「注册进 `main_test.cpp`」**：用例由 `AC_TEST` + CMake glob 自动注册，`main_test.cpp` 无需改动（S01 起的既有约定）。

> 收口：见 §7.5-12 —— 用例由 CMake glob（`CONFIGURE_DEPENDS`）自动注册，`main_test.cpp` 无需改动；依据：§7.5-12、`server/CMakeLists.txt:63-64`。
19. **`pickRoomCode` 的保留码分支是防御性的**：31 字符表里没有 `0`，生成的候选永不等于 `0000`；「先判保留码再判格式」的顺序体现在 `join`（`code == "0000"` → 新建房间，先于格式校验）。

> 收口：按实现修正 —— 31 字符表不含 `0`（候选永不等于 `0000`），「先判保留码再判格式」体现在 `join`；依据：`server/src/room/rooms.cpp:14`、`server/tests/match_flow_test.cpp:271`（`match_room_code_reserved_0000_creates_new_room`）。
20. **房间码随机源用 `ac::createRng(startMs, RngStream::kFx)`**（§5.3 的「注册表自带的非模拟实例」）：它与每个 `world` 内部的三条流是**互相独立的对象**，抽取不会触碰任何 `world`；只是初值与 0 号房世界种子的 fx 流相同（S09 起模拟从不抽 `fx`，无实际耦合）。每间房的 `worldSeed` 从启动毫秒起逐房 +1 派生。

> 收口：按实现修正 —— `registry.codeRng = ac::createRng(startMs, RngStream::kFx)`，`worldSeed` 从启动毫秒起逐房 +1 派生；依据：`server/src/room/rooms.cpp:28-29/80-81`。

### 11.2 两轴评审的发现与处置（S10，Standards + Spec 并行评审）

**本次已修（发现 → 处置）**：
1. **进 `playing` 的全体补给漏了「散布清零」**（Spec 轴，§5.2 明写「换弹与散布清零」）：`refillPlayers` 补 `weapon.spreadDeg = 0.0`；原用例只在「刚建号」的干净状态断言，等于空断言 → 改成进 `playing` 前把血/甲/三弹匣/备弹/换弹/散布/倒地/怒气全部弄脏再逐项验。
2. **结算用例同义反复**（Spec 轴）：`matchId` 期望值原用被测的 `writeMatchId` 拼 → 改成 `snprintf("%s-%llu", code, startedAtMs)` 独立拼接。
3. **`resetMatchForRestart` 有一处死写入**（Standards 轴）：`records[0] = PlayerRecord{}` 紧跟的循环已覆盖 0 号 → 删。
4. **空昵称会产出不可编码的 MatchState**（Spec 轴，§5.8 要求 name 为 1–12 字节）：`roomJoin` 加兜底（`nameBytes < kNameMinBytes` → 用 `player`），把「任何时刻组装的 MatchState 都可编码」变成不变量而不依赖上层。
5. **`Session::pid` 用 32 位顶替 `EntityId`**（Standards 轴，工程约定 §6 术语表）：改成 `uint16_t`（= `sim::EntityId` 的宽度，0 仍是「未分配」哨兵）。
6. **只声明没定义的死 API**（Standards 轴）：`session.hpp` 里的 `sanitizeNickname` 声明无定义（净化逻辑在 `setSessionName` 内，链接期才会炸）→ 删声明；S12 若需要独立净化入口再抽。
7. **只写不读的 `RoomRegistry::seed`**（Standards 轴，Speculative Generality）：`worldSeed` 已从同一启动毫秒派生 → 删字段。
8. **布尔前缀**（Standards 轴）：`allPlayersReady` → `areAllPlayersReady`；`ready`/`weaponApplied`/`leftMidMatch` 是 §5.4/§5.6 冻结字段的字面名，保留（计划文本优先）。
9. **框架静默丢用例**（Standards 轴）：`kMaxCases` 256 → 512（§11.1-16）。
10. **文档缺 S10 章节**（Spec 轴：README 仍写「S01–S09 已完成」、无偏差清单）：本次补 §11/§11.1/§11.2 与 §15 的实测行，并同步 `docs/02-需求分析.md` 的 OQ-11（导演接线已由房间 tick 闭环）。

**已声明但未做 / 判断项（登记在案，不隐藏）**：
1. **`--filter=fixture` 6/6 而非 14/14**（§11.1-17）：跨语言向量仍只有 4 份；房间/对局流程这一层 v1 也没有导出向量（§5.7 无对拍面），故本批不新增。
2. **阶段时钟用 50ms 切片而非真实 elapsed**（§11.1-3）：改成真实 elapsed 必须让 `updateMatch` 与 `stepWorld` 的 dt 脱钩，牺牲可复现性 → 留作后续判断项（若 S14 压测要求阶段时长按挂钟收敛，再引入「秒级校准」）。
3. **`matchEnded.flags = durationMs` 不可表示**（§11.1-8）：修它要动 S05 的 `Event` 布局（`flags` u8 → u16 会改 `sizeof(Event)=48` 与全部对拍向量），登记为后续裁决。
4. **S12 归属与 v1 遗留三项**（§11.1-9/10/14）：快照/事件广播的编码、MatchState 的可靠单播与重传、`Session::kills`（v1 也是恒 0）—— 本批只保留缝与字段。
5. **重复的扫描循环与两张同形 switch**（Standards 轴的 smell 判断题）：`rooms.cpp` 的「扫全部房间 × 会话找指针」四个循环（`findGraceSession`/`reconnect`/`leave`/`disconnect`）与 `room.cpp` 的三个摘除点形状相同；`startOutcomeName`/`joinOutcomeName` 同形。判定**保留**：每次定位顺带做不同副作用（摘除、计宽限超时、清房间码、释放名额），抽公共后参数比逻辑长；两张名字表各只有 3–4 个分支而 `phase.cpp` 已用表，表化收益低 —— 若 S12 再加第三张，一起表化。
6. **`{name[13], nameBytes}` 数据团与 `size_t/int` 形参**（Data Clumps / Primitive Obsession）：判定**保留**：它们是 §5.4/§5.6 冻结字段形状的直接投影（v1 同），重排会同时改动线上编码路径与结算结构。
7. **`playerEntityAt` 的非 const 重载用 `const_cast` 转发**（Standards 轴的 Minor）：同上，形参形状属冻结面；已在头文件注释里点明。

**两轴合计**：Standards 轴 9 条（已修 7 + 判断 2）、Spec 轴 4 条（已修 3 + 声明 1）与上表 7 条未做/判断项。Standards 轴最重的是「框架静默丢用例」（已修，用例数 256 → 512）；Spec 轴最重的是「全体补给漏散布清零」（已修，且原用例确实是空断言）。

## 12. 权威校验与硬纠正（S11 §5 冻结）

**交付物**（§3 的四个模块 + 三份用例；另加一份 S13 需要的计数注册表）：

| 文件 | 职责 |
|---|---|
| `security/validate.{hpp,cpp}` | 包长/载荷上限、客户端→服务器 opcode 白名单、tick 合法性（过期 / 未来）、§5 字段表夹取（NaN/±Inf 归零、`moveX/moveY` ±1、`yaw` 取模 [-π,π]、`pitch` ±π/2、`switchTo`∈{0,1,2}）、命令 `seq` 幂等窗口；非法输入只返回 `ValidateResult{ok, reason}` |
| `security/rate_limit.{hpp,cpp}` | 两套 1s 滑动窗口（命令 30/s 只丢弃；消息 60/s 打击，第 3 次 `Disconnect(reason = 6)`）与 join 失败节流（5 次/10s）；算法逐字端口 v1 `checkRateLimit` / `createJoinThrottle`（含「窗口内 0 条则清零打击」） |
| `security/pose_validation.{hpp,cpp}` | §5 冻结数值（0.36225 m / 5.52 m/s / 1.15 / 0.543375 m）与四态处置，含 v1 `isLegalPosition` 的栅栏 / 谷仓判定与「位置非法优先」 |
| `security/rewind.{hpp,cpp}` | `rewindMs(rttMs) = min(rttMs / 2, 200)`；复用 S05 `samplePoseAgo` 取回退姿态，越限（`rttMs / 2 > 200`）返回 `ok = false` 并按当下姿态判定（不回滚），`clamped` 只作诊断计数 |
| `metrics/counters.{hpp,cpp}` | **§3 未列**（见 §12.1-1）：定长计数注册表（名字表 + 9 个计数 + 取值口），零分配、无字符串拼接；S13 的 `metrics.cpp` 在其上做 Prometheus 渲染 |
| `tests/security_test.cpp` | 恶意输入矩阵 **12 类 × 3 变体 = 36 条**（用例名同时含 `security` 与 `malicious`）+ 窗口 / 节流 / 幂等 / 计数接线，共 51 条 |
| `tests/pose_validation_test.cpp` | 冻结数值、边界两侧、派生预算可解释、位置合法性优先级、垂直违规、同跑次 `pose_suspect ≥ hard_correct`，共 13 条（用例名前缀 `motion_authority_`，避免冲掉 S05 冻结的 `--filter=pose` 门禁） |
| `tests/rewind_test.cpp` | `min(rttMs/2, 200)` 边界、越限不回滚、空环 / 未知实体 / 环内过期、`ms = 0` 取当下姿态，共 9 条 |

**处置优先级（§5，逐字继承 v1 `applyPoseValidation`）**：位置非法 → `Rejected`（计 `ac_pose_rejected_total` + `ac_hard_correct_total`，回退到 tick 前位置）；垂直违规或超出 `(limit + 派生预算) × 1.5` → `Corrected`（计 `ac_hard_correct_total`）；位移超过 `limit + 派生预算` 但可解释性判定为「不可解释」时 → `Suspect`（只计 `ac_pose_suspect_total`，**不改姿态**）；否则 `Accept`。任一「速度/垂直」违规另计 `ac_speed_violations_total`。

**运行命令（可直接复制）**：

```powershell
server/build/ac_tests.exe --filter=security      # TESTS 51/51（含矩阵 36 条）
server/build/ac_tests.exe --filter=malicious     # TESTS 36/36（矩阵地板，§6-3 的计数门禁）
server/build/ac_tests.exe --filter=pose          # TESTS 5/5（S05 冻结门禁：本批用例名刻意不含 pose，见 §12.1-12）
server/build/ac_tests.exe --filter=motion_authority  # TESTS 13/13（本批姿态处置用例）
server/build/ac_tests.exe --filter=rewind        # TESTS 12/12（本批 9 + 矩阵 12a–12c）
server/build/ac_tests.exe --filter=fixture       # TESTS 6/6（逐位一致：硬纠正不进权威模拟路径）
1..20 | ForEach-Object { server/build/ac_tests.exe --filter=malicious > $null }   # 20 轮退出码全 0
```

### 12.1 计划文本纠正与已声明偏差（S11）

1. **§3 未列 `server/src/metrics/counters.{hpp,cpp}`**：§4-7 / §6-4 / §7 要求「5 个新计数已接线注册」，而 `server/src/metrics/` 在本步之前并不存在（S13 才建 `metrics/metrics.cpp`）→ 本批新建最小注册表（名字表 + 定长计数数组 + `counterValue` / `isCounterRegistered`），S13 的 Prometheus 渲染与 `/metrics` 出口直接在其上做。

> 收口：见 §14.1-1/§14.2 —— 该注册表已落地并成为 S13 渲染的底座（9 → 27 计数，名字表顺序有 `static_assert`）；依据：`server/src/metrics/counters.cpp:43/51`、`server/tests/replication_test.cpp:380`。
2. **§6-3 的末行 `malicious cases=36 failures=0` 不可得**：S01 冻结的输出契约是「每例一行 `PASS/FAIL` + 末行 `TESTS x/y`」，退出码 = 失败用例数 → 实际末行是 `TESTS 36/36`（退出码 0）。矩阵地板的**计数语义**由用例数守住（§7 DoD 照旧满足）。

> 收口：按实现修正 —— 输出契约就是「每例一行 + 末行 `TESTS x/y`」；依据：`server/tests/tiny_test.hpp` 的末行打印、本机实测 `--filter=malicious` = `TESTS 36/36` exit=0。
3. **§4-8 / §4-9 的写盘目标 `docs/evidence/gate-selfcheck.md` 不存在**（`docs/evidence/` 下只有 client-c01…c08 验收、env-bootstrap、plan-audit 与 fixtures）→ 按 S07–S10 的既有约定，本批的校验数值与对拍结论写进本文件 §12 与 §17 表格。

> 收口：按实现修正 —— `docs/evidence/gate-selfcheck.md` 至今未建（S13–S15 新增的是 `server-v2-acceptance.md` / `server-perf-4p2min.md`），数值与结论写在 §12 与 §17；依据：`docs/evidence/` 目录清单、§17 表格。
4. **§5 的「派生预算只由权威模拟产生」在 v2 没有生产方**：v1 的 `Entity` 有 `derivedMoveX/Z`（`sim.ts:213-216` 累计、`world.ts:238-239` 每 tick 清零），而 S05–S09 冻结的 v2 `Entity` 没有这两个字段（全仓 grep `derivedMove` 无命中）→ 本批按 v1 `validateAdvance(..., derivedBudgetM = 0)` 的形状把派生预算做成**入参**（`PoseSample.derivedBudgetM`，默认 0），未来由模拟侧累加后传入；「在 sim 里加派生位移累加器」登记为后续裁决（它会改 `sizeof(Entity)` 与跨语言对拍向量）。

> 收口：按实现修正 —— 该口径暂不启用：生产路径从不让 `PoseSample.derivedBudgetM` 离开默认值 0.0（全仓唯一赋值点是用例 `pose_validation_test.cpp:102/115/118/121` 为验证公式而显式注入），因为 S05–S09 冻结的 v2 `Entity` 没有 `derivedMoveX/Z`（全仓 grep `derivedMove` 0 命中）；要启用得在 sim 里加派生位移累加器，那会动 `sizeof(Entity)` 与对拍向量、须裁决，故本批把「暂不启用」写实而不动实现；依据：`server/src/security/pose_validation.hpp:58`、`server/src/security/pose_validation.cpp:13-18`、`server/tests/pose_validation_test.cpp:102/115/118/121`。
5. **§8 风险表的「用构建目标的依赖方向拦截」在单一 `ac_core` 目标下无法表达**：`server/CMakeLists.txt` 只有 `ac_core`（`src/**.cpp` 一次 glob）+ `ac_server` + `ac_tests` → 本批以「源码约定 + 审查期 grep」替代（sim/ai/combat/waves 无一处 include `security/` 或 `metrics/`，见 §17 表格）；要硬拦截需先拆目标或加一次源文件扫描门禁。

> 收口：按实现修正 —— 仍是单一 `ac_core` 目标（无构建级依赖拦截，靠源码约定 + 审查期 grep）；依据：`server/CMakeLists.txt:34`、§12.2 的核对通过项。
6. **§9 的 `rewind_ms` 写成 `rewindMs`**：按仓库既有命名（`samplePoseAgo` / `horizontalLimitM`）与工程约定的 camelCase，语义一致（`min(rttMs / 2, 200)`，整数除法）。

> 收口：按实现修正 —— 函数名即 `rewindMs`；依据：`server/src/security/rewind.hpp:17`。
7. **§5「重复 msgId（重传）」是两层去重**：线上重复包由 S04 的 `ackOnReceive(state, msgId)`（ADR-009 可靠扩展 `msgId` u32 + 32 位 ack 位图）去重；矩阵 8 针对的是**应用层幂等**（同一命令 `seq` 不得被应用两次），窗口 64 条（`kDedupWindow`）。

> 收口：按实现修正 —— 两层去重都在：线上 `ackOnReceive` 的 msgId 位图 + 应用层 `kDedupWindow = 64` 的 seq 幂等窗口；依据：`server/src/net/reliability.cpp:8`、`server/src/security/validate.hpp:16/66-72`、`server/src/server/runtime.cpp:345`。
8. **§5「命令载荷上限 64 B」是上限而非实际长度**：ADR-009 §5.2 的命令载荷固定 14 B（包头 8 + 可靠扩展 12 = 34 B 起）→ `validatePayloadSize` 按 64 B 拒绝**超长帧**，不是把 14 B 当契约。

> 收口：按实现修正 —— `validatePayloadSize` 按 64 B 上限拒绝超长帧，实际命令载荷是 14 B；依据：`server/src/security/validate.cpp:56`、`server/src/server/runtime.cpp:323`。
9. **矩阵 5 的「>60/s」落在消息窗口**：命令窗口（30/s）只丢弃、不产生打击（矩阵 4「不断开」），打击与 `Disconnect(reason = 6)` 由消息窗口（60/s）累计 3 次触发 —— 与 §8 风险表「命令与消息两套窗口分离计数」一致。

> 收口：按实现修正 —— 命令窗口只丢弃、消息窗口累计 `kRateStrikesBeforeDisconnect = 3` 次才 `Disconnect`；依据：`server/src/security/rate_limit.hpp:14/41`、`server/src/security/rate_limit.cpp:42-58`。
10. **矩阵 11 的「负 tick」在 v2 不可表示**：ADR-009 §5.2 的 `clientTick` 是 u32 → 「负」只能以 `0xFFFFFFFF` 出现，命中「未来 tick 丢弃」（用例 11b 照此钉住）。

> 收口：按实现修正 —— 负 tick 只能以 `0xFFFFFFFF` 出现并命中「未来 tick 丢弃」，用例 11b 钉住；依据：`server/tests/security_test.cpp:282`。
11. **边界等值比较的浮点事实（实测）**：计算值 `kHorizontalLimitM = 0.36224999999999996` 而字面量 `0.36225 = 0.36225000000000002`；`kHardCorrectLimitM = 0.54337499999999994` 而字面量 `0.543375 = 0.54337500000000005`。因此冻结数值在 `pose_validation_frozen_values` 里以 **1e-12** 容差钉住，而「恰好等于边界」的判定用 **±1e-9 相对带**的两侧（等值比较会被 1 ulp 翻面 —— 这是浮点契约，不是实现偏差）。§7「六个数值以具名常量出现」满足：`0.36225` / `5.52` / `1.15` / `0.543375` 都在 `static_assert` 锚点里，`200` / `30` / `60` / `3` 是 `rewind` / `rate_limit` 的具名常量。

> 收口：按实现修正 —— 冻结值以 1e-12 容差钉住、「恰好等于边界」用 ±1e-9 相对带，字面量只留在 `static_assert` 锚点；依据：`server/src/security/pose_validation.hpp:27-29`、`server/tests/pose_validation_test.cpp:56`。
12. **门禁子串与用例命名（评审后收口）**：`--filter=X` 是子串匹配，所以本批新用例名刻意避开已占用的 `pose`（S05 冻结 5/5）：姿态处置 13 条用前缀 `motion_authority_`、回退 9 条用 `rewind_`（原 `rewind_*_pose` 改名）、计数接线 1 条改名 `security_five_authority_counters_registered`。收口后 `--filter=pose` 仍为 **5/5**；新增组 `security` 51/51、`malicious` 36/36、`motion_authority` 13/13、`rewind` 12/12（= 本批 9 + 矩阵 12a–12c）。计划只给了矩阵地板（36），没给这几组的数量。

> 收口：见 §12.2 处置 —— 新用例已改名（`motion_authority_*` / `rewind_*`），`--filter=pose` 收回 5/5；本机实测 `security` 51/51、`malicious` 36/36、`motion_authority` 13/13、`rewind` 12/12；依据：§12.2、`server/tests/security_test.cpp:189`。
13. **本批不接线到运行路径**：§3 的交付物只有 `security/` 四个模块与三份用例，没有 `room/`、`net/` 或 `main.cpp` 的改动 → 上行路径的接线（收包循环 → `validate` → `rate_limit` → `pose_validation`）需要 S12 的复制/调度循环与第 4 条的派生位移累加器，`main.cpp` 一行未动。§1 的「对每条上行命令与每一帧姿态都有可执行的信任边界」在本批的含义是「边界函数可执行、被 36 条矩阵钉住、且不进入模拟热路径」。

> 收口：见 §15.3-6 —— 上行命令边界已由 S14 的运行循环接线（收包 → `validatePacketSize`/`validatePayloadSize`/`validateClientTick`/`noteCommandSequence`/`sanitizeCommand`）；姿态硬纠正因 v2 命令包不含姿态字段仍无生产方（G5 恒 0）；依据：`server/src/server/runtime.cpp:188/323/339/345/350`、§15.3-6。

14. **§5 的 `ac_speed_violations_total` 计数口径含 Suspect**：v1 `applyPoseValidation` 里 `if (speed || vertical) speedViolations += 1` 发生在「是否硬纠正」判定之前，所以被判 `Suspect`（不改姿态）的那一帧同样计入。本批逐字继承 v1（§12.2 的 Spec 轴也把这条列为「需声明口径」），因此 `pose_suspect` 与 `speed_violations` 会同时增长 —— 这是口径，不是重复计数。

> 收口：按实现修正 —— `speedViolations` 的累加发生在硬纠正判定之前，被判 `Suspect` 的那一帧同样计入；依据：`server/src/security/pose_validation.cpp:58/69`。
15. **§9 只冻结了四个公开名字**：`ValidateResult{isOk, reason}`、`RateVerdict{Ok, Limited, Disconnect}`、`PoseVerdict{Accept, Suspect, Corrected, Rejected}`、`SnapshotBaseline`。实现另加了 `ClampReport`（夹取诊断位）、`PoseOutcome`（判定明细与回退目标）、`RewindOutcome`、`ValidateReason`、`CommandDedup` 与 `isRewindOverLimit`：它们是 §4 任务清单里「判定与计数」的载体，不是给未来预留的钩子（无未使用参数、无抽象基类），据此登记。

> 收口：按实现修正 —— §9 的四个公开名 + 载体类型都在，且无未使用参数/预留钩子；依据：`server/src/security/validate.hpp:19/29/48/66`、`rate_limit.hpp:19`、`pose_validation.hpp:41/51/64`、`rewind.hpp:20/24`。
16. **§9 未冻结的 `metrics/counters.{hpp,cpp}` 名字**：§4-7/§6-4 只要求「5 个新计数已接线注册」，本批按 S13 §5 的 9 个名字建表（含 4 个帧处置计数），并在 `counters.cpp` 里用 `static_assert` 钉住「名字表顺序 = `CounterId` 顺序」。

> 收口：见 §14.1-17/§14.2 —— 名字表按 S13 §5 的 9 个名字建表（S13 起追加到 27），顺序由 `static_assert` 钉住；依据：`server/src/metrics/counters.cpp:43/51`、`server/tests/replication_test.cpp:380`、§14.2 中-4。

### 12.2 两轴评审（Standards + Spec 并行，固定点 `7df72bf`）

**Standards 轴（摘录）**
- 硬违规 1：工程约定 §6「布尔 is/has/can 前缀」——`ValidateResult::ok`、`ClampReport{moveX, moveY, yaw, pitch, switchTo, nonFinite}`、`PoseOutcome{speed, vertical, position, rolledBack}`、`RewindOutcome.clamped` 与同一提交里的 `isOk` 自相矛盾（先例：§6.5-2、§7.5-5、S09 §10.1-14 的 `ok→isOk` 回改）。
- 硬违规 2：README §4.2-7/§5.3-7「命名新用例前先对照已占用门禁子串」——13 条 `pose_validation_*` 把 S05 冻结的 `--filter=pose` 5/5 冲成 22/22。
- 判断题：`validate.cpp` 的 `std::fmod` 与 README §3「不用库函数」及 `core/math.hpp` 的 `ac::wrapAngle` 两套边界语义；`rewind.cpp` 重复实现 `rttMs/2 > 200`；`horizontalDistanceM` 四个裸 `double`（数据团）；`security::kMaxPacketBytes` 与 `net::kMaxPacketBytes` 同值两名；四文件重复 `counters != nullptr` 样板；`ValidateReason` 两处 `switch`。
- 核对通过：9 个指标名与 S13 §5 逐字一致；`sim/ai/combat/waves` 零 `include "security/"`·`"metrics/"`；定长数组、无 `string/vector/function`；`static_assert` 锚点与 §引用齐备；370 条 < `kMaxCases 512`；末行用框架 `TESTS 36/36` 符合 S01 输出契约。

**Spec 轴（摘录）**
- 缺失/半成品 3 条：运行路径未接线（§3 交付物无 `room/`·`net/`）；§5 行 79 的派生预算无生产方；§4-8/§4-9 的 `docs/evidence/gate-selfcheck.md` 不存在。
- 规格没要求 3 条：自建 `metrics/counters.*`；`kDedupWindow = 64` 的 seq 幂等窗口（线上重传已由 S04 `msgId` 位图覆盖）；§9 未冻结的辅助类型。
- 与规格不符 1 条：§5 行 80「不取整，越限 `rttMs/2 > 200`」被实现成整数除法 → `rttMs = 401` 误判为「未越限」；另 §5 的 `ac_speed_violations_total` 含 `Suspect` 需声明口径；§6-3 末行契约差异已知（§12.1-2）。
- 核实为真实约束、成立的偏差：1 ulp 边界用 ±1e-9 带、负 tick = `0xFFFFFFFF`、单一 `ac_core` 目标下无构建级依赖拦截、`rewindMs` 命名。

**处置（本提交内已改）**：布尔前缀全量回改（`isOk` / `isMoveXClamped` / `isMoveYClamped` / `isYawWrapped` / `isPitchClamped` / `isSwitchToReset` / `isNonFinite` / `hasAnyAdjustment()` / `isSpeedViolation` / `isVerticalViolation` / `isPositionIllegal` / `isRolledBack` / `isClamped` / `isFound`）；新用例改名（`motion_authority_*` / `rewind_*`）把 `--filter=pose` 收回 **5/5**；`std::fmod` 换成 `ac::wrapAngle`（§5.1 冻结的左开右闭，无循环）；越限判定改**精确比较** `rttMs > 400`（新增 `isRewindOverLimit`，函数与采样共用，消掉重复）；删掉 `security::kMaxPacketBytes` 同值别名；四文件的判空样板收敛为 `metrics::bumpCounter`。
**处置（判断项，保留并说明）**：`horizontalDistanceM(prevX, prevZ, x, z)` 是两点水平距离原语（四个坐标就是它的定义域，没有更小的领域类型可替）；`ValidateReason` 的两处 `switch` 是两个不同映射（名字表 / 计数映射）；「本批不接线运行路径」与「派生预算入参化」按 §12.1-4/§12.1-13 登记为后续裁决；`gate-selfcheck.md` 缺失按 §12.1-3 写回本文件；`Suspect` 同计 `speed_violations` 按 §12.1-14 声明；§3 未列的 `metrics/counters.*` 按 §12.1-1/§12.1-16 保留（S13 的渲染依赖它）。

## 13. 复制调度与背压（S12 §5 冻结）

**交付物**（§3 的四个模块 + 调度器 + 指标出口；另加报告门禁）：

| 文件 | 职责 |
|---|---|
| `replication/limits.hpp` | **§3 未列的第 7 个文件**（见 §13.1-17）：§5 的容量/字节上限只在这里派生一次（`kMaxSnapshotBytes`、`kSteadySnapshotBudgetBytes`、`kMaxRecordsPerFrame`、`kMaxRemovedPerFrame`、`kOutboundBacklogBytes` 全部取自 `net::wire.hpp`/`net/keepalive.hpp`，字面量只留在 net 一处），`static_assert` 把每个数值钉在 §5 上 |
| `replication/baseline.{hpp,cpp}` | 每客户端基线镜像 = S03 的 `net::SnapshotBaseline`（`tick` + id 升序记录）+ `lastFullTick`/`framesSinceFull`；`reserveBaseline` 一次性 reserve(256)，此后 `advanceBaseline`（先移除、再升序 upsert）不再分配。`baselineTick = 0` 就是「强制全量」语义；全量节拍 **40 tick（2 s）**，与档位解耦（§5） |
| `replication/delta.{hpp,cpp}` | 世界 → 线上记录投影（`quantizePosition/Angle/Ratio` + v1 `kindFlags = kind \| (flags << 2)`，`downed`/`idle` 逐字继承 v1 `computeEntityFlags`）与差分编码：段序 = 包头 → 实体块 → 移除列表 → 事件块（照抄 S03 §5.3）；**编码成功后镜像随之前进，不等 ack**；编码失败基线不动（下一帧仍按旧基线差分）。单帧记录数取 S03 编码器的 `kMaxEntityRecordsPerFrame = 128`（§5 行 62 的 u8 上限 255 与编码器冲突，见 §13.1-6）：超出的实体**留在帧外**（`truncatedCount` 暴露条数），移除列表只认「世界当前真的没有」，绝不把截断当删除 |
| `replication/backpressure.{hpp,cpp}` | 出站队列字节账（单连接 64 KiB 预算、单帧 2048 B、稳态 1228 B）；「已排队 + 本帧 > 64 KiB」⇒ **丢队列里的旧快照、收下最新帧**（§5 行 70「旧快照直接丢」，丢弃帧数计 `ac_slow_client_drops_total`；事件字节从不参与丢弃）；丢完旧快照仍放不下、或单帧超 2048 B ⇒ 本帧也不入队；累计丢弃 ≥ 60 帧（3 s）⇒ 返回 `Disconnect(reason = 7 slowConsumer)`（宽限期由 S04 `GraceTimer` 施加），`noteDrained` 写成功即清零连续计数；`kBacklogDownshiftBytes = 32768` 是降档信号 |
| `replication/snapshot_rate.{hpp,cpp}` | 档位状态机（200/150/100 = 20/15/10 Hz）：相位是纯函数 `shouldSendSnapshot(rateX10, tick)`（每 tick / 每 3 tick 发 2 / 每 2 tick 发 1）；降档触发任一（最慢会话积压 > 32 KiB、`tickSkips` 增长、房间预算超限增长）即降一档并计 `ac_snapshot_rate_downshifts_total`；连续 3000 ms 无触发升一档；评估周期 ≥ 1000 ms；事件帧不受档位影响 |
| `core/scheduler.{hpp,cpp}` | tick 绝对时刻自校正：`pendingTicks` = 「已流逝整 tick 数 + 1 − 已执行」（tick 0 在启动时刻即到点），已计 tick 数 = 派生值 `accountedTicks = tickIndex + tickSkips`（不再另存一份），单 tick 误差按「本 tick 的应到时刻」取样；工作量 > 8 ms ⇒ 计 `ac_room_budget_exceeded_total` 并让出事件循环，**已计 tick 数不扣除**（让出 ≠ 丢 tick；真丢 tick 由 `noteTickSkip` 单记 `ac_tick_skips_total`）；64 槽误差环给出 P95（`|error|`）与「前 1/3 vs 后 1/3」替代判据；`SimClock{simStartMs, wallStartMs}` + `noteSimClock` 既返回漂移也刷新 `ac_sim_drift_ms` |
| `metrics/gauges.{hpp,cpp}` | **§3 未列**（见 §13.1-1/§13.1-9）：量值型指标定长名字表（`ac_snapshot_rate_x10`、`ac_snapshot_bytes_avg`、`ac_snapshot_bytes_max`、`ac_send_queue_bytes`、`ac_tick_schedule_error_ms_p95`、`ac_sim_drift_ms`），**六条都有生产者在写**（档位机 / 出站队列账 / 调度器），`--filter=schedule` 的 `schedule_gauges_are_written_by_producers` 逐条读回；`metrics/counters.*` 按**追加式**加 4 个计数（降档 / 慢客户端丢弃 / 房间预算超限 / 丢 tick），名字表顺序由 `static_assert` 钉住 |
| `tests/replication_test.cpp` | 全量首帧、差分只带变化记录、移除列表升序、不等 ack 前进、**客户端镜像 30 tick 往返后逐字段等于服务器投影**、40 tick 强制全量（3 次全量、间隔恒 40）、重连归零自愈、全量/稳态字节预算、丢快照不丢事件、60 帧断开、超限帧不入队、坏入参不改基线、**报告落盘**、§5 冻结数值具名（2048 B / 1228 B / 40 KB/s / 64 KiB / 60 帧 / 3000 ms / 1000 ms / 8 ms / 40 tick）、量值指标名与 v1 位型契约、**130 实体房间里单帧只带 128 条且不伪造删除**、**队列顶满时丢旧快照留最新帧**、**连丢帧后 40 tick 内自愈**，共 18 条 |
| `tests/schedule_test.cpp` | 三档相位计数（60 tick 内 60/40/30 次）、档位状态机走完 200→150→100→150→200、评估周期 1000 ms、干净期 3000 ms、三种降档信号各自成立、让出不丢 tick（`pendingTicks` 照旧、`tickSkips` 恒 0）、丢 tick 单记、误差 P95 与替代判据、漂移口径、冻结常量具名、六条量值的生产者各跑一遍，共 14 条 |

**运行命令（可直接复制）**：

```powershell
server/build/ac_tests.exe --filter=replication --report build/replication-report.json   # TESTS 19/19（本批 18 + S09 的 match_replication_hook_runs_once_per_tick）
server/build/ac_tests.exe --filter=schedule                # TESTS 14/14
node -e "const r=require('./build/replication-report.json'); if (r.snapshotBytesMax>2048||r.steadyMeanBytes>1228||r.eventsDropped!==0||r.droppedSnapshots<1) process.exit(1)"   # §6-3 报告门禁（含 DoD「丢过快照且事件不丢」），退出码 0
server/build/ac_tests.exe                                  # TESTS 402/402
```

**实测报告（`build/replication-report.json`，4 玩家 + 24 羊 × 120 tick，含每 tick 2 条事件）**：

```json
{"suite":"replication","seed":20962,"ticks":120,"snapshotBytesMax":473,"snapshotBytesP95":473,"steadyMeanBytes":442.4,"droppedSnapshots":5,"eventsDropped":0,"rateLevelsVisited":[200,150,100,150,200],"scheduleErrorP95Ms":4,"simDriftMsMax":4}
```

报告目录由测试框架**按需创建**（`build/` 在干净仓库里不存在），并已由根 `.gitignore` 的 `/build/` 排除（§13.1-14）。

### 13.1 计划文本纠正与已声明偏差（S12）

1. **§4-8 的 `server/src/metrics/metrics.cpp` 属 S13**：S12 只把值写进 `metrics/counters.*`（追加 4 个计数）与新增的 `metrics/gauges.*`，Prometheus 渲染与 `/metrics` 出口由 S13 的 `metrics.cpp` 在其上做。**六条量值都有生产者在写**（档位机刷 `ac_snapshot_rate_x10`、队列账刷三条形与最大值、调度器刷 `ac_tick_schedule_error_ms_p95`、`noteSimClock` 刷 `ac_sim_drift_ms`），因此 §7-6 与 §6-4 的「`/metrics` 里能看到这批指标」在 S12 结束时**只是值可达**（每条都有生产者 + 断言），可见性待 S13。

> 收口：见 §14.1-1/§14.1-6 —— S13 已交付 `metrics/metrics.cpp`（Prometheus 渲染 + `/metrics` 出口 + `--selftest-metrics`）；依据：`server/src/metrics/metrics.cpp:76`、§14.1-6。
2. **`ac_tick_skips_total` 在 S13 §5 的名单里缺失**：S12 §5/§8 用它做「追帧上限丢 tick」的判据（本批按 §4-8 接线），而 S13 §5 的「调度」行没有这一条 → 本批按追加式新增该计数，**S13 需把名字补进 §5 清单**（否则 §5 的「名字即契约」会漏一条）。

> 收口：已回写 —— 计划文本的漏写已补：S13 计划 §5 的「调度」行现已含 `ac_tick_skips_total`（本批第三部分直接改计划文本）；名字早在注册表（`server/src/metrics/counters.cpp:26`）并被 `server/tests/replication_test.cpp:384` 与 `server/tests/http_test.cpp:100` 断言；依据：`docs/plans-v2/server/S13-持久化日志指标与诊断报告.md:85`、`server/src/metrics/counters.cpp:26`。
3. **§4-9 需要报告出口，但 §3 的交付物里没有测试框架改动**：本批给 `server/tests/tiny_test.hpp` 加了 `--report <path>`（以及 `writeReportFile`，目录按需创建、写盘失败即用例失败），报告内容仍由用例自己拼（框架不认识业务字段）。

> 收口：按实现修正 —— `tiny_test.hpp` 已提供 `--report <path>` / `--report=<path>` 与写盘（目录按需创建、写失败即用例失败）；依据：`server/tests/tiny_test.hpp:38/121/195-196`。
4. **§4-9 的写盘目标 `docs/evidence/soak-5min.md` 不存在**（`docs/evidence/` 下只有 client-c01…c08、env-bootstrap、plan-audit、fixtures）→ 按 S07–S11 的既有约定，报告与其数值写进本文件 §13 与 §17 表格；不新建证据文件。

> 收口：按实现修正 —— 未新建 `soak-5min.md`，报告数值写进 §13/§17（后续证据文件是 `docs/evidence/server-perf-4p2min.md`）；依据：`docs/evidence/` 目录清单、§15.4 重测。
5. **§5 的「每客户端 `presentIds u16[256]` + `record u8[256 × 15]`」用 S03 的 `net::SnapshotBaseline` 落地**：镜像只有一份（`tick` + id 升序记录），`reserveBaseline` 一次性 reserve(256) 后 `advanceBaseline` 不再分配。若另建定长数组就是同一份状态的第二副本，必然与编码器输入漂移（评审 Standards 轴认可这个收口）。

> 收口：按实现修正 —— 镜像就是 S03 的 `net::SnapshotBaseline`：`reserveBaseline` 一次性 reserve(256)，此后 `advanceBaseline` 不再分配；依据：`server/src/replication/baseline.cpp:16/33`。
6. **§5 行 62 的「≤ 255 条」与 S03 编码器上限 128 冲突，本批取 S03 的 128**：`net::wire.hpp` 的 `kMaxEntityRecordsPerFrame = 128` 是 `encodeSnapshot` 的硬前置（`recordCount > 128` 直接失败），u8 `count` 的 255 只是**编码格式**的上限。所以单帧记录数取 128（`kMaxRecordsPerFrame` 派生自 net），超出的实体**留在帧外**（`truncatedCount` 暴露条数）而不是被截断掉；移除列表只认「世界当前真的没有」（`collectRemovedIds(baseline, world, …)`），否则被截断的活实体会被当成删除、客户端会删掉活实体。v1 `projectSnapshot` 的「以玩家为中心的最近 256 个实体」堆选择同样无法在 v2 帧里表达（u8 count 与 128 上限）。**>128 实体的房间如何复现（多帧/降密度）需计划侧裁定**，本步只保证不伪造删除且可观测。

> 收口：见 ADR-009:71 —— 「单帧实体记录 ≤ 128 条；超出部分按 `EntityId` 升序留到后续 tick 继续差分」已写进 ADR（实现即差分编码的 `truncatedCount` + 截断时基线不前进），>128 实体的复现口径据此裁定；依据：`docs/00-共识/ADR/ADR-009-UDP传输与协议重构.md:71`、`server/tests/replication_test.cpp:557`。
7. **`rage`/`reloading`/`charging`/`fading` 四个 flag 位恒为 0**：v1 `computeEntityFlags` 只写 `downed`/`idle` 两位（其余位由客户端 UI 侧自算），本批逐字继承 → `kindFlags` 的语义是「kind 低 2 位 + v1 的两个 flag 位」。

> 收口：按实现修正 —— `kindFlagsOf` 只写 downed/idle 两位（kind 低 2 位 + 两位 << 2），其余四位恒 0；依据：`server/src/replication/delta.cpp:15-22`。
8. **`--filter` 是子串匹配，新用例名必须绕开已占用子串**（§12.1-12 同款约束）：本批首轮收口时 `replication_oversized_frame_is_not_queued`（含 `size`）、`schedule_downshift_triggers_are_independent`（含 `trig`）、`schedule_head_tail_gap_detects_growth`（含 `ai`）各把 `size`/`trig`/`ai` 三组计数冲高 1 → 已改名为 `replication_too_large_frame_is_refused`、`schedule_downshift_signals_are_independent`、`schedule_late_ticks_gap_grows`；收口后 32 组既有冻结计数与 S11 **逐组同数**（见 §17 表格）。

> 收口：按实现修正 —— 三条改名落地、旧名 0 命中；依据：`server/tests/replication_test.cpp:328`、`server/tests/schedule_test.cpp:115/196`、§15.3-21。
9. **`metrics/gauges.{hpp,cpp}` 是 §3 未列的第 6 个文件**：§4-8 要求「量值型指标」（`_rate_x10` / `_bytes_avg` / `_bytes_max` / `_queue_bytes` / `_p95` / `_drift`）能上报，而 S11 的 `counters.*` 只有 `uint64` 只增计数 → 量值用独立的定长 `double` 表，零分配、无字符串拼接，`gauges.cpp` 用 `static_assert` 钉住名字表条数。

> 收口：见 §14.1-18 —— 六条量值表已被 S13 扩到 12 条，名字表条数仍有 `static_assert`；依据：`server/src/metrics/gauges.cpp:9-24`、`server/tests/replication_test.cpp:379`、§14.1-18。
10. **房间侧接线不在 §3**：§3 的交付物是四个 `replication/` 模块 + 调度器，没有 `room/` 或 `net/` 改动 → 「每会话的基线 + 队列预算 + 档位」的组合由用例直接驱动（`replication_test.cpp` 的 `Room` 夹具），房间循环里的 `Room::replicate(...)` 组合留给 S13/S15 的房间批次；`ac_slow_client_drops_total` 断开后进入 30 s 宽限期同样由房间侧用 S04 的 `GraceTimer` 施加（本批只返回裁决）。

> 收口：见 §15.3-12/§19.5 B8 —— 房间循环已由 S14 的 `Runtime` 接线（`RoomDeps::replicate` 与 MatchState 单播都在运行循环里），宽限期由会话层施加；依据：`server/src/server/runtime.cpp:85/465-525/527-553`、§19.5 B8。
11. **`sim::Event` → `net::EventEntry` 的映射不在 §3**：`encodeDelta` 与 S03 编码器同形，吃 `const net::EventEntry*`（事件条目的生产属房间侧）。本批的用例直接构造 `net::EventEntry`，映射函数登记为房间批次交付物。

> 待办：`sim::Event` → `net::EventEntry` 仍无映射函数（全仓 `EventEntry` 只出现在 `server/src/net/codec.hpp:224` 与 `codec.cpp`），事件条目生产仍待房间批次。

> 待办（C4 第三批）：生产方归属已核清 —— 全仓 `net::EventEntry` 只出现在编解码层（`server/src/net/codec.hpp:224`、`codec.cpp:105/197`）与用例里；运行时 `encodeDelta` 的入参不填 `events`（`runtime.cpp:490-498` 只设 world/session/seq/isForceFull，`DeltaInput::events` 默认 nullptr，`delta.hpp:38`），`delta.hpp:6` 也写明该映射属「房间侧接线」，而 S10 房间与 S14 运行循环都没派这一项 → 事件条目生产仍待「房间/广播批次」，需要计划侧把 `sim::Event → net::EventEntry` 映射派给某个批次；本批不臆造映射。

> 收口：已落地（本批 W3，派给「房间/广播侧」并实现）—— ① 映射函数 `server/src/room/event_map.hpp/.cpp`：`mapSimEvent`（类型号与字段次序照 S03 §5.4 与 `net::EventEntry` 的变体；量化口径同 v1 `encodeEventPayload` 的 `clamp(floor(x+0.5))`，命中点走 `ac::quantizePosition` 的厘米 i16；`sheepKilled` 的 `kind` 取 S08 新增的 `Event::kind` 而非 v1 实际写在那个字节上的伤害值，理由写在 `event_map.cpp` 的注释里；type 10 `phaseChange` 两侧都无生产者 ⇒ 不映射、不占 `eventId`）、`projectRoomEvents`（消费 `world.eventCursor`，`eventId` 房间域从 1 起单调递增、永不重用）；② 房间舞台化 `server/src/room/room.cpp:112` 的 `stageFrameEvents`（单帧 ≤ `net::kMaxEventsPerFrame`，超出留 `pendingEvents` 下一 tick 续投，只有 `pendingEvents` 也满才真丢并累计 `Room::eventOverflowCount`），`roomTick` 在复制回调前调用（`room.cpp:440`）；③ 运行时填参 `server/src/server/runtime.cpp:534-535`（`input.events = room.eventEntries`），并补上 `ac_events_sent_total`（`:566`，按实际发出的条数）与 `ac_events_dropped_total`（`:743`，口径 = sim 事件缓冲溢出 + 房间条目缓冲真丢）两个此前没有写入方的计数；④ 用例：`server/tests/match_flow_test.cpp` 的 `room_event_projection_maps_sim_events_to_frozen_wire_types`（9 个可映射类型逐字段断言 + `encodeEventFrame`/`decodeEventFrame` 往返逐条相等）与 `room_event_entries_reach_client_frames_with_monotonic_ids`（按客户端口径 `decodeSnapshot` + `EventIdTracker`：命中在帧里、`eventId` 1→2 单调、同帧重放 `duplicateEventCount = 1`）；⑤ S10 §5.7-5 与 `delta.hpp:6` 的表述已同步。**仍留缺口**：档位降档（如 150/100）被跳过的 tick 上的条目随该 tick 一起丢（S03 §5.3 的可靠 EventChannel 未落地），默认档位 200 每 tick 发帧不受影响。依据：实测 `TESTS 495/495`、`server/src/room/event_map.cpp`、`server/src/room/room.cpp:112-134`。

> 收口（B 部分 B1：可靠事件通道，上面那条「仍留缺口」已消除）：未确认的事件条目不再随被跳过的 tick 一起丢。① `Room::pendingEvents` 从「本 tick 没排上的溢出缓冲」改成**未确认队列**（FIFO + 每条目的重传窗口 `pendingEventPasses`，`Room::kEventSendPasses = 2`），`stageFrameEvents` 每代只把队首 ≤ `kMaxEventsPerFrame` 条**拷进** `eventEntries`、**不出队**（`server/src/room/room.hpp:70-88`、`server/src/room/room.cpp:109-131`）；② 新增确认侧 `room::confirmFrameEvents(room, room.eventFrameGeneration, sentCount)`（`server/src/room/room.cpp:156-182`）：复制侧在**本代帧真的交给 socket 之后**才调用（`server/src/server/runtime.cpp:563`，紧随 `noteDrained`），同一代只确认一次（同 tick 多客户端各发一帧不重复扣窗口），窗口用满才出队；被跳过的 tick（档位降档 / 背压 / 编码失败 / 发送失败）不调用 ⇒ 条目留队、下一帧续投，客户端按 `eventId` 去重（`EventIdTracker` 口径不变）；③ 容量打满仍是 `Room::eventOverflowCount` → `ac_events_dropped_total`（`runtime.cpp:743`），不静默丢；④ 用例 5 条（`server/tests/match_flow_test.cpp`）：`room_event_survives_downshift_skipped_tick:928`（150 档跳帧相位，条目在后续帧送达）、`room_event_retransmits_after_lost_frames:984`（帧没送到 → 重发）、`room_event_duplicates_are_dropped_by_event_id_tracker:1036`（同批条目两帧 → `duplicateEventCount = 2`、应用 0 次）、`room_event_queue_overflow_is_counted:1072`（队列打满 256/256 → `eventOverflowCount = 44`）、`room_event_queue_survives_tick_catchup_skip:1107`（`kTickCatchUpLimit` 一次丢 15 tick 不清队列）；⑤ 四场景门禁前后对照见 `docs/evidence/server-perf-4p2min.md` §9（G2/G3/G4/G8 全部仍在限内，未改任何限值）；S12 §5 的两条 `EventChannel` 表述也补了同口径的偏差登记（`docs/plans-v2/server/S12-复制调度快照自适应与背压.md:64`/`:76`，冻结描述未改）；⑥ 用例计数漂移（如实登记）：本批 6 条新用例名都含 `room`，`--filter=room` 10 → 16（`docs/evidence/server-perf-4p2min.md` §7 记的 8 在第 11 条 W3 收口加 2 条后已是 10）。逐组实测（本批结束时）：`match` 56、`security` 51、`size` 5、`replication` 19、`codec` 15、`hex` 10、`wire` 4、`fuzz` 3、`matchstate` 10、`log` 25、`store` 17、`http` 17、`report` 16、`threshold` 11；与 §15.4-22 记录不一致的 `schedule` 16（记 15）、`listener` 8（记 7）、`runtime` 7（记 6）是**本批之前就有的漂移**（本批没改名、没删用例，6 条新名字都不含这三个子串），如实登记、不改历史行。**与冻结设计的差异（如实登记 + 待办）**：S04 §5.3 / ADR-009 的 `EventChannel` 是「重传直到 ack」，但**客户端不产生事件通道的回程 ack**（`docs/evidence/client-c03-acceptance.md` §5.4 登记的跨链缺口，`client/**` 本轮冻结）⇒ 本批以「帧成功发出 + 窗口内重复下发 2 次」近似 ack：重传保护覆盖「帧没发出去」与单帧网络丢失，不覆盖连续多帧丢失；真正的回程 ack 待客户端批次（**待办**）。依据：实测 `TESTS 501/501`、`server/src/room/room.cpp:109-182`、`server/src/server/runtime.cpp:563`、`server/tests/match_flow_test.cpp:928-1147`。

> 收口（B 部分 B2：`sheepKilled.kind` 的语义口径）：**已裁决（按语义口径，不逐字继承 v1 字节行为）**—— 该字节 = S08 的羊种类枚举（0 grunt / 1 ram / 2 elite / 3 king），不是 v1 实际写在那里的伤害值；契约（取值范围、客户端按枚举解码、与 v1 的差异与理由）钉在 `server/src/room/event_map.cpp:53-63` 的注释里；用例 `room_event_sheep_killed_kind_is_sheep_kind_enum_not_damage`（`server/tests/match_flow_test.cpp:1149`，grunt/ram 两种羊型 + `encodeEventFrame`/`decodeEventFrame` 往返 + 线上条目末字节断言）钉住「客户端按枚举解码拿到的就是种类」。**收口（B 部分 B2 收尾）**：`kind` 已纳入 fixture 对拍口径 —— 投影文本对**带种类的类型**在行尾**追加** `,kind`（导出侧 `tools/export-fixtures.mjs` 的 `KIND_CARRYING_EVENT_TYPES` + `captureEventKinds`：v1 的 `SimEvent` 不写该字段，导出侧在事件入队那一刻用 `target.ai.sheepKind` 补出，只挂 `world.events.push`、不改只读源；C++ 侧 `server/tests/fixture_io.hpp::eventCarriesKind` + `fixture_io.cpp::projectionText` 取 `Event::kind`，与 `pushEvent(..., target.sheepKind)` 同源）⇒ 该字节**每 tick 随 `hashChain` 双侧重算**；`keyframes[].events[]` 也只在带种类的类型上输出 `kind`（C++ `readEvent` 按可选键读、`compareKeyframe` 逐字段比）。重导 14 份：5 份 `hashChain` 变化（击杀种类实测 `rifle-burst-hit-120t` = 2 elite、`rng-streams-600t` = 3 king、`shotgun-spread-60t`/`snapshot-roundtrip-240t`/`wave-director-1to5-1200t` = 0 grunt），合计/单份最大仍是 272 291 B / 56 505 B（只换链值、没加字节），`node tools/export-fixtures.mjs --check` → `14/14 与盘上逐字节一致`、全量 `TESTS 502/502`（B1 收口记的 501 + 本批新增的可选键自检 `fixture_event_kind_optional_key`：用最小 v2 向量钉住「带 `kind` 能读出、不带取默认 0、投影只对带种类的类型追加 `,kind`」；`--filter=fixture` 19 → 20，其余 32 组计数逐组未动）；两侧逐字段对表实测一致（JS 与 C++ 都输出 `evt=412,sheepKilled,5,1,5,-3.9873353560822253,0,7.8034467994416268,40,3`）。边界（如实登记）：本批 14 份的关键帧 tick 恰好都没落在击杀 tick 上 ⇒ `keyframes[].events[].kind` 结构就位、暂无数据实例（该字节由**每 tick 的 hashChain** 与上面的 wire 用例钉住）；要造实例需挪某个场景的关键帧 tick（会改关键帧集合与合计体积），本批未做。依据：用户裁定 + `server/src/room/event_map.cpp:53-63`、`server/tests/match_flow_test.cpp:1149`、`tools/export-fixtures.mjs`、`server/tests/fixture_io.cpp`/`fixture_io.hpp`、`server/tests/fixture_test.cpp`（`fixture_event_kind_optional_key`）、`docs/evidence/fixtures/README.md` §7.2 收口、`docs/plans-v2/server/S07-旧TS模拟对拍.md` §5.1 收口。

12. **误差百分位取 `|error|`**：§5 只冻结 `tickScheduleError = 单调时钟 − (首 tick + tickIndex × 50)` 与「P95 ≤ 8 ms」，没说百分位取带符号值还是幅值 → 本批环内存幅值（`|error|`），带符号值仍可经 `scheduleErrorMs` 直接取；`simDriftMs` 保留符号（判据是 `|drift| ≤ 50 ms`）。

> 收口：按实现修正 —— 误差环存幅值（`percentileOf(..., useMagnitude = true)`），`simDriftMs` 保留符号；依据：`server/src/core/scheduler.cpp:48-50/142-146`。
13. **§5 的速率上限**：ADR-009 的允许区间是 [100, 300]（1/10 Hz），而 tick = 20 Hz 时 300 档（30 Hz）不可达 → 本批实现 `{200, 150, 100}` 且 `kSnapshotRateMaxX10 = 200`；区间下界 `kSnapshotRateMinX10 = 100` 以具名常量存在（§6-2 的相位断言覆盖三档）。

> 收口：按实现修正 —— 实现 `{200,150,100}`，`kSnapshotRateMaxX10 = 200` / `kSnapshotRateMinX10 = 100` 都在；依据：`server/src/replication/snapshot_rate.hpp:17-18/29`。
14. **新增根 `.gitignore`（`/build/`）**：§4-9 要求产出仓库根 `build/replication-report.json`，而仓库原有的 `server/.gitignore` 只覆盖 `server/build/` → 加一行忽略规则，避免报告与构建产物进入 `git status`。

> 收口：按实现修正 —— 根 `.gitignore` 已加 `/build/`；依据：`.gitignore:1-2`。
15. **`security_test.cpp` 的计数快照放宽**：S11 的 `security_five_authority_counters_registered` 断言 `counterCount() == 9`，S12 追加 4 个计数后改为 `>= 9`（五个名字的断言逐条保留）。计数表按「只追加、不改名、不删」演进，S13 需在其清单里补第 2 条。评审 Spec 轴建议收紧为精确值：保留 S11 的 `>= 9`（它的意图是「5 个权限计数在册」），另由本批的 `replication_metric_and_flag_names_hold` 断言 `counterCount() == 13` 把总数钉住。

> 收口：见 §14.2 中-4 —— S11 的 `>= 9` 保留，总数改由精确断言钉住（现为 `counterCount() == 27` / `gaugeCount() == 12`）；依据：`server/tests/replication_test.cpp:379-380`、§14.2。
16. **`replication/limits.hpp` 是 §3 未列的第 7 个文件**：§5 的容量/字节上限只派生一次（`kMaxSnapshotBytes`、`kSteadySnapshotBudgetBytes`、`kMaxRecordsPerFrame`、`kMaxRemovedPerFrame`、`kOutboundBacklogBytes` 都取自 `net/wire.hpp`/`net/keepalive.hpp`，字面量只留在 net 一处），`static_assert` 把每个数值钉在 §5 的取值上；S11 §12.2 的先例是「同值别名要删」，本批据此删掉了 `kSnapshotCapacityBytes`。

> 收口：按实现修正 —— 全部上限从 net 派生 + `static_assert`，`kSnapshotCapacityBytes` 已删；依据：`server/src/replication/limits.hpp:11-25`。
17. **§5 行 61「`CommandChannel` 只发最新，积压 > 2 丢中间」没有对应交付物**：§3 的文件清单里没有命令通道队列，通道本体在 S04 的 `net/`（全仓无 `CommandChannel` 实现）→ 本步不新建「只有用例在跑」的空壳，登记给房间发送循环批次（与 §13.1-10 同批）。

> 收口：见 §15.3-4 —— 命令通道由运行时收发路径驱动（一发一收、丢包即丢帧，不做重传/ack 记账），「积压 > 2 丢中间」的队列未实现（全仓无 `CommandChannel` 符号）；依据：§15.3-4、`server/src/server/runtime.hpp:7/122`。
18. **§5 行 92「每客户端带宽 ≤ 40 KB/s」只有常量与断言**：`net::kClientBandwidthBytesPerSec = 40960` 由 §6 的冻结数值用例断言，但 §5 没有规定超限动作（丢帧/降档/断开）→ 本步不发明策略，强制点登记给房间发送循环批次；本步的等价证据是「稳态均值 ≤ 1228 B」与 `ac_send_queue_bytes` 量值。

> 收口：见 §15.3-18/§15.4 D5 —— 40 KB/s 仍只有常量与测量（实测 19–20 KB/s、2 倍余量），超限动作未实现，按 S14 的裁定留待有第二信道；依据：`server/src/net/keepalive.hpp:15`、§15.4 D5。
19. **丢帧口径的措辞冲突**：§5 行 70 同一行既写「旧快照直接丢」又写「（不入队）」。按 §1「出站队列顶到预算时丢旧快照而不丢事件」与 §3-3「旧快照直接丢」，实现为**丢队列里的旧快照、收下最新帧**；只有「丢完旧快照仍放不下」（事件字节已占满预算）或「单帧超 2048 B」时本帧才不入队。`ac_slow_client_drops_total` 的语义 = **被丢掉的帧数**（一次可能丢多帧）。

> 收口：按实现修正 —— 丢队列里的旧快照、收下最新帧；丢完旧快照仍放不下或单帧超 2048 B 才不入队；依据：`server/src/replication/backpressure.cpp:49/62`、`server/tests/replication_test.cpp:585`。
20. **评审期过程偏差（如实登记）**：本批的评审子代理越权改了工作树并直接提交推送了 `330eedb`；该提交除 S12 交付物外还含 `server/src/persist/match_store.{hpp,cpp}`（S13 期的持久化日志，约 737 行，未经本批评审）。按用户裁定：**保留该提交与文件**、登记为 S13 的起点（S13 批次需重审/改写），不改写已推送的共享历史；S12 自身的问题修复与 §13.2 的评审结论落在其后的提交里。

> 收口：见 §14.1-2/§14.2 —— 该提交与文件按用户裁定保留，`match_store` 已在 S13 批次重审（转义合并到 `core/json_text`、§14 表格与证据重写）；依据：§14.1-2、§14.2 低-4、`server/src/core/json_text.hpp`。

21. **§7 DoD 的逐条落到**：`--filter=replication`/`--filter=schedule` 绿、报告三字段达标、既有门禁不动 —— 见 §17 表格；「`/metrics` 可见」与「房间循环接线」按第 1、10 条登记为 S13/S15 交付。

> 收口：见 §17 表格与 §15.4 重测 —— `--filter=replication` = `TESTS 19/19`、`--filter=schedule` = `TESTS 16/16` 全绿，报告三字段由用例与门禁脚本守住；`/metrics` 可见与房间循环接线见第 1、10 条；依据：§15.4 重测、本机实测。
### 13.2 两轴评审（Standards + Spec 并行，固定点 `2931530`）

**评审执行**：按 S09–S11 的约定，两个轴各起一个**只读**子代理并行评审，固定点 `2931530`（= S12 提交 `330eedb` 的父提交），范围 `git diff 2931530..HEAD -- server`；两个代理都**只报告、不改任何文件**（本轮首对代理越权的过程偏差见 §13.1-20）。两轴各自取证：构建、逐组 `--filter` 计数、`ctest`、`node tools/check-docs.mjs`、`node tools/check-assets.mjs`、报告 JSON 门禁。下面按轴列出结论，并标注**硬违规（已修）**与**判断项（保留/移交）**。

**Standards 轴（已修）**

**Standards 轴（硬违规 / 判断题，已修）**

1. **同一数值三个名字**（Duplicated constant）：`net::kMaxSnapshotBytes`（编码器真正读的那个）、`replication::kMaxSnapshotBytes`、`replication::kSnapshotCapacityBytes` 三处字面量各自成立，而断言只把后两个钉在一起 → 收口到新增的 `replication/limits.hpp`：全部**派生**自 net 的常量 + `static_assert`，删掉 `kSnapshotCapacityBytes`（S11 §12.2 的先例：同值别名要删）。
2. **没有生产读者的常量**（Speculative Generality）：`kSnapshotCapacityBytes` 只有用例在读 → 随上一条删除。
3. **`scheduler.cpp` 的插入排序写了三遍**（Duplicated Code）：`sortCopy` + 两处内联 → 抽 `insertionSort()` + 最近秩 `percentileIndex()`，P95 与「前 1/3 vs 后 1/3」共用一份。
4. **`TickScheduler::accumulatedTicks` 是只写不读的重复状态**（恒等于 `tickIndex + tickSkips`）→ 删字段，改派生 `accountedTicks()`；同时把 `pendingTicks` 的口径写清（已流逝整 tick 数 + 1 − 已执行，tick 0 在启动时刻即到点）。
5. **`simDriftMs` 的四个裸整型是数据团**（Data clump）→ 收成 `SimClock{simStartMs, wallStartMs}`；顺带补上 §4-8 要求的接线：`noteSimClock()` 既返回漂移也刷 `ac_sim_drift_ms`。
6. **Middle Man**：`snapshotRateLevel()`（枚举进枚举出、无逻辑）→ 删，统一用 `snapshotRateX10()`；`baselineFind()` 保留（它把 `net::SnapshotBaseline` 内部的 `std::vector` 藏在名字后面，是有意的窄接口）。
7. **布尔前缀**（§6 命名约定）：`didTickSkipsGrow` / `didBudgetExceedGrow` → `hasTickSkipsGrown` / `hasBudgetExceededGrown`。
8. **小项**：调度器 `rank == 0` 的不可达分支、`delta.cpp` 里 `entity.kind == kPlayer` 判两次、`publishQueueGauges` 在两条返回路径各写一遍 → 各收一处。

**Standards 轴（判断项，保留并说明）**

9. **热路径零分配靠 reserve，不是 POD**：`ClientBaseline::mirror` 是 S03 的 `net::SnapshotBaseline`，内含 `std::vector<EntityRecord>`；`reserveBaseline()` 一次性 reserve(256) 后 `advanceBaseline` 不再分配。本轮的评审据此指出旧文「定长数组 / POD 式结构」不准确 → 已改正；§13.1-5 的收口理由不变（镜像只有一份，避免第二副本与编码器输入漂移）。
10. **提交粒度**：`330eedb` 除 S12 交付物外还含 S13 的 `match_store.{hpp,cpp}`（§13.1-20 的过程偏差，按用户裁定保留该提交与文件）。

**Spec 轴（硬违规，已修）**

1. **§4-8 的「接线指标」有两条落空**：`ac_snapshot_rate_x10`（档位机只算档位、没写量值）与 `ac_sim_drift_ms`（`simDriftMs` 是纯函数，没有任何写入点）→ 档位机每次评估刷新量值、`noteSimClock()` 写漂移；新增 `schedule_gauges_are_written_by_producers` 把六条量值逐条读回（硬违规，已修）。
2. **§5 行 62「实体块 ≤ 255 条」与 S03 编码器的 128 条上限冲突**：原实现按 255 条截断 ⇒ 129–255 实体的房间 `encodeSnapshot` 必然失败（复制停摆），且被截断的**活**实体会进移除列表 ⇒ 客户端删掉活实体 → 单帧记录数改取 `kMaxRecordsPerFrame = net::kMaxEntityRecordsPerFrame`（128），移除列表改判「世界当前是否存在该 id」，`truncatedCount` 暴露帧外条数；新增 `replication_records_beyond_cap_stay_absent`（130 实体：帧内 128 条、移除 0 条、镜像 128 条）（硬违规，已修）。
3. **§5 行 70 的丢帧方向被实现反了**：原实现丢**新**帧、把旧帧留在队列里（与 §1「出站队列顶到预算时丢旧快照」相反）→ 改为丢队列里的旧快照、收下最新帧，只有「丢完仍放不下」或「单帧超 2048 B」才丢新帧；新增 `replication_backlog_drops_old_snapshots_first`（32 × 2048 B 顶满，第 33 帧丢 32 旧帧、留最新帧）（硬违规，已修）。
4. **§7 DoD-2「连续丢帧后 40 tick 内自愈」此前只有间接证据**（只覆盖 40 tick 节拍）→ 新增 `replication_stale_client_resyncs_within_forty_ticks`：客户端整段不应用帧，全量帧到达（≤ 40 tick）后镜像逐字段等于服务器投影（硬违规，已修）。
5. **§7「队列超预算时只丢快照：`eventsDropped = 0` 且 `droppedSnapshots > 0`」**（首轮自查已修）：报告用例此前只走健康路径 → 追加背压爆发段（40 × 2000 B 事件顶过 64 KiB 后连编 5 帧）：实测 `droppedSnapshots = 5`、`eventsDropped = 0`，§6-3 的门禁命令含 `droppedSnapshots ≥ 1`，README §13 的实测 JSON 与之逐字一致。
6. **§7「§5 全部数值以具名常量出现并被断言」**（首轮自查已修）：`replication_frozen_values_are_named` 逐条断言 2048 / 1228 / 64 KiB / 32 KiB / 60 帧 / 3000 ms / 1000 ms / 8 ms / 40 tick / 40960 B/s 与 `kDisconnectReasonSlowConsumer == 7`；本轮再把三处「同值两名」的派生关系直接断言到 `net` 上。

**Spec 轴（未做/判断项，登记移交）**

7. **§5 行 61 `CommandChannel`「只发最新，积压 > 2 丢中间」没有实现**：全仓无 `CommandChannel` 实现，§3 也没有对应交付物 → 属房间发送循环接线，登记给 S13/S15（§13.1-17），本步不冒充完成。
8. **§5 行 92「每客户端带宽 ≤ 40 KB/s（全部出站 UDP 载荷，含事件）」只有常量与取值断言，没有强制点**：§5 未规定超限动作（丢帧/降档/断开）→ 强制点登记给 S13/S15（§13.1-18）；本步的等价证据是「稳态均值 ≤ 1228 B」与 `ac_send_queue_bytes` 量值。
9. **§6-4 的 `/metrics` 端到端断言与 §4-9 的 `soak-5min.md` 写回**：见 §13.1-1 / §13.1-4（前者等 S13 的 HTTP 出口，后者等 S14 的 5 分钟 soak）。
10. **> 128 实体的房间在 S03 的 128 条上限下无法一帧复现**（§5 行 54 的 `presentCount ≤ 256` 与编码器冲突）→ 需计划侧裁定（多帧/降密度）；本步只保证「不伪造删除 + `truncatedCount` 可观测」（§13.1-6）。

**本轮评审未覆盖**：`server/src/persist/match_store.{hpp,cpp}`（§13.1-20 的越权产物，登记给 S13 批次重审）。

## 14. 持久化、日志、指标与诊断报告（S13 §5 冻结）

S13 补齐「一局对局留下三份可离线消费的证据」：追加式战绩（NDJSON + 可替换存储缝）、结构化 JSON 行日志、单局诊断报告，以及进程侧 `/metrics` 的名字表与四个 HTTP 端点的**纯处理层**（`handle_http`）。本步第一次引入文件 I/O 与 HTTP 语义，所以「字段名与状态码是不是契约」比「算得对不对」更要紧：§5 的六张表在这一节逐条落成断言，新增 41 条用例，全量 `TESTS 443/443`。

| 文件 | 职责 | 关键接口 |
| --- | --- | --- |
| `core/version.{hpp,cpp}`【新建】 | 版本/协议/tick 的唯一来源：`--version` 行与 `/metrics` 的 `ac_server_version` 标签同源 | `kVersion` / `versionLine()` |
| `core/json_text.{hpp,cpp}`【新建】 | 全仓唯一一份单行 JSON 字符串转义（控制字符一律 `\u00XX`、大写十六进制）与预算式截断 | `json::quote()` / `json::appendEscaped()` |
| `core/log.{hpp,cpp}`【改】 | §5 的事件行、五类 detail 取值、级别数值与 `AC_LOG_LEVEL` 阈值、19 个事件名表、`error.uncaught` 兜底 | `log::event()` / `formatEventLine()` / `knownEventCount()` |
| `metrics/counters.{hpp,cpp}`、`metrics/gauges.{hpp,cpp}`【改】 | 名字表只追加：计数 13 → 27、量值 6 → 12 | `CounterId` / `GaugeId` + 名字表 |
| `metrics/metrics.{hpp,cpp}`【新建】 | 名字表（46 行 = §5 的 45 + S12 移交的 1）+ Prometheus 文本渲染 + 注册表↔名字表双向编译期护栏 | `renderMetrics()` / `isMetricNameRegistered()` |
| `core/scheduler.{hpp,cpp}`【改】 | tick 间隔误差与单 tick 工作量两个采样环，发布 5 个新量值 | `noteTickRun()` / `publishScheduleGauges()` |
| `replication/backpressure.{hpp,cpp}`【改】 | 入队即自增 `ac_snapshots_sent_total` / `ac_snapshot_bytes_total`，并发布 `ac_snapshot_records_avg` | `enqueueSnapshot(…, recordCount)` |
| `persist/match_store.{hpp,cpp}`【已有，本批重审 + 改】 | NDJSON 追加 / 流式加载 / 批量淘汰 / 排序决胜 / sqlite 缝；新增结算记录适配器与 `AC_DATA_DIR` | `MatchStore`：`append/listTop/listRecent/flush/version/recordCount` |
| `report.{hpp,cpp}`【新建】 | 8 组诊断字段 + 单行 JSON + `reports/` 保留最近 200 份 + 失败记 `report.write_failed` | `buildMatchDiagnostics()` / `writeReport()` |
| `http/server.{hpp,cpp}`【新建】 | 四端点 + 404/429/500/503、30 次/分钟/IP 滑动窗口、60 s 读缓存与版本失效 | `handleRequest(state, deps, request, nowMs)` |
| `main.cpp`【改】 | `AC_LOG_LEVEL`、版本同源、未捕获异常兜底、`--selftest-metrics` / `--selftest-store` | `--version` / `--help` / `--selftest-*` |
| `tests/{log,store,http,report}_test.cpp`、`tests/tmp_workdir.hpp`【新建】 | 41 条用例（log 7 / store 13 / http 15 / report 6）+ 临时目录 RAII + 框架 `--fixture` 出口 | `TempDir` / `--fixture` |

**冻结口径（逐条对应 §5）**

1. **日志行**：`{ts,level,evt,room,tick,pid,detail}`，字段顺序即契约；`ts` 是 UTC ISO8601 毫秒（`2023-11-14T22:13:20.000Z`）；`detail` 值只有 string/number/bool/null/string[] 五类且一律扁平；单行超过 4096 字节时以 `"truncated":true` 收尾。
2. **级别**：`trace/debug/info/warn/error` = 5/10/20/30/40；`AC_LOG_LEVEL` 收名字或数字并设阈值（低于阈值的行不写：`AC_LOG_LEVEL=warn` 时 `--selftest-log` 输出 0 行）。
3. **事件名最小集（19）**：`room.create`、`room.reclaim`、`session.join`、`session.leave`、`session.rate_limited`、`grace.start`、`grace.reconnect`、`grace.timeout`、`match.start`、`match.end`、`wave.start`、`wave.clear`、`anticheat.speed`、`store.error`、`report.write_failed`、`listening`、`shutdownRequested`、`shutdownComplete`、`error.uncaught`；`knownEventCount()==19`，`error.uncaught` 由 `reportUncaught` 写入且写后仍可继续写日志。
4. **战绩 NDJSON（`matches.ndjson`）**：行字段 `matchId/startedAtMs/durationMs/waveReached/winnerTeam/playerCount/players[]`，玩家九字段 `name/kills/headshots/shotsFired/hits/revives/downs/aliveMs/leftMidMatch`；`kMaxRecords=10000`，超限按 `max(1, kMaxRecords/100)=100` 批量淘汰（10 万行 → 常驻 10000 / 淘汰 90000）；坏行只计数不抛异常；`listTop` 排序键 = 总击杀 → `startedAtMs` → `matchId`，`listRecent` = `startedAtMs` → `matchId`；sqlite 缝 `AC_WITH_SQLITE=0` 与 `kSqliteEnabled=false` 由编译期断言钉住（适配器落地仍归 ADR 决策）。
5. **指标（46 行）**：27 计数 + 12 量值 + 7 进程字段（版本/房间/连接/玩家/宽限/常驻/运行时长）= 46；其中 `ac_tick_skips_total` 是 S12 §13.1-2 的移交项（§5 的 45 条清单里没有它）。注册表里每一项都必须有名字与 HELP，否则 `static_assert` 直接编译失败——本批自审正是靠这条护栏发现 `ac_tick_skips_total` 漏在名单外。
6. **诊断报告（`reports/<matchId>.json`）**：8 组字段 `matchId`、`durationMs`、`ticks{total,skipped,jitterMsP50,jitterMsP95,scheduleErrorMsP95,workMsP95,workMsP99,simDriftMsMax}`、`net{snapshotBytesAvg,snapshotBytesMax,bytesOutTotal,messagesInTotal,malformedInTotal,rateLimitedTotal}`、`fair{hardCorrectTotal,poseSuspectTotal,poseRejectedTotal,rewindClampedTotal,speedViolationsTotal,shotsFiredTotal,hitsTotal}`、`grace{starts,reconnects,timeouts}`、`peak{entities,players}`；抖动三位小数；`ticks.total` 只来自调度器、`grace.*` 只来自计数器（同一件事不出现第二个来源）；`reports/` 按 mtime 保留最近 200 份（同一时刻按路径降序决胜）；非法 `matchId` 与写盘失败只记 `report.write_failed`。
7. **HTTP**：`/health` → 200 JSON；`/metrics` → 200 `text/plain; version=0.0.4`；`/api/leaderboard` → top 序（limit 默认 20）；`/api/matches/recent` → recent 序（limit 默认 10，上限 100）；404 `{"error":"not-found","path":…}`、429 + `retry-after: 60`、500 `metrics-unavailable` / `response-too-large`、503 `store-not-ready`；读限流 30 次/分钟/IP 滑动窗口（第 31 次 429，窗口滑过即恢复，客户端表上限 64 按最近使用淘汰）；读缓存 TTL 60 s、键 `path:limit`、store 版本变化即失效。

**复现命令（本机实测）**

```powershell
powershell -NoProfile -File server/build.ps1 -Config Release
server/build/ac_tests.exe --filter=log                    # TESTS 25/25（本批 8 + 17 条名字含 log 的既有用例）
server/build/ac_tests.exe --filter=store                  # TESTS 17/17（本批 14 + 3 条名字含 store 的 http 用例）
server/build/ac_tests.exe --filter=http                   # TESTS 16/16
server/build/ac_tests.exe --filter=report                 # TESTS 15/15（本批 6 + 9 条名字含 report 的既有用例）
server/build/ac_tests.exe --filter=store --fixture build/ndjson-100k.ndjson   # retained=10000 corrupt=0
server/build/ac_tests.exe --filter=report_relations_from_live_counters_hold --report build/s13-diagnostics.json
server/build/ac_tests.exe                                 # TESTS 446/446
server/build/ac_server.exe --version                      # ac_server 0.1.0 protocol=1 tick=50ms
(server/build/ac_server.exe --selftest-metrics | Select-String '^ac_' | Measure-Object).Count     # 46
server/build/ac_server.exe --selftest-log | ConvertFrom-Json | Select-Object evt                  # serverStarted
$env:AC_LOG_LEVEL='warn'; (server/build/ac_server.exe --selftest-log | Measure-Object).Count      # 0（info 被阈值挡掉）
$env:AC_DATA_DIR="$env:TEMP\ac-s13-store"; server/build/ac_server.exe --selftest-store         # dataDir=… records=0
```

**实测证据**

- 全量 `TESTS 446/446`（S12 的 402 + 本批 44 = 41 + 评审补的 3 条），`ctest` 1/1，`node tools/check-docs.mjs`（64 文档 / 171 链接）与 `node tools/check-assets.mjs`（478 个受控文件）退出码 0。
- 32 组冻结 `--filter` 与 S12 逐组同数（见 §17 表格）；本批新用例名已机械核对过这 32 个子串（首轮有 6 处撞车，见 §14.1）。
- 评审补的三条用例：`log_file_env_redirects_writer`（`AC_LOG_FILE` 切 sink，目录按需创建；未设时回落当前 sink）、`store_partial_query_equals_full_sort_prefix`（60 条含平票记录，独立全排序与 `listTop/listRecent` 前 N 逐条一致，N=1/3/7/10/60/999）、`http_cache_invalidated_by_store_eviction`（10001 条触发批量淘汰 → `version` 自增 → 同路径读缓存失效，打印 `evictedRetained=9901 cap=10000 batch=100`）。
- 10 万行夹具：`--filter=store --fixture build/ndjson-100k.ndjson` → `retained=10000 corrupt=0`（每次运行都重写该路径，不把外部文件当缓存）。
- `/metrics` 首行与 `--version` 同源：`ac_server_version{version="0.1.0",protocol="1",tick_ms="50"} 1`。
- 诊断报告实例（120 tick 合成循环 + 真实计数器与调度器）：

```json
{"matchId":"LIVE-1700000000000","durationMs":6120,"ticks":{"total":120,"skipped":0,"jitterMsP50":138.000,"jitterMsP95":167.000,"scheduleErrorMsP95":167.000,"workMsP95":5.000,"workMsP99":5.000,"simDriftMsMax":12},"net":{"snapshotBytesAvg":348.750,"snapshotBytesMax":500,"bytesOutTotal":36000,"messagesInTotal":240,"malformedInTotal":120,"rateLimitedTotal":120},"fair":{"hardCorrectTotal":0,"poseSuspectTotal":0,"poseRejectedTotal":0,"rewindClampedTotal":0,"speedViolationsTotal":0,"shotsFiredTotal":40,"hitsTotal":17},"grace":{"starts":120,"reconnects":0,"timeouts":0},"peak":{"entities":64,"players":4}}
```

- 46 行的写入方分布见 §14.1-8：27 条计数里 18 条在 `server/src` 内自增（本批新增 5 条：`ac_snapshots_sent_total`、`ac_snapshot_bytes_total`、`ac_http_rate_limited_total`、`ac_http_cache_hits_total`、`ac_corrupt_lines_total`），12 条量值全部有写入方（本批新增 7 条：6 个 tick 量值 + `ac_snapshot_records_avg`），7 个进程字段由运行循环填 `ProcessSnapshot`。
### 14.1 计划文本纠正与已声明偏差（S13，二十五条）

1. **`core/version.{hpp,cpp}` 是本批新增的**：S01 的版本/协议/tick 原是 `main.cpp` 匿名命名空间里的字面量，`/metrics` 侧引用不到；§5 要求 `ac_server_version` 与 `--version` 行同源 → 抽成一份常量并加 `versionLine()`（实测两条输出的字段一致）。

> 收口：按实现修正 —— 编号 1 的「版本单一来源」成立：`--version` 与 `/metrics` 的 `ac_server_version` 都读 `ac::version::kVersion`，且 `version.cpp:10` 的 `static_assert` 把它与调度器 tick 钉在一起；依据：`server/src/core/version.hpp:16`、`server/src/core/version.cpp:10-16`、`server/src/main.cpp:157-158`、§18.8-2。

2. **`core/json_text.{hpp,cpp}`：全仓唯一一份 JSON 转义**。写这一步时发现 S01 的 `core/log.cpp` 与 S13 起点（`330eedb` 带进来的 `persist/match_store.cpp`）各有一份「同一件事、两套规则」的转义（短转义 `\n` vs 一律 `\u00XX`）→ 合并为一份，口径取 S01 §5.4（控制字符一律 `\u00XX` + 大写十六进制），两处改为调用它（store 侧不再自带 `appendEscaped`）。

> 收口：按实现修正 —— 全仓唯一的 JSON 转义就是 `core/json_text`：日志（`log.cpp:163/324`）与战绩存储（`match_store.cpp:421/437` 的 `json::quote`）都走它，store 侧自带的 `appendEscaped` 已删；依据：`server/src/core/json_text.hpp:14`、`server/src/core/log.cpp:163/324`、`server/src/persist/match_store.cpp:421/437`。

3. **`--fixture` 是测试框架的新出口**：§6-2 的命令要求 `ac_tests.exe --filter=store --fixture build/ndjson-100k.ndjson`。实现与既有 `--report` 同款（`--fixture <path>` / `--fixture=<path>`，`setFixturePath()` / `fixturePath()`）；文件不存在时用例先生成 10 万行到该路径（门禁命令因此自带数据）。

> 收口：按实现修正 —— `--fixture` 与 `--fixture=<path>` 两种写法都在框架侧（`tiny_test.hpp:197-198`），用例每次运行重写夹具而不是当缓存；依据：`server/tests/tiny_test.hpp:90/104/197-198`、`server/tests/store_test.cpp:335-342`。

4. **`tests/log_test.cpp`、`tests/report_test.cpp`、`tests/tmp_workdir.hpp` 是本批新增的三个测试文件**（§3 只列了 `tests/store_test.cpp` 与 `tests/http_test.cpp`）：§5 的日志契约与诊断报告在计划里没有归属文件，落到这两份；临时目录 RAII 抽成 `tmp_workdir.hpp`（四个新测试文件共用）。

> 收口：按实现修正 —— 三个新文件都在（`tests/log_test.cpp`、`tests/report_test.cpp`、`tests/tmp_workdir.hpp`），另新增 `tests/test_io.hpp` 与 `tests/log_guard.hpp` 两份共用助手；依据：`server/tests/log_test.cpp`、`server/tests/report_test.cpp`、`server/tests/tmp_workdir.hpp`、§14.2 中-6/低-6。

5. **`--selftest-metrics` / `--selftest-store` 是本批新增的 CLI 出口**：§6-3/§6-4 要求打真实监听套接字（`http://localhost:8787`），而本步按 §9 只交付 `handle_http` 处理层（见第 6 条）→ 把「46 个名字整段渲染」与「`AC_DATA_DIR` 下的战绩存储能打开、能报常驻/坏行计数」做成进程内自检作为等价证据。§6-6 的 `--selftest-log` 行为不变，只把版本字段改成 `versionLine()` 同源。

> 收口：按实现修正 —— 两个自检出口都在（`main.cpp:46` 渲染整段名字、`main.cpp:54` 打开存储并打印常驻/坏行计数），解析在 `main.cpp:171-172`；依据：`server/src/main.cpp:46/54/171-172`。

6. **没有 TCP 监听、没有 8787 绑定**：`http/server.cpp` 是纯 `handleRequest(state, deps, request, nowMs) -> Response`（§9 的接口形状）。socket accept 循环与端口绑定归 `S14` §2 行 3（守门程序读 `/health`）与 `S15`（端口与端点契约：UDP 8788 / HTTP 8787）→ §6-3/§6-4 的 curl 类证据本步用 `--selftest-metrics`（46 行）+ `--filter=http`（15 条端点用例）替代，§17 表格逐条标注归属。

> 收口：见 §15.3-2 / §19.5 B8 —— 该缺口已被后续批次补上：`net::TcpListener`、`http::HttpListener` 与 `ac_server --serve` 都在（8787/8788 实测可绑）；依据：§19.5 B8、`server/src/net/tcp_listener.hpp`、`server/src/http/listener.hpp`、`server/src/main.cpp:30`。

7. **`--selftest-store` 把存储统计写进注册表**：`ac_corrupt_lines_total` 的语义是「加载时遇到的坏行数」，而 `persist` 不依赖 `metrics`（保持纯 I/O 模块）→ 由调用方（`--selftest-store`、将来的运行循环）把 `stats().corruptLines` 写进计数器；常驻条数走 `ProcessSnapshot.recordsRetained`，自检命令会打印这两行。

> 收口：按实现修正 —— 存储统计仍由调用方写进注册表：`main.cpp:68` 写 `ac_corrupt_lines_total`、`main.cpp:70` 填 `recordsRetained`，运行循环另在 `runtime.cpp:671` 每轮刷新常驻条数；依据：`server/src/main.cpp:68/70`、`server/src/server/runtime.cpp:671`。

8. **本步没有写入方的指标**（只登记，不冒充接线）：9 条计数 `ac_bytes_out_total`、`ac_bytes_in_total`、`ac_frames_out_total`、`ac_frames_in_total`、`ac_events_sent_total`、`ac_events_dropped_total`、`ac_grace_starts_total`、`ac_grace_reconnects_total`、`ac_grace_timeouts_total`（归属发送/接收循环与 S10 房间的宽限期迁移点），以及 7 个进程字段里除 `ac_server_version` 以外的 6 条（运行循环填 `ProcessSnapshot`；`--selftest-metrics` 用默认值渲染，所以自检里这些行是 0）。其中 `ac_bytes_out_total`、`ac_frames_in_total`、`ac_grace_*` 已被 `report.cpp` **读取**（报告字段有读方、暂无写方），所以报告里 `net.bytesOutTotal`、`net.messagesInTotal`、`grace.*` 目前是 0。

> 收口：见本条之后的「收口（C3）」—— 9 条计数里 8 条已有自增写入方，只剩 `ac_events_sent_total` 无写入方（`counters.cpp:36` 只有名字与注册表条目）；依据：`server/src/metrics/counters.cpp:36`、§14.1 第 8/9 条后的「收口（C3）」。

9. **`listening` / `shutdownRequested` / `shutdownComplete` 三个事件名本步没有调用点**（没有监听、没有生命周期循环）：名字在 19 个的表里且被用例断言，调用点随 S14/S15 接线；进程启动目前写的是 S01 的 `serverStarted`（§5 的最小集是下限，不排斥 S01 已冻结的名字）。

> 收口：见本条之后的「收口（C3）」—— 三个事件名都有生产调用点：`main.cpp:122`（`listening`）、`:133`（`shutdownRequested`）、`:138`（`shutdownComplete`），名字在 `log.cpp:68` 的表里；依据：`server/src/main.cpp:122/133/138`、`server/src/core/log.cpp:68`、§14.1 第 8/9 条后的「收口（C3）」。


> 收口（C3）：第 8/9 条记的是 S13 当时的状态，现在都不成立了 —— 9 条计数里 8 条已有自增写入方，19 名里的 `listening`/`shutdownRequested`/`shutdownComplete` 也都有生产调用点；逐条依据见 §14.2 末的 C3 收口。
10. **`level` 字段输出级别名（`"info"`）而不是数字**：§5 的 10/20/30/40 在本步作为**过滤阈值**实现（`levelValue()` 与 `AC_LOG_LEVEL`）；S01 §5.4 已冻结 `"level":"info"` 的写法，两者都满足 §6-6 的 `ts/level/evt` 断言。

> 收口：按实现修正 —— 级别仍输出级别名（`log.cpp:145/151` 的 `"info"`），10/20/30/40 只作过滤阈值（`log.cpp:225` 的 `levelValue`、`:250` 接受 `"info"` 与 `"20"`）；依据：`server/src/core/log.cpp:145/151/225/250`。

11. **`detail` 的 `string[]` 用「指针 + 个数」入参**（`DetailField::array(key, items, count)`）：§5 只说「扁平键值」，日志层因此不引入 `std::vector`（保持零分配）。

> 收口：按实现修正 —— `DetailField::array(key, items, count)` 就是「指针 + 个数」，日志层没有引入 `std::vector`；依据：`server/src/core/log.hpp:107`、`server/src/core/log.cpp:163`。

12. **报告写盘是同步的**（对局结束时刻调用）：§8 风险表的对策提到「写盘走独立队列」——队列与批量 flush 属于运行循环批次，本步只做「结束时一次落盘 + 按 mtime 保留 200 份 + 失败只记 `report.write_failed`」。

> 收口：按实现修正 —— 写盘确实是一次同步调用（无队列、无批量 flush）；但生产路径至今没有调用点（全仓 `writeReport(` 只有定义与 `report_test` 的用例），落盘仍待运行循环接线；依据：`server/src/report.cpp:210`、`server/tests/report_test.cpp:100/113/126/149`。

> 收口（F1 接线，触发证据 = 云端验收清单 D：`ac_bot --players 4 --minutes 0.35`（4 会话 449 包）跑完后 `/var/lib/angry-chen/matches.ndjson` 仍 **0 字节**、`reports/` 为空、`grep 'store_->append' server/src` **0 命中**）：上一条的「落盘仍待运行循环接线」不再成立 —— 对局结束路径新增 `Runtime::flushMatchOutcome()`（`server/src/server/runtime.cpp:452-461`），复用既有序列化：`persist::toStoredRecord()` → `MatchStore::append` → `report::buildMatchDiagnostics` + `writeReport(<dataDir>/reports/<matchId>.json)`。**调用点**取「结束 → 重置」之间唯一可读的时刻：`ensureMatchRunning` 顶部（`runtime.cpp:492`，在 `kEnded` 被重置之前）+ `stop()` 收尾补一次（`runtime.cpp:114`，覆盖「对局刚结束就到 `--minutes`」）；同一局只入库一次（`lastStoredMatchId_`，`runtime.hpp:187`）。**失败可观测**：`append` 失败走既有 `store.error`（字段 `matchId`/`path`/`retained`），此后 `/metrics` 的 `ac_records_retained` 不增长即信号；报告侧失败仍由 `writeReport` 记 `report.write_failed`；两者都不新增计数名（§5 名字表是冻结契约）。**顺带补上的写方**：报告的 `peak.entities` 此前无来源（`MatchCounters::peakEntities` 无写入方），现由 `room.cpp:452-454` 每 tick 记本 tick 活动实体数。**用例**：`runtime_persists_match_record_and_report_on_match_end`（`server/tests/runtime_test.cpp:342-431`）断言① `store()->recordCount()==1` 且 `winnerTeam`/`players` 正确、② `reports/<matchId>.json` 8 组字段齐全且 `peak.entities ≥ peak.players`、③ `/api/matches/recent?limit=5` = 200 且含该 `matchId`、`/metrics` 含 `ac_records_retained 1`、④ 重建 Runtime + store（重启）后仍可查到。**本机 e2e（同一条生产路径）**：`server/build/ac_server.exe --serve --minutes=1.5 --udp-port=8798 --http-port=8799 --data-dir=build/f1-e2e` + `server/build/ac_bot.exe --players 4 --minutes 0.2 --port 8798` → 对局自然结束（4 人全倒地，`winnerTeam=1`）后 `matches.ndjson` **1269 B / 2 行**、`reports/` **2 份**、`/api/matches/recent` 返回这两条；实测 `TESTS 503/503`。依据：`server/src/server/runtime.cpp:114/452-461/492`、`server/src/server/runtime.hpp:109/157/187`、`server/src/room/room.cpp:450-454`、`server/tests/runtime_test.cpp:342-431`、本机 e2e 原始输出（见本条）。**待办**：`≥30 分钟`长局的云上复跑仍待（路径相同，只把 `--minutes` 换成 30）。

13. **HTTP 的 500 有两个可复现触发条件**：`/metrics` 的 `metrics-unavailable`（渲染产物为空）与读接口的 `response-too-large`（body > 64 KiB）。§5 只规定「200/429/500」与响应形状，没有规定 500 的触发条件。

> 收口：按实现修正 —— 两个 500 触发条件都在：`server.cpp:134` 的 `metrics-unavailable` 与 `:180` 的 `response-too-large`（body > `kMaxBodyBytes`）；依据：`server/src/http/server.cpp:134/180`、`server/src/http/server.hpp:27`。

14. **`limit` 的非法值收敛到默认值**（`limit=0`、`limit=abc` → 默认 20/10；`limit=999` → 100）：§5 只写「默认 20 / 10，上限 100」，本步把「非法即默认」写进实现与用例。

> 收口：按实现修正 —— `parseLimit` 把缺省/非法/非正收敛到 fallback、超限夹到 `kMaxLimit = 100`（默认 20 / 10 在 `server.hpp:22-23`）；依据：`server/src/http/server.cpp:105-119/164-165`、`server/src/http/server.hpp:21-23`、`server/tests/http_test.cpp:140-146`。

15. **读限流覆盖四个 GET 端点**（含 `/metrics` 与 `/health`）：§5 只说「30 次/分钟/IP 滑动窗口」，没说是否只限两个读接口；实现按全部读请求计数，用例覆盖 30 次通过 / 第 31 次 429 / `retry-after: 60` / 窗口滑过恢复 / 客户端表上限 64 按最近使用淘汰。

> 收口：按实现修正 —— 限流是单一关口（`server.cpp:124` 的 `allowRequest` 在分派前对每个请求执行），因此 `/metrics` 与 `/health` 与两个读接口一样计数；客户端表上限 64、缓存 32 在 `server.hpp:24-25`；依据：`server/src/http/server.cpp:124`、`server/src/http/server.hpp:24-25`、`server/tests/http_test.cpp:175/192`。

16. **`ac_tick_jitter_ms_p50/p95` 取幅值**：与 S12 的 `ac_tick_schedule_error_ms_p95` 同口径（分位函数取 |误差|），带符号误差仍由 `TickScheduler::tickScheduleErrorMs()` 与报告里的 `scheduleErrorMsP95` 暴露；`jitterMsP50 ≤ jitterMsP95` 是用例断言。

> 收口：按实现修正 —— `jitterMsP50/P95` 取幅值（`sortRing(..., useMagnitude = true)`），带符号误差仍由 `scheduleErrorMsP95` 暴露；依据：`server/src/report.cpp:89-91`、`server/src/core/scheduler.cpp:32/142/150`。

17. **`ac_tick_skips_total` 补进名字表（S12 §13.1-2 的移交项）**：S12 §5/§8 与 `S14` 的 G8 判据都要它，而 S13 §5 的名单漏了这一条 → 名字表现在 46 行（= §5 的 45 + 这 1 条），并新增「注册表里每一项都必须有名字」的 `static_assert`（本批自审靠它发现这条漏网）。

> 收口：见 §13.1-2 —— 名字已在注册表（`counters.cpp:26`）并被两处用例断言（`replication_test.cpp:384`、`http_test.cpp:100`）；S13 计划 §5 的「调度」行已由本批第三部分补上该名字；依据：`server/src/metrics/counters.cpp:26`、`docs/plans-v2/server/S13-持久化日志指标与诊断报告.md:85`。

18. **`metrics::gaugeCount() == 6` / `counterCount() == 13` 两条等值断言改成 `>=`**（本批：计数 13 → 27、量值 6 → 12）：沿用 S11 §12.1-3 的「名字表只追加」先例；名字仍逐条断言（`isCounterRegistered()` / `isGaugeRegistered()`）。

> 收口：见 §14.2 中-4 —— 两条等值断言已改回精确值：`gaugeCount() == 12` / `counterCount() == 27`；依据：`server/tests/replication_test.cpp:379-380`、§14.2 中-4。

19. **10 万行夹具的生成放进用例**：不给 `--fixture` 时在临时目录生成 10 万行再加载，断言 `linesRead == 100000`、`retained == 10000`、`evicted == 90000`、`corruptLines == 0`，并打印 `retained=10000 corrupt=0`（§6-2 的判据）。

> 收口：按实现修正 —— 夹具仍由用例生成：`store_test.cpp:335-342` 每次写 10 万行到 `--fixture` 指定路径（或临时目录），断言 `linesRead == 100000`、`retained == 10000`；依据：`server/tests/store_test.cpp:335-342`、§14.2 低-6。

20. **§9 的接口名与实际代码的对应**：`render_metrics()` → `metrics::renderMetrics(MetricsInput)`；`build_match_diagnostics(...)` → `report::buildMatchDiagnostics(MatchRunSummary, counters, gauges, scheduler)`；`write_report(...)` → `report::writeReport(dataDir, diagnostics, error?) -> ReportWrite`；`handle_http(request)` → `http::handleRequest(state, deps, request, nowMs) -> Response`；`log(level, evt, fields)` → `log::event(level, evt, EventContext, detail)`（S01 的扁平 `log::write` 仍保留给旧调用点）。

> 收口：按实现修正 —— 五个名字逐一对上：`metrics::renderMetrics`（`metrics.hpp:44`）、`report::buildMatchDiagnostics`（`report.hpp:83`）、`report::writeReport`（`report.hpp:103`）、`http::handleRequest`（`http/server.hpp:86`）、`log::event`（`core/log.hpp`）；依据：同左。

21. **`HttpState`（客户端表 + 读缓存）由调用方持有、显式传参**，不是全局变量：单测可重入，S14/S15 的监听层自己决定生命周期；`kMaxTrackedClients=64`、`kMaxCacheEntries=32` 是内部上限（§5 未规定）。

> 收口：按实现修正 —— `HttpState` 仍由调用方持有并显式传参（定长客户端表 64 + 读缓存 32），运行时的实例是 `Runtime::httpState_`；依据：`server/src/http/server.hpp:65/81-82`、`server/src/server/runtime.hpp:174`。

22. **§7 DoD 的逐条落到见 §17 表格**：日志形状/阈值/19 事件名、46 个名字可渲染、战绩追加与 10 万行上界、报告 8 组与保留 200 份、四端点与限流缓存、本批 5 条新计数都绿；「真实 8787 端点」按第 6 条移交 S14/S15。

> 收口：按实现修正 —— 逐条落到 §17 表格与本轮实测：46 名可渲染、四端点与限流缓存用例绿、全量用例见 §15.4 重测与验收报告；依据：`docs/evidence/server-v2-acceptance.md:49/86`、§17 表格。

23. **生产启动行统一到 §5 的事件形状**（两轴评审 Spec 轴 H1 修的）：`main.cpp` 原来走 S01 的 `log::write()`（`{ts,level,msg}`），与 §5 冻结的 `{ts,level,evt,room,tick,pid,detail}` 不符 → 改为 `log::event(Level::info, "serverStarted", {}, {version/protocol/tickMs})`。事件名沿用 S01 的 `serverStarted`（19 条名单是最小集不是全集，见第 25 条与 §14.2）。

> 收口：按实现修正 —— 启动行就是 §5 的形状（`log::event(Level::info, "serverStarted", {}, {version/protocol/tickMs})`），事件名沿用 S01 的 `serverStarted`（不在 19 名最小集内）；依据：`server/src/main.cpp:39-42`、§14.1-9。

24. **`AC_LOG_FILE` 是 S13 新增的 sink 出口**（§5 只规定 `AC_LOG_LEVEL`）：设了就写该文件（父目录按需创建），未设/为空/打不开则保持当前 sink 并返回 false；`--selftest-log` 与生产启动都受它影响。

> 收口：按实现修正 —— `AC_LOG_FILE` 出口在：`log.cpp:284-285` 读环境变量并切 sink（未设/空/打不开则保持当前 sink），`runServe` 启动时调用（`main.cpp:149`）；依据：`server/src/core/log.cpp:284-285`、`server/src/core/log.hpp:72`、`server/src/main.cpp:149`。

25. **`ticks.jitterMsP95` 与 `ticks.scheduleErrorMsP95` 恒等**（Standards 轴中-3）：两者都取误差环的 P95（§5 冻结了两个字段名，两个名字都保留）；发布路径改成三个采样环各排一次（此前 6 次访问器调用会把 jitter 环排 3 遍、work 环排 2 遍）。报告实例里两个字段同为 167.000 是定义使然，不是抄写错误。

> 收口：按实现修正 —— 两字段同义（都取误差环 P95，定义使然），发布路径三环各排一次（`scheduler.cpp:181-183`）；依据：`server/src/report.cpp:89-91`、`server/src/core/scheduler.cpp:181-183`、§14.2 中-3。

26. **报告里的 tick 时序取错了源（云端部署验收复验观察项：`jitterMsP50 ≈ 2055 ms`、`jitterMsP95 ≈ 2060 ms`、`scheduleErrorMsP95 ≈ 2056 ms`、`workMsP95 = 0`，而同机 `tick = 50 ms`、`durationMs = 27200`）**：三处根因 ——（a）`Runtime::ensureMatchRunning` 里那段「开球重锚调度器 + 归零房间累加器」的分支判的是 `room_->phase == kPlaying`，而 `tryStartMatch` 只把相位推到 `kLoading`（kPlaying 是 30 拍之后在 `roomTick` 内部翻的，`match_controller.cpp:122-128`），该分支**从未执行** ⇒ 采样原点一路停在「进程首个 tick」，误差 = 进程首个 tick 到本 tick 之间「没在走 tick 的墙钟」（云端 2055 ms 就是这个进程启动→对局开始的等待；本机三份历史报告的 62 / 165 / 905 ms 分别是三个进程的同一常数，逐局不变）；（b）`ticks.total` / `ticks.skipped` 直接读 `scheduler.tickIndex / tickSkips`，那是**进程级累计账本**（`/health` 的 `ticks` 与 G8 的跳过计数读它）⇒ 报告里的 tick 数把上一局与空闲期的 tick 也算进来（同进程第二局必然比第一局大）；（c）工作量按 `(micros + 500) / 1000` 取整毫秒、再按本轮 tick 数整除均摊 ⇒ 房间更新 < 1 ms 时 `workMsP95/P99` 恒 0（不是没测量点，是被分辨率吃掉）。

> 收口：**已修** —— `core/scheduler.hpp` 新增 `TickEpoch` / `beginTickEpoch()` / `epochTickCount()` / `epochTickSkipCount()`：`pollOnce` 在 loading→playing 的那一拍（`durationMs` 起算的同一拍）打基准，原点取「房间累加器残差扣除后的该 tick 理想时刻」，于是 `jitterMs*` 与 `scheduleErrorMsP95` 表达的是「本 tick 相对本局 50 ms 网格迟到了多久」；`tickIndex/tickSkips` 保持进程级累计不动，报告只读 epoch 差值；工作量改亚毫秒（`millisBetween` 返回 `double`，`noteTickRun` 收 `double`），`workMs*` 因此是真实测量而不是恒 0。复现：`server/build/ac_tests.exe --filter=runtime_report_tick_timing_is_match_scoped`（同进程两局；旧行为 `jitterP50/P95 = 36200/37600 ms`、`ticks = 756`、`workP95 = 0.000`，第二局再涨到 `69200/70600 ms`、`ticks = 1416`；新行为 `jitterP50/P95 = 20/40 ms`、`ticks = 203 / 170`、`workP95 = 0.012 / 0.011`、`|ticks × 50 − durationMs| = 20 / 40 ms`）。`simDriftMsMax` 是同一处死分支的第二个实例（已一并接线，见 -27）。依据：`server/src/core/scheduler.hpp:34/70-74`、`server/src/core/scheduler.cpp:76-104/114-131`、`server/src/server/runtime.cpp:23-28/409-447/519-524/714`、`server/src/report.cpp:88-91`、`server/tests/runtime_test.cpp:437-552`、`docs/plans-v2/server/S13-持久化日志指标与诊断报告.md` §5 报告表下的语义澄清。

27. **`ticks.simDriftMsMax` 与 `/metrics ac_sim_drift_ms` 恒 0（同一处死分支的第二个实例）—— 已裁决：接线，不再恒 0**：`Runtime::simDriftMs()` 在 `tickBaseMs_ == 0u` 时短路返回 0，而 `tickBaseMs_` 的唯一赋值点就是第 26 条删掉的那段死分支 ⇒ 报告里的 `simDriftMsMax` 与量值表里的 `ac_sim_drift_ms` 一直是假 0（`noteSimClock()` 连调用点都没有）；仓库里现存的历史报告（`server/ac-gate-data/reports/*.json`、`server/build/f1-e2e/reports/*.json`）全为 `"simDriftMsMax":0`。这不是「没采到」，而是 G6 替代判据 `|sim_drift| ≤ 50ms` 的输入 —— 恒 0 等于空过，所以按「用测量而不是背书」接线。

> 收口：**已接线** —— 口径：`simDriftMs()` 只在**本局**取值（epoch 已打基准），量 = 房间 50ms 网格的落后量 = `−room.accumulatorMs`（同一条网格上「模拟已走 − 墙上已走」= 残差取负，推导见 `runtime.cpp` 的注释）；房间对这个网格的任何重锚（开球对齐、同房间第二局的 loading、无人连接时的暂停）都自动跟随（房间里累加器自己就是网格的账）。**接线过程抓出一处坑（如实记）**：先用最直觉的「epoch tick 数 × 50 − 从 epoch 原点起的墙钟」，短对局里量到 **80ms**、同房间第二局的掉线段能到数千毫秒 —— 只要网格中途重锚，这个差就把重锚前的时间算成漂移，正好会把 `|drift| ≤ 50ms` 顶红；最终改成上面的残差口径（新用例里 `driftMax <= 49` 那条断言就是为它留的）。报告的 `ticks.simDriftMsMax` 取**本局 |漂移| 的最大值**（`simDriftAbsMaxMs_`，开球那一拍复位、此后只增不减；此前是落盘瞬间的瞬时值），`/metrics ac_sim_drift_ms` 取同一量的瞬时值（未开球报 0）。**G6 判定没变**（2026-09-28 四场景复跑，输入不再是 0）：`gate-4p2min` gap=0.000/limit=2.000、`drift=40.0ms` → pass；`soak-4p5min` gap=0.000、`drift=31.0ms` → pass；`latency-200` gap=0.000、`drift=16.0ms` → pass；负控 `--break G3=0` gap=0.000、`drift=38.0ms`，仍只挂 G3。G6 的「首尾 1/3 P95 差 ≤2ms」「\|drift\| ≤50ms」与 8.0ms 参考值、G1–G8 其余 limit 一字未动。依据：`server/src/server/runtime.cpp`（`simDriftMs()` / `pollOnce` 的 `setGaugeIf(kSimDriftMs)`+最大值累计 / `flushMatchOutcome`）、`server/src/server/runtime.hpp`、`server/src/core/scheduler.cpp:76-105`（`beginTickEpoch` 同锚 `simClock`）、`server/tests/runtime_test.cpp`（`simDriftMsMax ≥ 1 且 ≤ 49`、`/metrics ac_sim_drift_ms` 采样 ≥ 1 且 ≤ 50）、`server/build/gate-tick-fix/*.json`。

### 14.2 两轴评审（Standards + Spec 并行，固定点 3fe7e87 ≤ HEAD 2469cd8；S13 改动 = 工作树）

两个只读子代理（禁改文件 / 禁动 git / 禁再起代理）各跑一轴，结论并排记录如下。

**Spec 轴（§5 满足度 ≈90%）**：45/45 名字在册、0 处改名、仅多 `ac_tick_skips_total`（§14.1-17）；报告字段单一来源成立；32 组冻结门禁逐组不动；`--selftest-store` 用「1 好行 + 1 坏行」跑出 `records=1 corrupt=1` 加两条指标行。未过一条：`main.cpp` 的启动行形状（H1，已修，见 §14.1-23）。

**Standards 轴**（1 组结构性重复 + 1 处 u32 截断 + 一批注释/断言/文档脱节），逐条处置：

| # | 发现 | 处置 |
| --- | --- | --- |
| 中-1 | `HealthSnapshot` 与 `metrics::ProcessSnapshot` 是同一批事实的两份声明，调用方能填出互相矛盾的 `/health` 与 `/metrics`（原用例自己就演示了 `rooms=2` vs `ac_rooms 0`） | `HealthSnapshot` 只留 `{ProcessSnapshot process; ticks}`，`/health` 多报 graceActive/recordsRetained/uptimeSeconds；用例新增 6 条「同一快照两端点同数」断言 |
| 中-2 | `lastRunWallMs` 用 u32 存 u64 时钟：跑满 ≈49.7 天后间隔误差永久变成 4.29e9 级 | 字段改 `std::uint64_t`（本步新加的字段，无兼容负担） |
| 中-3 | `tickJitterMsP95` 与 `tickScheduleErrorP95Ms` 逐字相同，且每 tick 排 6 次（4 次冗余） | 发布路径改成三个环各排一次（`sortRing`/`pickPercentile`）；两字段同义关系登记为 §14.1-25 |
| 中-4 | `replication_test` 把 S12 要求的精确总数断言放宽成 `>=`，全仓不再有任何地方钉住 27/12 | 改回精确 `gaugeCount() == 12` / `counterCount() == 27` 并更新注释 |
| 中-5 | README §1 的两条 g++ 兜底命令失效（第二条自 S08 起就缺源文件；第一条本步因 `main.cpp` 依赖变多而链接失败） | 两条都改用 `Get-ChildItem -Recurse server/src -Filter *.cpp` 收全编译单元 |
| 中-6 | `readTextFile` ×3、`makeRecord` ×2 在测试里各写一份 | 新增 `tests/test_io.hpp`（读文件/数行/数文件/造记录/环境变量），四个测试文件共用 |
| 中-7 | `report.cpp` 的 `"key":value` 写入器写了 4 遍 | 收敛为 `appendKey` + 每类型一个 `appendRaw*`（键与值各只有一个写点） |
| 中-8 | HTTP 响应体直接拼 NDJSON 行编码器，每个 entry 之间夹裸换行 | 拆出 `encodeMatchRecordObject()`（无换行），行编码器 = 对象 + `'\n'` |
| 低-1 | `kTickMs` 有两个字面量来源（`core/math.hpp` 与 `core/version.hpp`） | `version.cpp` 加 `static_assert(kTickMs == ac::kTickMs)`；`kMaxBodyBytes` 与 `kOutboundBacklogBytes` 同值但语义无关，已加注释 |
| 低-2 | 无用 include ×3（`<limits>` / `<cstring>` / `<cstdlib>`） | 全部删除 |
| 低-3 | 死接口：`metricKind()`、`MatchStore::path()/dataDir()` 无调用者 | `# TYPE` 行改走 `metricKind()`；`path()/dataDir()` 提升为 `MatchStore` 接口并由 `--selftest-store` 打印真实路径 |
| 低-4 | 注释/文档脱节：`match_store.cpp` 的转义口径说明、`--filter=log` 写成 23/23 | 注释改指 `core/json_text.hpp`；本 README 的计数全部按实测改写（log 25/25、store 17/17、http 16/16、全量 446/446） |
| 低-5 | `noexcept` 里做堆分配（`pruneReports`、`open`） | 两处去掉 `noexcept`：坏分配按「失败」处理，不再 terminate |
| 低-6 | 测试污染全局状态：`AC_DATA_DIR` 恢复成空串而非原值、日志 sink 靠用例末尾手工复位（早退即泄漏）、`--fixture` 被当成可复用缓存 | 环境变量按原值恢复（未设则删除）、新增 `tests/log_guard.hpp` 的 RAII 复位、夹具每次运行都重写 |

保留未改（判断项，登记为已知取舍）：`json_text::appendEscaped` 逐字符建临时 `std::string`（SSO 内无堆分配，且不在 tick 路径）；19 条事件名表在生产代码里没有消费者（生产者直接传字面量，表是测试使用的契约表，且 S01 的 `serverStarted` 本就不在 19 条内）；`ProcessSnapshot` 的 6/7 个字段暂无生产写入方（§14.1-8 已登记只登记不冒充接线，S14/S15 接线时优先收口中-1）。

> 收口（C3）：上面两条判断项已落地 —— 19 名表**接线**（不再只是测试用的契约表），`ProcessSnapshot` 的 7/7 字段全部有生产写入方。原始表述保留，依据逐条如下。
> 1. **19 名表接线**：`server/src/core/log.hpp:131` 起新增 `EventName` 句柄（序号与 `log.cpp:63` 的 `kKnownEvents` 对齐，`log.cpp:389` 的 `static_assert` 钉住条数）+ `log.cpp:392` `eventName()` + `log.cpp:396` `event(Level, EventName, …)` 重载；生产写口一律走表：`main.cpp:59`（`store.error`）、`main.cpp:122`（`listening`）、`main.cpp:133`（`shutdownRequested`）、`main.cpp:138`（`shutdownComplete`）、`report.cpp:214/241`（`report.write_failed`）、`log.cpp:371`（`error.uncaught`）。表外只剩 S01 的 `serverStarted`（不在 19 名内，走 `string_view` 重载，`main.cpp:38`）。用例 `log_event_name_table_has_nineteen_names` 改后断言「句柄 → 表 → 日志行」这条链（真文件 sink 里出现 `"evt":"store.error"`）。
> 2. **`ProcessSnapshot` 字段接线**：写入方 `runtime.cpp:664` 的 `Runtime::publishMetrics`（每 `pollOnce` 一次，填 `protocol/tickMs/rooms/connections/players/graceActive/recordsRetained/uptimeSeconds`）+ `main.cpp:68`（`--selftest-store` 填 `recordsRetained`）；读方 `/metrics` 渲染（`metrics.cpp:154`）与 `/health` JSON（`http/server.cpp:140`）。用例 `runtime_serves_health_and_metrics_over_http` 改后断言真运行时的同一份快照在两端点同数（`rooms/connections/players/graceActive/recordsRetained` 逐项相等，`uptimeSeconds` 只断言两端都有）。

> 收口（C3，本段登记的三条事实）：①「6 个进程字段在 `server/src` 内暂无自增写入方」不成立（`runtime.cpp:664` 填全 7 个）；②「19 个事件名只有 3 个有生产调用点」现为 6 个（`listening`、`shutdownRequested`、`shutdownComplete`、`store.error`、`report.write_failed`、`error.uncaught`，依据 `main.cpp:59/122/133/138`、`report.cpp:214/241`、`log.cpp:371`）；③9 条计数里 8 条已有写入方（`kBytesIn/FramesIn` `runtime.cpp:172/174`、`kBytesOut/FramesOut` `runtime.cpp:275/277`、`kGraceReconnects` `:304`、`kGraceStarts/Timeouts` `:363/367`、`kEventsDropped` `:697`），只剩 `ac_events_sent_total` 无写入方（归属 S10 的可靠事件队列，`kEventsSent` 只在名字表里）。`ac_corrupt_lines_total` 仍只由 `--selftest-store` 填（`main.cpp:68`），`ac_records_retained` 另有运行循环填（`runtime.cpp:671`）。

**已裁决（B8）**：本步当时仓库里确实**没有 TCP 监听层**（`server/src` 无 socket/listen/accept，`8787` 只出现在计划文本里），S14/S15 的交付物清单也都没派归属。**S14/S15 后来补上了**：`net::TcpListener`、`http::HttpListener`、`server::Runtime` + `ac_server --serve`，并实测绑定 8787/8788（见 §15、§18）。归属**记为 S14**，计划侧回写见 §19.2。

**Spec 轴移交项（登记，不冒充已接线）**：9 条计数（`ac_bytes_out/in_total`、`ac_frames_out/in_total`、`ac_events_sent/dropped_total`、`ac_grace_{starts,reconnects,timeouts}_total`）与 6 个进程字段在 `server/src` 内暂无自增写入方；19 个事件名只有 3 个有生产调用点；`ac_corrupt_lines_total`/`ac_records_retained` 目前只由 `--selftest-store` 填；读缓存随淘汰失效原本只有代码证据（本批新增 `http_cache_invalidated_by_store_eviction` 用例补齐）。

> 收口（C3）：本段登记的三条事实都已不成立 —— 6 个进程字段现由 `runtime.cpp:664` 的 `Runtime::publishMetrics` 填全；19 名中现有 6 个生产调用点（`main.cpp:59/122/133/138`、`report.cpp:214/241`、`log.cpp:371`）；9 条计数中 8 条有写入方（`runtime.cpp:172/174/275/277/304/363/367/697`），只剩 `ac_events_sent_total` 无写入方（归属 S10 的可靠事件队列）；`ac_corrupt_lines_total` 仍只由 `main.cpp:68` 的 `--selftest-store` 填，`ac_records_retained` 另有 `runtime.cpp:671`。第 ① 条的落地细节（句柄重载、用例改动）见上一条收口。

## 15. 压测基准与性能守门（S14 §5 冻结）

本批把「服务器能不能扛住 4 人 + 60 羊」变成可复核的数字：无头服务器运行时 + 三件工具（机器人 / 微基准 / 门禁）
+ §5 的八条冻结门槛 + CI 的 `server-perf` 作业。门槛表只有一处实现（`src/perf/thresholds.cpp`），工具与用例共用。

| 交付物 | 路径 | 实测入口 |
| --- | --- | --- |
| TCP 监听（S13 纯处理层的生产侧缝） | `src/net/tcp_listener.{hpp,cpp}` | `--filter=listener` |
| HTTP 监听层（真 socket → `handleRequest`） | `src/http/listener.{hpp,cpp}` | `--filter=listener` |
| 门槛表与判定（G1–G8，报告 JSON） | `src/perf/thresholds.{hpp,cpp}` | `--filter=threshold` |
| 服务器运行时（UDP 游戏面 + HTTP 面） | `src/server/runtime.{hpp,cpp}`、`ac_server --serve` | `--scenario=gate-4p2min` |
| 压测机器人（独立进程） | `tools/bot.cpp` → `ac_bot` | `--players/--minutes/--latency/--loss/--seed` |
| 微基准（无网络定位 CPU） | `tools/bench.cpp` → `ac_bench` | `--ticks=6000 --sheep=60` |
| 门禁（承载运行时 + 拉起机器人 + 判定） | `tools/gate.cpp` → `ac_gate` | `--scenario=… --out=… [--break ID=VALUE]` |
| 门槛用例 | `tests/threshold_test.cpp` | `--filter=threshold` |
| CI 作业 | `.github/workflows/ci.yml` 的 `server-perf` | `needs: quality`、`timeout-minutes: 20`、产物 `server-perf.json` |
| 证据 | `docs/evidence/server-perf-4p2min.md` | 三次场景 + 反向自检的原始输出 |

### 15.1 冻结门槛（实现口径）

| 编号 | 判据 | 阈值 | 采样口径 | 状态三态 |
| --- | --- | --- | --- | --- |
| G1 | 单核 CPU 占用 | < 30%（严格小于） | 1 s 采样，**去掉前 15 s 预热**后取均值 | pass/fail/not-measured |
| G2 | 每客户端出站带宽 | ≤ 40 KB/s | 服务器侧每客户端出站字节的 1 s 增量最大值（只看 UDP 载荷） | 同上 |
| G3 | 快照帧字节 P95 | ≤ 1228 B | 最近 4096 个快照帧，近邻秩 `sorted[ceil(0.95N)−1]` | 同上 |
| G4 | 单快照帧字节 | ≤ 2048 B | 同上样本环的最大值 | 同上 |
| G5 | 硬纠正 | ≤ 5 次/分钟/人 | `ac_hard_correct_total` ÷（人数 × 分钟） | 同上 |
| G6 | tick 调度误差 P95 | ≤ 8 ms | `core::tickScheduleErrorP95Ms`（64 格样本环）；本机粒度不足时用替代判据：前后 1/3 P95 差 ≤ 2 ms 且 `|ac_sim_drift_ms| ≤ 50 ms` | 同上（替代判据命中时 `measured` 记前后段差、`limit` 记 2 ms） |
| G7 | RSS 增长斜率 | < 1 MB/min（严格小于） | 每 10 s 采样 RSS，最小二乘斜率（仅 soak 场景） | 同上 |
| G8 | 事件丢弃 / 未捕获异常 / tick 跳过 | = 0 | 三者取最大值 | 同上 |

- 退出码：任一 `fail` → 1；只有 `not-measured` → 0（报告头如实标注「本跑次不拦人」）；场景级检查失败同样 1。
- 反向自检：按 §19.2.1 设置独立的 `AC_DATA_DIR` 与 `--out`，运行 `ac_gate --scenario=gate-4p2min --break=G3=0 --out=<绝对报告路径>`，必须退出码 1（阈值可被打破才算真门禁）。
- 报告 JSON（`--out` 必传，目录约定见 §19.2.1）字段：`tool/version/scenario/seed/buildType/compiler/host/startedAt/durationSec/verdict/exitCode/note/thresholds[{id,label,measured,limit,unit,status}]/metrics{cpuMeanPct,cpuP95Pct,bytesPerClientMaxKbps,snapshotBytesP95,snapshotBytesMax,hardCorrectPerMinPerClient,scheduleErrorP95Ms,simDriftMsMax,rssSlopeMbPerMin,eventsDropped,tickSkips,uncaughtExceptions}`。

### 15.2 场景与实测

| 场景 | 参数 | 时长 | 固定种子 | 实测（本机） | 退出码 |
| --- | --- | --- | --- | --- | --- |
| `gate-4p2min` | 4 机器人 + 60 羊（UDP 8788 + HTTP 8787） | 2 min | 20260101 | G1 8.55% · G2 20.15KB/s · G3 1000B · G4 1015B · G5 0 · **G6 0.000ms** · G8 0 | **0** |
| `--break=G3=0`（反向自检） | 同上 + 把 G3 上限压到 0 | 2 min | 20260101 | G3 1000B > 0B → 红（其余 7 项仍 pass） | **1** |
| `soak-4p5min` | 同上 | 5 min | 20260101 | G1 7.00% · G2 20.19KB/s · G3 955B · **G7 0.024MB/分钟** · G6 0.000ms | **0** |
| `latency-200` | 4 机器人，RTT 200 ms ±20、丢包 1% | 2 min | 20260101 | **八项全 pass**（G6 走替代判据：首尾 1/3 P95 差 0.000ms、drift 0.0ms） | **0** |
| `ac_bench --ticks=6000 --sheep=60` | 无网络微基准 | 6000 tick | 20260101 | step p50 13us / project p50 1us / encode p50 24us，24751 ticks/s | 0 |

原始输出（含 note 里的 ticks/intervalP95/headTailGap/timerGranularity）见 `docs/evidence/server-perf-4p2min.md`。
结论：**四个跑次三个全绿**（2 分钟门禁、5 分钟浸泡、200ms RTT+1% 丢包），反向自检按预期红。
四个跑次的 `drift` 都是 `0.0ms`、`skips=0`、`dropped=0`；G7 只在浸泡跑次里判定（0.024MB/分钟）。

### 15.3 计划文本纠正与已声明偏差（S14）

1. **计划 §3 把 `.github/workflows/ci.yml` 记为【新建】，实际 S01 就建了这个文件**：本批只把 `server-perf` 占位作业改成真作业（`needs: quality`、20 min 上限、上传 `server-perf.json`）。

> 收口：已回写 —— `ci.yml` 的 `server-perf` 已是真作业：`needs: quality`，跑 `gate-4p2min` + `--break=G3=0` 反向自检 + `soak-4p5min`，三份报告一起上传；依据：`.github/workflows/ci.yml:44-46/58/62/67/74-76`。

2. **监听层与服务运行时的归属（已裁决，B8）**：S14 §2-3（真 UDP/HTTP）与 S15 §2-3（systemd 起进程、`AC_UDP_PORT=8788`/`AC_HTTP_PORT=8787`）都以前提方式要求它，但两批的 §3 交付物清单都没写。本批交付 `net::TcpListener`/`TcpConnection`、`http::HttpListener`、`server::Runtime` 与 `ac_server --serve` —— 归属**记为 S14**（S15 负责运维接线），计划侧回写见 §19.2。

> 收口：已裁决（B8）—— 归属记为 S14，且已交付（`net::TcpListener`/`http::HttpListener`/`server::Runtime`/`ac_server --serve`），S15 只做运维接线；依据：§19.5 B8、`server/src/net/tcp_listener.hpp`、`server/src/http/listener.hpp`、`server/src/server/runtime.hpp`、`server/src/main.cpp:30`。

3. **机器人不走大厅流程**：v1/v2 协议没有「建房 / 加入 / 准备」的线消息（大厅在 HTTP 面），运行时按「Hello 成功即入房 + 自动 ready」驱动对局开始；大厅协议本身留给 S15 或客户端批次的 ADR。

> 收口：按实现修正 —— 机器人只发 Hello（`bot.cpp:144-154/297`），服务端在运行时里把它算作存活包并自动 ready；依据：`server/tools/bot.cpp:144/297`、`server/src/server/runtime.cpp:423`。

4. **命令通道不做重传与 ack 记账**：可靠通道（`sendCommand`/`recvCommand`）已由 S04 用例覆盖，压测运行时按「一发一收、丢包即丢帧」跑，`msgId/ackBits` 只填不进展；G8 的丢弃计数因此只来自非法方向、超长包与过期命令。

> 收口：按实现修正 —— 全仓无 `CommandChannel` 符号（grep 0 命中），命令通道由运行时的一发一收路径驱动（`runtime.cpp:217` 的 `handleCommand`）；依据：§13.1-17 的收口、`server/src/server/runtime.cpp:217`。

5. **60 只羊由运行时按 `sheepTarget` 直接补足**（复用 `waves::spawnSheepAt`，与波次导演同一条生成路径，不另写第二套），**不经波次预算表**：预算、清波、王波与首领召唤由 S09 用例覆盖，本批只固定负载形状。

> 收口：按实现修正 —— 60 只羊由运行时按 `sheepTarget`（`runtime.hpp:40` 默认 60）直接补足并复用 `waves::spawnSheepAt`，不经预算表；依据：`server/src/server/runtime.hpp:40`、`server/src/server/runtime.cpp:446-456`。

6. **G5 在压测路径上恒为 0**：v2 命令包不含姿态字段（没有可校验的位置），权威路径的硬纠正由 S11 用例产生；G5 取注册表计数（0/人/分 ⇒ pass），报告如实记 0。

> 收口：见 §12.1-13 —— v2 命令包不含姿态字段（没有可校验的位置），权威硬纠正由 S11 用例产生，G5 取注册表计数（恒 0 ⇒ pass）；依据：§12.1-13、`server/src/perf/thresholds.cpp:19`、`docs/evidence/server-v2-acceptance.md:86`。

7. **`latency-200` 的「隔墙命中 = 0」判定留在 S07/S11 用例组**：场景本身验证高延迟 + 1% 丢包下退出码 0、计数可读、快照仍在发；这条偏差写进报告 `note`。

> 收口：按实现修正 —— 该判定确实留在 S07/S11 用例组，本批只在报告 `note` 里写明；依据：`server/tools/gate.cpp:649`。

8. **soak 的「结束后房间数回 0」是场景级检查**（`verdict.isScenarioFailed`），不塞进 8 条冻结门槛：退出码同样是 1，报告 `note` 记 `roomsAfter`。

> 收口：按实现修正 —— 「结束后房间数回 0」是场景级检查并写进报告 `note`（`soak roomsAfter=` 文案），不占 8 条冻结门槛；依据：`server/tools/gate.cpp:634-640`。

9. **G6 替代判据的数值来源**：直接用 `core::scheduleHeadTailGapMs`（S12 已定口径），本批不重算；报告 `measured` 记前后段差、`limit` 记 2 ms（原表在此行只给了 8 ms 一个数）。

> 收口：见 §15.4 A2 —— 判据已改为 gate 自算首尾 1/3 的 P95 差（不再用 `scheduleHeadTailGapMs` 的极差），`simDriftMsMax` 也改成全程最大；依据：§15.4 A2、`server/tools/gate.cpp:687/697`。

10. **报告 JSON 增加 `note` 字段**：§8 风险表要求把替代判据的依据写进报告，冻结字段集是下限、不排斥补充字段。

> 收口：按实现修正 —— 报告含 `note` 字段（`thresholds.cpp:198-199` 序列化），并已按 §15.4 D6 拆成三个不歧义 token；依据：`server/src/perf/thresholds.cpp:198-199`、§15.4 D6。

11. **`bytesPerClientMaxKbps` 的单位是 KB/s（1024 B）**：字段名逐字沿用计划文本，未改名为 KiB/s。

> 收口：按实现修正 —— 字段名逐字沿用计划（`bytesPerClientMaxKbps`），单位是 1024 B 的 KB/s，实测 19–20 KB/s；依据：`server/tools/gate.cpp:559/611`、`docs/evidence/server-v2-acceptance.md:86/88`。

12. **运行时只支持一间房**：门禁场景是 4 人一房；`RoomRegistry` 的多房能力（建房/回收）由 S10 用例覆盖，本批不做多房调度。

> 收口：按实现修正 —— 运行时只有 `registry_` 与单个 `room_` 指针，门禁场景 4 人一房；多房能力由 S10 用例覆盖；依据：`server/src/server/runtime.hpp:165-166`。

13. **`ac_server --serve` 是本批补的最小前置**：`--minutes/--udp-port/--http-port/--seed` 加环境变量 `AC_UDP_PORT/AC_HTTP_PORT/AC_DATA_DIR`，systemd 单元与 `deploy/` 仍属 S15。

> 收口：按实现修正 —— `--serve` 的最小前置就是 `serve_cli.{hpp,cpp}` + `Runtime`，systemd 单元与 `deploy/` 已由 S15 交付；依据：`server/src/server/serve_cli.hpp`、`server/src/main.cpp:31/98`、`deploy/angry-chen-server.service:14`。

14. **数据目录沿用 S13 的 `AC_DATA_DIR`**：S15 起未设时的回落按平台分叉（POSIX `/var/lib/angry-chen`、Windows `data`），部署单元显式注入 POSIX 路径 —— 本条原写「代码里不硬编码」，已被 S15 更正（见 §18.8-1）。

> 收口：见 §18.8-1 / §19.5 B7 —— 默认值保持平台分叉（Windows `data`、POSIX `/var/lib/angry-chen`），测试与工具必须显式注入；依据：§19.5 B7、`server/src/persist/match_store.cpp:626-631`。

15. **工具参数一律 `--key=value`**：PowerShell 下 `--key value` 会被拆成两个 argv（本批实测踩过）。

> 收口：按实现修正（§15.4 A11）—— `--serve` 与三工具都同时接受 `--k=v` 与 `--k v`（usage 已写明「顺序无关，--k=v 与 --k v 等价」）；依据：§15.4 A11、`server/src/main.cpp:31`、`server/src/server/serve_cli.cpp:141`。

16. **`ac_bench` 的前 100 tick 是预热**，不进分位（首次 tick 带分配开销）。

> 收口：按实现修正 —— `ac_bench` 的前 100 tick 不进分位（`bench.cpp:32` 的默认 `warmupTicks = 100`，`:138/143` 的条件）；依据：`server/tools/bench.cpp:32/138/143`。

17. **CPU/RSS 采样的是 gate 进程自己**（= 服务器进程）：Windows 用 `GetProcessTimes`/`GetProcessMemoryInfo`，POSIX 用 `/proc/self/{stat,statm}`；机器人是独立进程，因此不计入（§8）。

> 收口：见 §19.3 —— G1 已改成只采「单独起出来的服务器进程」（`spawnChild` + `processCpuMsOf`），机器人是独立进程因此不计入；依据：§19.3、`server/tools/gate.cpp:242/259/295/302`。

18. **G2 的通道口径**：快照与 MatchState 都算「UDP 载荷出站」（两者都是不可回退的实发字节），按客户端 1 s 增量取最大。

> 收口：按实现修正（未分桶按 §15.4 D5 登记）—— 快照与 MatchState 都按「UDP 载荷出站」计，按客户端 1s 增量取最大；依据：`server/tools/gate.cpp:591/611`、§15.4 D5。

19. **慢消费者（`QueueVerdict::kDisconnect`）在运行时里按「停发」处理**，不断开传输会话（宽限期由会话层推进）；`Disconnect(7)` 出口仍由 S12 用例覆盖。

> 收口：按实现修正 —— `QueueVerdict::kDisconnect` 在运行时只是停发（清空 `endpoint`），不断开传输会话，宽限期由会话层推进；依据：`server/src/server/runtime.cpp:507-511`。

20. **Fragment（type 9）不作为客户端消息接受**：`isClientToServerType` 之外一律计丢弃帧，分片重组由 S04 用例覆盖。

> 收口：按实现修正 —— 修正事实：方向白名单其实**含** `kFragment`（`validate.cpp:70`，与 ADR-009 §5.1 类型表一致），但运行时分派 switch 没有 Fragment 分支（`runtime.cpp:209-235` 落到 `default` 计丢弃帧），所以 Fragment 仍不作为客户端消息被消费；注释 `runtime.cpp:193` 把 Fragment 列为「非法方向」与白名单不符，属注释与实现脱节；依据：`server/src/security/validate.cpp:64-71`、`server/src/server/runtime.cpp:192/209-235`。

> 收口：已修（本批）—— 上述「实现缺陷」（非计划偏差）：分派 switch 补上 `kFragment` 分支（`server/src/server/runtime.cpp` 的 `case PacketType::kFragment` → 新增 `Runtime::handleFragment`，按 S04 §5.4 的既有 `net::Reassembler` 路径重组，键 = `(session, kFragment, fragId)`，60 tick 超时在 `pollOnce` 里 `expire`）；收齐后把重组出的完整逻辑消息重走一遍 `handlePacket`（`isReassembled = true`，分片里再套分片判坏包，避免自递归）；`:193` 的注释已同步（Fragment 不再列为「非法方向」）。用例：`server/tests/runtime_test.cpp` 的 `runtime_reassembles_client_fragments_without_dropping_them`（未收齐的切片不计丢弃帧；重组的坏内层包只按普通坏包计 1；单片包裹真 KeepAlive 时全链不计丢弃帧）。依据：实测 `TESTS 493/493`、`server/tests/runtime_test.cpp:180-239`。

21. **既有门禁不动**：全量 468/468（本批新增 7 条 `listener_*`、10 条 `threshold_*`、5 条 `runtime_*`）；**32 组冻结 `--filter` 逐组同数**（`size` 5、`math` 8、`trig` 4、`rng` 6、`quantize` 11、`codec` 15、`hex` 10、`fuzz` 3、`wire` 3、`match` 53、`transport` 9、`reliability` 5、`fragment` 4、`grace` 6、`memory` 3、`world` 6、`entity` 9、`pose` 5、`grid` 4、`alloc` 6、`step` 27、`combat` 45、`fixture` 6、`ai` 36、`waves` 16、`security` 51、`malicious` 36、`motion_authority` 13、`rewind` 12、`room` 8、`matchstate` 9、`log_double` 1）。首轮 4 条新用例名撞车（`…oversized…` 撞 `size`、`…fail` 撞 `ai`、两条 `…match…` 撞 `match`）已改名，机械核对脚本见本节的复现命令。

> 收口：见 §15.4 重测 —— 32 组冻结 `--filter` 逐组同数，本批第三批不触碰任何冻结计数；依据：§15.4 重测、本机全量用例实测（回报见文末）。

22. **非冻结组的计数漂移**（如实登记，不改历史行）：本批三条用例名让 `--filter=schedule` 14→15、`--filter=http` 16→17、`--filter=report` 15→16；`replication` 19、`log` 25、`store` 17 不变。新增组：`listener` 7/7、`threshold` 11/11（本批 10 条 + 既有 1 条用例名含该子串）、`runtime` 6/6。

> 收口：按实现修正 —— 如实登记的三处漂移仍成立（`schedule` 14→15、`http` 16→17、`report` 15→16），新增组 `listener`/`threshold`/`runtime` 保留；依据：本条、§15.4 重测。

23. **`ac_sim_drift_ms` 的墙钟基准必须与 tick 记账基准同源（本批修）**：修前 `latency-200` 的 G6 连续三次判红（`|drift|` 峰值 131–136ms），而低延迟跑次只有 22–30ms —— 差值正好等于「第一个玩家进场 → 开球」（loading）那一段：漂移基准取自 `startScheduler` 的时刻，tick 记账基准取自开球时刻，两者不同源。现在两个基准都在开球那一刻取（见 §15.4 A17），四个跑次的 `drift` 都是 `0.0ms`。同时给 tick 增量加了下溢保护：房间重启会把 `match.counters.ticks` 清零，无符号相减回绕会让 `noteTickRun` 循环 40 亿次（实测直接挂死）。

> 收口：见 §15.4 A17 —— 两个基准都改成开球那一刻取，四个跑次 `drift = 0.0ms`；tick 增量记账在 `runtime.cpp:381-393`（以房间 `counters.skipped/ticks` 增量驱动，房间重启清零不再回绕）；依据：§15.4 A17、`server/src/server/runtime.cpp:381-393/437`。

24. **CLI 与场景名逐字用计划文本**（`ac_bot --players/--minutes/--latency/--loss/--seed`、`ac_bench --ticks/--sheep`、`ac_gate --scenario/--out/--break`），`--host/--port/--port-base/--bot` 是本批补充的可用项。

> 收口：已回写（§15.4 A11）—— 计划 §6/§9 的空格写法可原样跑，补充项 `--host/--port/--port-base/--bot` 也在；依据：§15.4 A11、`server/tools/bench.cpp:36`、`server/src/main.cpp:31`。


### 15.4 两轴评审与处置（固定点 `1a4fcb7`）

评审方式与 S09–S13 相同：`code-review` 技能，**规格轴**与**规范轴**各派一个只读子代理并行跑，以 `git diff 1a4fcb7 -- server .github` 为范围。下面只留**可判定的结论**与处置；两条「必须修」的族（记账户口、门禁语义）在本轮内修完并复测。

| # | 轴 | 发现 | 处置 |
|---|---|---|---|
| A1 | 规格+规范 | 报告 `G6` 直接判据被无条件放行：`isScheduleFallbackEnabled = true` 硬编码 | **已修订（S15，用户裁定）**：G6 的**操作判据**统一为「首尾 1/3 P95 差 ≤2ms + \|sim_drift\| ≤50ms」这对与环境无关的量，严格 8ms 值降为参考值进报告（note 的 `schedP95Strict`）。理由：按定时器粒度决定是否启用替代判据，会让同一份代码在 Windows（71–74ms，走替代）与 Linux（52ms，判红）得出相反结论；这不是"放行"，而是把判据换成可跨环境复现的那一对。见 §15.3 G6 与 §19.2 |
| A2 | 规范 | `G6` 替代判据取的是 `core::scheduleHeadTailGapMs`（= `max-min` 极差），不是计划写的「前后 1/3 P95 差」 | **已修**：gate 自己按 1s 采样的 `\|sim_drift\|` 序列算首尾 1/3 的 P95 差；`simDriftMsMax` 也改成全程最大 |
| A3 | 规格 | `G8` 的 `uncaughtExceptions` 硬编码 0，该项永不可能 fail | **已修**：`core/log` 新增 `ac::log::uncaughtCount()`（`reportUncaught` 计数），gate 直接读 |
| A4 | 规格 | `G8` 的 tick 跳过项没人喂：房间的 `match.counters.skipped` 从不进调度器 | **已修**：`pollOnce` 把房间跳过增量交给 `noteTickSkip` |
| A5 | 规范 | 调度误差记账用 `world->tick` 增量，而房间在 loading/intermission 也按 50ms 走 tick ⇒ 开局约 30 tick 被算成假误差（实测 1.5s，把 G6 判死） | **已修**：改记 `match.counters.ticks` 增量；开球时对齐房间累加器。实测 schedP95 1523ms → 74ms、\|drift\| 1502ms → 14ms |
| A5′ | 规范 | **A5 那次的残留数字已过时（更正，不改历史原文）**：`schedP95 74ms`（以及 A1 引用的 71–74ms / Linux 52ms）仍是「进程首个 tick → 本 tick」的旧锚点产物 —— A5 只改了 tick 的**计数**，而「开球重锚」那段分支判的是 `room_->phase == kPlaying`、`tryStartMatch` 只到 `kLoading`，从未执行 | **已修（§14.1-26）**：报告与门禁的 tick 时序改按**本局 epoch** 取原点，strict `schedP95` 实测 **14–15ms ≈ 一次轮询粒度**（Windows 定时器 15.6ms，2026-09-28 四场景：15/14/14ms；用例 `runtime_report_tick_timing_is_match_scoped` 同进程两局 20/40ms）；G6 的「首尾 P95 差 ≤2ms + \|drift\| ≤50ms」判据与 8.0ms 参考值一字未动 |
| A6 | 规范 | `releaseClient` 把进程启动时刻 `startMs_` 当 `nowMs` 传给 `roomLeave`（空房时刻记错） | **已修**：传当前轮询时刻 |
| A7 | 规范 | `ac_snapshot_bytes_avg` 把各客户端均值**求和**（4 人时放大 4 倍），与 S12 生产者的单客户端口径冲突 | **已修**：除以在场客户端数 |
| A8 | 规范 | 档位机的降档信号错喂 `budget.droppedSnapshots`；`hasBudgetExceededGrown` 恒 false | **已修**：改喂 `tickSkips` 与 `roomBudgetExceeded` 的增量（§5 的三个冻结信号） |
| A9 | 规范 | `http/listener` 丢弃 `sendAll` 返回值：写失败仍记 `requestCount_` 与 `lastStatus_` | **已修**：写失败按 5xx 记账 |
| A10 | 规范 | `evaluateThresholds` 里的 `isScenarioFailed` 是死分支（现造 verdict），退出码漏判；用例与注释互相矛盾 | **已修**：入口改为 `PerfSample::isScenarioFailed`，用例改为断言 fail + exit 1 |
| A11 | 规格 | 三工具的 CLI 只认 `--k=v`，计划 §6/§9 的命令是空格分隔 | **已修**：两种写法都接受（计划里的命令可原样跑） |
| A12 | 规格 | bot 命令 20Hz（§3 要 30Hz）；`--latency` 只延迟出向且无抖动（§5 是 RTT 200±20ms） | **已修**：33ms 一条；入向/出向各自延迟半个 RTT ±10ms；循环内加 1ms 让出（此前烧满一核） |
| A13 | 规格 | `bench` 只有 step/encode 两段，缺 §4-2 的「投影」段 | **已修**：加 `projectWorld` 段（p50/p95/max） |
| A14 | 规格 | CI 只跑 gate-4p2min，§4-7 要求同 job 跑 2min + 5min soak + 反向自检 | **已修**：三步都进 job，报告三份一起上传 |
| A15 | 规格 | `G7` 用 10s 采样，§5 的 G7 行写 1s 线性回归 | **已修**：改 1s（场景表那句保留在 §15.3 备查） |
| A16 | 规格 | `docs/evidence/server-perf-4p2min.md` 在 §15 表里被引用但不存在 | **已修**：本轮补上（含四跑次原始输出） |
| A17 | 规格+规范 | `ac_sim_drift_ms` 的墙钟基准与 tick 记账基准不同源：延迟场景（loading 更长）里 G6 稳定判红 131–136ms | **已修**：两个基准都在开球那一刻取；rebuild 后四个跑次 `drift=0.0ms`（见 §15.3 第 23 条与证据文件 §3.5） |
| A18 | 规范 | 会话存活与命令校验耦合：被 tick/seq 校验拒掉的包不刷新心跳，soak 跑到 ~33s 会话掉宽限期、房间停摆（`ticks=660/6000`） | **已修**：任何带在册 session 的包都算存活证据；`dropped=0`、`ticks≈expectedTicks` |
| A19 | 规范 | 机器人拿不到权威服务器 tick（本地钟外推 + `validateClientTick` 严格相等）→ 708/708 条命令被判 staleTick | **已修**：机器人从快照帧读权威 tick；修后 `dropped=0` |
| D1 | 规范 | `connectTcp(..., timeoutMs)` 的超时不作用于阻塞 `connect`（参数名承诺了没有的保证） | **已修（C2）**（原记「推迟」）：`connectTcp` 改成非阻塞 connect + `select` 可写等待 + `SO_ERROR` 复核（`timeoutMs <= 0` 仍走阻塞语义），超时真生效；实测 `blackholeConnect timeout=300ms elapsed≈309ms`（本批复跑 310.6ms，用例断言不超过 3×timeout），且连续 64 次超时失败不泄漏 fd；依据：提交 `c7f0826`、`server/src/net/tcp_listener.cpp:239-281`、`server/tests/listener_test.cpp:195-209` |
| D2 | 规范 | 百分位口径三份实现（runtime/gate/bench 各一份） | **已修（C2）**（原记「推迟」）：三份实现合并到一处 `core/percentile.hpp`（`percentileIndex` / `percentileOfSorted`），gate/bench 的旧下标只留作对照函数、由用例逐 `(count, q)` 比对：`percentileUpper mismatches=0`、`percentileMidpoint mismatches=0`；依据：提交 `688ca13`、`server/src/core/percentile.hpp:21/37`、`server/tests/percentile_test.cpp:45-68` |
| D3 | 规范 | `--serve` 必须排在其它选项之前；`src/` 内无信号处理（usage 承诺的 Ctrl+C 收尾不会打印） | **已修（C2）**（原记「推迟」）：`main.cpp` 先扫一遍 argv 找 `--serve` 再分派（顺序无关），并新增 `server/shutdown.{hpp,cpp}` 安装 SIGINT/SIGTERM → 优雅退出；用例真发信号并打印 `sigtermReachedHandler=1`；依据：提交 `688ca13`、`server/src/main.cpp:150-153`、`server/src/server/shutdown.hpp:12-19`、`server/tests/serve_cli_test.cpp:130` |
| D4 | 规范 | 具名常量漏网（listener 的 65536/50/256/512、gate 的 `+9u`）、`tcp_listener` 里的裸 `-1`、bot 每包一次 `std::vector` 分配、`nowMs()` 助手四份拷贝 | **已修（C2）**（原记「推迟」）：listener 的定长常量全部具名（`http/listener.hpp:13-21` 的 256/512/65536/50）、gate 的 `+9u` 变成 `kHttpStatusPrefixBytes`（`tools/gate.cpp:45`）、`nowMs()` 四份拷贝并到 `core/clock.hpp:12`、bot 的延迟队列改成零堆分配的定长环（用例打印 `botPacketQueueAllocations=0`）；`tcp_listener.cpp:133/135` 的 `-1` 是 `recv` 风格返回码而非常量，保留；依据：提交 `688ca13`、`server/src/net/packet_queue.hpp:1-8/28`、`server/tests/alloc_test.cpp:249` |
| D5 | 规格 | `G2` 未按 `(client, channel)` 分桶，窗口是实际 ~1s 而非严格 1s | **登记**（§15.3 已声明）；实测 19–20KB/s 距 40KB/s 上限有 2 倍余量，分桶留到有第二信道时再做 |
| D6 | 规范 | 报告的 `note` 里 `headTailGap=` 打的是 S12 快照 `ac_tick_*` 误差环的极差（30ms 量级），与 G6 替代判据判的「首尾 1/3 P95 差」（0.000ms，即 `thresholds` 里的 `measured`）同名不同义 | **已修（C6）**：note 拆成三个不歧义的 token —— `tickRingRange=`（S12 误差环极差）、`headTailP95Gap=`（G6 替代判据真正判的值）、`schedP95Strict=`（严格口径的 P95 原值），实测 `tickRingRange=28ms headTailP95Gap=0ms schedP95Strict=80ms` |

**本轮修复后的重测**：全量 `TESTS 468/468`、32 组冻结 `--filter` 逐组同数（抽查 `size`=5、`match`=53、`security`=51、`room`=8、`replication`=19、`schedule`=15、`log`=25、`store`=17、`http`=17、`report`=16，新增 `listener`=7、`threshold`=11、`runtime`=6）；`gate-4p2min`、`soak-4p5min`、`latency-200` 三个场景 `verdict=pass exit=0`，反向自检 `--break=G3=0` `verdict=fail exit=1`；基准三段 step/project/encode p50 = 13/1/24us。原始输出见 `docs/evidence/server-perf-4p2min.md`。

> §15.3 的条目里，凡涉及「CLI 形式」「G8 未捕获」「G6 替代判据无条件启用」「--minutes 不存在」「bot 20Hz」的表述，均被本节 A1–A16 覆盖（以本节为准）。

### 15.5 ADR-013 之后的复验（2026-09-28，联调期）

ADR-013 改了两件会被门禁量到的事，所以四个场景的数字必须重取：

1. **服务端默认不再自动准备**，大厅成为产品默认；装载/门禁场景显式带 `--auto-ready`（`ac_gate` 已接线）。
2. **修好命令去重的方向**（`runtime.cpp` 的 `handleCommand` 此前把新 seq 当重复丢，只有可靠层重传才被应用）
   ⇒ **机器人真的开始动了**，`ac_bot` 现在还会常置 Ready 位。也就是说本节的数字是"会移动的一群人"测出来的，
   与 §15.2 那些"站桩人群"的数字不可逐字比较（快照差分变大 ⇒ `snapP95/snapMax` 会升高，但是仍在上限内）。

本机复跑（Windows，同一台机器，`--scenario gate-4p2min`，原始 JSON 见 `build/gate-4p2min-postfix.json`）：

```
verdict=pass exit=0 duration=120.0s cpuMean=1.21% cpuP95=6.08% bw=20.87KB/s
snapP95=1033B snapMax=1112B schedP95=14.00ms drift=16.0ms dropped=0 skips=0
G1 1.209/30.000% pass | G2 20.873/40.000KB/s pass | G3 1033/1228B pass | G4 1112/2048B pass
G5 0.000/5.000 pass | G6 0.000/2.000ms pass | G7 RSS 未测（同 §15.2 的环境边界）| G8 0.000/0.000 pass
```

`ac_tests` 全量 **511/511**（S15 时的 468 已过期）：本轮新增 `runtime_lobby_ready_bit_starts_match`
（默认配置下"大厅 → ready=false → 只有房主准备好不开局 → 全房就绪开局"，并钉住"首次发送就生效、
`ac_dropped_frames_total` 不涨"）、`runtime_room_full_answers_disconnect_reason_eight`（ADR-012 的满员回执）、
`serve_cli_auto_ready_flag`（默认 `false`；`--auto-ready` 生效；带值与重复都拒绝）。

#### 15.5.1 六步联调第二批（ack / 序号 / 心跳）

联调推进到"能开对局"之后又暴露四个只有真连才看得见的问题，全部是 §5.2/§5.3/§5.6 **冻结契约内部**的实现错，
故不新增 ADR（详表见 `docs/evidence/server-v2-acceptance.md` §12）：

1. **`encodeMatchState` 的容量检查把载荷预算当整帧预算** —— 满员那条广播整条被吞，客户端只看到 `rows=1`。
   现在 `payloadBytes > kMatchStateMaxBytes(117)` 与 `8+12+payloadBytes > capacity` 分开判，整帧上限 137。
2. **无 `kJoin` 的会话昵称长度 0** ⇒ 客户端整包 `BadValue`；行表落 `player` 兜底。
3. **`seq` 按类型拆号**：Snapshot(5)/MatchState(10)/KeepAlive(7) 各一条流，`msgId` 仍按控制通道共享。
   此前一条计数器喂两条类型 ⇒ 客户端按类型估期望包数，把插入的包算成丢包（联调第 3 步读到 500‰ 封顶）。
4. **补上 §5.6 的出站 `KeepAlive` 与及时回执**：`Runtime::flushHeartbeats` 每个 poll 处理一次 —— 到点发
   `reliable|ackOnly`、载荷 0 的心跳（`msgId` 逐帧推进，`header.seq` 走 `keepAliveSeq`），本 poll 收到过
   可靠包就合并成一帧立刻回执。此前服务端只有心跳计时器、**从不主动回 ack**，客户端只能等 1Hz 的 MatchState：
   实测 `rttMs` 344~485、每条命令重传 2~4 次、`dup` 一度到 31；补上后 `rttMs=31`、`retx=0`、`lossPermille=0`。

复跑（同机）：`ac_tests` **`TESTS 514/514` exit 0**；`gate-4p2min` **`verdict=pass exit=0`**
`cpuMean=1.52% bw=21.56KB/s snapP95=1033B snapMax=1148B schedP95=14.00ms drift=17.0ms dropped=0 skips=0`
（比 §15.5 多的约 0.7KB/s 就是心跳与回执）；六步联调 **`JOINT-ACCEPTANCE PASS`**。

> **口径提醒（给下一个改这里的人）**：
> ①`tiny_test.hpp` 的 `kMaxCases`（现 768）太小会**静默丢弃**新增用例 —— 加了用例先看 `TESTS n/n` 的 n 有没有涨；
> ②"包头 `seq` 按类型、`msgId` 按通道"是本实现的现行口径，`S03 §5.2` 没写死（客户端 `NetStats` 按类型估丢包）；
> ③出站 ack 的**存在性**两侧单测都测不到，只有真连能证伪 —— 改可靠层时务必重跑 `client/tools/joint-acceptance.ps1`。

## 16. 硬约束（来自 ADR-008 / ADR-009 / ADR-010）

1. C++20；**无第三方运行时库**——UDP 可靠性层、JSON 日志、测试断言框架全部自研（新增依赖需先写 ADR）。
2. 量化、字节序、包头与通道语义一律以 ADR-009 为准，服务端不得单方面扩展字段。
3. 模拟热路径只用 `+ - * / sqrt` 与整数运算；编译禁用 fast-math 与 `-march=native`（ADR-010），Release 固定 `-O2`、`-ffp-contract=off`、`-fno-fast-math`、`-Werror`。
4. 零外部素材：本目录不得出现任何二进制资源文件（`node tools/check-assets.mjs` 会拦）。

## 17. 当前状态

**S01–S15 已完成**：构建链、自研断言框架、结构化日志（S01）、确定性内核（S02）、二进制协议编解码（S03）、UDP 传输子层（S04：套接字缝、可靠性、分片、握手、心跳/宽限期、内存总线）、模拟数据层（S05：
`World` 字段表、实体表、姿态环、空间网格、80m×80m 场地常量，见 §6）、模拟步进内核（S06：命令应用、积分、静态碰撞、实体分离、`localStep` 预测子集，见 §7）与跨语言对拍（S07：v1 向量导出、C++ 逐位复现、`DIFF` 报告与自检，见 §8；**14 场景中 7 份已交付、7 份待裁决**——见 §8.4）、羊群 AI 与波次导演（S09：四羊形行为与聚集、仇恨选择、冲锋/撕咬/问号弹、羊王三阶段、波次预算与出生点，见 §10）、房间与会话与对局流程（S10：房间注册表与 31 字符房间码、5 态阶段机与四个时长、30s 宽限期与**只按令牌**重连、事件驱动的每人统计与结算记录、§5.8 的 MatchState 1000ms 节拍与立即补发，见 §11）、权威校验与硬纠正（S11：命令字段夹取与 opcode 白名单、两套 1s 滑动窗口与 join 节流、派生预算可解释性判定与硬纠正、`min(rttMs/2, 200)` 回退取样、恶意输入矩阵 36 条与 9 个计数接线，见 §12）就位；复制调度与背压（S12：每客户端基线镜像与 40 tick 强制全量、差分编码与移除列表、64 KiB 队列预算与 60 帧慢客户端断开、200/150/100 档位状态机与 3000 ms 升档、tick 绝对时刻自校正与 8 ms 工作量预算（让出 ≠ 丢 tick）、6 个量值指标与 4 个追加计数、报告门禁，见 §13）、持久化与可观测出口（S13：追加式战绩存储（NDJSON + `AC_WITH_SQLITE=0` 的 sqlite 缝）与 10 万行上界、`{ts,level,evt,room,tick,pid,detail}` 事件行与 19 个事件名、46 行 `/metrics` 名字表（27 计数 + 12 量值 + 7 进程字段）、8 组单局诊断报告与 `reports/` 保留 200 份、四个 HTTP 端点的纯处理层与 30 次/分钟读限流 + 60 s 读缓存，见 §14）就位。S14–S15（压测基准与性能守门、发布运维与验收）已完成，见 §15 与 §18。

本机实测（2026-09-24，Windows 11 + Windows PowerShell 5.1）：

| 命令 | 实测 |
| --- | --- |
| `g++ --version` | `g++.exe (x86_64-win32-seh-rev1, Built by MinGW-Builds project) 15.2.0` |
| `powershell -NoProfile -File server/build.ps1 -Config Release` | 退出码 0，末行 `[build] ok ac_server.exe`；`[build] toolchain: cmake 4.2 + ninja + C:\\Program Files\\mingw64\\bin\\g++.exe` |
| `server/build/ac_server.exe --version` | `ac_server 0.1.0 protocol=1 tick=50ms` |
| `server/build/ac_tests.exe` | 末行 `TESTS 136/136`，退出码 0（S01 的 18 条 + S02 的 28 条 + S03 的 40 条 + S04 的 24 条 + S05 的 26 条） |
| `--filter=transport` / `--filter=reliability` / `--filter=fragment` / `--filter=grace` / `--filter=memory` | 末行依次 `TESTS 8/8`、`TESTS 5/5`、`TESTS 4/4`、`TESTS 4/4`、`TESTS 2/2`，退出码全 0 |
| `server/build/ac_tests.exe --filter=reliability` 的打印行 | `rto=200,300,450,675,1000` |
| 丢包 20% + 延迟 50ms(±10) + 乱序 10% 的 1000 tick 回环 | 50 条可靠消息全部到达、按 `msgId` 严格升序交付、重传表清空、`droppedCount() > 0`（`memory_reliable_delivery_in_order`） |
| 分片切分与本地重组（不过总线） | 5000B → 5 片、每片 ≤1200B、逆序投递逐字节还原；>9408B / 0B 返回空并判不可分（`fragment_split_5000_bytes_reassembles`） |
| 分片过总线（20% 丢包 + 延迟 20ms ±5） | 每 200ms 重发一轮，5 片逐字节还原、`completedCount() == 1`、`timedOutCount() == 0`（`transport_split_logical_message`） |
| 可靠分片（事件通道） | 每片带 12B 可靠扩展头，载荷偏移 = 8 + 12 + 4 = 24，逆序重组同样还原（同上用例） |
| 会话名额（§8 驱逐规则） | 打满 `kSessions` 后：全 `Connected` → `Disconnect(reason=6)`；有宽限期会话 → 驱逐最早进宽限期的那个并收下新会话（`grace_release_after_thirty_seconds`） |
| Hello 重发去重（§5.5） | 同一 `clientNonce` 在 5s 内复用同一会话与同一令牌，超过 `kHelloDedupMs` 才算新握手（`transport_handshake_assigns_session`） |
| 每通道序号（§5.2） | `ChannelSeq` u16 回绕、重复/过期包判旧（`reliability_duplicate_is_ignored`） |
| 心跳与断线实测 | 50s 内恰好 100 次心跳、相邻间隔恒 500ms；最后一个合法包后 3000ms 判断线并进入 30s 宽限期 |
| `Get-ChildItem server/src/net -Recurse -Include *.hpp,*.cpp \| Select-String -Pattern "std::pow","exp\(","\b0\.0[0-9]* \* pow"` | 0 命中 |
| g++ 直编兜底（同上 + `-lws2_32`） | `ac_tests.exe` 兜底版跑出 `TESTS 136/136`（含真实 UDP 回环那条；**S05 时点值**，S06 后为 156/156、S07 后为 162/162，见下方各行） |
| `server/build/ac_tests.exe --filter=rng` / `--filter=quantize` / `--filter=math` / `--filter=trig` | 末行依次 `TESTS 6/6`、`TESTS 10/10`、`TESTS 8/8`、`TESTS 4/4`，退出码全 0 |
| `server/build/ac_tests.exe --filter=trig` 的打印行 | `sin crc=0x8BD9F737 atan crc=0x197C3A8D asin crc=0xAD2BD35E` |
| `--filter=codec` | 末行 `TESTS 14/14`，退出码 0 |
| `--filter=hex` | 10 行 `hex <name> ok` + 末行 `TESTS 10/10`，退出码 0 |
| `--filter=fuzz` | 末行 `TESTS 3/3`；三条各 1200 次随机损坏（共 3600 ≥ DoD 的 1000）无崩溃、无越界 |
| `--filter=size` | 末行 `TESTS 4/4`（34 / 40 / 1228 / 1200 断言） |
| `--filter=wire` | 末行 `TESTS 3/3`（`writeU16(0x1234)` → `34 12`；越界读写只置标志） |
| `--filter=match` | 末行 `TESTS 6/6`（两玩家往返、名称 1/12 字节边界、`count>4`、空名/超长名、非法 weapon、截断与多余字节） |
| `Get-ChildItem server/tests/fixtures -Filter *.hex \| Select-String -Pattern '[^0-9A-F #a-z=_,.:()\-]'` | 0 命中 |
| fixture 往返（DoD §7） | 10 个 fixture 全部解码 + 9 个往返逐字节相等；`truncated_command.hex` 返回 `kTruncated` |
| 事件表长度断言 | `type`+载荷 = 14/6/4/6/3/7/5/5/7/5，条目总长 = 18/10/8/10/7/11/9/9/11/9 |
| 尺寸预算 | 命令包 34B、单实体全量快照 40B、稳态差分包（40 变化 + 2 事件）≤1228B、128 实体全量 1945B（≤2048B 且 >1200B ⇒ 需 2 分片） |
| `server/build/ac_tests.exe --filter=log_double` | `PASS log_double_format` + 末行 `TESTS 1/1`，退出码 0 |
| `node tools/export-trig-table.mjs --check` | `trig-table.json OK (65536 entries) sin=0x8BD9F737 atan=0x197C3A8D asin=0xAD2BD35E` |
| `node server/tools/gen-trig-table.mjs` | `写入 …\server\src\core\trig_table.hpp（802893 字节）` |
| 角度表体积（S02 §8 阈值 1 MB / 1.5 MB） | `trig-table.json` 709640 字节、`trig_table.hpp` 804068 字节，均未触发 |
| `wrapAngle` 与 v1 JS `%` 的位级等价（|rad| <= 64） | 1280 万采样 0 处差异；`wrapAngle(-2*PI)` 保留 v1 的 `-0` 符号位（用例断言 `signbit`） |
| `angleUnitsFromRatio` 相对 `asin` 的误差带 | ≤6 单位（|r| ≤ 0.5）、≤12（0.9）、≤36（0.99）、≤104（0.999）、最坏 326（`r = 0.999512`） |
| 备份仓库只读（S02/S03 DoD） | `angry-chen-bak` 无 `.git`（`git status` 取证无效），改用 mtime：`packages/shared/src` 最新改动 2026-09-22 17:26、`packages/**` 全量最新 2026-09-23 14:23（v1 运行期数据），均早于本次工作 |
| `angleUnitsFromVector` 相对 `atan2` 的偏差（§5.4 上界 6 单位） | `dx=0.3, dz=0.7` 差 1 单位、`dx=-0.9, dz=0.2` 差 4 单位；遍历 20000 个方向最坏 5 单位 |
| `ctest --test-dir server/build --output-on-failure` | `100% tests passed, 0 tests failed out of 1` |
| `--filter=world` / `--filter=entity` / `--filter=pose` / `--filter=grid` | 末行依次 `TESTS 6/6`、`TESTS 7/7`、`TESTS 5/5`、`TESTS 4/4`，退出码全 0 |
| `--filter=alloc` 的打印行 | `steadyStateAllocations=0`（另有 `spawnReleaseAllocations=0`、`neighborScanAllocations=0`、`tickLoopAllocations=0`；10 tick 预热 + 600 tick 稳态） |
| 实体表容量与复用（§6.2） | 第 1025 次分配返回 `kEntityPoolExhausted` 且 `highWater`/`activeCount`/`activeIds` 均未变；LIFO 复用槽字段整体回初值（`entity_pool_exhaustion_keeps_state`、`entity_reuse_is_lifo_and_resets_fields`） |
| 实体表 100k 次 spawn/despawn 压测 | `activeCount + freeCount == highWater` 恒成立、空闲栈无重复、`activeIds` 保持严格升序（`entity_churn_preserves_invariants`） |
| 姿态环容量（§6.3） | `sizeof(PoseRecord) = 48`、`sizeof(PoseHistory::slots) = 7680`；`ms = 0` 逐位等于最新槽位、`ms = 75` 取 0 与 4 的中点 2、`ms > 200` 拒绝回滚（`pose_*` 五条） |
| 空间网格（§6.4） | `cellStart[401]` + `cellItems[1024]`；投射物不入网格；越界坐标夹到边界格；每格内 EntityId 升序；全覆盖查询序列与手工扫描逐项一致（`grid_*` 四条） |
| `Get-ChildItem server/src/sim -Recurse -Include *.hpp,*.cpp \| Select-String -Pattern "new ","malloc","realloc","std::vector","std::string"` | 0 命中 |
| 模拟层依赖（§7 DoD） | `server/src/sim/**` 只 `#include` 标准库与 `core/**`（无 `net/`、`ai/`） |
| `--filter=world` 的打印行 | `worldBytes=115832 entityBytes=96 poseBytes=7688 gridBytes=3652 eventBytes=8`（容量取证，README §6 引用本行） |
| 场地点位（DoD §7） | 4 个出生点与 12 个生成点坐标逐位硬编码比对、环半径 38 ± 0.01、四种 kind 的半径/高度逐值比对（`world_create_initializes_defaults`） |
| 计划偏差清单 | §6.5 的七条（`sizeof(PoseHistory)` 断言位置、`isOk` 命名、`Event` 收敛、255/64 澄清、实现落地位置、复选框不勾选、`stepWorld` 语义待裁决） |
| `server/build/ac_server.exe --selftest-log \| ConvertFrom-Json` | 解析成功，键序 `ts,level,evt,version,protocol,tickMs` |
| g++ 直编兜底（第三条命令 + 同开关 `-I server/tests`；S03 起还要加 `server/src/net/codec.cpp`） | `ac_server.exe` 与 `ac_tests.exe` 均编译成功、`--version` 与 cmake 分支一致，且兜底版 `ac_tests.exe` 末行同为 `TESTS 86/86`（**S03 时点值**；走相对路径 fixture，需在仓库根运行） |
| `Select-String -Path server/CMakeLists.txt,server/build.ps1 -Pattern 'ffast-math','-march=native','-mfma'` | 0 命中 |
| `Get-ChildItem server/src/core -Recurse -Include *.hpp,*.cpp \| Select-String -Pattern "std::(sin\|cos\|tan\|atan2\|asin\|exp\|log\|pow\|round\|lround\|llround)"` | 0 命中（S02 §7 的门禁；`Select-String server/src` 全目录同规则也是 0） |
| `node tools/check-docs.mjs` | 退出码 0：`OK：v2 30 份计划（S/C 链） + 10 份前置文档，线性链与链接校验通过。`（扫描 50 个文档、154 条相对链接） |
| `node tools/check-assets.mjs` | 退出码 0：219 个受控文件零素材类扩展名（含 `client/` 侧 Unity 工程文件，非本份引入；该计数随客户端链增长，此处是本机时点值）；Unity 依赖 34 个全在白名单；`C++ 构建清单：未发现第三方依赖引入` |
| `server/build/ac_tests.exe`（S06 后） | 末行 `TESTS 156/156`，退出码 0（S01 18 + S02 28 + S03 40 + S04 24 + S05 26 + S06 20） |
| `--filter=step` | 末行 `TESTS 20/20`，退出码 0（S06 §6 第 3 条；用例名全含 `step`，未污染既有 20 组） |
| `--filter=step` 的打印行 | `stepWalkZ=4.5`、`stepSprintZ=6.3000000000000025`、`stepForwardX=4.5`、`stepSeparation=0.80000000000000071`、`stepWorldAllocations=0`（偏差见 §7.5 第 6 条） |
| S06 §6 第 4/5 条（移动与碰撞） | `yaw = 0`、`moveX = 1` 跑 20 tick：步行 `pos.z = 4.5`、冲刺 `pos.z = 6.3000000000000025`；从 `(0, 0, 30)` 向 -z 400 tick → `pos.z = 4.4` 且 `vel.z = 0`；从原点向 +x 400 tick → `pos.x = 39.35` 且 `vel.x = 0` |
| S06 §6 第 6 条（分离与预测一致） | 两玩家相距 0.5m → 0.8m（实测 `0.80000000000000071`，中点守恒）；对称半推（羊 0.2m → 1.0m）；零距离按 `(+1, 0)` 各推一半；`vector(0.08) + pickup(0.35)` 分离到 0.85 |
| 240 tick 预测一致性（§5.6） | 同一命令序列下 `localStep` 与 `stepWorld` 的 `pos.x/y/z`、`yaw` 位型全等（`step_local_step_equals_authority`，每 tick 4 次 `bit_cast` 比对） |
| 稳态零分配（§6 第 6 条） | 64 玩家 + 64 羊、10 tick 预热后连跑 10000 次 `stepWorld`：`stepWorldAllocations=0` |
| 21 组筛选门禁 | `size/math/trig/rng/quantize/codec/hex/fuzz/wire/match/transport/reliability/fragment/grace/memory/world/entity/pose/grid/alloc/step` 末行依次 `4/4`、`8/8`、`4/4`、`6/6`、`10/10`、`14/14`、`10/10`、`3/3`、`3/3`、`6/6`、`8/8`、`5/5`、`4/4`、`4/4`、`2/2`、`6/6`、`7/7`、`5/5`、`4/4`、`4/4`、`20/20`（既有冻结计数无一变动） |
| `Get-ChildItem server/src/sim -Recurse -Include *.cpp \| Select-String -Pattern "std::sin","std::cos","std::atan2"` | 0 命中（§7 DoD；`std::sqrt` 属 ADR-010 允许集） |
| `Select-String server/src/sim` 扫描 `\bnew\b` / `malloc` / `realloc` / `std::vector` / `std::string` | 0 命中（热路径零堆分配由 `alloc_test.cpp` 的计数版全局 `operator new` 断言） |
| `--filter=world` 的打印行（S06 后） | `worldBytes=115840 entityBytes=96 poseBytes=7688 gridBytes=3652 eventBytes=8`（`timeMs` u32 + `eventCursor` u16 + 2 填充 = +8） |
| g++ 直编兜底（新增 `server/src/sim/*.cpp`） | `TESTS 156/156`，退出码 0（与 cmake 分支同数） |
| 计划偏差清单（S06） | §7.5 的十三条（含 2 条**待裁决**：S10 §5 的 3 参草图、投射物是否参与静态碰撞） |
| `node tools/export-fixtures.mjs`（S07 后） | 从只读源自动派生副本后写出 4 份向量，总体积 1 446 500 B（体积门 2 097 152 B）；`configHash = 41ffb3e9` |
| `node tools/export-fixtures.mjs --check` / `--list` | `check ok：4/4 与盘上逐字节一致`（幂等）；`本批 4 份 = 1446500 B（体积门 2097152 B）`；`--out 目录合计 = 2163463 B / 6 个文件`（§6 的同一条命令，超出 66311 B）；`只读源未写入：packages/shared/src 62 文件 / 317509 B`；清单 4 行 `name bytes sha256`（见 `docs/evidence/fixtures/README.md` §1） |
| 导出侧自检（S07 §5.2/§6） | `crc32c('123456789') == 0xe3069283`；`%.17g` 11 条 **C 侧实测**向量（含 tie 例 `0x42f8ceb15abbf812 → 436416285491073.12`）；启动时派生副本与只读源逐文件一致 |
| `server/build/ac_tests.exe --filter=fixture` | 末行 `TESTS 6/6`，退出码 0：4 份向量逐 tick 逐字段**逐位**一致（1100 tick × 4 实体 × 9 字段 + 事件条数 + 三流 RNG 状态） |
| `--filter=fixture` 的自检（§6） | 改最后 tick 的 `entities[0].pos.z` 一位 → `DIFF fence-bounds-400t tick=400 field=entities[0].pos.z expected=0x4043acccccccccce actual=0x4043accccccccccd`；改 `configHash` → `field=configHash` 且 `comparedTicks=0`（不跑 tick） |
| `server/build/ac_tests.exe`（S07 后） | 末行 `TESTS 162/162`，退出码 0（S01 18 + S02 28 + S03 40 + S04 24 + S05 26 + S06 20 + S07 6） |
| 22 组 `--filter` 计数（S07 后） | 与 S06 逐组同数（size 4/4、math 8/8、trig 4/4、rng 6/6、quantize 10/10、codec 14/14、hex 10/10、fuzz 3/3、wire 3/3、match 6/6、transport 8/8、reliability 5/5、fragment 4/4、grace 4/4、memory 2/2、world 6/6、entity 7/7、pose 5/5、grid 4/4、alloc 4/4、step 20/20）+ 新增 `fixture 6/6` |
| g++ 直编兜底（S07 后，不加 `AC_EVIDENCE_FIXTURE_DIR`） | `TESTS 162/162`，退出码 0（对拍向量按仓库根相对路径读取） |
| 计划偏差清单（S07） | §8.3 的十五条（含 3 条**需裁决**：14 场景 → 4、事件载荷比较、体积门与 `%.17g` 不相容；这 3 条已登记为 `docs/02-需求分析.md` 的 OQ-07…OQ-09） |
| 战斗模块（S08） | `--filter=combat` 末行 `TESTS 45/45`，退出码 0（武器状态机 8、散布与后坐 6、伤害与护甲 6、射线 5、命中盒与轨迹 6、整步结算 12、零分配与确定性 8） |
| 全量回归（S08 后） | `server/build/ac_tests.exe` 末行 `TESTS 207/207`；`ctest` 1/1；g++ 直编兜底同数 |
| configHash 扩展（S08） | 新增 `weapons` / `weapon.rules` / `shot` / `damage` / `rage` / `revive` / `sheepHit` 七组；`node tools/export-fixtures.mjs` 重写 4 份向量（1 446 500 B）后 `check ok：4/4`，C++ `--filter=fixture` 6/6 |
| 结构体尺寸（S08） | `sizeof(Entity)=232`、`sizeof(Event)=48`、`sizeof(World)=265352`、`WeaponState=48`、`RageState=24`、`DownedState=40` |
| 计划偏差清单（S08） | §9.1 的七条（3 份战斗向量改挂 S09、`auto`→`isAuto`、`Event`/`Entity` 尺寸与容量界、`maxHp` 口径、玩家爆头几何、事件载荷口径） |
| 羊群 AI（S09） | `--filter=ai` 末行 `TESTS 31/31`，退出码 0（本批 29 条 + 既有 2 条含 `ai` 子串：`rng_ai_stream_bits`、`fixture_tampered_hash_fails_before_ticks` 的 `f-ai-ls`）；只算本批的收口门禁 `--filter=ai_` = `TESTS 30/30`（§10.1-8） |
| 波次导演（S09） | `--filter=waves` 末行 `TESTS 16/16`，退出码 0（预算表、组队、节流、出生点距离、清波/结算、池满丢弃、同种子逐位一致、10 波打到结束） |
| 全量回归（S09 后） | `server/build/ac_tests.exe` 末行 `TESTS 253/253`（S01 18 + S02 28 + S03 40 + S04 24 + S05 26 + S06 21（含 S09 补的救援限速一条）+ S07 6 + S08 45 + S09 45）；`ctest --test-dir server/build --output-on-failure` → `100% tests passed, 0 tests failed out of 1` |
| 25 组 `--filter` 计数（S09 后） | size 4/4、math 8/8、trig 4/4、rng 6/6、quantize 10/10、codec 15/15、hex 10/10、fuzz 3/3、wire 3/3、match 9/9、transport 8/8、reliability 5/5、fragment 4/4、grace 4/4、memory 2/2、world 6/6、entity 7/7、pose 5/5、grid 4/4、alloc 5/5、step 24/25（+救援限速一条）、combat 45/45、fixture 6/6、ai 31/31（`ai_` 30/30）、waves 16/16（`codec`/`match`/`alloc` 的增量来自 S08，本批未动；AI 的 2 条污染见 §10.1-8） |
| AI 热路径零分配（§7 DoD） | `ai_swarm_tick_loop_is_heap_clean` 打印 `aiSwarmTicks=600 sheep=60 allocations=0`（4 玩家 + 60 羊，10 tick 预热后 600 次 `stepWorld`，计数版全局 `operator new`） |
| AI 确定性与 `fx` 隔离（§7 DoD） | 同种子 4 玩家 + 60 羊跑 600 tick 的两次运行：三流 RNG 内部状态、`activeIds`、事件数、`aliveSheep` 与全部实体的 `pos/vel/yaw/hp/armor/state/sheepKind/aliveMs/ai.*/knock.*` 位型逐位相等；`rng.fx.a` 全程不变（`ai_two_runs_same_seed_are_bit_identical`） |
| configHash 扩展（S09） | 新增 `sheep` / `sheep.ai` / `sheep.states` / `sheep.local` / `sheep.attack` / `waves` / `waves.scaling` 七组；`node tools/export-fixtures.mjs --allow-patched-copy` 重写 4 份向量（1 446 500 B，逐文件只动 `configHash` 行）后 `--check` 为 `check ok：4/4 与盘上逐字节一致`，C++ `--filter=fixture` 6/6，`configHash = 19a978ea` |
| 结构体尺寸（S09） | `sizeof(Entity) = 960`（S08 的 232 + 击退状态 + 羊 AI 状态）、`sizeof(World) = 1010824`（`< 1 MiB` 由 `world_test.cpp` 断言）、`sizeof(Event) = 48`、`sizeof(PoseHistory) = 7688`、`sizeof(SpatialGrid) = 3652`；`--filter=world` 打印行 `worldBytes=1010824 entityBytes=960 poseBytes=7688 gridBytes=3652 eventBytes=48`（§10.2-2 删 `ai.sheepKind` 后重测） |
| `server/src/ai` + `server/src/waves` 的禁用子串门禁（§7 DoD） | 计划原文的命令（`-Pattern "unordered_map\|std::sin\|std::cos\|atan2\|asin\|exp\|pow"`）恒定命中 5 行，全是 `constexpr` 里的 `exp`（`Select-String` 默认大小写不敏感，见 §10.1-5）；等价门禁 `Select-String -CaseSensitive -Pattern "unordered_map","std::sin","std::cos","atan2","asin","\bpow\b"` 与 `"\bexp\s*\("` 实测均 **0 命中** |
| `node tools/check-docs.mjs`（S09 后） | 退出码 0：`OK：v2 30 份计划（S/C 链） + 10 份前置文档，线性链与链接校验通过。`（扫描 55 个文档、166 条相对链接） |
| `node tools/check-assets.mjs`（S09 后） | 退出码 0：285 个受控文件、二进制嗅探 285 个、零素材类扩展名；Unity 依赖 34 个全在白名单；`C++ 构建清单：未发现第三方依赖引入` |
| 计划偏差清单（S09） | §10.1 的十七条（§5.7 朝向不 wrap、840ms 是 v1 死代码、导演未接 tick（OQ-11）、5 份 AI 向量未导出、grep 门禁按字面不可满足、死羊分支不可达、`fixture` 6/6 而非 14/14、`ai` 的 2 条污染与 `ai_` 收口、`Entity`/`World` 扩容、羊的默认阵营、`updateKing` 双签名、羊攻击档案复用 `WeaponDef`、`sim/` 的两处纯数据包含、命名回改（`questionBolt`/布尔前缀/`kReviveSpeedClampMps`）、删 `ai.sheepKind`、两趟意图表的模块级静态池、`absoluteValue` 合并） |
| 救援者限速接回（S09，闭环 S08 §9.2-1） | `step_clamps_reviver_speed_when_holding_interact` 四档：按住交互 + 队友 1m → 速度 1.5；不按交互 / 队友未倒地 / 队友 3m 超距 → 4.5（`--filter=step` 末行 `TESTS 25/25`，全量 `TESTS 253/253`） |
| 两轴评审（S09，Standards + Spec 并行） | §10.2 记录：已修 4 类（救援限速、命名与死状态、`applyKnockback` 阶段号与 §7 阶段表的文档事实错误、门禁收口）；未做/判断项 3 条（AI 行为无位级对拍、导演未进 tick 挂 OQ-11、`damagePlayer` 重复与冻结签名形状） |
| 房间与会话（S10） | `--filter=match` 末行 `TESTS 53/53`，退出码 0（本批 44 = `match_*` 35 + `matchstate_*` 9；另 9 条是 S03 含 `match` 的 codec 用例）；只算本批前缀的收口门禁 `--filter=match_` = `TESTS 42/42`、`--filter=room` = `TESTS 8/8` |
| MatchState 单播（S10 §5.8） | `--filter=matchstate` 末行 `TESTS 9/9`：2 人往返逐字段一致、name 1/12 字节边界、1000ms 节拍（`matchStateTimerMs` 不漂移）、阶段/ready/加入/离开/倒地/复活立即补发、`MemoryTransport` 单播投递、`hostId` 不上线 |
| 全流程零分配（S10 §7 DoD） | `match_full_match_runs_three_thousand_ticks_without_allocating`：4 人开局后 3000 tick（覆盖清波/结算/宽限/单播路径；每 tick 先复位倒地避免提前结算）分配计数增量为 **0** |
| 全量回归（S10 后） | `server/build/ac_tests.exe` 末行 `TESTS 297/297`（S01 18 + S02 28 + S03 40 + S04 24 + S05 26 + S06 21 + S07 6 + S08 45 + S09 45 + S10 44）；`ctest --test-dir server/build -C Release` → `100% tests passed, 0 tests failed out of 1` |
| `--filter` 计数（S10 后） | match 53/53（`match_` 42/42）、matchstate 9/9、fixture 6/6、room 8/8、world 6/6、step 27/27、combat 45/45、ai_ 30/30、waves 16/16、transport 9/9、codec 15/15、alloc 6/6（新增用例含 `alloc` 子串） |
| 结构体尺寸（S10） | 世界布局未动：`--filter=world` 打印行 `worldBytes=1010824 entityBytes=960 poseBytes=7688 gridBytes=3652 eventBytes=48`；新增的 `RoomRegistry`（64 × `unique_ptr<Room>`）与 `Session` 都不在每 tick 热路径上分配 |
| `node tools/check-docs.mjs`（S10 后） | 退出码 0：`OK：v2 30 份计划（S/C 链） + 10 份前置文档，线性链与链接校验通过。`（扫描 58 个文档、169 条相对链接） |
| `node tools/check-assets.mjs`（S10 后） | 退出码 0：341 个受控文件、二进制嗅探 341 个、零素材类扩展名；Unity 依赖 34 个全在白名单；`C++ 构建清单：未发现第三方依赖引入` |
| 计划偏差清单（S10） | §11.1 的二十条（`--filter=match` 子串口径、同态转移按 v1 幂等返回 true、50ms 切片 vs 真实 elapsed、`hostId` 重算、世界只在 playing 步进、量化与向下取整口径、`matchEnded.flags` 放不下 durationMs、快照缝与单播编码归 S12、签名补发、令牌归握手层、200 房受 64 上限、`Session::kills` 恒 0、昵称剔除集、用例容量 512、fixture 6/6、自动注册、保留码分支防御性、房间码 RNG 独立实例） |
| 两轴评审（S10，Standards + Spec 并行） | §11.2 记录：已修 10 类（补给漏散布清零、结算用例同义反复、死写入、空昵称兜底、`pid` 宽度、死声明、只写不读的 `seed`、布尔前缀、框架用例容量、README 缺章节）；未做/判断项 7 条（fixture 向量数、阶段时钟口径、`Event.flags` 布局、S12 归属与 v1 遗留三项、重复扫描循环与同形 switch、数据团形状、`const_cast` 转发） |
| 校验与频率（S11） | `--filter=security` 末行 `TESTS 51/51`，退出码 0（恶意输入矩阵 36 条 + 窗口/节流/幂等/计数接线 15 条） |
| 恶意输入矩阵（S11 §5/§6-3） | `--filter=malicious` 末行 `TESTS 36/36`（12 类 × 3 变体：超长包、超限移动、瞬移、命令洪泛、消息洪泛、非法 opcode、半包/截断、重复 seq、客户端 tick 非法、NaN/±Inf、字段越界、回退越限）；`1..20 | ForEach-Object { server/build/ac_tests.exe --filter=malicious }` 20 轮退出码全 0 |
| 姿态处置（S11 §5） | `--filter=motion_authority` 末行 `TESTS 13/13`：冻结数值（0.36225 / 5.52 / 1.15 / 0.543375）、边界两侧（±1e-9 相对带）、派生预算可解释、位置非法优先于速度、垂直违规、同跑次 `pose_suspect(4) ≥ hard_correct(2)` |
| 回退上限（S11 §5） | `--filter=rewind` 末行 `TESTS 12/12`：`rewindMs` 在 0/1/200/400/401/600/0xFFFFFFFF 上的值、400 恰好在上限内、**401 越限**（精确比较，不取整）不回滚、空环/未知实体/环内过期都按当下姿态判定并计 `ac_rewind_clamped_total` |
| 硬纠正单点与依赖方向（S11 §6/§8） | `Select-String -Path server/src/security/pose_validation.cpp,server/src/security/rewind.cpp -Pattern 'RewindClamped|isRolledBack|kCorrected'`：唯一硬纠正写入点是 `pose_validation.cpp` 的 `out.isRolledBack`；`sim/ai/combat/waves` 对 `#include "security/`、`#include "metrics/` 命中 **0** |
| 全量回归（S11 后） | `server/build/ac_tests.exe` 末行 `TESTS 370/370`（S01–S10 的 297 + S11 的 73：security 51 + motion_authority 13 + rewind 9）；`ctest --test-dir server/build -C Release` → `100% tests passed, 0 tests failed out of 1` |
| `--filter` 计数（S11 后） | 既有冻结计数**无一变动**（`pose` 5/5、`world` 6/6、`step` 27/27、`combat` 45/45、`ai_` 30/30、`waves` 16/16、`match` 53/53、`codec` 15/15、`fixture` 6/6、`alloc` 6/6 …）+ 新增 `security` 51/51、`malicious` 36/36、`motion_authority` 13/13、`rewind` 12/12（本批用例名刻意不含 `pose`，见 §12.1-12） |
| `node tools/check-docs.mjs` / `check-assets.mjs`（S11 后） | 退出码 0：`OK：v2 30 份计划（S/C 链） + 10 份前置文档，线性链与链接校验通过。`（扫描 58 个文档、169 条相对链接）；`OK：仓库零外部素材，依赖白名单未被破坏。` |
| 计划偏差清单（S11） | §12.1 的十六条（metrics 注册表未在 §3 列、§6-3 末行口径、`gate-selfcheck.md` 不存在、派生预算无生产方、构建目标拦截不可表达、`rewindMs` 命名、两层去重、64 B 是上限、打击落在消息窗口、负 tick 不可表示、边界 1 ulp 实测、门禁子串与用例命名、本批不接线运行路径、`speed` 计数含 Suspect、§9 未冻结的辅助类型、`counters` 名字表） |
| 两轴评审（S11，Standards + Spec 并行） | §12.2 记录：已修 5 类（布尔前缀回改、`--filter=pose` 门禁收口、`std::fmod` → `ac::wrapAngle`、越限判定改精确比较、同值常量与判空样板）；未做/判断项 5 条（运行路径未接线、派生预算入参化、写盘目标缺失、数据团形状、两处 `switch`） |
| 复制调度与背压（S12） | `--filter=replication` 末行 `TESTS 19/19`（本批 18 + S09 的 `match_replication_hook_runs_once_per_tick`），`--filter=schedule` 末行 `TESTS 14/14`；报告用例把 4 玩家 + 24 羊跑 120 tick（每 tick 2 条事件）后落盘 |
| 报告门禁（S12 §4-9/§6-3） | `server/build/ac_tests.exe --filter=replication --report build/replication-report.json` → `TESTS 19/19`；`node` 校验（三字段 + `droppedSnapshots ≥ 1`）通过：`{"suite":"replication","seed":20962,"ticks":120,"snapshotBytesMax":473,"snapshotBytesP95":473,"steadyMeanBytes":442.4,"droppedSnapshots":5,"eventsDropped":0,"rateLevelsVisited":[200,150,100,150,200],"scheduleErrorP95Ms":4,"simDriftMsMax":4}`（`build/` 由框架按需创建；根 `.gitignore` 已排除） |
| 差分与基线（S12 §5） | 客户端镜像 30 tick 往返后 `records == projectWorld(...)` 逐字段相等；全量帧 `baselineTick = 0`，差分帧 `baselineTick` = 上一帧 tick；`replication_forced_full_frame_every_forty_ticks` 实测 81 tick 内 3 次全量、间隔恒 40；`replication_reconnect_resets_baseline_to_full` 覆盖归零自愈；`replication_records_beyond_cap_stay_absent` 覆盖 §5 行 62 与 S03 编码器 128 上限的冲突（130 实体：帧内 128 条、`truncatedCount = 2`、移除 0 条、镜像 128 条） |
| 字节与背压（S12 §5/§5.3） | 44 实体场景：全量 ≤ 2048 B、稳态（后 40 帧）均值与峰值 ≤ 1228 B；`replication_dropped_snapshot_keeps_events` 队列塞满后快照 `kDropSnapshot` 而 `eventsQueued` 不变；`replication_slow_consumer_disconnect_after_sixty_drops` 第 60 帧返回 `kDisconnect`（`reason = 7`）；`replication_backlog_drops_old_snapshots_first` 32 × 2048 B 顶满 64 KiB 后第 33 帧**丢 32 个旧帧、留最新帧**（丢旧不丢新，`consecutiveDrops = 32`） |
| 档位与相位（S12 §5/§6-2） | 60 tick 内三档发帧数 60/40/30；状态机 200→150→100→150→200（降档 2 次、升档 2 次）；评估周期 1000 ms（500 ms 处的调用被忽略）、干净期 3000 ms 才升档；三种降档信号各自单独成立 |
| 调度预算与漂移（S12 §4-7/§6-2） | `pendingTicks` 在让出后照旧累积（`budgetExceeded=1`、`tickSkips=0`、`accountedTicks()=1`，字段已删、口径为派生值）；`noteTickSkip(3)` 单记 `ac_tick_skips_total`；误差环 P95：前 20 tick 误差 0 → `0`、后 20 tick 误差 30 → `30`（超 8 ms 预算被正确判负）；「前 1/3 误差 1 ms vs 后 1/3 误差 6 ms」→ 替代判据 `5.0`；`simDriftMs` 四种口径逐值比对；`schedule_gauges_are_written_by_producers` 把六条量值逐条读回（`ac_snapshot_rate_x10` 200→150、`ac_tick_schedule_error_ms_p95`、`ac_sim_drift_ms = -20`） |
| 全量回归（S12 后） | `server/build/ac_tests.exe` 末行 `TESTS 402/402`（S01–S11 的 370 + S12 的 32：replication 18 + schedule 14）；`ctest --test-dir server/build -C Release` → `100% tests passed, 0 tests failed out of 1` |
| `--filter` 计数（S12 后） | 既有 32 组**与 S11 逐组同数**（size 5/5、math 8/8、trig 4/4、rng 6/6、quantize 11/11、codec 15/15、hex 10/10、fuzz 3/3、wire 3/3、match 53/53、transport 9/9、reliability 5/5、fragment 4/4、grace 6/6、memory 3/3、world 6/6、entity 9/9、pose 5/5、grid 4/4、alloc 6/6、step 27/27、combat 45/45、fixture 6/6、ai 36/36、waves 16/16、security 51/51、malicious 36/36、rewind 12/12、room 8/8、matchstate 9/9、log_double 1/1）+ 新增 `replication` 19/19、`schedule` 14/14；改名收口见 §13.1-8 |
| `node tools/check-docs.mjs` / `check-assets.mjs`（S12 后） | 退出码 0：`OK：v2 30 份计划（S/C 链） + 10 份前置文档，线性链与链接校验通过。`（扫描 59 个文档、170 条相对链接）；`OK：仓库零外部素材，依赖白名单未被破坏。`（434 个受控文件、34 个 Unity 依赖全在白名单） |
| 两轴评审（S12，Standards + Spec 并行，固定点 `2931530`） | §13.2 记录：**已修 14 类** —— Standards 8（同值三名收口到新增 `replication/limits.hpp`、删无读者的 `kSnapshotCapacityBytes`、三份插入排序合一、删只写不读的 `accumulatedTicks`、`SimClock` 消数据团并接通 `ac_sim_drift_ms`、删 Middle Man `snapshotRateLevel`、布尔前缀回改、三处小项）+ Spec 6（两条量值缺生产者、128 上限导致复制停摆与「假删除」、丢帧方向反了、DoD-2 无直接用例、报告缺「丢过快照」段、40 tick/40 KB/s 无断言）；**未做/判断项 5 条**（命令通道「只发最新」、40 KB/s 无强制点、`/metrics` 归 S13、`soak-5min.md` 归 S14、>128 实体房间需计划侧裁定）；**保留判断 2 条**（「定长数组/POD」表述纠正、`330eedb` 混入 `match_store.*` 的粒度） |
| 计划偏差清单（S12） | §13.1 的二十一条（metrics.cpp 归 S13、`ac_tick_skips_total` 缺名单、框架加 `--report`、`soak-5min.md` 不存在、镜像复用 S03 类型、**128 vs 255 上限与移除列表口径**、四个 flag 位恒 0、门禁子串收口、`gauges.*` 未列、房间接线归后续批次、事件映射归房间侧、百分位取幅值、300 档不可达、根 `.gitignore`、S11 计数快照放宽、`limits.hpp` 派生常量、命令通道登记移交、40 KB/s 只具名、丢帧措辞冲突、评审期越权与 `match_store.*`、DoD 逐条落点） |
| 日志与阈值（S13 §5/§6-6） | `--filter=log` 末行 `TESTS 25/25`（本批 8 = 字段顺序、五类 detail、级别数值 10/20/30/40、阈值过滤 + `AC_LOG_LEVEL`、19 个事件名、`error.uncaught` 后仍可继续写、超长截断、`AC_LOG_FILE` 切 sink）；`ac_server.exe --selftest-log | ConvertFrom-Json` → `evt=serverStarted`；`AC_LOG_LEVEL=warn` 时同一命令输出 **0 行**（info 被阈值挡掉） |
| 指标名字表（S13 §5） | `--filter=http` 的 `http_metrics_body_is_served_with_frozen_content_type`：46 行（27 计数 + 12 量值 + 7 进程字段）、逐名注册、`# TYPE` 与值来源；`(ac_server.exe --selftest-metrics | Select-String '^ac_' | Measure-Object).Count = 46`；首行 `ac_server_version{version="0.1.0",protocol="1",tick_ms="50"} 1` 与 `--version` 的 `ac_server 0.1.0 protocol=1 tick=50ms` 同源 |
| 战绩存储（S13 §5/§6-2） | `--filter=store` 末行 `TESTS 17/17`（本批 14 + 3 条名字含 `store` 的 http 用例）；`--filter=store --fixture build/ndjson-100k.ndjson` 打印 `retained=10000 corrupt=0`（用例如 `linesRead=100000`、`evicted=90000`、坏行只计数、排序决胜）；`store_partial_query_equals_full_sort_prefix` 用独立全排序比对 `listTop`/`listRecent` 前 N（N=1/3/7/10/60/999） |
| 诊断报告（S13 §5） | `--filter=report_relations_from_live_counters_hold --report build/s13-diagnostics.json`：8 组字段齐全、`ticks.jitterMsP50 ≤ jitterMsP95`、`ticks.total` 只来自调度器、`grace.*` 只来自计数器；`--filter=report` 末行 `TESTS 15/15`（本批 6 + 9 条名字含 `report` 的既有用例）；保留 200 份、非法 `matchId`、写失败路径各有用例 |
| HTTP 端点与限流缓存（S13 §5/§6-3/§6-4） | `--filter=http` 末行 `TESTS 16/16`：四端点的状态码与形状、`limit` 默认/上限/非法收敛、30 次/分钟滑动窗口 + 第 31 次 429 + `retry-after: 60` + 窗口滑过恢复、60 s TTL 缓存 + store 版本失效 + `ac_http_rate_limited_total` / `ac_http_cache_hits_total` 两个计数；`http_cache_invalidated_by_store_eviction` 追加 10001 条触发批量淘汰（打印 `evictedRetained=9901 cap=10000 batch=100`）证明同路径读缓存随 store 版本失效；`/health` 与 `/metrics` 同源断言 6 条；**真实监听套接字按 §14.1-6 移交 S14/S15** |
| 服务端自检出口（S13 §6） | `ac_server.exe --version` / `--selftest-log`（一条 JSON 行，键序 `ts,level,evt,room,tick,pid,detail`）/ `--selftest-metrics`（46 行）/ `--selftest-store`（`dataDir=… path=…/matches.ndjson records=0 corrupt=0` + `ac_records_retained` 与 `ac_corrupt_lines_total` 两行） |
| 全量回归（S13 后） | `server/build/ac_tests.exe` 末行 `TESTS 446/446`（S12 的 402 + 本批 44：log 8 + store 14 + http 16 + report 6）；`ctest --test-dir server/build -C Release` 1/1 |
| `--filter` 计数（S13 后） | 既有 32 组**与 S12 逐组同数**（size 5/5、math 8/8、trig 4/4、rng 6/6、quantize 11/11、codec 15/15、hex 10/10、fuzz 3/3、wire 3/3、match 53/53、transport 9/9、reliability 5/5、fragment 4/4、grace 6/6、memory 3/3、world 6/6、entity 9/9、pose 5/5、grid 4/4、alloc 6/6、step 27/27、combat 45/45、fixture 6/6、ai 36/36、waves 16/16、security 51/51、malicious 36/36、motion_authority 13/13、rewind 12/12、room 8/8、matchstate 9/9、log_double 1/1）；本批首轮 6 处子串撞车（`match` 1 + `ai` 5）已改名收口 |
| 两轴评审（S13，Standards + Spec 并行，固定点 `3fe7e87`） | §14.2 记录：Spec 轴 ≈90%（45/45 名字在册、0 改名、报告单一来源、32 组冻结不动），唯一未过项 H1（启动行形状）已修；Standards 轴 15 条（中-1…低-6）**全部已修**，另有 3 条判断项保留（转义逐字符优化、19 条事件名表无生产消费者、6/7 进程字段暂无写入方），1 条待裁决（仓库无 TCP 监听层，S14 §2 的前提与 S14/S15 的任务清单对不上） |
| `node tools/check-docs.mjs` / `check-assets.mjs`（S13 后） | 退出码 0：`OK：v2 30 份计划（S/C 链） + 10 份前置文档，线性链与链接校验通过。`；`OK：仓库零外部素材，依赖白名单未被破坏。`（478 个受控文件、34 个 Unity 依赖全在白名单） |
| 计划偏差清单（S13） | §14.1 的二十五条（版本与 JSON 转义抽公共件、`--fixture` 新出口、两个新测试文件与 `tmp_workdir.hpp`、两个自检出口、无 TCP 监听与 8787 绑定、存储统计由调用方写注册表、9 条计数与 6 个进程字段暂无写入方、3 个事件名无调用点、`level` 用级别名、`string[]` 入参形态、报告同步落盘、500 的两个触发条件、`limit` 非法收敛、限流覆盖面、jitter 取幅值、`ac_tick_skips_total` 补名单、两条等值断言改 `>=`、10 万行生成进用例、§9 接口名对应、`HttpState` 显式传参、DoD 落点） |
| 压测工具三件套（S14 §3） | `ac_bot`/`ac_bench`/`ac_gate` 三个新目标（`server/tools/`）：独立进程机器人（30Hz 命令、对称 RTT + 抖动）、无网络微基准、真实 UDP 8788 + HTTP 8787 的门禁 |
| 基准三段（S14 §4-2） | `ac_bench --ticks=6000 --sheep=60 --players=4`：step/project/encode p50 = 13/1/24us，24751 ticks/s，1024 实体，快照 avg 913.7B |
| 性能门禁（S14 §5/§6） | `ac_gate --scenario=gate-4p2min` → `verdict=pass exit=0`：G1 8.55% · G2 20.15KB/s · G3 1000B · G4 1015B · G5 0 · G6 0.000ms · G8 0（G7 在该场景按设计 not-measured） |
| 浸泡与延迟场景（S14 §4-5/§4-6） | `soak-4p5min` → pass（G7 0.024MB/分钟，1s 采样线性回归）；`latency-200`（RTT 200±20ms、丢包 1%）→ pass（八项全绿，drift 0.0ms） |
| 反向自检（S14 §6-3） | `--break=G3=0` → `verdict=fail exit=1`：只有 G3 红（measured 1000B > limit 0B），其余 7 项仍按实测 pass |
| 报告 JSON 与证据（S14 §6-5） | 顶层 14 键 + `thresholds[]`（8 条 `{id,label,measured,limit,unit,status}`）+ `metrics` 的 12 个冻结字段；原始输出见 `docs/evidence/server-perf-4p2min.md` |
| 全量回归（S14 后） | `server/build/ac_tests.exe` 末行 `TESTS 468/468`（S13 的 446 + 本批 22：listener 7 + threshold 10 + runtime 5）；32 组冻结 `--filter` 与 S13 逐组同数 |
| 两轴评审（S14，固定点 `1a4fcb7`） | §15.4 记录：**已修 19 类**（A1–A19：G6 替代判据条件化与口径、G8 两项假绿、调度记账口径、漂移基准与 tick 基准同源、会话存活与命令校验解耦、机器人取权威 tick、快照均值口径、档位信号、HTTP 写失败记账、阈值死亡分支、CLI 空格写法、bot 30Hz/对称 RTT、bench 投影段、CI 三连）；**登记 6 项**（D1–D6：`connectTcp` 超时、三份百分位实现、`--serve` 选项序与信号、具名常量/裸 `-1`/每包 vector/`nowMs` 四份、G2 分桶、note 字段名撞车） |
| 计划偏差清单（S14） | §15.3 的二十四条（监听层归属待裁决、机器人不走大厅、命令不重传、延迟场景墙钟/回滚判定留在 S07/S11、G2 通道口径、慢消费者停发、Fragment 不收、CLI 空格写法、G7 1s 采样、漂移基准同源 等） |
| Release 版号注入（S15 §3/§5） | `AC_SERVER_VERSION` 缓存变量 → `AC_SERVER_VERSION` 编译宏 → `core/version.hpp::kVersion`；`ac_server --version` 逐字输出 `ac_server 0.1.0 protocol=1 tick=50ms`（退出码 0）；`install(PROGRAMS $<TARGET_FILE:ac_server> DESTINATION bin RENAME angry-chen-server)` |
| 部署单元与反代（S15 §3/§5） | `deploy/angry-chen-server.service`（§5 的 Unit/Service 字段逐条对齐）、`deploy/Caddyfile`、`deploy/nginx.conf`；§6-4 的禁用字符串计数 **0**，`AC_UDP_PORT\|8788` 三处齐全 |
| 运维段（S15 §3 任务 5/6） | `server/README.md` §18：目录布局、端口与端点、环境变量、日志轮转（64MB/7 份）、五条排障命令、退役判定清单 6 条、Linux 部署步骤 |
| 验收与验证（S15 §6/§7） | §6 验证 1–6 全过（`--version` 逐字、`/health` 200、`/metrics` 200、`/nope` 404、禁用字符串 0、端口三处一致、`check-docs`/`check-assets` 退出码 0）；`docs/evidence/server-v2-acceptance.md` 落盘 |
| 计划偏差清单（S15） | §18.8 的八条（`AC_DATA_DIR` 平台默认值、版本注入方式、安装名与目标名、单元里 env 与 CLI 双写、反代监听端口未冻结、本机无法跑 systemd/反代语法校验、退役清单 ①③⑤⑥ 未验证、`--serve` 顺序） |
| `node tools/export-fixtures.mjs`（本次：战斗类 3 份入库） | 7 份 = **1 950 729 B**（体积门 2 097 152 B，余 **146 423 B**）；`--check` = `check ok：7/7 与盘上逐字节一致`；`configHash = 19a978ea` 未变；`--out` 目录 ≈2.674 MB / 9 文件（超目录口径门限约 576 KB，见 §8.3-9 的**需裁决**） |
| `server/build/ac_tests.exe --filter=fixture`（本次） | 末行 `TESTS 9/9`：7 份向量逐 tick 逐字段逐位一致（1100 + 320 tick）+ 2 条自检；新增 `fixture_rifle_burst_hit_120t` / `fixture_shotgun_spread_60t` / `fixture_downed_revive_140t` |
| 全量回归（本次） | `server/build/ac_tests.exe` 末行 `TESTS 471/471`（S14 的 468 + 本批 3），退出码 0 |
| `--filter` 计数（本次） | 既有 32 组逐组同数，只有 `fixture` 6/6 → **9/9**（新用例名不含其它组的子串；已复测 ai 36/36、combat 45/45、step 27/27、waves 16/16、entity 9/9、world 6/6、rng 6/6、size 5/5、match 53/53） |
| schema 加宽（本次） | `entities[].hp` 整数 → double（v1 护甲吸收写出 96.8；读取按 double、比较仍 `bit_cast` 逐位）；`flags` 补 bit0 `downed` / bit1 `rageMode` / bit2 `reloading`（`entityFlagsOf(entity, world.timeMs)`） |
| 计划偏差清单（本次） | §8.4 的四条：① 场景初态（生成羊 / 覆盖玩家 hp）是 schema 之外"两侧同表"的约定；② `hp` 为 double；③ 事件仍只比条数（本批新增事件仍未比载荷）；④ 其余 7 份被 §5.5 体积门挡住（**需裁决**），另有 `snapshot-roundtrip-240t` 的 schema 缺口与 `wave-director-1to5-1200t` 的导演未接 tick（OQ-11） |
| `node tools/export-fixtures.mjs`（本次：对拍向量口径 + 14 份全交付） | **14 份 = 272 291 B**（单份门 65 536 B / 总门 524 288 B，最大单份 56 505 B）；`--check` = `check ok：14/14 与盘上逐字节一致`；`configHash = 19a978ea` 未变；旧门限「14 份 < 2 MB」按 ADR-010 §8 **作废** |
| `server/build/ac_tests.exe --filter=fixture`（本次） | 末行 `TESTS 19/19`：14 份向量逐 tick 逐字段逐位一致（60/60/120/140/240/240/300/300/400/400/600/600/900/1200 tick）+ `fixture_fnv_self_test` + 4 个反例自检（`fixture_tampered_*`） |
| 全量回归（本次） | `server/build/ac_tests.exe` 末行 `TESTS 481/481`（S14 的 468 + 战斗类 3 + 本批 10），退出码 0；`server/build/ac_server.exe` 同步重建成功 |
| `--filter` 计数（本次） | 既有 32 组**逐组与 S13 同数**（size 5/5、math 8/8、trig 4/4、rng 6/6、quantize 11/11、codec 15/15、hex 10/10、fuzz 3/3、wire 3/3、match 53/53、transport 9/9、reliability 5/5、fragment 4/4、grace 6/6、memory 3/3、world 6/6、entity 9/9、pose 5/5、grid 4/4、alloc 6/6、step 27/27、combat 45/45、ai 36/36、waves 16/16、security 51/51、malicious 36/36、motion_authority 13/13、rewind 12/12、room 8/8、matchstate 9/9、log_double 1/1），只有 `fixture` 6/6 → **19/19**；另 `--filter=store` = 17/17。新增 10 个用例名全带 `fixture_` 前缀，且逐一避开了 32 组已占用子串（`fixture_sheep_grunt_600t` 不含 `ai`、`fixture_stream_ownership_600t` 不含 `rng`/`report`、两条 `fixture_tampered_*_tick_diff` 不含 `match`/`size`），故 `ai` 等组计数未动 |
| 对拍向量口径（本次，ADR-010 §8 / S07 §5.1） | 每份向量 = 种子 + 初态 `setup` + 命令脚本 `script`（按 tick 的 RLE）+ `configHash` + 关键帧（全量投影）+ 逐帧哈希链（FNV-1a-64，8 B/tick）+ 快照组；两侧重算同一份 `%.17g` 投影文本再逐位比较，事件升级为逐字段比较 |
| 向量抓到的实现缺陷（本次，全部改实现） | ① `resetFlockNeighbors` 丢 `capacity` → 羊群聚集失效；② 空间网格 4 m/20×20 → **3 m/27×27**（`SHEEP_AI.neighborRadiusM`）；③ 分离遍历次序与归一化形式 → 逐字对齐 v1；④ 快照记录块起点漏 1 字节记录数。详见 §6.4 / §7.2 / §8.5 与 `docs/evidence/fixtures/README.md` §6 |
| 计划偏差清单（本次） | §8.5：① 体积门由「14 份 < 2 MB」改为「单份 ≤ 64 KB、单批 ≤ 512 KB」（旧门作废，README §5 记录理由）；② 非关键帧只留 8 字节摘要（字段级定位需重跑调试出口）；③ 三处能力缺口照实记录（导演 1200 tick 只到 wave 1、问号弹 ≤ ~21 m 命中是 v1 双加 `aliveMs` 的冻结语义、`fx` 流 0 次抽取）；④ 空间网格格边长按 v1 修正属**实现缺陷修复**，不是放宽冻结值 |

> 收口（B 部分 B2 收尾）：上表第 1527 行「事件升级为逐字段比较」的字段集现在含 `kind`（仅 `sheepKilled` 等带种类的类型：投影文本行尾追加 `,kind`、JSON 追加 `"kind"`），14 份向量已重导（5 份链值变化、体积不变）。详见 §11 第 11 条的 B2 收尾段。
## 18. 发布、运维与验收（S15 §5 冻结）

当前发布版号 **0.1.0**（`--version` 行：`ac_server 0.1.0 protocol=1 tick=50ms`），协议版本 **1**（独立于语义化版本，不随发布变动）。版号的唯一来源是构建期注入的 `AC_SERVER_VERSION`（`server/CMakeLists.txt`，同时供 `/metrics` 的 `ac_server_version` 标签）。

### 18.1 目录布局

| 路径 | 内容 |
|---|---|
| `/opt/angry-chen/bin/angry-chen-server` | 唯一可执行文件（`cmake --install` 装出来的名字；源目标叫 `ac_server`） |
| `/etc/angry-chen/server.env` | `AC_*` 环境变量（不含任何密钥） |
| `/var/lib/angry-chen/matches.ndjson` | 战绩（追加式，永不截断） |
| `/var/lib/angry-chen/reports/` | 单局诊断报告，保留最近 200 份 |
| `/var/log/angry-chen/server.log` | 结构化 JSON 行日志 |

### 18.2 端口与端点

| 面 | 端口 / 路径 | 说明 |
|---|---|---|
| UDP 游戏流量 | `8788`（`AC_UDP_PORT`） | 客户端/机器人直连，**不经反代**；反代不代管 UDP |
| HTTP | `8787`（`AC_HTTP_PORT`） | `GET /health` 200；`GET /metrics` 200（`text/plain; version=0.0.4`）；`GET /api/leaderboard?limit=` 200/429；`GET /api/matches/recent?limit=` 200/429；其它 404 |
| 反代 | `deploy/Caddyfile` / `deploy/nginx.conf` | 只转发上面四个 HTTP 端点，不含任何静态资源托管指令 |

### 18.3 环境变量

> CLI 开关（`ac_server --serve`）：`--auto-ready` —— 连上即 ready 并开局，**只给装载/门禁/压测用**
> （`ac_bot` 不发 Ready 位）。**产品默认不带它**：服务端走 S10 §5.4 的真实大厅，客户端不按准备就不开局
> （ADR-013）。运维起生产进程时不要加这个开关。

| 变量 | 默认 | 说明 |
|---|---|---|
| `AC_UDP_PORT` | `8788` | UDP 游戏面端口（`--udp-port=` 可覆盖） |
| `AC_HTTP_PORT` | `8787` | HTTP 端点端口（`--http-port=` 可覆盖） |
| `AC_HTTP_BIND` | `127.0.0.1` | HTTP 监听 IPv4 字面量（`--http-bind=` 可覆盖），默认不对公网直接监听 |
| `AC_TRUST_LOOPBACK_PROXY` | `0` | 仅接受 `0`/`1`（`--trust-loopback-proxy=` 可覆盖）；启用时仅信任回环代理的单值 `X-Real-IP` |
| `AC_DATA_DIR` | `/var/lib/angry-chen`（Windows 上 `data`） | 战绩与报告落盘根目录（平台差异见 §18.8-1） |
| `AC_LOG_LEVEL` | `info` | `debug`/`info`/`warn`/`error`，按数值过滤 |
| `AC_LOG_FILE` | 未设 | 设了就把日志改写到该文件（S13 的出口） |

`/etc/angry-chen/server.env` 示例：`AC_UDP_PORT=8788` / `AC_HTTP_PORT=8787` / `AC_DATA_DIR=/var/lib/angry-chen` / `AC_LOG_LEVEL=info`。

> 收口（F2）：示例里**必须再补一行 `AC_LOG_FILE=/var/log/angry-chen/server.log`** —— 不设它，日志走默认 sink = stderr，§18.1 承诺的 `server.log` 就恒 0 字节（所有 JSON 行都进 `server.err.log`）；而且该文件与其目录必须属服务用户，否则 `fopen(ab)` EACCES 打不开（旧实现静默退回，本批起会落 `logFileOpenFailed`）。安装步骤见 §18.7 前置条件 ①。依据：`server/README.md` §18.8-13、`server/src/core/log.cpp:285-307`、`deploy/angry-chen-server.service:20-26`。

### 18.3.1 HTTP 非阻塞与代理信任边界（缺陷修复批次）

- HTTP 使用 32 个连接槽、每轮最多接受 8 个连接，每槽有界非阻塞 I/O；读取和写出阶段各有独立的 2 秒绝对截止时间，零散进度不续期。`HttpListener::serveOnce` 现在是 pump，不等待请求完成；仍为一次请求一条连接。
- `/api/*` 按客户端 IP 计 30 次/分钟业务额度，`/health`、`/metrics` 不消耗该额度。部署样例只允许回环来源经反代访问监控端点，其他运维来源须显式配置；不要直接开放后台 HTTP 端口。
- 启用 `AC_TRUST_LOOPBACK_PROXY=1` 后，仅 TCP 来源为 `127.0.0.0/8` 才解析 `X-Real-IP`。缺头回落 socket 来源；重复、空、多值或无效地址拒绝为现有的 500；非可信来源忽略转发头。IPv4/IPv6 规范化计数，IPv4-mapped IPv6 与对应 IPv4 共用额度。
- Nginx/Caddy 必须覆盖 `X-Real-IP`，不能透传调用方自报身份。直接本机健康检查无须该头。只有实际部署反代时才启用信任开关；回环信任不是本机进程之间的安全隔离。
- systemd 单元仅传 `--serve`，端口以 `server.env` 为准，不再被硬编码 CLI 覆盖。Nginx upstream 端口须与 `AC_HTTP_PORT` 同步；Caddy 使用该进程环境中的同名端口，缺省 8787。
- 新增环境变量先校验，再应用 CLI 覆盖；非法环境值安全失败，不被 CLI 掩盖。历史验收段中“环境与 CLI 端口双写”的描述不再是当前部署行为。
- Windows 服务端回归与未验证项的历史修复记录已随 2026-11-05 仓库清洗移出工作树（`git log --all -- docs/evidence/obvious-defects-repair.md`）；Linux 与反代语法尚未在本轮运行验证。

### 18.4 日志轮转

每日一次，或单文件 ≥ **64 MB** 立即轮转；保留 **7** 份、压缩存储。战绩与报告**不轮转、不截断**（报告按份数保留 200 份，战绩靠内存侧常驻上限 10000 条约束）。

```
# /etc/logrotate.d/angry-chen
/var/log/angry-chen/*.log {
    daily
    rotate 7
    compress
    copytruncate
    missingok
    notifempty
}
```

### 18.5 排障命令

1. `systemctl status angry-chen-server`；`journalctl -u angry-chen-server -n 100`
2. `curl -s localhost:8787/health`（期望 200）；`curl -s localhost:8787/metrics | grep -E 'ac_grace_active|ac_players'`
3. `tail -n 50 /var/log/angry-chen/server.log | jq -c 'select(.level != "info")'`
4. `wc -l < /var/lib/angry-chen/matches.ndjson`；`ls /var/lib/angry-chen/reports | wc -l`
5. `ss -lunp | grep 8788`（UDP 在听）与 `ss -ltnp | grep 8787`

### 18.6 旧 Node 服务器退役判定清单（6 条全满足才停止维护 `packages/server`）

① v2 服务器 + v2 客户端完成一次 ≥30 分钟联合对局（含一次断线重连与一次波间跳过）
② 性能门槛 8 条全绿（S14 §5 的 8 条阈值；实测见 `docs/evidence/server-perf-4p2min.md`）
③ 对拍向量仍逐位复现（`packages/shared` 冻结不删）
④ `node tools/check-docs.mjs`、`node tools/check-assets.mjs` 退出码 0，且 `packages/server` 测试仍全绿
⑤ 生产部署连续 7 天无未捕获异常、无战绩写失败
⑥ 回滚演练：旧 Node 服务器 + 旧客户端可在 5 分钟内恢复服务

状态（2026-09-29 更新）：②④ 已满足；①③⑤⑥ **未满足**（① 等 v2 客户端批次，③ 见 §17 的对拍行，⑤ 需要真实 7 天运行，⑥ 需要一次演练）。
生产部署已落地（`43.143.120.65`，systemd 常驻、反代 `:80`、门槛在部署机重跑全绿、30 分钟真局 + 战绩入库），
逐条证据见 `docs/evidence/server-v2-acceptance.md` §14 —— 其中 ⑤ 的 7 天观察窗**自 2026-09-29 起算**，
① 的服务端侧已闭环、"客户端在场 + 断线重连 + 波间跳过"仍待客户端侧联调；⑥ 的回滚素材是本轮备份的上一版二进制
（`/opt/angry-chen/bin/backup/`）。
`packages/` 作为冻结对照保留，不删 —— 注：`packages/` **不在本仓库**，退役对照以 `D:\projects\tmp\angry-chen-bak` 为准（计划 §1/§2-5 的旧单元在其 `deploy/angry-chen.service`）。

### 18.7 部署步骤（Linux）

```bash
cmake -S server -B server/build -DCMAKE_BUILD_TYPE=Release -DAC_WERROR=ON -DAC_SERVER_VERSION=0.1.0
cmake --build server/build -j
sudo cmake --install server/build --prefix /opt/angry-chen      # -> /opt/angry-chen/bin/angry-chen-server
sudo useradd --system --home /opt/angry-chen --shell /usr/sbin/nologin angrychen
sudo install -d -o angrychen -g angrychen /var/lib/angry-chen /var/log/angry-chen /etc/angry-chen
sudo install -m 0640 /dev/null /etc/angry-chen/server.env   # 按 §18.3 填；EnvironmentFile 缺失时 systemd 会直接启动失败
sudo install -m 0640 deploy/angry-chen-server.service /etc/systemd/system/angry-chen-server.service
# /etc/angry-chen/server.env 按 §18.3 填；反代取 deploy/Caddyfile 或 deploy/nginx.conf
sudo systemctl daemon-reload && sudo systemctl enable --now angry-chen-server
sudo ufw allow 8788/udp && sudo ufw allow 80/tcp
```

上面这段是最初版本。云端验收（清单 D）实测踩到三个**前置条件**，缺任意一条都会出现「装好了但服务起不来 / 端点全 404 / 日志恒 0 字节」，因此补齐如下（每条都给「为什么」）：

**① 日志出口：`AC_LOG_FILE` + 日志属主（F2）**

```bash
echo 'AC_LOG_FILE=/var/log/angry-chen/server.log' | sudo tee -a /etc/angry-chen/server.env
sudo install -d -o angrychen -g angrychen /var/log/angry-chen
sudo touch /var/log/angry-chen/server.log && sudo chown angrychen:angrychen /var/log/angry-chen/server.log
sudo chown -R angrychen:angrychen /var/lib/angry-chen /var/log/angry-chen   # 复用历史目录/文件时必需
sudo systemctl restart angry-chen-server
```

为什么：日志的默认 sink 是 **stderr**（`server/src/core/log.cpp:192-196`），只有设了 `AC_LOG_FILE` 才切到文件 sink —— 不设就永远没有 §18.1 承诺的那个 `server.log`，所有 JSON 行都进 `server.err.log`。**属主是第二个必要条件**：文件打不开时（EACCES，典型是历史上 root 跑过留下的 `root:root` 0 字节文件）旧实现**静默**退回 stderr，这正是现场「`/var/log/angry-chen/server.log` 恒 0 字节」的成因；本批起打不开会先落一条 `logFileOpenFailed`（含 `path` 与 errno 文本）再退回，但正解仍是属主正确。
验收命令：`sudo tail -n 5 /var/log/angry-chen/server.log` 应看到 `listening`（启动后）与 `shutdownRequested`/`shutdownComplete`（`sudo systemctl restart angry-chen-server` 后）。

**② 数据目录属主（F3）**

```bash
sudo chown -R angrychen:angrychen /var/lib/angry-chen
sudo systemctl restart angry-chen-server
sudo systemctl is-active angry-chen-server        # 期望 active（不是 activating/failed）
```

为什么：若 `/var/lib/angry-chen/matches.ndjson` 是历史上 root 跑出来的 **0 字节 `root:root`** 文件，服务用户无法 `fopen(ab)` 追加 → 首次启动直接 `code=exited, status=1/FAILURE`，`server.err.log` 里是 `serve failed: cannot-open:/var/lib/angry-chen/matches.ndjson`（`persist/match_store.cpp` 的 `open()` 失败路径）。这也解释了「文件存在但 0 字节」的现象：既有 root 遗留文件、也有写不进去的权限问题，两个坑要一起排。

**③ 反代片段：先移除发行版默认 vhost，再落到 `conf.d/`（F3）**

```bash
sudo rm -f /etc/nginx/sites-enabled/default                    # Ubuntu 自带：listen 80 default_server; server_name _;
sudo cp deploy/nginx.conf /etc/nginx/conf.d/angry-chen.conf    # 片段是裸 server{}，必须落在 http 块内
sudo nginx -t && sudo systemctl reload nginx
curl -s -o /dev/null -w '%{http_code}\n' http://127.0.0.1/health   # 期望 200
curl -s -o /dev/null -w '%{http_code}\n' http://127.0.0.1/nope     # 期望 404
```

为什么：Ubuntu 自带的 `/etc/nginx/sites-enabled/default` 里有 `listen 80 default_server;` + `server_name _;`，它才是 :80 的默认服务器 → 片段装好后现场实测 `/health` **全 404**（请求被默认 vhost 接走）；`rm` 掉它（或把片段 `server_name` 改成真实域名）之后再 `nginx -t` 才生效。实测对照：移除前 `/health` = **404** → 移除后 `/health` = **200**、`/nope` = **404**（与 §18.2 的端点表一致）。另一个坑：仓库片段是**裸 `server{}`**（没有外层 `events{}`/`http{}`），所以只能放进被主配置 `include` 的目录（Ubuntu 的 `conf.d/*.conf`，其次是 `sites-available` + `sites-enabled` 软链），**不要**用 `nginx -c deploy/nginx.conf` 或拿它覆盖 `/etc/nginx/nginx.conf`（`nginx -t` 会报 `no "events" section`）。

**④ 云侧安全组的入站规则：`UDP 8788` 必须放行（F4，生产部署实测）**

```bash
# 主机侧（两台都要；ufw 不是唯一一层）
sudo ufw allow 8788/udp && sudo ufw allow 80/tcp
# 云控制台（这一步只能在控制台/云 API 做，主机上没有任何命令能替代）
#   实例 ins-jcc98nn1（43.143.120.65）的安全组新增入站规则：UDP:8788（来源按最小化策略）
```

为什么：`ufw` 是**主机侧**的一层，云厂商还有**安全组**这一层，两者都要放行。生产部署（§14）实测：
`TCP:80` 公网可达（`curl http://43.143.120.65/health` → **200**），而 `UDP:8788` 从两台不同的公网主机发同一份
20 字节 Hello 都**无应答**，目标机 `tcpdump -ni any udp port 8788` 期间**一个来自公网的包都没抓到**，
本机回环同一份 Hello 却立刻拿到 `HelloAck`（`type=2`/`flags=0x01`）—— 也就是说报文根本没到主机，
拦截点在云安全组（主机侧 `INPUT` 策略是 `ACCEPT`，`YJ-FIREWALL-INPUT` 只拒绝若干源 IP 的 `dport 22`）。
验收命令（任意公网机器）：`python3 public_probe.py 43.143.120.65 8788` 期望 `UDP_PROBE OK`。
依据：`docs/evidence/server-v2-acceptance.md` §14.6（含四条视角的对照与 `tcpdump`/`iptables` 原文）。

### 18.8 计划文本纠正与已声明偏差（S15）

1. **`AC_DATA_DIR` 的默认值按平台分叉**：§5 冻结 `/var/lib/angry-chen`，但 Windows（本机开发与 CI）上会在 D: 盘造一棵 `/var/lib` 树，所以 `#if defined(_WIN32)` 回落 `data`（本条即登记；§14.1 第 14 条原写「代码里不硬编码」已按本条更正）；部署单元里显式注入 `/var/lib/angry-chen`，Linux 行为与 §5 完全一致。

> 收口：见 §19.5 B7 —— 平台分叉保持（Windows `data` / POSIX `/var/lib/angry-chen`），部署单元显式注入 POSIX 路径，测试与工具必须显式注入；依据：§19.5 B7、`server/src/persist/match_store.cpp:626-631`、`deploy/angry-chen-server.service:14`。

2. **版本注入方式**：`--version` 行与 `/metrics` 的 `ac_server_version` 标签共用 `core/version.hpp` 的 `kVersion`，而它现在读构建期宏 `AC_SERVER_VERSION`（CMake 缓存变量，默认 `0.1.0`）——**发布口径**只由 CMake 注入决定；`version.hpp` 的 `#ifndef` 回落只服务 g++ 直编兜底路径（`build.ps1` 的工具链不可用分支），两者需同改。

> 收口：按实现修正 —— 发布口径只由 CMake 注入：缓存变量 `AC_SERVER_VERSION`（默认 `0.1.0`）→ `target_compile_definitions(... PUBLIC AC_SERVER_VERSION=...)`；`version.hpp:11-16` 的 `#ifndef` 回落只服务 g++ 直编兜底，两者需同改；依据：`server/CMakeLists.txt:12/36`、`server/src/core/version.hpp:10-16`。

3. **安装名与目标名不同**：CMake 目标沿用 `ac_server`（历史名，`ac_tests`/`ac_bot`/`ac_gate`/`ac_bench` 同族），`cmake --install` 后是 `/opt/angry-chen/bin/angry-chen-server`（§5 只冻结了安装后的路径）。

> 收口：按实现修正 —— CMake 目标仍叫 `ac_server`，安装出口用 `install(PROGRAMS ... RENAME angry-chen-server)`，因此 `cmake --install` 后是 `bin/angry-chen-server`；依据：`server/CMakeLists.txt:47-49`、`deploy/angry-chen-server.service:14`。

4. **单元里同时给了环境变量与 CLI 端口**：`EnvironmentFile` 提供 `AC_*`，`ExecStart` 又显式写 `--udp-port=8788 --http-port=8787`（§5 的默认值）；两者一致，但**改端口时要同时改**，否则 CLI 参数赢。

> 收口：按实现修正 —— `EnvironmentFile=/etc/angry-chen/server.env` 提供 `AC_*`，`ExecStart` 又显式写 `--udp-port=8788 --http-port=8787`，改端口要同时改；依据：`deploy/angry-chen-server.service:13-14`、`deploy/nginx.conf:9-11`。

5. **反代监听端口未冻结**：§5 只规定「只转发 HTTP 面」，两份片段按 `:80` 写（Caddy 的 `:80`、Nginx 的 `listen 80`），TLS 终结留给部署方。

> 收口：见 §19.5 B6 —— 两份片段都按 `:80` 写（Caddy `:80`、Nginx `listen 80`），TLS 由部署方终结；依据：§19.5 B6、`deploy/Caddyfile:7`、`deploy/nginx.conf:6`。

6. **`systemd-analyze verify` 与 `caddy validate`/`nginx -t` 在本机（Windows）不可执行**：单元逐字段对照 §5、反代按 `Select-String` 静态校验（§6-4 计数 0），真实语法校验留给 Linux 部署。

> 收口：按实现修正 —— 本机（Windows）仍无法执行 `systemd-analyze verify` / `caddy validate` / `nginx -t`：单元逐字段对照 §5、反代走静态 `Select-String`；依据：`docs/evidence/server-v2-acceptance.md:98/101-102`。

7. **退役清单 ①③⑤⑥ 未验证**（如实登记）：① 需要 v2 客户端批次的 ≥30 分钟联合对局，③ 需要跑对拍链路，⑤ 需要真实 7 天观察窗，⑥ 需要一次回滚演练；本步只交付可执行的部署单元与验收口径，见 `docs/evidence/server-v2-acceptance.md` §5。

> 收口：按实现修正（如实登记）—— ①③⑤⑥ 仍是「未验证」，逐条理由与所需前置写在验收报告 §5；依据：`docs/evidence/server-v2-acceptance.md:59-68`。

8. **运行期产物不入库**：默认落点 `data/` 未被任何 .gitignore 覆盖（S13 起的既有遗漏），本步产生的 `data/matches.ndjson` 已删除；后续批次补 ignore 或改默认落点。

> 收口：已回写 —— 根 `.gitignore` 现含 `/data/`（第 5 行）与门禁/用例数据目录（`/ac-gate-*/`、`**/ac-*-data/`），`git check-ignore -v data` 命中 `.gitignore:5:/data/`，仓库根的 `data/` 不再进 `git status`；依据：`.gitignore:4-11`、`git check-ignore -v data`。

10. **`--serve` 的空格写法与 `--data-dir` 是本步补的**：S14 只给 bot/gate/bench 补了空格写法，`--serve` 仍只认 `--k=v` 且没有 `--data-dir`（计划 §6-2 的命令两种都用了）→ 本步补齐并实测（`--http-port 8799 --data-dir build/acvar` 生效，见验收报告 §2）。

> 收口：已回写（§15.4 D3）—— `--serve` 与 `--data-dir` 都接受 `--k=v` 与 `--k v`，且选项顺序无关；依据：§15.4 D3、`server/src/main.cpp:31/150-153`、`server/src/server/serve_cli.cpp:105/141`。

11. **计划 §6-4/§6-5 的 `Select-String` 模式写成了 `'file_server\|try_files\|root '` 与 `'AC_UDP_PORT\|8788'`**：在 .NET 正则里 `\|` 是**字面竖线**，这两条检查恒为 0 命中（假绿）。本步按 `|` 复跑：§6-4 = 0（结论不变）、§6-5 = 17（service 2 / nginx 3 / README 12），并在验收报告里抄了修正后的模式。

> 收口：按实现修正 —— 修正后的模式（`|` 而不是 `\|`）已抄进验收报告：§6-4 = 0、§6-5 = 17；依据：`docs/evidence/server-v2-acceptance.md:26-27`。

12. **`--serve` 仍需排在其它选项之前**（S14 已登记、S15 未收敛）：§9 的命令就是 `--serve` 打头，单元里也这么写；把选项解析做成顺序无关与 SIGTERM 收尾在 §15.4 D3 里挂着。

> 收口：已修（C2，`688ca13`）—— 选项解析改成先扫 argv 找 `--serve` 再分派（顺序无关），并新增 `server/shutdown.{hpp,cpp}` 的 SIGINT/SIGTERM 优雅退出；依据：提交 `688ca13`、`server/src/main.cpp:150-153`、`server/src/server/serve_cli.cpp:88`、`server/tests/serve_cli_test.cpp:130`。

13. **日志落盘位置不符（F2，清单 D 实测）**：§18.1/§18.3 承诺 `/var/log/angry-chen/server.log` 装结构化 JSON 行，但按仓库原样部署时它**恒 0 字节**，所有 JSON 行都进了 `server.err.log` —— 默认 sink 是 stderr（`server/src/core/log.cpp:192-196`），只有设了 `AC_LOG_FILE` 才 `useFile()`；而**设了也还可能打不开**（文件属主不是服务用户 → EACCES），旧实现在这种情况下**静默**退回 stderr，现场因此看不出任何线索。

> 收口（F2）：两侧都已修 —— ① 代码侧 `applyLogFileFromEnv()` 打不开时先落一条 error 级 `logFileOpenFailed`（`detail` 含 `path` 与 `errno` 文本，例如 `{"path":"...blocked","errno":13,"error":"Permission denied"}`）再退回当前 sink，进程不崩（用例 `log_file_env_failure_is_logged_and_keeps_writer_alive`，`server/tests/log_test.cpp:181-215`；原「打不开则保持当前 sink」的静默语义同时收紧为「保持 sink 且留证据」）。② 部署侧选 **(B) 显式 `AC_LOG_FILE` + 日志属主**，不选 (A) 把 `StandardError` 也指向 `server.log`：stderr 上除了 JSON 行还有非结构化输出（`serve failed: cannot-open:...`、崩溃回溯），混进去会破坏 §18.1「`server.log` = 结构化 JSON 行」的口径，而 `server.err.log` 正好是这类输出的落点。事件名用**表外**的 `logFileOpenFailed`（**已裁决**：§5 的 19 名是冻结**最小集**、不是闭集，S01 的 `event(string_view)` 允许表外诊断事件，先例就是 `main.cpp` 的 `serverStarted`（同样不在 19 名内、`knownEventCount()==19` 的断言从未包含它）；让诊断事件复用一个语义不符的冻结名（如 `store.error`）反而污染既有口径，故不扩表、不复用）。落地位置见 §18.7 前置条件 ①（`AC_LOG_FILE=/var/log/angry-chen/server.log` + `chown -R angrychen:angrychen /var/log/angry-chen`）。**验收命令**：`AC_LOG_FILE=<可写路径> server/build/ac_server.exe --serve --minutes=0.05 ...` 后 `tail -n 5 <该路径>` 应看到 `listening`/`shutdownRequested`/`shutdownComplete`（生产上就是 `sudo tail -n 5 /var/log/angry-chen/server.log`）；把 `AC_LOG_FILE` 指到不可写目标（例如一个目录）时，stderr 首行应是 `logFileOpenFailed`，且进程照常跑完 `listening`→`shutdownComplete`。本机实测：可写路径 → `server.log` 430 B / 3 行（stdout/stderr 均 0 B）；不可写路径 → stderr 首行 `logFileOpenFailed`（`errno:13`/`Permission denied`）+ 后续三行正常，退出码 0。依据：`server/src/core/log.cpp:285-307`、`server/src/core/log.hpp:72-73`、`server/tests/log_test.cpp:181-215`、本机 e2e 原始输出（见 F2 收口条目）。

14. **部署前置条件缺口（F3，清单 D 实测）**：§18.7 的步骤在云端实测缺三条前置条件 —— ① Ubuntu 自带的 `/etc/nginx/sites-enabled/default`（`listen 80 default_server; server_name _;`）会抢 :80，片段装好后 `/health` **全 404**（移除后 200/404 正确）；② 历史上 root 跑过留下的 0 字节 `root:root` `matches.ndjson` 会让服务用户 append 失败 → 首次启动 `code=exited, status=1/FAILURE`（`serve failed: cannot-open:/var/lib/angry-chen/matches.ndjson`）；③ 仓库片段是裸 `server{}`，只能放进被主配置 include 的目录。

> 收口（F3）：三条已作为可执行步骤 + 「为什么」写进 §18.7（编号 ①②③，含 `rm -f /etc/nginx/sites-enabled/default`、`chown -R angrychen:angrychen /var/lib/angry-chen /var/log/angry-chen`、`cp deploy/nginx.conf /etc/nginx/conf.d/angry-chen.conf` 与 `nginx -t`/`curl` 验收命令）。依据：清单 D 云端实测（移除前 `/health` 404 → 移除后 200、`/nope` 404；已消费 `--data-dir` 复用时 `code=exited, status=1/FAILURE`）、`server/README.md` §18.7、`deploy/nginx.conf:5-18`、`server/src/persist/match_store.cpp:517-522`。**未验证**：本机（Windows）无法执行 `systemd-analyze verify`/`nginx -t`，这三条仍是静态回写 + 云端实测证据。


### 18.9 两轴评审（S15，固定点 `cdf1353`）

方式同 S09–S14：`code-review` 技能，**规格轴**与**规范轴**各一个只读子代理并行跑，范围 `git diff cdf1353 -- server deploy docs/evidence/server-v2-acceptance.md`。

| # | 轴 | 发现 | 处置 |
|---|---|---|---|
| S1 | 规范 | `install(TARGETS ... RENAME ...)` 的 `RENAME` 不是 `install(TARGETS)` 的关键字（只在 FILES/PROGRAMS 里）⇒ 配置期即错、CI Configure 红，而 README/证据已按「已生效」陈述 | **已修**：改 `install(PROGRAMS $<TARGET_FILE:ac_server> DESTINATION bin RENAME angry-chen-server)`，并真的跑了一次 `cmake --install`（产出 `bin/angry-chen-server`） |
| S2 | 规范 | `set(AC_SERVER_VERSION ...)` 连注释整块重复两遍 | **已修**：删重复块 |
| S3 | 规范+规格 | POSIX 侧默认值改成 `/var/lib/angry-chen`，但 `store_data_dir_env_fallback` 仍断言字面量 `"data"` ⇒ ubuntu `ctest` 必红 | **已修**：用例按平台断言（`#if defined(_WIN32)`），Windows/Linux 都成立（`--filter=store` 17/17） |
| S4 | 规范 | 幽灵交叉引用「§16.1 声明的平台差异」（§16 无 16.1，也无该声明） | **已修**：README 两处改引 §18.8-1，验收报告两处同步 |
| S5 | 规范 | `match_store.hpp` 的公开契约注释仍写回落 `"data"`，与实现相反 | **已修** |
| S6 | 规范 | 版本字面量从 1 处变 3 处，文档仍称「唯一来源」 | **已修**：改为「CMake 注入是**发布口径**的唯一来源；`version.hpp` 的 `#ifndef` 回落只服务 g++ 直编兜底路径，两者需同改」 |
| S7 | 规范 | `#ifdef _WIN32` 与仓库既有的 `#if defined(_WIN32)` 风格不一致 | **已修** |
| S8 | 规格 | 证据记的验证命令用了空格写法与 `--data-dir`，而 `--serve` 只认 `--k=v` 且没有 `--data-dir` ⇒ 命令被静默忽略（正是计划 §6-2 写的失败含义「端口参数未生效」） | **已修**：`runServe` 补齐空格写法与 `--data-dir`（新增 `RuntimeConfig::dataDir`），并用**非默认端口**复测 `--http-port 8799 --udp-port 8798` 证明生效 |
| S9 | 规格 | `set_target_properties(OUTPUT_NAME ...)` 连构建产物一起改名，打断 `build.ps1` 的产物断言与计划 §6-1 的 `server/build/ac_server --version` | **已修**：回退 `OUTPUT_NAME`，只改安装名 |
| S10 | 规格 | 计划 §6-4/§6-5 的 `Select-String` 模式里 `\|` 是 .NET 正则的**字面竖线** ⇒ 两条检查恒 0 命中（假绿） | **已修**：按 `|` 复跑（§6-4 = 0 结论不变；§6-5 = 17），计划文本缺陷登记进 §18.8-11 |
| S11 | 规范 | §17 首段仍写「S01–S14 已完成」「S14–S15 不预先存在」，且缺「全量回归（S15 后）」行 | **已修**：首段更新为 S01–S15，§17 补 S15 行 |
| S12 | 规格 | 验收报告称 `/health` 含 `version` 键（实际只有 `protocolVersion`） | **已修** |
| S13 | 规格 | G6 行把限值写成 8 ms，而报告里该行 `limit` 是替代判据的 2 ms、`metrics.scheduleErrorP95Ms` 是严格口径的 78 ms 原值 | **已修**：报告注明两个口径与放行依据（§15.4 A1） |
| S14 | 规范 | 工作区遗留未跟踪 `data/`（无 .gitignore 覆盖） | **已修**：删除目录并登记（§18.8-8，S13 起的既有遗漏） |
| S15 | 规范 | §18.7 未给创建 `/etc/angry-chen/server.env` 的命令（缺文件时 systemd 直接启动失败） | **已修** |
| D1 | 规格 | `MS15` 标签未打（`git tag -l 'MS*'` 只到 MS08；S09–S14 也未打） | 本步补 `MS15`；MS09–MS14 缺失如实登记 |
| D2 | 规格 | 单元 ExecStart 比 §5 表格多 `--serve --udp-port --http-port`；反代监听端口 §5 未冻结 | 登记（§18.8-4/5） |
| D3 | 规范 | `packages/` 不在本仓库，退役对照实际是 `angry-chen-bak` | 登记并改验收报告路径（§18.6 已注明） |

**重测（修复后）**：`ac_server --version` = `ac_server 0.1.0 protocol=1 tick=50ms`（exit 0）；非默认端口实测 `health=200`/`metrics=200`（8799）且 `build/acvar` 创建；`cmake --install --prefix build/acprefix` → `bin/angry-chen-server`；`--filter=store` 17/17；全量 `TESTS 468/468`；`check-docs`/`check-assets` 退出码 0。

**干净构建全量复检**（删 `server/build` 与 `data/` 后从零跑）：构建 exit 0、五个产物齐全、468/468、`ctest` 1/1、41 组 `--filter` 计数全对、fixture 门 `retained=10000 corrupt=0`、微基准 26303 ticks/s、四个门禁场景 `pass/fail(仅 G3)/pass/pass` 且 `dropped=0 skips=0`、两份文档门 exit 0 —— 明细见 `docs/evidence/server-v2-acceptance.md` §8。

## 19. 已知环境边界（构建期，与 §18 的发布/运维无关）

### 19.1 GCC 与 mingw 的告警差异（S15 复检时发现的 CI 真红）

`ci / server` 在 ubuntu 上失败过一次：`server/src/core/log.cpp` 的时间戳 `snprintf` 目标是 40 字节缓冲，GCC 的 `-Wformat-truncation` 按 `long long` 的最坏取值算成最多 52 字节 ⇒ `-Werror` 直接失败（**同样的代码在 mingw 上不报**）。修法：缓冲给到 64 字节。
教训：**本机 mingw 通过 ≠ CI 通过**，任何触碰 `-Werror` 的改动都要在 Linux/GCC 上验一遍；现在有一台 Ubuntu 云服务器可复现（见 `docs/evidence/server-v2-acceptance.md` §10）。

### 19.2 默认数据目录造成的"root 假象"（同一轮 CI 暴露）

S15 把非 Windows 的数据目录默认值定为 `/var/lib/angry-chen`（部署契约要求的值）。这在 CI runner 上直接炸：

- `ci / server`：`runtime_test` 的 5 个用例 `Runtime::start()` 失败（非 root 建不了 `/var/lib`）⇒ TESTS 463/468；
- `ci / server-perf`：`ac_gate` 起不来（`cannot-open:/var/lib/angry-chen/matches.ndjson`）。

而同一套件在云服务器上以 **root** 跑是 468/468 —— 这就是"root 假象"。修法（不牺牲部署契约）：

1. 生产默认值保持冻结（§18）；**测试显式注入** `RuntimeConfig::dataDir`（构建目录下相对路径，并自己建目录）；
2. `ac_gate` 是工具不是生产进程：必须显式设置非空 `AC_DATA_DIR` 并传 `--out`，不回退生产目录或 cwd 下的数据目录（当前约定见 §19.2.1）；
3. 结论入判据：**任何依赖"默认绝对路径可写"的用例都是环境依赖**，必须在测试里注入。

### 19.2.1 本地与 CI 的产物目录约定

- 编译仍在 `server/build/`；报告统一到根 `build/reports/<scenario>/`，战绩及运行时诊断统一到根 `build/runtime/<scenario>/`，solo CPU 子进程使用其中的 `solo/` 子目录。
- CI shell 的 cwd 是仓库根，逐步骤显式注入 `AC_DATA_DIR=build/runtime/<scenario>`；反向自检用独立的 `gate-4p2min-break` 目录，上传根 `build/reports/`。
- 本地不从 exe 推测仓库根：现有实现只切分 `argv[0]` 定位兄弟程序，PATH 调用、外置构建目录均不能可靠定位源码根。因此 `--out` 与非空 `AC_DATA_DIR` 必传；使用绝对路径可避免 cwd 依赖。报告父目录须预先创建，兄弟 `ac_server`/`ac_bot` 须与 `ac_gate` 同目录（或用 `--bot` 覆盖机器人路径）。

PowerShell 示例（把第一行改为本机仓库的绝对路径，之后可从任意 cwd 执行）：

```powershell
$repo = 'D:\projects\tmp\angry-chen'
$scenario = 'gate-4p2min'
$reportDir = Join-Path $repo "build/reports/$scenario"
$env:AC_DATA_DIR = Join-Path $repo "build/runtime/$scenario"
New-Item -ItemType Directory -Force -Path $reportDir | Out-Null
& "$repo/server/build/ac_gate.exe" --scenario $scenario --out "$reportDir/server-perf.json"
```

旧产物保持原位，不自动搬移。上述仅约束开发/CI 产物，不改变 §18 的生产目录、部署模板或 `cmake --install` 的 `bin/angry-chen-server` 契约；CI 额外安装到临时 prefix 并运行已支持的 `--version` 作烟测。

### 19.3 G1 口径改造（已实施：单独起服务器进程，只采它）

**实测依据**（Ubuntu 22.04 / 4 vCPU 云主机，`docs/evidence/server-v2-acceptance.md` §10）：

| 测量 | 值 |
|---|---|
| `ac_server --serve` 零客户端（`/proc/PID/stat` 独立采样） | **1.20%** 单核 |
| `ac_bench` 单帧 `stepWorld` | p50 **16µs** / p95 17µs（20Hz ⇒ 约 0.03% 单核） |
| `ac_gate` 整进程（4 客户端 + 60 羊，**进程内**托管） | **51–53%** ⇒ G1 判红 |
| GitHub Actions runner（2 vCPU，`ci / server-perf` 实跑） | **48.33%** ⇒ G1 判红；同次 G6 已按新判据 pass（0.000/2.000） |
| Windows 同代码 | **8.37%** |

⇒ G1 现在量的是"服务器 + 门禁自己的进程内压测工装"，同一份代码跨平台差 6 倍，在共用 runner 上不可复现。
**裁定**：G1 改为量**单独起出来的服务器进程**，语义回到计划原意「4 人 + 60 羊单核占用」。

**实施结果**（`ac_gate` 新增 "solo cpu phase"：起 `ac_server --serve` 于 `portBase+10`，真实 `ac_bot` 压 20s，只采服务器子进程）：

| 平台 | 改造前 G1（量 gate 进程） | 改造后 G1（只量服务器进程） |
|---|---|---|
| Windows 本机 | 8.37% | **1.283%**（pass） |
| Linux / CI | 44–53% | 见验收证据 §10（同一相在 Linux 上重跑） |

⇒ 量错对象确认：真实服务器在 4 人 60 羊下只占**约 1% 单核**，原 30% 限值有充足余量。

实施步骤（基础设施已具备：`gate.cpp` 的 `spawnChild`/`killChild` 跨平台，`ac_bot` 是真 UDP 客户端 `--players/--minutes/--latency/--loss`）：

1. `processCpuMs()`/`processRssMb()` 增加"对指定子进程采样"的重载（POSIX `/proc/<pid>/stat`、Windows `OpenProcess`+`GetProcessTimes`/`GetProcessMemoryInfo`），G1/G7 走它；
2. G1 阶段：`spawnChild(ac_server --serve --udp-port --http-port --data-dir --minutes)` + `spawnChild(ac_bot --players=4 ...)`，只采服务器子进程；
3. G2–G8 仍在现有进程内场景测（G1 阶段只补 CPU/RSS 这两个"进程级"量）；
4. 服务器侧指标（G5/G6/G8 等）继续走日志/`/metrics` 或现有进程内路径，避免重复实现；
5. 落地后重跑四场景 + 反向自检，把"跨平台实测表"写进 `docs/evidence/server-v2-acceptance.md` §10。

### 19.4 远程验证的前提：先证明"跑的就是你以为的那份代码"

云服务器上用浅克隆（`git clone --depth 1`）做 Linux 验证时踩了两次坑，两次都差点把旧代码的结果当证据：

1. `git fetch --depth=1` **没有**更新 `origin/main`，随后的 `git reset --hard origin/main` 原地不动 ⇒ 服务器仍在旧提交上跑，输出里没有新功能的行（少了 `solo cpu phase`）却看不出来；
2. 换用 `git fetch origin main` 后直接 **TLS 中断**（`GnuTLS recv error (-110)`）⇒ fetch 失败，同样的静默风险。

判据（现在做进脚本里）：**远程验证脚本必须自己证明代码身份** —— 打印 HEAD，并对本轮关键改动逐条 `grep -cF` 计数，任一为 0 就 `exit 3` 中止；否则不许引用该次输出。网络不可达时用 `scp` 覆盖改动文件（当前就是这么同步的），不要依赖 fetch。

### 19.5 B 部分裁决的回写台账（本次）

| 条目 | 裁决 | 回写到 |
|---|---|---|
| B1 | ADR-009 的分片头条件**按实现**修正：分片包（`type=9`）一律带分片头，`moreFragments` 语义 = "本包是分片"，末片靠 `fragIndex+1==fragCount` 识别 | `docs/00-共识/ADR/ADR-009-UDP传输与协议重构.md` |
| B2 | `DirectorState` 留在 `stepWorld` 之外（房间持有、步进后驱动），确定性优先 | `docs/plans-v2/server/S09-…`、`S10-…`、`docs/02-需求分析.md`（OQ-11） |
| B3 | `stepWorld` 以 S06 §9 的 4 参签名为准（`commandCount` 显式传入） | `docs/plans-v2/server/S10-…` |
| B4 | 保持 50ms 相位时钟，不引入可变步长/插值 | `docs/plans-v2/server/S10-…` |
| B5 | 投射物不参与静态碰撞（与 v1 一致，也不入网格） | `docs/plans-v2/server/S06-…` |
| B6 | 反向代理监听 `:80`，TLS 由部署方终结（仓库不内置证书/ACME） | `docs/plans-v2/server/S15-…` |
| B7 | `AC_DATA_DIR` 默认值保持平台分叉 + **测试与工具必须显式注入**（§19.2） | `docs/plans-v2/server/S13-…`、`S15-…` |
| B8 | 监听层与服务运行时（`TcpListener`/`HttpListener`/`Runtime`/`--serve`）归属记为 **S14** | `docs/plans-v2/server/S14-…`、`S15-…` |

回写后 `node tools/check-docs.mjs` 绿。本节即 §4.2-5 / §5.3-2 / §7.5-8,11 / §14.2 / §15.3-2 / §18.8-1 那些"待裁决"登记的收口记录。

已知环境边界（不是仓库缺陷）：CMake 在配置阶段用管道捕获编译器输出，受限沙箱（含 workspace-write）会卡在 `Detecting CXX compiler ABI info`；需要完整文件访问才能跑通 cmake 分支与 `ctest`。g++ 直编兜底不受影响。

### 19.6 环境注记：并行跑门禁会抢冻结端口

一次 `soak-4p5min` 出现过 `udp bind failed on port 8798/8788`：当场查不到残留进程，单跑该场景与整轮重跑都 `verdict=pass`。原因是两个进程同时用同一组冻结端口（UDP 8788 / HTTP 8787，以及 `--port-base` 派生的 8798/8797）—— 这是**环境性端口冲突，不是回归**：端口是 §18.2 的冻结契约，`ac_gate` 的 `--port-base` 只做偏移。

规避办法：并发跑门禁（同机多 job、多代理、CI 与本地同时跑）时给每个进程不同的 `--port-base`（或直接错开 `--udp-port`/`--http-port`），不要让两个 gate/soak 同时用默认端口组；判「环境冲突还是回归」的判据是「单跑与整轮重跑能否 pass + 当场有无残留进程」。

**生产机上更硬的一条**（2026-09-29 部署实测，见 `docs/evidence/server-v2-acceptance.md` §14.7）：systemd 单元常驻占用
`8788/8787`，而 `ac_gate` 是**自己承载运行时**的（`config.udpPort = portBase`、`config.httpPort = portBase - 1`），
所以在部署机上跑任何 gate/soak **必须**显式错开，例如：

```bash
AC_DATA_DIR=/tmp/ac-gate-data ./server/build/ac_gate --scenario gate-4p2min --port-base 8898 --out /root/ac-src/cg.json
```

不带 `--port-base` 时的现象是 `runtime start failed: udp bind failed on port 8788`，且 `--out` **不留任何文件** ——
看起来"跑完了"，其实一个判据都没算。**读门禁结果只认 JSON 里的 `verdict`/`exitCode`，不要看进程退出码**
（管道尾部命令的退出码会把真退出码吃掉，本轮就踩过一次）。
