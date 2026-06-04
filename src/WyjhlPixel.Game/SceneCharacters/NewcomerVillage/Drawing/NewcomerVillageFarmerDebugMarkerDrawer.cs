using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.Camera;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫调试：用明亮色绘制脚底十字标记，方便验证农夫位置与内容。
/// </summary>
internal static class NewcomerVillageFarmerDebugMarkerDrawer
{
  private static Texture2D? _pixel;
  private static bool _enabled = false;

  internal static void Init(Texture2D pixel) => _pixel = pixel;

  internal static void Toggle() => _enabled = !_enabled;

  internal static void Draw(
    SpriteBatch spriteBatch,
    Vector2 worldBottomCenter,
    float cameraZoom,
    float layerDepth,
    Color color)
  {
    if (!_enabled || _pixel == null)
      return;

    var snapped = CameraPositionSnapper.Snap(worldBottomCenter, cameraZoom);
    int size = 6;
    spriteBatch.Draw(_pixel, new Rectangle((int)snapped.X - size, (int)snapped.Y, size * 2, 1), color);
    spriteBatch.Draw(_pixel, new Rectangle((int)snapped.X, (int)snapped.Y - size, 1, size * 2), color);
  }
}