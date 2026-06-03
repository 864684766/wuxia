namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// UserRole 精灵表抠图参数（仅去除近白背景，本体保持不透明）。
/// </summary>
public static class UserRoleSpriteAlphaKeyConfig
{
  /// <summary>视为纯白背景的最小 R/G/B 分量。</summary>
  public const byte BackgroundMinChannel = 218;

  /// <summary>背景判定低饱和度上限。</summary>
  public const int MaxBackgroundSaturation = 35;

  /// <summary>描边清除：近白像素亮度下限。</summary>
  public const byte HaloStripMinChannel = 210;
}
