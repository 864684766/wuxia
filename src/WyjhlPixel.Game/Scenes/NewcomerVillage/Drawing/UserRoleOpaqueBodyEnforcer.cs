using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 强制 UserRole 非透明像素 Alpha 为 255。
/// </summary>
public static class UserRoleOpaqueBodyEnforcer
{
  /// <summary>
  /// 将仍可见的像素设为完全不透明。
  /// </summary>
  /// <param name="pixels">像素数组。</param>
  public static void Enforce(Color[] pixels)
  {
    for (int i = 0; i < pixels.Length; i++)
    {
      if (pixels[i].A == 0)
        continue;
      var c = pixels[i];
      pixels[i] = new Color(c.R, c.G, c.B, (byte)255);
    }
  }
}
