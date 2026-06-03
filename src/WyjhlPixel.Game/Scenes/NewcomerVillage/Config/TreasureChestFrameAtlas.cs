using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 宝箱精灵表帧矩形。
/// </summary>
public static class TreasureChestFrameAtlas
{
  /// <summary>关闭宝箱源矩形。</summary>
  public static readonly Rectangle ClosedFrame = new(215, 402, 424, 274);

  /// <summary>打开宝箱源矩形。</summary>
  public static readonly Rectangle OpenFrame = new(835, 348, 446, 329);

  /// <summary>
  /// 根据状态读取宝箱源矩形。
  /// </summary>
  /// <param name="state">宝箱状态。</param>
  /// <returns>源矩形。</returns>
  public static Rectangle GetFrame(TreasureChestState state)
  {
    if (state == TreasureChestState.Open)
      return OpenFrame;
    return ClosedFrame;
  }
}
