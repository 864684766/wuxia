using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 判定主角脚底是否与场景 NPC 水平占位重叠。
/// </summary>
public static class PlayerSceneCharacterHorizontalOverlapChecker
{
  /// <summary>
  /// 判定主角是否落在 NPC 水平阻挡范围内。
  /// </summary>
  /// <param name="playerFeet">主角脚底世界坐标。</param>
  /// <param name="npcFeet">NPC 脚底世界坐标。</param>
  /// <param name="npcRadius">NPC 圆形阻挡半径。</param>
  /// <returns>是否水平重叠。</returns>
  public static bool Overlaps(Vector2 playerFeet, Vector2 npcFeet, float npcRadius)
  {
    float margin = MapWorldDepthSortConfig.PlayerHorizontalOverlapMarginPixels;
    float halfW = npcRadius + margin;
    float left = npcFeet.X - halfW;
    float right = npcFeet.X + halfW;
    return playerFeet.X >= left && playerFeet.X <= right;
  }
}
