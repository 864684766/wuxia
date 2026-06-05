using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 绘制乞丐老人。
/// </summary>
public static class QgrwzNpcDrawer
{
  /// <summary>
  /// 绘制 NPC。
  /// </summary>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    QgrwzNpcState state,
    float cameraZoom,
    float layerDepth)
  {
    var (source, origin, flip) = QgrwzNpcFrameResolver.Resolve(
      state.Facing, state.AnimColumn);
    var effects = flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
    float scale = QgrwzNpcWorldScaleProvider.Get(state.Facing, state.AnimColumn);
    float drawScale = SceneCharacterFootPinnedDrawScaleSnapper.Snap(scale, cameraZoom);
    var pos = CameraPositionSnapper.Snap(state.DisplayPosition, cameraZoom);
    spriteBatch.Draw(
      texture, pos, source, Color.White, 0f, origin, drawScale, effects, layerDepth);
  }
}
