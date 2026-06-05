using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 钓翁脚底锚定绘制（世界脚点固定，与农夫一致）。
/// </summary>
internal static class NewcomerVillageFishermanS124FootPinnedDrawInvoker
{
  internal static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    int frameIndex,
    Rectangle source,
    Vector2 worldFeet,
    float scale,
    float cameraZoom,
    float layerDepth,
    Color color)
  {
    var origin = NewcomerVillageFishermanS124SpriteTrimFootOriginProvider.Get(frameIndex);
    var pos = CameraPositionSnapper.Snap(worldFeet, cameraZoom);
    float drawScale = SceneCharacterFootPinnedDrawScaleSnapper.Snap(scale, cameraZoom);
    spriteBatch.Draw(texture, pos, source, color, 0f, origin, drawScale, SpriteEffects.None, layerDepth);
  }
}
