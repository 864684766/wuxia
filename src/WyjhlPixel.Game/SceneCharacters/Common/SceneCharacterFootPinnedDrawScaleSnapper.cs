using WyjhlPixel.Core.PixelArt;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 脚底锚点绘制时吸附缩放，减轻亚像素糊化。
/// </summary>
public static class SceneCharacterFootPinnedDrawScaleSnapper
{
  /// <summary>
  /// 吸附后的 SpriteBatch 缩放系数。
  /// </summary>
  /// <param name="worldScale">世界缩放。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <returns>吸附后的 scale。</returns>
  public static float Snap(float worldScale, float cameraZoom)
  {
    return PixelPerfectScaleSnapper.Snap(cameraZoom * worldScale);
  }
}
