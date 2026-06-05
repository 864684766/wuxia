namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 不绘制贴地阴影的 buildSprites 编号（如水池 #15，避免 S029/S030 草地出现方影）。
/// </summary>
public static class NewcomerVillageBuildingShadowSkipConfig
{
  /// <summary>是否跳过该精灵的阴影层。</summary>
  /// <param name="spriteId">buildSprites 编号。</param>
  /// <returns>为 true 时不绘制阴影。</returns>
  public static bool ShouldSkip(int spriteId)
  {
    return spriteId == NewcomerVillageBuildingSector029030PondPlacementConfig.PondSpriteId;
  }
}
