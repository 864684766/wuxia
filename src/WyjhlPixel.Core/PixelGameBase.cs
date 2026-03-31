using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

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
            RenderTargetUsage.PreserveContents);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(SceneTarget);
        GraphicsDevice.Clear(new Color(12, 12, 18));
        DrawScene(gameTime);

        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);

        var dest = GetIntegerScaleViewport();
        SpriteBatch.Begin(
            SpriteSortMode.Deferred,
            BlendState.Opaque,
            SamplerState.PointClamp,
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
        var vp = GetIntegerScaleViewport();
        if (!vp.Contains(windowX, windowY))
            return null;

        int scale = vp.Width / InternalWidth;
        float x = (windowX - vp.X) / (float)scale;
        float y = (windowY - vp.Y) / (float)scale;
        return new Vector2(x, y);
    }

    public Vector2? GetLogicalMousePosition()
    {
        var ms = Microsoft.Xna.Framework.Input.Mouse.GetState();
        return WindowToLogical(ms.X, ms.Y);
    }

    protected Rectangle GetIntegerScaleViewport()
    {
        int w = GraphicsDevice.PresentationParameters.BackBufferWidth;
        int h = GraphicsDevice.PresentationParameters.BackBufferHeight;
        int scale = Math.Max(1, Math.Min(w / InternalWidth, h / InternalHeight));
        int dw = InternalWidth * scale;
        int dh = InternalHeight * scale;
        int x = (w - dw) / 2;
        int y = (h - dh) / 2;
        return new Rectangle(x, y, dw, dh);
    }
}

