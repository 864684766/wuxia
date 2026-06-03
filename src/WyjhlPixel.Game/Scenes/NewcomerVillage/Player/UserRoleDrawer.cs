using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 绘制 UserRole 主角精灵。
/// </summary>
public static class UserRoleDrawer
{
  /// <summary>
  /// 绘制主角（指定层深度，用于与建筑统一排序）。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">UserRole 纹理。</param>
  /// <param name="state">主角状态。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void DrawWithDepth(
    SpriteBatch spriteBatch,
    Texture2D texture,
    NewcomerVillagePlayerState state,
    float layerDepth)
  {
    var (source, flip) = UserRoleFrameResolver.Resolve(state.Facing, state.AnimColumn);
    var effects = flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
    SpriteDrawHelper.DrawBottomCenter(
      spriteBatch,
      texture,
      source,
      state.DisplayPosition,
      NewcomerVillagePlayerConfig.WorldScale,
      layerDepth,
      effects);
  }
}
