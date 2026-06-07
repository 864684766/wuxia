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

  /// <summary>
  /// 白底精灵表：抠边缘连通白底并填孔，不剥光晕（避免帧缝向内侵蚀白发）。
  /// </summary>
  public static Texture2D ProcessInteriorWhitePreservingNoHalo(Texture2D source, GraphicsDevice device)
  {
    return ProcessWhiteBackgroundHairSafe(source, device);
  }

  /// <summary>
  /// 白底或透明底 + 白发/白须 NPC：自动识别底图，抠白后多遍填孔，不剥光晕、不扫描线掏空。
  /// </summary>
  public static Texture2D ProcessWhiteBackgroundHairSafe(Texture2D source, GraphicsDevice device)
  {
    var pixels = ReadPixels(source);
    int w = source.Width;
    int h = source.Height;
    bool[] authorTransparent = SceneCharacterAuthorTransparencyPreserver.Capture(pixels);
    bool hasAuthorTransparency = HasAnyAuthorTransparency(authorTransparent);
    PrepareWhiteBackgroundHairSafePixels(
      pixels, w, h, authorTransparent, hasAuthorTransparency);
    UserRoleOpaqueBodyEnforcer.Enforce(pixels);
    RestoreAuthorTransparencyIfNeeded(pixels, authorTransparent, hasAuthorTransparency);
    return CreateTexture(device, w, h, pixels);
  }

  /// <summary>
  /// 道士 S100：填孔后在内存中去贴边 fringe，配合绘制描边；不修改磁盘 PNG。
  /// </summary>
  public static Texture2D ProcessTaoistS100(Texture2D source, GraphicsDevice device)
  {
    var pixels = ReadPixels(source);
    int w = source.Width;
    int h = source.Height;
    bool[] authorTransparent = SceneCharacterAuthorTransparencyPreserver.Capture(pixels);
    bool hasAuthorTransparency = HasAnyAuthorTransparency(authorTransparent);
    PrepareWhiteBackgroundHairSafePixels(
      pixels, w, h, authorTransparent, hasAuthorTransparency);
    SceneCharacterTaoistDrawEdgeStripRunner.Run(pixels, w, h);
    FillInteriorHolesAggressively(pixels, w, h, authorTransparent, hasAuthorTransparency);
    UserRoleOpaqueBodyEnforcer.Enforce(pixels);
    RestoreAuthorTransparencyIfNeeded(pixels, authorTransparent, hasAuthorTransparency);
    return CreateTexture(device, w, h, pixels);
  }

  private static void PrepareWhiteBackgroundHairSafePixels(
    Color[] pixels,
    int width,
    int height,
    bool[] authorTransparent,
    bool hasAuthorTransparency)
  {
    float transparentRatio = CountTransparentRatio(pixels);
    if (transparentRatio > 0.02f)
    {
      FillInteriorHolesAggressively(
        pixels, width, height, authorTransparent, hasAuthorTransparency);
      return;
    }

    SceneCharacterColoredConnectivityForegroundPreserver.Apply(pixels, width, height);
    FillInteriorHolesAggressively(
      pixels, width, height, authorTransparent, hasAuthorTransparency);
  }

  private static bool HasAnyAuthorTransparency(bool[] authorTransparent)
  {
    for (int i = 0; i < authorTransparent.Length; i++)
    {
      if (authorTransparent[i])
        return true;
    }

    return false;
  }

  private static float CountTransparentRatio(Color[] pixels)
  {
    int transparent = 0;
    for (int i = 0; i < pixels.Length; i++)
    {
      if (pixels[i].A < SceneCharacterAuthorTransparencyPreserver.TransparentAlphaThreshold)
        transparent++;
    }

    return (float)transparent / pixels.Length;
  }

  private static void FillInteriorHolesAggressively(
    Color[] pixels,
    int width,
    int height,
    bool[] authorTransparent,
    bool hasAuthorTransparency)
  {
    SceneCharacterForegroundHoleFiller.Fill(pixels, width, height);
    if (hasAuthorTransparency)
      SceneCharacterForegroundHoleFiller.Fill(pixels, width, height, authorTransparent);
    SceneCharacterForegroundHoleFiller.Fill(pixels, width, height);
  }

  private static void RestoreAuthorTransparencyIfNeeded(
    Color[] pixels,
    bool[] authorTransparent,
    bool hasAuthorTransparency)
  {
    if (!hasAuthorTransparency)
      return;
    SceneCharacterAuthorTransparencyPreserver.Restore(pixels, authorTransparent);
  }

  /// <summary>
  /// 已是透明底的精灵表：仅填体内小孔并强制不透明，避免帧缝光晕向内侵蚀白发。
  /// </summary>
  public static Texture2D ProcessPreKeyedTransparent(Texture2D source, GraphicsDevice device)
  {
    var pixels = ReadPixels(source);
    int w = source.Width;
    int h = source.Height;
    bool[] authorTransparent = SceneCharacterAuthorTransparencyPreserver.Capture(pixels);
    SceneCharacterForegroundHoleFiller.Fill(pixels, w, h, authorTransparent);
    UserRoleOpaqueBodyEnforcer.Enforce(pixels);
    SceneCharacterAuthorTransparencyPreserver.Restore(pixels, authorTransparent);
    return CreateTexture(device, w, h, pixels);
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
