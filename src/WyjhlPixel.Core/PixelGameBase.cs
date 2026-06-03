using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using WyjhlPixel.Core.Graphics;
using WyjhlPixel.Core.Presentation;

namespace WyjhlPixel.Core;

/// <summary>
/// 像素游戏基类：固定内部逻辑分辨率，离屏渲染后按最近邻整数倍放大到窗口。
/// </summary>
public abstract class PixelGameBase : Game
{
    protected GraphicsDeviceManager GraphicsManager { get; }
    public int InternalWidth { get; }
    public int InternalHeight { get; }
    protected SpriteBatch SpriteBatch { get; private set; } = null!;
    protected RenderTarget2D SceneTarget { get; private set; } = null!;
    public OwnedGraphicsStates GfxStates { get; } = new();

    /// <summary>为 true 时将离屏画面拉伸铺满窗口（对照模式用）。</summary>
    public bool StretchPresentationToWindow { get; set; }

    /// <summary>为 true 时以窗口内最大整数倍呈现（居中，可能留黑边，不拉伸糊屏）。</summary>
    public bool FillPresentationToWindow { get; set; }

    protected PixelGameBase(int internalWidth = 320, int internalHeight = 180, int initialScale = 3)
    {
        GraphicsManager = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = internalWidth * initialScale,
            PreferredBackBufferHeight = internalHeight * initialScale,
            SynchronizeWithVerticalRetrace = true,
        };

        InternalWidth = internalWidth;
        InternalHeight = internalHeight;

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        Window.AllowUserResizing = true;
        Window.ClientSizeChanged += OnClientSizeChanged;
        base.Initialize();
    }

    private void OnClientSizeChanged(object? sender, EventArgs e)
    {
        var w = Math.Max(1, Window.ClientBounds.Width);
        var h = Math.Max(1, Window.ClientBounds.Height);
        GraphicsManager.PreferredBackBufferWidth = w;
        GraphicsManager.PreferredBackBufferHeight = h;
        GraphicsManager.ApplyChanges();
    }

    protected override void LoadContent()
    {
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        SceneTarget = new RenderTarget2D(
            GraphicsDevice,
            InternalWidth,
            InternalHeight,
            false,
            SurfaceFormat.Color,
            DepthFormat.None,
            0,
            RenderTargetUsage.DiscardContents);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(SceneTarget);
        var clear = StretchPresentationToWindow ? Color.Black : new Color(12, 12, 18);
        GraphicsDevice.Clear(clear);
        DrawScene(gameTime);

        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);

        bool fill = StretchPresentationToWindow || FillPresentationToWindow;
        var dest = GetPresentationDestination();
        var sampler = PixelGamePresentationSamplerResolver.Resolve(GfxStates, fill);
        SpriteBatch.Begin(
            SpriteSortMode.Deferred,
            GfxStates.Opaque,
            sampler,
            DepthStencilState.None,
            RasterizerState.CullNone);
        SpriteBatch.Draw(SceneTarget, dest, Color.White);
        SpriteBatch.End();

        base.Draw(gameTime);
    }

    /// <summary>在内部分辨率下绘制（已绑定到 SceneTarget）。</summary>
    protected abstract void DrawScene(GameTime gameTime);

    /// <summary>将窗口坐标映射到逻辑像素坐标（黑边外返回 null）。</summary>
    protected Vector2? WindowToLogical(int windowX, int windowY)
    {
        var vp = GetPresentationDestination();
        return PixelGamePresentationWindowToLogicalMapper.Map(
            windowX, windowY, vp, InternalWidth, InternalHeight);
    }

    public Vector2? GetLogicalMousePosition()
    {
        var ms = Microsoft.Xna.Framework.Input.Mouse.GetState();
        return WindowToLogical(ms.X, ms.Y);
    }

    /// <summary>离屏 RT 呈现到窗口的目标区域。</summary>
    protected Rectangle GetPresentationDestination()
    {
        var p = GraphicsDevice.PresentationParameters;
        bool fill = StretchPresentationToWindow || FillPresentationToWindow;
        return PixelGamePresentationDestinationBuilder.Build(
            p.BackBufferWidth,
            p.BackBufferHeight,
            InternalWidth,
            InternalHeight,
            fill);
    }

    protected Rectangle GetIntegerScaleViewport() => GetPresentationDestination();
}

