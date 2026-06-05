using System.Collections.Generic;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 从彩色种子连通扩展，按行裁剪 sheet 留白，保留体内白发/白须。
/// </summary>
public static class SceneCharacterColoredConnectivityForegroundPreserver
{
  /// <summary>
  /// 近白像素距最近彩色种子的最大步数；超出视为 sheet 留白。
  /// </summary>
  private const int MaxNearWhiteHairDistanceFromColoredSeed = 10;

  /// <summary>
  /// 每行近白保留相对彩色跨度的外扩边距。
  /// </summary>
  private const int ScanlineNearWhiteMarginPixels = 1;

  /// <summary>
  /// 保留角色前景并精准剔除外部白底（白发/白须保留不透明）。
  /// </summary>
  public static void Apply(Color[] pixels, int width, int height)
  {
    var inForeground = BuildForegroundMask(pixels, width, height);
    var distanceToColoredSeed = BuildDistanceToColoredSeed(
      pixels, width, height, inForeground);
    var keep = BuildKeepMask(
      pixels, inForeground, distanceToColoredSeed);
    TrimNearWhiteOutsideRowColoredSpan(pixels, keep, width, height);
    WritePixels(pixels, keep);
  }

  private static bool[] BuildForegroundMask(Color[] pixels, int width, int height)
  {
    var inForeground = new bool[pixels.Length];
    var queue = new Queue<int>();

    for (int i = 0; i < pixels.Length; i++)
    {
      if (!IsColoredSeed(pixels[i]))
        continue;
      inForeground[i] = true;
      queue.Enqueue(i);
    }

    while (queue.Count > 0)
    {
      int i = queue.Dequeue();
      int x = i % width;
      int y = i / width;
      TryVisitForegroundNeighbor(inForeground, queue, pixels, width, height, x + 1, y);
      TryVisitForegroundNeighbor(inForeground, queue, pixels, width, height, x - 1, y);
      TryVisitForegroundNeighbor(inForeground, queue, pixels, width, height, x, y + 1);
      TryVisitForegroundNeighbor(inForeground, queue, pixels, width, height, x, y - 1);
    }

    return inForeground;
  }

  private static int[] BuildDistanceToColoredSeed(
    Color[] pixels,
    int width,
    int height,
    bool[] inForeground)
  {
    const int unset = int.MaxValue;
    var distance = new int[pixels.Length];
    for (int i = 0; i < distance.Length; i++)
      distance[i] = unset;

    var queue = new Queue<int>();
    for (int i = 0; i < pixels.Length; i++)
    {
      if (!inForeground[i] || !IsColoredSeed(pixels[i]))
        continue;
      distance[i] = 0;
      queue.Enqueue(i);
    }

    while (queue.Count > 0)
    {
      int i = queue.Dequeue();
      int x = i % width;
      int y = i / width;
      int nextDistance = distance[i] + 1;
      TryAssignDistance(
        inForeground, distance, queue, width, height, x + 1, y, nextDistance);
      TryAssignDistance(
        inForeground, distance, queue, width, height, x - 1, y, nextDistance);
      TryAssignDistance(
        inForeground, distance, queue, width, height, x, y + 1, nextDistance);
      TryAssignDistance(
        inForeground, distance, queue, width, height, x, y - 1, nextDistance);
    }

    return distance;
  }

  private static bool[] BuildKeepMask(
    Color[] pixels,
    bool[] inForeground,
    int[] distanceToColoredSeed)
  {
    var keep = new bool[pixels.Length];
    for (int i = 0; i < pixels.Length; i++)
    {
      if (!inForeground[i])
        continue;
      if (IsNearWhiteBackground(pixels[i])
        && distanceToColoredSeed[i] > MaxNearWhiteHairDistanceFromColoredSeed)
        continue;
      keep[i] = true;
    }

    return keep;
  }

  private static void TrimNearWhiteOutsideRowColoredSpan(
    Color[] pixels,
    bool[] keep,
    int width,
    int height)
  {
    var componentId = new int[pixels.Length];
    for (int i = 0; i < componentId.Length; i++)
      componentId[i] = -1;

    int nextComponentId = 0;
    for (int i = 0; i < pixels.Length; i++)
    {
      if (!keep[i] || componentId[i] >= 0)
        continue;
      TrimOneComponentRowSpans(
        pixels, keep, componentId, width, height, i, nextComponentId);
      nextComponentId++;
    }
  }

  private static void TrimOneComponentRowSpans(
    Color[] pixels,
    bool[] keep,
    int[] componentId,
    int width,
    int height,
    int startIndex,
    int component)
  {
    var queue = new Queue<int>();
    var rowToIndices = new Dictionary<int, List<int>>();
    componentId[startIndex] = component;
    queue.Enqueue(startIndex);

    while (queue.Count > 0)
    {
      int i = queue.Dequeue();
      int x = i % width;
      int y = i / width;
      if (!rowToIndices.TryGetValue(y, out var indices))
      {
        indices = new List<int>();
        rowToIndices[y] = indices;
      }

      indices.Add(i);
      TryEnqueueComponentPixel(
        keep, componentId, queue, width, height, x + 1, y, component);
      TryEnqueueComponentPixel(
        keep, componentId, queue, width, height, x - 1, y, component);
      TryEnqueueComponentPixel(
        keep, componentId, queue, width, height, x, y + 1, component);
      TryEnqueueComponentPixel(
        keep, componentId, queue, width, height, x, y - 1, component);
    }

    foreach (var pair in rowToIndices)
      TrimRowNearWhiteOutsideColoredSpan(pixels, keep, width, pair.Value);
  }

  private static void TrimRowNearWhiteOutsideColoredSpan(
    Color[] pixels,
    bool[] keep,
    int width,
    List<int> indices)
  {
    var coloredColumns = new List<int>();
    for (int j = 0; j < indices.Count; j++)
    {
      int i = indices[j];
      if (!IsNearWhiteBackground(pixels[i]))
        coloredColumns.Add(i % width);
    }

    if (coloredColumns.Count == 0)
    {
      for (int j = 0; j < indices.Count; j++)
      {
        int i = indices[j];
        if (IsNearWhiteBackground(pixels[i]))
          keep[i] = false;
      }

      return;
    }

    int left = coloredColumns[0];
    int right = coloredColumns[0];
    for (int j = 1; j < coloredColumns.Count; j++)
    {
      int column = coloredColumns[j];
      if (column < left)
        left = column;
      if (column > right)
        right = column;
    }

    left -= ScanlineNearWhiteMarginPixels;
    right += ScanlineNearWhiteMarginPixels;
    for (int j = 0; j < indices.Count; j++)
    {
      int i = indices[j];
      if (!IsNearWhiteBackground(pixels[i]))
        continue;
      int column = i % width;
      if (column < left || column > right)
        keep[i] = false;
    }
  }

  private static void TryEnqueueComponentPixel(
    bool[] keep,
    int[] componentId,
    Queue<int> queue,
    int width,
    int height,
    int x,
    int y,
    int component)
  {
    if (x < 0 || y < 0 || x >= width || y >= height)
      return;
    int i = y * width + x;
    if (!keep[i] || componentId[i] >= 0)
      return;
    componentId[i] = component;
    queue.Enqueue(i);
  }

  private static void WritePixels(Color[] pixels, bool[] keep)
  {
    for (int i = 0; i < pixels.Length; i++)
    {
      if (keep[i])
      {
        var c = pixels[i];
        pixels[i] = new Color(c.R, c.G, c.B, (byte)255);
      }
      else
      {
        pixels[i] = Color.Transparent;
      }
    }
  }

  private static bool IsColoredSeed(Color color)
  {
    if (color.A < SceneCharacterAuthorTransparencyPreserver.TransparentAlphaThreshold)
      return false;
    return UserRoleAlphaKeyEvaluator.Evaluate(color).A != 0;
  }

  private static bool IsNearWhiteBackground(Color color)
  {
    if (color.A < SceneCharacterAuthorTransparencyPreserver.TransparentAlphaThreshold)
      return true;
    return UserRoleAlphaKeyEvaluator.Evaluate(color).A == 0;
  }

  private static void TryVisitForegroundNeighbor(
    bool[] inForeground,
    Queue<int> queue,
    Color[] pixels,
    int width,
    int height,
    int x,
    int y)
  {
    if (x < 0 || y < 0 || x >= width || y >= height)
      return;
    int i = y * width + x;
    if (inForeground[i])
      return;
    if (pixels[i].A < SceneCharacterAuthorTransparencyPreserver.TransparentAlphaThreshold)
      return;
    inForeground[i] = true;
    queue.Enqueue(i);
  }

  private static void TryAssignDistance(
    bool[] inForeground,
    int[] distance,
    Queue<int> queue,
    int width,
    int height,
    int x,
    int y,
    int nextDistance)
  {
    if (x < 0 || y < 0 || x >= width || y >= height)
      return;
    int i = y * width + x;
    if (!inForeground[i] || distance[i] <= nextDistance)
      return;
    distance[i] = nextDistance;
    queue.Enqueue(i);
  }
}
