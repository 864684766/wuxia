using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 将主角位置限制在地图内。
/// </summary>
public static class NewcomerVillagePlayerBoundsClamp
{
  /// <summary>
  /// 夹紧主角底边中心坐标。
  /// </summary>
  /// <param name="position">当前位置。</param>
  /// <returns>地图内位置。</returns>
  public static Vector2 Clamp(Vector2 position)
  {
    float margin = NewcomerVillagePlayerConfig.MapEdgeMargin;
    float minX = margin;
    float maxX = NewcomerVillageMapConfig.MapWidth - margin;
    float minY = margin;
    float maxY = NewcomerVillageMapConfig.MapHeight - margin;
    float x = System.Math.Clamp(position.X, minX, maxX);
    float y = System.Math.Clamp(position.Y, minY, maxY);
    return new Vector2(x, y);
  }
}
