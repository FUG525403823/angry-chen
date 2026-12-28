# 陈sir Vs 羊问界 · 客户端

[操作与联机](../docs/v3/play.md) · [Windows 整包构建](../README.md#从源码构建) · [阶段记录](../docs/v3/README.md)

默认启动场景为 `Assets/Scenes/Remix.unity`。主要逻辑在 [Boot/Remix](Assets/Scripts/Boot/Remix)，全局启动分流在 [GameBootstrap.cs](Assets/Scripts/Boot/GameBootstrap.cs)。运行单人需要同目录的 ac_server.exe。编辑器可用环境变量 `AC_REMIX_SERVER` 指定服务端。

## 当前客户端目录

从 `Assets/Scripts/Boot/Remix/RemixGame.cs` 进入。脚本按功能分组，移动时保留配套的 .meta 文件。

| 子目录 | 职责 |
|---|---|
| Actors | 玩家视角、队友、羊群和精英标识 |
| Audio | 音量设置、音效和配乐 |
| Data | 生成的内容表、地图数据和武器定义 |
| Network | 单人启动、在线会话、输入与快照 |
| Profile | 个人档案、控制设置与恢复 |
| Proof | 播放器自动操作、组队回归与性能采样 |
| UI | 菜单、图标、地图预览、投票和战斗界面 |
| Weapons | 枪械几何、运动、换弹、抛壳与整备 |
| World | 六张地图和场景绘制 |

## 旧版客户端工程和协议回归

以下资料保留旧客户端的开发与打包流程。启动参数 `-classic` 可以切回旧入口。

本目录是 v2 重构后的**客户端工程根**（Unity 工程）。它与 `server/`（C++ 权威服务器）**完全分离**，两者只通过 [ADR-009](../docs/00-共识/ADR/ADR-009-UDP传输与协议重构.md) 冻结的 UDP 协议通信，不共享源码。

| 入口                                 | 位置                                                             |
| ------------------------------------ | ---------------------------------------------------------------- |
| 线性制作计划（C01 → C15）            | [docs/plans-v2/client/](../docs/plans-v2/client/)                |
| 计划索引、跨链依赖与推荐执行顺序     | [docs/plans-v2/README.md](../docs/plans-v2/README.md)            |
| 技术前提（引擎/版本/依赖白名单）     | [docs/03-技术选型-v2.md](../docs/03-技术选型-v2.md)              |
| 零外部素材与问界额标策略             | [ADR-003](../docs/00-共识/ADR/ADR-003-美术素材与问界标识策略.md) |
| 跨语言确定性契约                     | [ADR-010](../docs/00-共识/ADR/ADR-010-跨语言确定性与对拍.md)     |
| 旧 TypeScript 客户端（已移出） | git 历史 `cea8adb^`（仓库外旧备份已于 2026-11-05 删除） |

**当前状态**：C01（MC01）已交付工程基线与构建链（程序集边界、URP 管线资产、零素材门、唯一构建入口）；C02（MC02）在其上落地确定性数学（`Vec3`、mulberry32 三流、量化/反量化、共享角度表）、v2 协议解码（命令/快照/事件/MatchState）与批处理自检框架。渲染、玩法与表现由 C03 起落地。实测记录见 `docs/evidence/client-c01-acceptance.md` 与 `docs/evidence/client-c02-acceptance.md`。

**环境**：编辑器入口固定为环境变量 `AC_UNITY`（User 作用域），本机已设为 `D:\tools\unity\unity_install\2022.3.62t16\Editor\Tuanjie.exe`（设置与实测见 `docs/evidence/env-bootstrap.md`）。未重启的终端里 `$env:AC_UNITY` 可能为空，`client/build.ps1` 会回读 HKCU 里的同名变量。工程首次生成用 `-createProject client`，此后一律用 `-projectPath client`。

## 开发验证

请按[对应改动选择关键检查](../README.md#验证)。Windows 预览使用[隔离构建](../README.md#从源码构建)。历史客户端的 C01 和 C02 检查清单已移除，相关记录可在 `v3.1.0` 查阅。

## 目录约定（C01 §5.3）

| 路径 | 用途 |
|---|---|
| `Assets/Scripts/Core/`、`Assets/Scripts/Sim/` | 基础设施（断言、受限 JSON）；客户端仿真（确定性数学、量化、编解码、局部步进） |
| `Assets/Scripts/Net/`、`Assets/Scripts/View/` | UDP 传输与会话；相机、插值、实体视图 |
| `Assets/Scripts/UI/`、`Assets/Scripts/Audio/` | 面板与 HUD；程序化合成与混音 |
| `Assets/Editor/`、`Assets/Tests/` | 编辑器工具与构建入口；编辑器专用自检，不进包体 |
| `Assets/Settings/`、`Assets/UniversalRenderPipelineGlobalSettings.asset` | URP 管线、渲染器与全局设置资产（纯文本 YAML） |
| `tools/`、`build.ps1` | 零素材门；唯一构建入口 |

程序集依赖方向冻结为 `View → Net → Sim → Core`（`Ac.Audio → Ac.Core`；`Ac.UI → Ac.View/Net/Sim/Core`）；`Ac.Editor` 与 `Ac.Tests` 平台仅 `Editor`（`Ac.Editor` 另引两个 URP 运行时程序集，仅用于管线资产引导）。新增代码只能落在上表目录内，方向由 `Ac.Tests.SuiteRegistry.RunAll` 的 `c01.assemblies.references` 用例守住。

## 生成目录与入库规则

- `Library/`、`Temp/`、`Obj/`、`Logs/`、`Build/`、`Builds/`、`UserSettings/` 由编辑器生成，**不入库**（见 `.gitignore`）：构建临时播放器在 `Build/Windows64/stage/<run-id>/`，发布归档与清单在 `Build/Windows64/release/<run-id>/`，最新指针在 `release/latest.txt`，引擎与批处理日志在 `Logs/build/<run-id>/`。
- `ProjectSettings/*.asset`、`Packages/manifest.json`、`Packages/packages-lock.json`、`Assets/**`（含 `*.meta`）全部纯文本入库（ForceText + Visible Meta Files）。
- 零外部素材：网格、材质、shader、音频、字体一律代码生成或用系统字体；图片/音频/模型/字体文件放不进仓库（`client/tools/verify-assets.ps1` 与 `node tools/check-assets.mjs` 双重判定）。

硬约束（来自 ADR-003 / ADR-008 / ADR-010）：

1. 零外部素材：网格、材质、shader、音频全部代码生成；**不导入 TMP Essentials 等素材包**，UI 文本用系统字体（`Font.CreateDynamicFontFromOSFont`）。
2. 依赖白名单：只用 Unity 官方包（URP；输入用内置 Input，不引 Input System），无第三方包、无 Asset Store 素材。
3. 模拟相关代码（预测/和解/数学）必须遵守 ADR-010 的确定性规则，并与服务端吃同一批对拍向量。
4. `Library/`、`Temp/`、`Build*/` 等生成目录不入库（见 `.gitignore`）。
