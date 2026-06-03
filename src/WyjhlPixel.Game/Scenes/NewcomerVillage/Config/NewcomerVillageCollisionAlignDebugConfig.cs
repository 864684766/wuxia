namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 碰撞图与底图全屏对照调试参数。
/// </summary>
public static class NewcomerVillageCollisionAlignDebugConfig
{
  /// <summary>进入场景时是否默认开启全屏对照（标定完成后可设为 false）。</summary>
  public static readonly bool EnableOnStart = false;

  /// <summary>对照模式是否绘制 HUD/边框等装饰 UI。</summary>
  public static readonly bool ShowAlignChrome = false;

  /// <summary>对照模式用 cover 缩放铺满视口（true=无黑边，false=整图可见）。</summary>
  public static readonly bool UseCoverZoom = true;

  /// <summary>碰撞图叠加半透明色（RGBA）。</summary>
  public static readonly Microsoft.Xna.Framework.Color CollisionOverlayTint =
    new(255, 40, 160, 200);
}
