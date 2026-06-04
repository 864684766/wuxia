using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Core.Graphics;

/// <summary>
/// 可复用的 GPU 状态实例（勿将 MonoGame 内置静态 BlendState/SamplerState 传入 SpriteBatch）。
/// </summary>
public sealed class OwnedGraphicsStates
{
  /// <summary>标准 Alpha 混合。</summary>
  public BlendState AlphaBlend { get; } = new()
  {
    ColorSourceBlend = Blend.SourceAlpha,
    AlphaSourceBlend = Blend.One,
    ColorDestinationBlend = Blend.InverseSourceAlpha,
    AlphaDestinationBlend = Blend.InverseSourceAlpha,
  };

  /// <summary>加法高亮（水面泡沫/反光）。</summary>
  public BlendState Additive { get; } = new()
  {
    ColorSourceBlend = Blend.SourceAlpha,
    AlphaSourceBlend = Blend.One,
    ColorDestinationBlend = Blend.One,
    AlphaDestinationBlend = Blend.One,
  };

  /// <summary>不透明混合（离屏目标合成）。</summary>
  public BlendState Opaque { get; } = new()
  {
    ColorSourceBlend = Blend.One,
    AlphaSourceBlend = Blend.One,
    ColorDestinationBlend = Blend.Zero,
    AlphaDestinationBlend = Blend.Zero,
  };

  /// <summary>最近邻采样。</summary>
  public SamplerState PointClamp { get; } = new()
  {
    Filter = TextureFilter.Point,
    AddressU = TextureAddressMode.Clamp,
    AddressV = TextureAddressMode.Clamp,
  };

  /// <summary>线性采样（非整数倍铺满窗口时避免像素列跳变）。</summary>
  public SamplerState LinearClamp { get; } = new()
  {
    Filter = TextureFilter.Linear,
    AddressU = TextureAddressMode.Clamp,
    AddressV = TextureAddressMode.Clamp,
  };
}
