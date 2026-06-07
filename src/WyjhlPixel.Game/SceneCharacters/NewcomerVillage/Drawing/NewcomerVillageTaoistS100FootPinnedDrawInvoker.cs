using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 道士 S100 脚底锚定绘制。
/// </summary>
internal static class NewcomerVillageTaoistS100FootPinnedDrawInvoker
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
    var origin = NewcomerVillageTaoistS100SpriteTrimFootOriginProvider.Get(frameIndex);
    var pos = CameraPositionSnapper.Snap(worldFeet, cameraZoom);
    float drawScale = SceneCharacterFootPinnedDrawScaleSnapper.Snap(scale, cameraZoom);
    if (NewcomerVillageTaoistS100OutlineConfig.Enabled)
    {
      var outlineColor = new Color(
        NewcomerVillageTaoistS100OutlineConfig.Color.R,
        NewcomerVillageTaoistS100OutlineConfig.Color.G,
        NewcomerVillageTaoistS100OutlineConfig.Color.B,
        color.A);
      SceneCharacterSpriteBlackOutlineDrawer.Draw(
        spriteBatch,
        texture,
        pos,
        source,
        0f,
        origin,
        drawScale,
        SpriteEffects.None,
        layerDepth,
        cameraZoom,
        outlineColor,
        NewcomerVillageTaoistS100OutlineConfig.ScreenPixels);
    }

    spriteBatch.Draw(texture, pos, source, color, 0f, origin, drawScale, SpriteEffects.None, layerDepth);
  }
}
