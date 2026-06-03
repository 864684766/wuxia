using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 从底图与碰撞图构建阻挡掩码。
/// </summary>
public static class MapAnalyzedBlockedMaskBuilder
{
  /// <summary>
  /// 分析并输出阻挡掩码。
  /// </summary>
  /// <param name="baseMap">村落地图。</param>
  /// <param name="collisionMap">碰撞底图。</param>
  /// <param name="buildSprites">建筑精灵表。</param>
  /// <param name="chestTexture">宝箱纹理。</param>
  /// <returns>阻挡掩码。</returns>
  public static MapAnalyzedBlockedMask Build(
    Texture2D baseMap,
    Texture2D collisionMap,
    Texture2D buildSprites,
    Texture2D chestTexture)
  {
    return MapAnalyzedWalkabilityAnalysisBuilder.Build(
      baseMap, collisionMap, buildSprites, chestTexture).Mask;
  }
}
