using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 提供阴影 PNG 的源矩形（整张贴图）。
/// </summary>
public static class BuildingShadowSpriteSourceRectProvider
{
  /// <summary>
  /// 获取完整贴图区域。
  /// </summary>
  /// <param name="texture">阴影贴图。</param>
  /// <returns>源矩形。</returns>
  public static Rectangle GetFull(Texture2D texture)
  {
    return new Rectangle(0, 0, texture.Width, texture.Height);
  }
}
