using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 将主角脚底吸附到与相机相同的世界像素网格（用于绘制与镜头跟随）。
/// </summary>
public static class PlayerDisplayPositionSnapper
{
  /// <summary>
  /// 吸附显示用脚底坐标。
  /// </summary>
  /// <param name="physicsPosition">物理脚底坐标。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <returns>与相机网格对齐的显示坐标。</returns>
  public static Vector2 Snap(Vector2 physicsPosition, float cameraZoom)
  {
    return CameraPositionSnapper.Snap(physicsPosition, cameraZoom);
  }
}
