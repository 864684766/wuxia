using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 绘制建筑脚底阴影。
/// </summary>
public static class BuildingShadowDrawer
{
  /// <summary>
  /// 绘制单个建筑阴影。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="buildSprites">建筑纹理。</param>
  /// <param name="shadowTexture">阴影 PNG。</param>
  /// <param name="placement">建筑摆放。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D buildSprites,
    Texture2D shadowTexture,
    BuildingPlacementEntry placement,
    float layerDepth)
  {
    if (NewcomerVillageBuildingShadowSkipConfig.ShouldSkip(placement.SpriteId))
      return;
    BuildingShadowLayeredSpriteDrawer.Draw(
      spriteBatch, buildSprites, shadowTexture, placement, layerDepth);
  }
}
