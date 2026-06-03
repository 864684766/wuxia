using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 绘制单个宝箱。
/// </summary>
public static class TreasureChestDrawer
{
  /// <summary>宝箱世界缩放。</summary>
  private static float WorldScale =>
    TreasureChestCollisionScaleConfig.WorldScale;

  /// <summary>
  /// 按底部中心绘制宝箱。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">宝箱纹理。</param>
  /// <param name="chest">宝箱配置。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    TreasureChestEntry chest,
    float layerDepth)
  {
    var source = TreasureChestFrameAtlas.GetFrame(chest.State);
    SpriteDrawHelper.DrawBottomCenter(
      spriteBatch, texture, source, chest.WorldPosition,
      WorldScale, layerDepth);
  }
}
