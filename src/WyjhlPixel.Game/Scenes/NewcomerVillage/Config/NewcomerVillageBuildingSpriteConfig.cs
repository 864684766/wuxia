using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑精灵表切片（由 buildSprites.png 不透明区域自动测算）。
/// </summary>
public static class NewcomerVillageBuildingSpriteConfig
{
  /// <summary>全部建筑源矩形。</summary>
  public static readonly BuildingSpriteEntry[] Entries =
  {
    new(0, new Rectangle(21, 109, 286, 214)),
    new(1, new Rectangle(365, 110, 220, 169)),
    new(2, new Rectangle(666, 113, 206, 159)),
    new(3, new Rectangle(944, 113, 238, 168)),
    new(4, new Rectangle(1228, 118, 267, 162)),
    new(5, new Rectangle(669, 383, 153, 146)),
    new(6, new Rectangle(1314, 384, 251, 168)),
    new(7, new Rectangle(51, 385, 207, 137)),
    new(8, new Rectangle(361, 385, 225, 137)),
    new(9, new Rectangle(48, 643, 222, 170)),
    new(10, new Rectangle(324, 645, 207, 165)),
    new(11, new Rectangle(579, 646, 199, 161)),
    new(12, new Rectangle(840, 645, 204, 165)),
    new(13, new Rectangle(1096, 645, 189, 164)),
    new(14, new Rectangle(1338, 646, 210, 164)),
    new(15, new Rectangle(1314, 384, 251, 168)),
  };

  /// <summary>
  /// 按编号查找源矩形。
  /// </summary>
  /// <param name="spriteId">精灵编号。</param>
  /// <returns>源矩形。</returns>
  public static Rectangle GetSourceRect(int spriteId)
  {
    foreach (var entry in Entries)
    {
      if (entry.Id == spriteId)
        return entry.SourceRect;
    }

    return Entries[0].SourceRect;
  }
}
