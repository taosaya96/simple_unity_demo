//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;

namespace ChocDino.UIFX
{
	/// <summary>
	/// A soft shadow filter for uGUI components
	/// </summary>
	[AddComponentMenu(FilterBase.AddComponentsFiltersPath +"Beta/UIFX - Soft Shadow Filter (beta)")]
	public class SoftShadowFilter : FilterBase
	{
		private const string DisplayShaderPath = "Hidden/ChocDino/UIFX/Blend-SoftShadow";

		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterUsedShaders()
		{
			ShaderUsageRegistry.Register(nameof(SoftShadowFilter), "Soft Shadow", ShaderUsageCategory.Filters, new[]
			{
				Compositor.CompositeShaderPath, FilterBase.ResolveShaderPath,
				DisplayShaderPath, SoftShadow.ShaderId, BoxBlurReference.BlurShader.Id, DistanceMap.ShaderId
			});
		}
		#endif
		
#if UIFX_BETA
		[Tooltip("The clockwise angle the shadow is cast at. Range is [0..360]. Default is 135.0")]
		[Range(0f, 360f)]
		[SerializeField] float _angle = 135f;

		[Tooltip("The distance the shadow is cast. Range is [0..1024]. Default is 200.0")]
		[Range(0f, 1024f)]
		[SerializeField] float _distance = 200f;

		[Range(0.1f, 2f)]
		[SerializeField] float _spread = 0.5f;

		[Range(0.5f, 4f)]
		[SerializeField] float _power = 1.5f;

		[Tooltip("The amount of blur to apply which makes the shadow softer.")]
		[Range(0f, 128f)]
		[SerializeField] float _softness = 4f;

		[Tooltip("The color of the shadow")]
		[SerializeField] Color _color = Color.black;

		/// <summary>The clockwise angle the shadow is cast at. Range is [0..360]. Default is 135.0</summary>
		public float Angle { get { return _angle; } set { ChangeProperty(ref _angle, value); } }

		/// <summary>The distance the shadow is cast. Range is [0..512]. Default is 32</summary>
		public float Distance { get { return _distance; } set { ChangeProperty(ref _distance, value); } }

		/// <summary>The amount of blur to apply which makes the shadow softer.</summary>
		public float Softness { get { return _softness; } set { ChangeProperty(ref _softness, value); } }

		/// <summary>The color of the shadow</summary>
		public Color Color { get { return _color; } set { ChangeProperty(ref _color, value); } }

		private SoftShadow _effect = null;
		private DistanceMap _distanceMap = null;
		private ITextureBlur _blurfx = null;

		protected override string GetDisplayShaderPath()
		{
			return DisplayShaderPath;
		}

		internal override bool CanApplyFilter()
		{
			if (_blurfx == null) return false;
			if (_effect == null ) return false;
			if (_distanceMap == null) return false;
			return base.CanApplyFilter();
		}

		protected override bool DoParametersModifySource()
		{
			if (_color.a <= 0f) return false;
			if (Mathf.Abs(_distance) < 0.1f) return false;
			if (this.Strength <= 0f) return false;
			return base.DoParametersModifySource();
		}

		protected override void OnEnable()
		{
			_blurfx = new BoxBlurReference();
			_effect = new SoftShadow(this);
			_distanceMap = new DistanceMap();
			base.OnEnable();
		}

		protected override void OnDisable()
		{
			if (_blurfx != null)
			{
				_blurfx.FreeResources();
				_blurfx = null;
			}
			if (_distanceMap != null)
			{
				_distanceMap.FreeResources();
				_distanceMap = null;
			}
			if (_effect != null)
			{
				_effect.FreeResources();
				_effect = null;
			}
			base.OnDisable();
		}
		
		#if UNITY_EDITOR
		protected override void OnValidate()
		{
			// OnValidate is called when the scene is saved, which causes the material (fields without properties) to lose their properties, so we force update them here.
			if (_effect != null)
			{
				float angle = _effect.Angle;
				_effect.Angle = 0f;
				_effect.Angle = angle;
			}
			if (_blurfx != null)
			{
				_blurfx.ForceDirty();
			}
			base.OnValidate();
		}
		#endif

		protected override void GetFilterAdjustSize(ref Vector2Int leftDown, ref Vector2Int rightUp)
		{
			if (_effect != null)
			{
				SetupFilterParams();
				_effect.GetAdjustedBounds(ref leftDown, ref rightUp);
			}
		}

		private void SetupFilterParams()
		{
			Debug.Assert(_effect != null);

			_distanceMap.Result = DistanceMapResult.Outside;
			_distanceMap.DistanceShape = DistanceShape.Circle;
			_distanceMap.MaxDistance = Mathf.CeilToInt(Mathf.Abs(_distance) * _strength * ResolutionScalingFactor * 1.5f + 1f);

			_effect.Angle = _angle;
			_effect.Distance = _distance * _strength;
			_effect.Color1 = _color;
			_effect.Color2 = _color;
			_effect.Spread = _spread;
			_effect.Power = _power;

			_blurfx.SetBlurSize(_softness * _strength * ResolutionScalingFactor);
		}

		protected override RenderTexture RenderFilters(RenderTexture source)
		{
			SetupFilterParams();

			var distance = _distanceMap.Process(source);
			var blurredDistance = _blurfx.Process(distance);
			_effect.DistanceTexture = blurredDistance;
			
			var softShadow = _effect.Process(source);

			if (_effect.DistanceTexture != softShadow)
			{
				_distanceMap.FreeTextures();
			}

			return softShadow;
		}
#endif
	}
}