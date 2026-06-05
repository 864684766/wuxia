using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 主角行走精灵表（Protagonist/walk.png 1536×1024）每行三帧精确源矩形。
/// </summary>
public static class UserRoleFrameAtlas
{
  /// <summary>朝下：左步、站立、右步。</summary>
  public static readonly Rectangle[] DownFrames =
  {
    new(385, 46, 153, 266),
    new(673, 46, 153, 266),
    new(968, 46, 155, 266),
  };

  /// <summary>朝上：左步、站立、右步。</summary>
  public static readonly Rectangle[] UpFrames =
  {
    new(402, 365, 159, 272),
    new(691, 365, 158, 273),
    new(987, 365, 159, 273),
  };

  /// <summary>朝右：左步、站立、右步（左向水平翻转）。</summary>
  public static readonly Rectangle[] RightFrames =
  {
    new(406, 694, 157, 280),
    new(683, 692, 162, 277),
    new(976, 692, 169, 277),
  };

  /// <summary>
  /// 按行索引取帧数组。
  /// </summary>
  /// <param name="rowIndex">行索引（0 下 / 1 上 / 2 右）。</param>
  /// <returns>三帧源矩形。</returns>
  public static Rectangle[] GetRowFrames(int rowIndex)
  {
    return rowIndex switch
    {
      1 => UpFrames,
      2 => RightFrames,
      _ => DownFrames,
    };
  }
}
