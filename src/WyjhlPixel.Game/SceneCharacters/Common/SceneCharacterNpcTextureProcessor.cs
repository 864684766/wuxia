using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 场景 NPC 纹理后处理：抠底 + 多遍近白光晕 + 浅灰抗锯齿边 + 不透明化。
/// </summary>
public static class SceneCharacterNpcTextureProcessor
{
  /// <summary>
  /// 标准抠图（<see cref="UserRoleAlphaKeyEvaluator"/>，适合农夫等）。
  /// </summary>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    return Process(source, device, SceneCharacterNpcKeyMode.Standard);
  }

  /// <summary>
  /// 农妇/乞丐：仅抠边缘连通纯白底（保留体内白围裙/白发）+ 去光晕。
  /// </summary>
  public static Texture2D ProcessInteriorWhitePreserving(Texture2D source, GraphicsDevice device)
  {
    return Process(source, device, SceneCharacterNpcKeyMode.InteriorWhitePreserving);
  }

  /// <summary>
  /// 保守抠纯白底（钓翁白须等，全图 RGB≥248）。
  /// </summary>
  public static Texture2D ProcessConservativeWhiteKey(Texture2D source, GraphicsDevice device)
  {
    return Process(source, device, SceneCharacterNpcKeyMode.ConservativeWhiteKey);
  }

  private enum SceneCharacterNpcKeyMode
  {
    Standard,
    ConservativeWhiteKey,
    InteriorWhitePreserving,
  }

  private static Texture2D Process(
    Texture2D source,
    GraphicsDevice device,
    SceneCharacterNpcKeyMode keyMode)
  {
    var pixels = ReadPixels(source);
    int w = source.Width;
    int h = source.Height;
    bool[] authorTransparent = SceneCharacterAuthorTransparencyPreserver.Capture(pixels);
    switch (keyMode)
    {
      case SceneCharacterNpcKeyMode.ConservativeWhiteKey:
        ApplyConservativeWhiteKey(pixels);
        break;
      case SceneCharacterNpcKeyMode.InteriorWhitePreserving:
        SceneCharacterInteriorWhitePreservingKeyApplicator.Apply(pixels, w, h);
        break;
      default:
        ApplyUserRoleAlphaKey(pixels);
        break;
    }
    SceneCharacterNpcEdgeStripPassRunner.RunHaloStrip(pixels, w, h);
    if (keyMode == SceneCharacterNpcKeyMode.Standard)
    {
      SceneCharacterNpcEdgeStripPassRunner.RunChromaStrip(pixels, w, h);
      SceneCharacterNpcEdgeStripPassRunner.RunNeutralGrayStrip(pixels, w, h);
    }
    if (keyMode == SceneCharacterNpcKeyMode.InteriorWhitePreserving)
    {
      SceneCharacterForegroundHoleFiller.Fill(pixels, w, h, authorTransparent);
      SceneCharacterScanlineForegroundGapPuncher.Punch(pixels, w, h);
    }
    UserRoleOpaqueBodyEnforcer.Enforce(pixels);
    SceneCharacterAuthorTransparencyPreserver.Restore(pixels, authorTransparent);
    return CreateTexture(device, w, h, pixels);
  }

  private static Color[] ReadPixels(Texture2D source)
  {
    var pixels = new Color[source.Width * source.Height];
    source.GetData(pixels);
    return pixels;
  }

  private static void ApplyUserRoleAlphaKey(Color[] pixels)
  {
    for (int i = 0; i < pixels.Length; i++)
      pixels[i] = UserRoleAlphaKeyEvaluator.Evaluate(pixels[i]);
  }

  private static void ApplyConservativeWhiteKey(Color[] pixels)
  {
    const byte minChannel = 248;
    for (int i = 0; i < pixels.Length; i++)
    {
      var c = pixels[i];
      if (c.A < 8)
        pixels[i] = Color.Transparent;
      else if (c.R >= minChannel && c.G >= minChannel && c.B >= minChannel)
        pixels[i] = Color.Transparent;
      else
        pixels[i] = new Color(c.R, c.G, c.B, (byte)255);
    }
  }

  private static Texture2D CreateTexture(
    GraphicsDevice device,
    int width,
    int height,
    Color[] pixels)
  {
    var tex = new Texture2D(device, width, height);
    tex.SetData(pixels);
    return tex;
  }
}
