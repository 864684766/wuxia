# WyjhlPixel（MonoGame 像素游戏框架）

一个用于开发 **2D 像素游戏**的 MonoGame 项目骨架，默认提供：
- **固定逻辑分辨率**（例如 320×180）
- **离屏渲染 RenderTarget2D**
- **整数倍缩放 + 最近邻采样（PointClamp）**，保证像素边缘清晰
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
├─ publish.bat
├─ build.sh
├─ publish/                       # publish 输出目录（执行 publish.bat 生成）
└─ src/
   ├─ WyjhlPixel.Core/            # 框架核心层（可复用）
   │  ├─ WyjhlPixel.Core.csproj
   │  ├─ PixelGameBase.cs         # 像素渲染基类：逻辑分辨率/离屏渲染/整数缩放/PointClamp
   │  ├─ Input/
   │  │  └─ InputState.cs         # 输入状态（按键/鼠标边沿触发）
   │  ├─ Scenes/
   │  │  ├─ IScene.cs             # 场景接口：Update + DrawWorld + DrawUi
   │  │  └─ SceneStack.cs         # 场景栈（Push/Pop/Replace）
   │  └─ UI/
   │     └─ UiPrimitives.cs       # UI 基础绘制（矩形填充/描边）
   └─ WyjhlPixel.Game/            # 游戏入口层（可运行）
      ├─ WyjhlPixel.Game.csproj
      ├─ Program.cs               # 入口
      ├─ Game1.cs                 # 组合层：驱动 Input + SceneStack，在 DrawScene 分发到 World/UI
      └─ Scenes/
         └─ Gameplay/
            └─ GameplayScene.cs   # 示例场景：World 方块 + UI 顶栏/按钮（P 或点击切换暂停）
      └─ Content/
         └─ Content.mgcb          # 内容管道（贴图、字体等资源）
```

### 分层职责建议
- **`WyjhlPixel.Core`**：基础设施与通用层（渲染/输入/场景/通用 UI 能力），尽量不写“具体游戏内容”
- **`WyjhlPixel.Game`**：游戏内容层（关卡/角色/具体 UI/规则），并负责把 `Core` 组合起来形成可运行游戏

### 场景中的两层绘制（World/UI）
- **World（世界层）**：放地图、角色、特效等（通常配合相机/世界坐标）
- **UI（界面层）**：放 HUD、菜单、对话框等（屏幕坐标，不跟随相机）

## 环境要求
- Windows 10/11
- .NET SDK 8（本仓库 `global.json` 会锁定到 .NET 8 系列）

## 编译与运行（命令行）

### 方式 A：脚本一键
- **编译**：双击 `build.bat`
- **发布 exe**：双击 `publish.bat`

### 方式 B：dotnet 命令

#### 编译（Release）
```bash
dotnet build src/WyjhlPixel.Game/WyjhlPixel.Game.csproj -c Release
```

输出（示例）：
- `src/WyjhlPixel.Game/bin/Release/net8.0/WyjhlPixel.Game.exe`

#### 发布（生成可测试目录）
```bash
dotnet publish src/WyjhlPixel.Game/WyjhlPixel.Game.csproj -c Release -r win-x64 --self-contained false -o publish
```

输出：
- `publish/WyjhlPixel.Game.exe`

> 说明：当前为 **framework-dependent**（`--self-contained false`），目标机器需要安装 .NET 8 运行时。

## 从哪里开始写游戏
- 游戏“组合与启动”在 `src/WyjhlPixel.Game/Game1.cs`
- 游戏内容建议从 `src/WyjhlPixel.Game/Scenes/` 开始扩展（例如新增 `MainMenuScene`、`LevelScene`）
- 像素渲染与缩放逻辑在 `src/WyjhlPixel.Core/PixelGameBase.cs`
- 推荐把后续新增的“通用系统”放到 `Core`，把“游戏内容”放到 `Game`

