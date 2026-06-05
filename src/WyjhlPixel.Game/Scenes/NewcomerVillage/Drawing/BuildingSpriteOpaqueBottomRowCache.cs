using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 启动时缓存每栋建筑可见地基行（跳过底缘地皮留白，避免每帧 GetData）。
/// </summary>
public static class BuildingSpriteOpaqueBottomRowCache
{
  private static int[] _bottomRowBySpriteId = System.Array.Empty<int>();

  /// <summary>
  /// 由已处理建筑纹理构建缓存。
  /// </summary>
  /// <param name="buildSprites">建筑精灵表。</param>
  public static void Build(Texture2D buildSprites)
  {
    var entries = NewcomerVillageBuildingSpriteConfig.Entries;
    int maxId = FindMaxId(entries);
    _bottomRowBySpriteId = new int[maxId + 1];
    FillRows(buildSprites, entries);
  }

  /// <summary>
  /// 获取精灵最低不透明行（相对源矩形顶）。
  /// </summary>
  /// <param name="spriteId">精灵编号。</param>
  /// <returns>行索引。</returns>
  public static int GetBottomRow(int spriteId)
  {
    if (spriteId < 0 || spriteId >= _bottomRowBySpriteId.Length)
      return 0;
    return _bottomRowBySpriteId[spriteId];
  }

  private static int FindMaxId(BuildingSpriteEntry[] entries)
  {
    int max = 0;
    for (int i = 0; i < entries.Length; i++)
      max = System.Math.Max(max, entries[i].Id);
    return max;
  }

  private static void FillRows(
    Texture2D buildSprites,
    BuildingSpriteEntry[] entries)
  {
    for (int i = 0; i < entries.Length; i++)
    {
      var e = entries[i];
      _bottomRowBySpriteId[e.Id] = BuildingSpriteOpaqueBottomRowFinder.Find(
        buildSprites, e.SourceRect);
    }
  }
}
