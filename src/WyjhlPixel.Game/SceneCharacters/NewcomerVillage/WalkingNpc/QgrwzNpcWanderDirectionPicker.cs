using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 碰墙后挑选新的闲逛方向。
/// </summary>
public static class QgrwzNpcWanderDirectionPicker
{
  private static readonly Vector2[] Cardinals =
  {
    new(0f, 1f),
    new(0f, -1f),
    new(1f, 0f),
    new(-1f, 0f),
  };

  private static int _seed = 7919;

  /// <summary>
  /// 随机四向单位向量（尽量避免与上一方向相反）。
  /// </summary>
  public static Vector2 Pick(Vector2 previousDirection)
  {
    Vector2 opposite = -previousDirection;
    for (int attempt = 0; attempt < 8; attempt++)
    {
      int index = NextInt() % Cardinals.Length;
      var dir = Cardinals[index];
      if (previousDirection == Vector2.Zero)
        return dir;
      if (Vector2.Dot(dir, opposite) > -0.9f)
        return dir;
    }
    return Cardinals[NextInt() % Cardinals.Length];
  }

  private static int NextInt()
  {
    _seed = _seed * 1103515245 + 12345;
    return (_seed >> 16) & 0x7fff;
  }
}
