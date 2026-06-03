using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 计算农夫绘制位置，使脚底仍落在世界脚点且躯体中心水平稳定。
/// </summary>
internal static class NewcomerVillageFarmerBreathDrawPositionCalculator
{
  /// <summary>
  /// 计算世界绘制位置。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <param name="worldFeet">目标脚底世界坐标。</param>
  /// <param name="worldScale">世界缩放。</param>
  /// <returns>SpriteBatch position。</returns>
  internal static Vector2 Calculate(
    int frameIndex,
    Vector2 worldFeet,
    float worldScale)
  {
    var foot = NewcomerVillageFarmerSpriteConfig.GetFootPivot(frameIndex);
    int centerX = NewcomerVillageFarmerSpriteBodyCenterXConfig.Get(frameIndex);
    float offsetX = (foot.OriginX - centerX) * worldScale;
    return new Vector2(worldFeet.X - offsetX, worldFeet.Y);
  }
}
