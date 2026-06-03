using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 绘制 UserRole 主角（整像素高度 + 脚底吸附）。
/// </summary>
public static class UserRoleDrawer
{
  /// <summary>
  /// 绘制主角。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="state">状态。</param>
  /// <param name="layerDepth">层深度。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  public static void DrawWithDepth(
    SpriteBatch spriteBatch,
    Texture2D texture,
    NewcomerVillagePlayerState state,
    float layerDepth,
    float cameraZoom)
  {
    var (source, flip) = UserRoleFrameResolver.Resolve(state.Facing, state.AnimColumn);
    var effects = flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
    float scale = NewcomerVillagePlayerWorldScaleProvider.Get(source.Height);
    SpriteDrawHelperPixelPerfectBottomCenterDraw.Draw(
      spriteBatch,
      texture,
      source,
      state.DisplayPosition,
      scale,
      cameraZoom,
      layerDepth,
      effects);
  }
}
