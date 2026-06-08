# WyjhlPixel（MonoGame 像素游戏框架）

一个用于开发 **2D 像素游戏**的 MonoGame 项目骨架，默认提供：
- **固定逻辑分辨率**（例如 320×180）
- **离屏渲染 RenderTarget2D**
- **整数倍缩放 + 最近邻采样（PointClamp）**，保证像素边缘清晰；默认 `FillPresentationToWindow` **铺满窗口**（无黑边）；关闭后退回整数倍居中
- 支持 **命令行 build / publish**，可生成可运行的 `.exe`

## 目录结构（分层架构）

> 约定：`Game` 只负责“启动与组合”，核心能力沉淀到 `Core`。
>
> 同时采用两种常见分层视角：
> - **职责分层**：UI 层 / 游戏逻辑层 / 基础设施层
> - **渲染分层**：World（世界层）/ UI（界面层）

```
.
├─ WyjhlPixel.sln
├─ global.json
├─ build.bat
├─ run.bat
├─ publish.bat                    # 发布 Windows x64
├─ publish-mac.bat                # 在 Windows 上交叉发布 macOS 包
├─ build.sh
├─ run.sh
├─ publish.sh                     # 在 macOS / Git Bash 发布 macOS 包
├─ publish/                       # publish 输出（见下方发布说明）
└─ src/
   ├─ WyjhlPixel.Core/            # 框架核心层（可复用）
   │  ├─ WyjhlPixel.Core.csproj
   │  ├─ PixelGameBase.cs         # 像素渲染基类：逻辑分辨率/离屏渲染/整数缩放/PointClamp
   │  ├─ Input/
   │  │  └─ InputState.cs         # 输入状态（按键/鼠标边沿触发）
   │  ├─ Camera/
   │  │  ├─ Camera2D.cs           # 2D 相机：位置/缩放/边界与变换矩阵
   │  │  ├─ CameraTransformMatrix.cs
   │  │  └─ CameraBoundsClamp.cs
   │  ├─ Scenes/
   │  │  ├─ IScene.cs             # 场景接口：Update + DrawWorld + DrawUi
   │  │  └─ SceneStack.cs         # 场景栈（Push/Pop/Replace）
   │  └─ UI/
   │     └─ UiPrimitives.cs       # UI 基础绘制（矩形填充/描边）
   └─ WyjhlPixel.Game/            # 游戏入口层（可运行）
      ├─ WyjhlPixel.Game.csproj
      ├─ Program.cs               # 入口
      ├─ Game1.cs                 # 组合层：驱动 Input + SceneStack，在 DrawScene 分发到 World/UI
      ├─ Content/
      │  ├─ Content.mgcb          # 内容管道（贴图、字体等资源）
      │  ├─ Tiles/NewcomerVillage/   # 新手村底图（VillageBase Map.png）
      │  └─ Sprites/NewcomerVillage/ # 建筑精灵表（buildSprites.png）
      ├─ SceneCharacters/          # 场景 NPC（每场景一文件夹，见 docs/SCENE_CHARACTERS.md）
      │  ├─ Common/               # 呼吸动画、与主角等高缩放、底边中心绘制
      │  └─ NewcomerVillage/      # 新手村人物（农夫等）
      └─ Scenes/
         ├─ Gameplay/
         │  └─ GameplayScene.cs   # 示例场景（保留）
         └─ NewcomerVillage/
            ├─ NewcomerVillageScene.cs
            ├─ Config/             # 地图尺寸、资源键、建筑源矩形与摆放
            ├─ Drawing/            # 底图 + 建筑绘制
            └─ Camera/             # 预览用相机移动（后续可改为跟随主角）
```

### 分层职责建议
- **`WyjhlPixel.Core`**：基础设施与通用层（渲染/输入/场景/通用 UI 能力），尽量不写“具体游戏内容”
- **`WyjhlPixel.Game`**：游戏内容层（关卡/角色/具体 UI/规则），并负责把 `Core` 组合起来形成可运行游戏

### 场景中的两层绘制（World/UI）
- **World（世界层）**：放地图、角色、特效等（通常配合相机/世界坐标）
- **UI（界面层）**：放 HUD、菜单、对话框等（屏幕坐标，不跟随相机）

## 环境要求
- **Windows 10/11** 或 **macOS 11+**（Intel / Apple Silicon）
- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0)（本仓库 `global.json` 锁定 8.0.x）
- macOS 需已安装 **.NET 8 运行时**（`--self-contained false` 发布时）

## 编译与运行（命令行）

### 方式 A：脚本一键

| 脚本 | 作用 |
|------|------|
| `build.bat` / `build.sh` | 编译 Release |
| **`run.bat` / `run.sh`** | **编译并启动游戏**（默认进入新手村场景） |
| `publish.bat` | 发布 Windows x64 到 `publish/` |
| `publish-mac.bat` | **在 Windows 上**交叉发布 macOS 到 `publish/osx-arm64`（或 `osx-x64`） |
| `publish.sh` | 在 macOS / Git Bash 发布 macOS（默认 Apple Silicon；Intel 见下） |

**Windows（推荐）**

```bat
run.bat
```

或双击项目根目录下的 **`run.bat`**。

发布 macOS 包（交叉编译，无需 Mac）：

```bat
publish-mac.bat
```

Intel Mac：`publish-mac.bat osx-x64`

**Git Bash / WSL / macOS / Linux**

```bash
chmod +x run.sh   # 首次需要
./run.sh
```

> `run.bat` / `run.sh` 内部执行 `dotnet run -c Release`，会自动编译缺失项并启动 `WyjhlPixel.Game`。

### 方式 B：dotnet 命令

#### 运行（开发调试，自动编译）

```bash
dotnet run --project src/WyjhlPixel.Game/WyjhlPixel.Game.csproj -c Release
```

#### 编译（Release）
```bash
dotnet build src/WyjhlPixel.Game/WyjhlPixel.Game.csproj -c Release
```

输出（示例）：
- `src/WyjhlPixel.Game/bin/Release/net8.0/WyjhlPixel.Game.exe`

#### 发布（生成可测试目录）

**Windows 本机包**

```bat
publish.bat
```

或：

```bash
dotnet publish src/WyjhlPixel.Game/WyjhlPixel.Game.csproj -c Release -r win-x64 --self-contained false -o publish
```

输出：`publish/WyjhlPixel.Game.exe`

**macOS 包（可在 Windows 上交叉发布，无需 Mac）**

```bat
publish-mac.bat
```

Intel Mac：

```bat
publish-mac.bat osx-x64
```

等价的 `dotnet` 命令：

```bash
dotnet publish src/WyjhlPixel.Game/WyjhlPixel.Game.csproj -c Release -r osx-arm64 --self-contained false -o publish/osx-arm64
```

在 macOS / Git Bash 上也可用 `publish.sh`（默认 `osx-arm64`，Intel 传 `osx-x64`）。

输出：
- `publish/osx-arm64/WyjhlPixel.Game`（Apple Silicon）
- `publish/osx-x64/WyjhlPixel.Game`（Intel）

将对应目录拷到 Mac 后运行：

```bash
chmod +x WyjhlPixel.Game
./WyjhlPixel.Game
```

> 说明：当前为 **framework-dependent**（`--self-contained false`），目标机器需要安装 [.NET 8 运行时](https://dotnet.microsoft.com/download/dotnet/8.0)。交叉发布的 macOS 包无法在 Windows 上运行验证，需在目标 Mac 上测试。对外分发未签名包时，用户可能需在「系统设置 → 隐私与安全性」中允许打开。

## 从哪里开始写游戏
- 游戏“组合与启动”在 `src/WyjhlPixel.Game/Game1.cs`
- 游戏内容建议从 `src/WyjhlPixel.Game/Scenes/` 开始扩展（例如新增 `MainMenuScene`、`LevelScene`）
- 像素渲染与缩放逻辑在 `src/WyjhlPixel.Core/PixelGameBase.cs`
- 推荐把后续新增的“通用系统”放到 `Core`，把“游戏内容”放到 `Game`

## 新手村场景（NewcomerVillage）

当前默认进入 **新手村预览场景**，展示大地图局部视野（非整图缩放到全屏）：

| 资源 | 路径 | 说明 |
|------|------|------|
| 底图 | `Content/Tiles/NewcomerVillage/VillageBase Map.png` | 世界坐标 `(0,0)` 绘制，尺寸见 `NewcomerVillageMapConfig` |
| 碰撞底图 | `Content/Tiles/NewcomerVillage/VillageBaseMap_Collision.png` | 黑=不可走、白=可走（8×8 格采样） |
| 建筑 | `buildingShadow.png` | **顶边对齐脚底**（Y 偏移 0），高度≈建筑高 13%，仅向下延伸；双层半透明贴地 |
| 移动 | 圆形 + MTV + 滑墙 | 双序分离轴滑墙；网格兜底仅检圆心并可保留单轴位移 |
| 宝箱 | `Content/Sprites/Common/Chest_SpriteSheet.png` | `TreasureChestPlacementConfig` 控制位置、开关状态和内容 |

**相机 / 清晰度**：内部分辨率 **640×360**，世界层用统一 `CameraWorldRenderMatrix` 绘制；镜头跟随经 `CameraSnapAndBoundsApplier` 夹紧至底图范围（`MapWidth/Height` 与 PNG 一致），避免贴边时出现地图外黑区；`FillPresentationToWindow` 铺满窗口（PointClamp）。宝箱参与行走/物理阻挡掩码。

**布局**（`Config/Layout/`）：参考示例图聚落式分布，沿村道与台地分散摆放；**x≤870** 避开东侧河道。建筑入口强制可走走廊见 `MapBuildingEntranceCorridorPatchConfig`。北侧大宅 **#0** 在 **S027** `(270,325)`；神社 **#3** 在 **S044** `(765,355)`；医馆 **#9** 在 **S049/S050** `(558,503)`（较 `(518,353)` 右移 40px、下移 150px）；钱庄 **#13** 在 **S068** `(939,666)`（较 `(799,626)` 右移 140px、下移 40px）；**#15** 石砌水池（buildSprites 完整源矩形，非底图）在 **S029/S030/S041/S042 四块交界**（底部中心由 `NewcomerVillageBuildingPondPlacementCenterCalculator` 计算，约 `(523,332)`；旧 **#6** 水池摆放已移除）；**S029/S031** 的 **#1/#2** 已移除；侧翼民居 **#7** 在 **S097/S098 交界** `(102,928)`；中央住宅 **#8** 在 **S114/S115** `(610,1050)`（较 `(610,990)` 下移 60px）；杂货 **#12** 在 **S116/S117** `(851,1055)`（较 `(851,1015)` 下移 40px）；客栈 **#14** 在 **S091** `(667,810)`（较 `(642,810)` 右移 25px）；铁匠 **#11** 在 **S066** `(484,636)`；**鬼屋**（**#3**）在 **S104/S105 交界** `(851,893)`（较原址 `(851,863)` 下移 30px）。

**行走碰撞**：地形由 **碰撞底图** 决定；建筑与宝箱由精灵不透明像素 + 入口走廊叠加。维护说明见 [docs/WALKABILITY_COLLISION_MAP.md](docs/WALKABILITY_COLLISION_MAP.md)。

**前景遮挡**：碰撞图绿色像素表示「可穿行前景」，运行时会从底图生成覆盖层，在人物和宝箱之后绘制。

**操作**：WASD/方向键移动主角，镜头跟随。默认进入**正常游戏**（底图 + 建筑 + 主角）。**B** 行走 overlay（灰=底图挡、棕=建筑），**G** 区块网格，**M** 碰撞图全屏对照。详见 [docs/DEBUG_REPORTING.md](docs/DEBUG_REPORTING.md)。

**主角**：`UserRole.png` 每方向三帧（非等分网格，见 `Config/UserRoleFrameAtlas.cs`），方向为下/上/右（左=右向翻转），站立取中间帧；WASD/方向键移动，镜头跟随**吸附后的显示脚底**（`DisplayPosition`，与相机同一像素网格，避免斜走抖动）；仅去除近白背景、本体强制不透明；与建筑同一深度批次按脚底 Y 排序遮挡。

**添加图片**：放入 `Content/` 对应子目录 → 在 `Content.mgcb` 登记 → `Content.Load<Texture2D>("相对路径(无扩展名)")`。

**场景 NPC**：见 [docs/SCENE_CHARACTERS.md](docs/SCENE_CHARACTERS.md)（`SceneCharacters/{场景名}/` 分层）。  
**NPC 白发 / 白边 / 透底（AI 必读）**：见 [docs/NPC_SPRITE_WHITE_HAIR_AND_TRANSPARENCY.md](docs/NPC_SPRITE_WHITE_HAIR_AND_TRANSPARENCY.md)。

