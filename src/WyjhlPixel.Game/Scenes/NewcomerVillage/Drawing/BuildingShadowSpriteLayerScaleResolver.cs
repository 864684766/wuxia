using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 解析单层阴影世界缩放（宽=占位，高=建筑高度比例）。
/// </summary>
public static class BuildingShadowSpriteLayerScaleResolver
{
  /// <summary>
  /// 计算 SpriteBatch 缩放向量。
  /// </summary>
  /// <param name="spriteId">建筑编号。</param>
  /// <param name="texture">阴影贴图。</param>
  /// <param name="layer">层参数。</param>
  /// <returns>缩放 (X,Y)。</returns>
  public static Vector2 Resolve(
    int spriteId,
    Texture2D texture,
    BuildingShadowPaintLayerEntry layer)
  {
    float worldW = ResolveWorldWidth(spriteId, layer);
    float worldH = BuildingShadowSpriteWorldHeightResolver.Resolve(spriteId);
    float sx = worldW / texture.Width;
    float sy = worldH / texture.Height;
    return new Vector2(sx, sy);
  }

  private static float ResolveWorldWidth(
    int spriteId,
    BuildingShadowPaintLayerEntry layer)
  {
    float w = BuildingShadowSpriteWorldWidthResolver.Resolve(spriteId);
    return w * layer.WidthScaleMultiplier;
  }
}
