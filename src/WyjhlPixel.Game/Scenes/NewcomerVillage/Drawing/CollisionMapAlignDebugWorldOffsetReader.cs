using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 读取碰撞对照绘制用的世界左上角偏移（与物理采样一致）。
/// </summary>
public static class CollisionMapAlignDebugWorldOffsetReader
{
  /// <summary>
  /// 碰撞层绘制锚点：底图对齐偏移 + 垂直校准。
  /// </summary>
  /// <returns>世界像素左上角。</returns>
  public static Vector2 Read()
  {
    float x = MapCollisionAlignConfig.WorldOffsetX;
    float y = ReadWorldOffsetY();
    return new Vector2(x, y);
  }

  private static float ReadWorldOffsetY()
  {
    float anchor = MapCollisionAlignConfig.WorldOffsetY;
    return CollisionMaskOffsetYApplier.ToDrawAnchorWorldY(anchor);
  }
}
