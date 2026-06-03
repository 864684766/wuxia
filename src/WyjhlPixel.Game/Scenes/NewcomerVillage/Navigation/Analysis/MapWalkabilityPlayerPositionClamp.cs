using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 将主角位置限制在底图世界范围内。
/// </summary>
public static class MapWalkabilityPlayerPositionClamp
{
  /// <summary>
  /// 夹紧到底图内（含边距）。
  /// </summary>
  /// <param name="position">当前位置。</param>
  /// <param name="buffer">碰撞缓存。</param>
  /// <returns>夹紧后位置。</returns>
  public static Vector2 Clamp(Vector2 position, MapCollisionPixelBuffer buffer)
  {
    float maxX = buffer.BaseMapWidth - 1f;
    float maxY = buffer.BaseMapHeight - 1f;
    float x = System.MathF.Max(0f, System.MathF.Min(position.X, maxX));
    float y = System.MathF.Max(0f, System.MathF.Min(position.Y, maxY));
    return new Vector2(x, y);
  }
}
