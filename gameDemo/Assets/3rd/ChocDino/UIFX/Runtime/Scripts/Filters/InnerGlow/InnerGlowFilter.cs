//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityInternal = UnityEngine.Internal;

namespace ChocDino.UIFX
{
	public enum InnerGlowFillMode
	{
		Color,
		Gradient,
		GradientTexture,
	}

	/// <summary>
	/// </summary>
	[AddComponentMenu(AddComponentsFiltersPath + "Beta/UIFX - Inner Glow Filter (beta)")]
	public class InnerGlowFilter : FilterBase
	{
		[Tooltip("How much to downsample before blurring")]
		[SerializeField] Downsample _downSample = Downsample.Auto;

		[Tooltip("The maximum size of the blur kernel as a fraction of the diagonal length.  So 0.01 would be a kernel with pixel dimensions of 1% of the diagonal length.")]
		[Range(0f, 128f)]
		[SerializeField] float _size = 24f;

		[Tooltip("")]
		[Range(0f, 1f)]
		[SerializeField] float _choke = 0f;

		[Tooltip("")]
		[Range(0f, 1f)]
		[SerializeField] float _noise = 0f;

		[Tooltip("")]
		[Range(0f, 1f)]
		[SerializeField] float _opacity = 1f;

		[Tooltip("")]
		[SerializeField] InnerGlowFillMode _fillMode = InnerGlowFillMode.Gradient;

		[SerializeField] AnimationCurve _contourCurve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f, 1f, 1f));

		[SerializeField] Texture2D _gradientTexture = null;

		[Tooltip("The color of the glow.")]
		[SerializeField] Color _color = Color.white;

		[Tooltip("The gradient to use in InnerGlowFillMode.Gradient mode.")]
		[SerializeField] Gradient _gradient = ColorUtils.GetBuiltInGradient(BuiltInGradient.PinkYellow);

		/// <summary>The maximum size of the blur kernel as a fraction of the diagonal length.  So 0.01 would be a kernel with pixel dimensions of 1% of the diagonal length.</summary>
		public float Size { get { return _size; } set { ChangeProperty(ref _size, value); } }

		/// <summary></summary>
		public float Choke { get { return _choke; } set { ChangeProperty(ref _choke, value); } }

		/// <summary>How much to downsample before blurring</summary>
		public Downsample Downsample { get { return _downSample; } set { ChangePropertyEnum(ref _downSample, value); } }

		/// <summary></summary>
		public float Noise { get { return _noise; } set { ChangeProperty(ref _noise, value); } }

		/// <summary></summary>
		public float Opacity { get { return _opacity; } set { ChangeProperty(ref _opacity, value); } }

		/// <summary></summary>
		public InnerGlowFillMode FillMode { get { return _fillMode; } set { ChangePropertyEnum(ref _fillMode, value); } }

		/// <summary>The color of the glow.</summary>
		public Color Color { get { return _color; } set { ChangeProperty(ref _color, value); } }

		/// <summary>The gradient to use in InnerGlowFillMode.Gradient mode.</summary>
		public Gradient Gradient { get { return _gradient; } set { ChangePropertyRef(ref _gradient, value); } }

		/// <summary></summary>
		public AnimationCurve ContourCurve { get { return _contourCurve; } set { ChangePropertyRef(ref _contourCurve, value); } }

		/// <summary></summary>
		public Texture2D GradientTexture { get { return _gradientTexture; } set { ChangePropertyRef(ref _gradientTexture, value); } }

		private BoxBlurReference _currentBlur;
		private GradientTexture _textureFromGradient;
		private GradientTexture _textureFromCurve;

		static new class ShaderProp
		{
			public static readonly int Color = Shader.PropertyToID("_Color");
			public static readonly int Choke = Shader.PropertyToID("_Choke");
			public static readonly int Noise = Shader.PropertyToID("_Noise");
			public static readonly int GradientTex = Shader.PropertyToID("_GradientTex");
			public static readonly int ContourTex = Shader.PropertyToID("_ContourTex");
		}
		static class ShaderKeyword
		{
			public const string UseNoise = "USE_NOISE";
		}

		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterUsedShaders()
		{
			ShaderUsageRegistry.Register(nameof(InnerGlowFilter), "Inner Glow", ShaderUsageCategory.Filters, new[]
			{
				Compositor.CompositeShaderPath, FilterBase.ResolveShaderPath,
				BoxBlurReference.BlurShader.Id, BlendShaderPath
			});
		}
		#endif

		private const string BlendShaderPath = "Hidden/ChocDino/UIFX/Blend-InnerGlow";

		protected override string GetDisplayShaderPath()
		{
			return BlendShaderPath;
		}

		protected override void Awake()
		{
			_expand = FilterExpand.None;
			base.Awake();
		}

		internal override bool CanApplyFilter()
		{
			if (_currentBlur == null) return false;
			return base.CanApplyFilter();
		}

		protected override bool DoParametersModifySource()
		{
			if (!base.DoParametersModifySource()) return false;

			if (_opacity <= 0f) return false;
			if (_strength <= 0f) return false;

			return true;
		}

		protected override void OnEnable()
		{
			_rectAdjustOptions.padding = 8;
			_rectAdjustOptions.roundToNextMultiple = 8;
			if (_currentBlur == null)
			{
				_currentBlur = new BoxBlurReference();
				_currentBlur.IterationCount = 2;
			}
			ChocDino.UIFX.GradientTexture.Create(ref _textureFromCurve, 128, false, true);
			if (_fillMode == InnerGlowFillMode.Gradient && _textureFromGradient == null)
			{
				ChocDino.UIFX.GradientTexture.Create(ref _textureFromGradient, 128, false, true);
			}
			base.OnEnable();
		}

		protected override void OnDestroy()
		{
			ObjectHelper.Dispose(ref _textureFromGradient);
			ObjectHelper.Dispose(ref _textureFromCurve);
			if (_currentBlur != null)
			{
				_currentBlur.FreeResources();
				_currentBlur = null;
			}
			base.OnDestroy();
		}

		#if UNITY_EDITOR
		protected override void OnValidate()
		{
			// OnValidate is called when the scene is saved, which causes the material (fields without properties) to lose their properties, so we force update them here.
			if (_currentBlur != null)
			{
				_currentBlur.ForceDirty();
			}	
			base.OnValidate();
		}
		#endif

		protected override void GetFilterAdjustSize(ref Vector2Int leftDown, ref Vector2Int rightUp)
		{
			if (_currentBlur != null)
			{
				//SetupFilterParams();
				//_currentBlur.AdjustBoundsSize(ref leftDown, ref rightUp);
			}
		}

		private void SetupFilterParams()
		{
			if (_currentBlur != null)
			{
				_currentBlur.Downsample = _downSample;
				_currentBlur.SetBlurSize(_size * _strength * ResolutionScalingFactor);
			}
		}

		protected override RenderTexture RenderFilters(RenderTexture source)
		{
			SetupFilterParams();
			return _currentBlur.Process(source);
		}

		protected override void SetupDisplayMaterial(Texture source, Texture result)
		{
			_displayMaterial.SetFloat(ShaderProp.Choke, 1f - _choke);
			if (_noise > 0f)
			{
				_displayMaterial.EnableKeyword(ShaderKeyword.UseNoise);
				_displayMaterial.SetFloat(ShaderProp.Noise, _noise);
			}
			else
			{
				_displayMaterial.DisableKeyword(ShaderKeyword.UseNoise);
			}
			if (_fillMode == InnerGlowFillMode.Color)
			{
				Color c = _color;
				// Premultiply by alpha
				c.r *= c.a;
				c.g *= c.a;
				c.b *= c.a;
				c *= _strength * _opacity;
				_displayMaterial.SetColor(ShaderProp.Color, c);
				_displayMaterial.SetTexture(ShaderProp.GradientTex, null);
			}
			else if (_fillMode == InnerGlowFillMode.Gradient)
			{
				Color c = Color.white;
				c *= _strength * _opacity;
				_displayMaterial.SetColor(ShaderProp.Color, c);

				ChocDino.UIFX.GradientTexture.Create(ref _textureFromGradient, 128, false, true);
				_textureFromGradient.Update(_gradient);
				_displayMaterial.SetTexture(ShaderProp.GradientTex, _textureFromGradient.Texture);
			}
			else if (_fillMode == InnerGlowFillMode.GradientTexture)
			{
				Color c = Color.white;
				c *= _strength * _opacity;
				_displayMaterial.SetColor(ShaderProp.Color, c);
				_displayMaterial.SetTexture(ShaderProp.GradientTex, _gradientTexture);
			}
			_textureFromCurve.Update(_contourCurve);
			_displayMaterial.SetTexture(ShaderProp.ContourTex, _textureFromCurve.Texture);
			base.SetupDisplayMaterial(source, result);
		}
	}
}