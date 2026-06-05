namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 钓翁精灵表锚点（230×66，脚底锁定）。
/// </summary>
public static class NewcomerVillageFishermanS124SpriteConfig
{
  /// <summary>甩竿动画帧数。</summary>
  public const int CastFrameCount = 4;

  /// <summary>各帧绘制原点（相对裁剪矩形左上角）。</summary>
  public static readonly SceneCharacterSpriteFramePivotEntry[] DrawOrigins =
  {
    new(16, 37),
    new(14, 46),
    new(12, 36),
    new(10, 37),
  };

  /// <summary>取帧绘制原点。</summary>
  public static SceneCharacterSpriteFramePivotEntry GetDrawOrigin(int frameIndex)
  {
    return DrawOrigins[Clamp(frameIndex)];
  }

  private static int Clamp(int frameIndex)
  {
    if (frameIndex < 0)
      return 0;
    if (frameIndex >= CastFrameCount)
      return CastFrameCount - 1;
    return frameIndex;
  }
}
