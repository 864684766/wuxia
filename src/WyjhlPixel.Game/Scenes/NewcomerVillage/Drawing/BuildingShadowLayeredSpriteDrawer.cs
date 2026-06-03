using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 顶对齐多层贴地阴影（锚定可见地基）。
/// </summary>
public static class BuildingShadowLayeredSpriteDrawer
{
  /// <summary>
  /// 绘制单个建筑阴影。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="buildSprites">建筑纹理（用于地基扫描缓存）。</param>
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
    _ = buildSprites;
    var layers = NewcomerVillageBuildingShadowSpriteConfig.PaintLayers;
    for (int i = 0; i < layers.Length; i++)
      DrawOneLayer(spriteBatch, shadowTexture, placement, layers[i], layerDepth);
  }

  private static void DrawOneLayer(
    SpriteBatch spriteBatch,
    Texture2D shadowTexture,
    BuildingPlacementEntry placement,
    BuildingShadowPaintLayerEntry layer,
    float layerDepth)
  {
    var source = BuildingShadowSpriteSourceRectProvider.GetFull(shadowTexture);
    var top = BuildingShadowSpriteTopAnchorResolver.Resolve(
      placement.WorldPosition, placement.SpriteId);
    var scale = BuildingShadowSpriteLayerScaleResolver.Resolve(
      placement.SpriteId, shadowTexture, layer);
    var color = BuildingShadowSpriteLayerColorBuilder.Build(
      placement.WorldPosition, layer);
    SpriteDrawHelperTopCenterScaleDraw.Draw(
      spriteBatch, shadowTexture, source, top, scale, color, layerDepth);
  }
}
