using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 将全部宝箱摆放写入建筑阻挡掩码。
/// </summary>
public static class MapBuildingBlockMaskChestAppender
{
  /// <summary>
  /// 在已有掩码上追加宝箱阻挡格。
  /// </summary>
  /// <param name="mask">建筑阻挡掩码。</param>
  /// <param name="chestTexture">宝箱纹理（已抠底）。</param>
  /// <param name="tileSize">格子边长。</param>
  public static void Append(bool[,] mask, Texture2D chestTexture, int tileSize)
  {
    var pixels = ReadPixels(chestTexture);
    MarkAllChests(mask, pixels, chestTexture.Width, tileSize);
  }

  private static Color[] ReadPixels(Texture2D texture)
  {
    var pixels = new Color[texture.Width * texture.Height];
    texture.GetData(pixels);
    return pixels;
  }

  private static void MarkAllChests(
    bool[,] mask,
    Color[] pixels,
    int textureWidth,
    int tileSize)
  {
    foreach (var chest in TreasureChestPlacementConfig.Chests)
    {
      TreasureChestPlacementTileMarker.Mark(
        mask, pixels, textureWidth, chest, tileSize);
    }
  }
}
