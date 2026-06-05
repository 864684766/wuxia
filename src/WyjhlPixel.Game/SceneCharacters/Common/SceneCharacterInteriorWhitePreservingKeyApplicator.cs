using System.Collections.Generic;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 抠底时保留体内白发/浅色：仅去除与纹理外缘连通的近白背景。
/// </summary>
public static class SceneCharacterInteriorWhitePreservingKeyApplicator
{
  /// <summary>
  /// 应用抠图（体外近白底透明，体内白发与浅色高光保留不透明）。
  /// </summary>
  public static void Apply(Color[] pixels, int width, int height)
  {
    var exterior = new bool[pixels.Length];
    var queue = new Queue<(int X, int Y)>();

    void TryEnqueueExterior(int x, int y)
    {
      if (x < 0 || y < 0 || x >= width || y >= height)
        return;
      int i = y * width + x;
      if (exterior[i])
        return;
      if (!IsExteriorBackground(pixels[i]))
        return;
      exterior[i] = true;
      queue.Enqueue((x, y));
    }

    for (int x = 0; x < width; x++)
    {
      TryEnqueueExterior(x, 0);
      TryEnqueueExterior(x, height - 1);
    }

    for (int y = 0; y < height; y++)
    {
      TryEnqueueExterior(0, y);
      TryEnqueueExterior(width - 1, y);
    }

    while (queue.Count > 0)
    {
      var (x, y) = queue.Dequeue();
      TryEnqueueExterior(x + 1, y);
      TryEnqueueExterior(x - 1, y);
      TryEnqueueExterior(x, y + 1);
      TryEnqueueExterior(x, y - 1);
    }

    for (int i = 0; i < pixels.Length; i++)
    {
      if (exterior[i])
        pixels[i] = Color.Transparent;
      else if (pixels[i].A >= 8)
        pixels[i] = new Color(pixels[i].R, pixels[i].G, pixels[i].B, (byte)255);
      else
        pixels[i] = Color.Transparent;
    }
  }

  private static bool IsExteriorBackground(Color color)
  {
    if (color.A < 8)
      return true;
    return UserRoleAlphaKeyEvaluator.Evaluate(color).A == 0;
  }
}
