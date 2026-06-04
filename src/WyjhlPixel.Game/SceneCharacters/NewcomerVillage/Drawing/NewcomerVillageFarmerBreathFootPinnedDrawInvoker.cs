using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫脚底锚定绘制调用（固定世界脚点，消除帧间水平漂移）。
/// </summary>
internal static class NewcomerVillageFarmerBreathFootPinnedDrawInvoker
{
  /// <summary>
  /// 绘制一帧。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="frameIndex">帧索引。</param>
  /// <param name="source">裁剪源矩形。</param>
  /// <param name="worldFeet">世界脚点。</param>
  /// <param name="scale">世界缩放。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  /// <param name="color">乘色。</param>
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
    var origin = NewcomerVillageFarmerSpriteTrimFootOriginProvider.Get(frameIndex);
    var pos = CameraPositionSnapper.Snap(worldFeet, cameraZoom);
    float drawScale = SceneCharacterFootPinnedDrawScaleSnapper.Snap(scale, cameraZoom);
    spriteBatch.Draw(texture, pos, source, color, 0f, origin, drawScale, SpriteEffects.None, layerDepth);
  }
}
