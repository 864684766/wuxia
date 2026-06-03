using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// UserRole 精灵表每行三帧的精确源矩形（非等分网格）。
/// </summary>
public static class UserRoleFrameAtlas
{
  /// <summary>朝下：左步、站立、右步。</summary>
  public static readonly Rectangle[] DownFrames =
  {
    new(385, 46, 153, 266),
    new(673, 46, 153, 266),
    new(968, 47, 155, 265),
  };

  /// <summary>朝上：左步、站立、右步。</summary>
  public static readonly Rectangle[] UpFrames =
  {
    new(402, 365, 159, 272),
    new(691, 365, 158, 272),
    new(987, 365, 159, 272),
  };

  /// <summary>朝右：左步、站立、右步（左向水平翻转）。</summary>
  public static readonly Rectangle[] RightFrames =
  {
    new(406, 694, 157, 280),
    new(684, 692, 161, 277),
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
