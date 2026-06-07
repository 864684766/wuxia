using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 在精灵本体下方绘制 1px 黑色描边（屏幕像素），遮盖贴图白边/透明缝。
/// </summary>
public static class SceneCharacterSpriteBlackOutlineDrawer
{
  private static readonly Vector2[] CardinalOffsets =
  {
    new(-1f, 0f),
    new(1f, 0f),
    new(0f, -1f),
    new(0f, 1f),
  };

  private static readonly Vector2[] DiagonalOffsets =
  {
    new(-1f, -1f),
    new(1f, -1f),
    new(-1f, 1f),
    new(1f, 1f),
  };

  /// <summary>
  /// 先绘制描边，再由调用方绘制本体。
  /// </summary>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Vector2 position,
    Rectangle source,
    float rotation,
    Vector2 origin,
    float scale,
    SpriteEffects effects,
    float layerDepth,
    float cameraZoom,
    Color outlineColor,
    int outlineScreenPixels = 1,
    bool includeDiagonals = true)
  {
    if (outlineScreenPixels <= 0 || cameraZoom <= 0f)
      return;

    float step = outlineScreenPixels / cameraZoom;
    float behindDepth = layerDepth + 0.00001f;
    DrawOffsetPass(
      spriteBatch,
      texture,
      position,
      source,
      rotation,
      origin,
      scale,
      effects,
      behindDepth,
      step,
      outlineColor,
      CardinalOffsets);
    if (includeDiagonals)
    {
      DrawOffsetPass(
        spriteBatch,
        texture,
        position,
        source,
        rotation,
        origin,
        scale,
        effects,
        behindDepth,
        step,
        outlineColor,
        DiagonalOffsets);
    }
  }

  private static void DrawOffsetPass(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Vector2 position,
    Rectangle source,
    float rotation,
    Vector2 origin,
    float scale,
    SpriteEffects effects,
    float layerDepth,
    float step,
    Color outlineColor,
    Vector2[] directions)
  {
    for (int i = 0; i < directions.Length; i++)
    {
      var offset = directions[i] * step;
      spriteBatch.Draw(
        texture,
        position + offset,
        source,
        outlineColor,
        rotation,
        origin,
        scale,
        effects,
        layerDepth);
    }
  }
}
