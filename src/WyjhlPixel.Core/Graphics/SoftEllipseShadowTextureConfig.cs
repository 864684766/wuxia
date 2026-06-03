namespace WyjhlPixel.Core.Graphics;

/// <summary>
/// 软边椭圆阴影贴图生成参数（归一化椭圆 + 幂次衰减）。
/// </summary>
public static class SoftEllipseShadowTextureConfig
{
  /// <summary>贴图宽度（像素）。</summary>
  public const int Width = 48;

  /// <summary>贴图高度（像素）。</summary>
  public const int Height = 24;

  /// <summary>边缘衰减幂次（越大边缘越柔）。</summary>
  public const float EdgeFalloffPower = 2.4f;

  /// <summary>中心最大 Alpha。</summary>
  public const byte MaxAlpha = 255;
}
