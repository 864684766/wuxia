using System.Collections.Generic;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 追加带类别的脚底横向采样点。
/// </summary>
public static class MapWorldPlayerCollisionFootLineTaggedAppender
{
  /// <summary>
  /// 追加脚底左/中/右三点。
  /// </summary>
  /// <param name="list">目标列表。</param>
  /// <param name="feetBottomCenter">精灵底边中心。</param>
  public static void Append(
    List<MapWorldPlayerCollisionSamplePoint> list,
    Vector2 feetBottomCenter)
  {
    float y = MapWorldPlayerCollisionFootYResolver.Resolve(feetBottomCenter.Y);
    float half = NewcomerVillagePlayerCollisionConfig.LateralHalfWidth;
    float x = feetBottomCenter.X;
    Add(list, x - half, y);
    Add(list, x, y);
    Add(list, x + half, y);
  }

  private static void Add(
    List<MapWorldPlayerCollisionSamplePoint> list,
    float x,
    float y)
  {
    var pos = new Vector2(x, y);
    list.Add(new MapWorldPlayerCollisionSamplePoint(
      pos, PlayerCollisionSampleKind.FootLine));
  }
}
