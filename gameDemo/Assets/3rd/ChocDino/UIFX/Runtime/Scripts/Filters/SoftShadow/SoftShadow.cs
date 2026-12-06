//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;

namespace ChocDino.UIFX
{
	public class SoftShadow
	{
		public float Angle { get { return _angle; } set { ChangeProperty(ref _angle, value); } }
		public float Distance { get { return _distance; } set { ChangeProperty(ref _distance, value); } }
		public float Spread { get { return _spread; } set { ChangeProperty(ref _spread, value); } }
		public float Power { get { return _power; } set { ChangeProperty(ref _power, value); } }
		public Color Color1 { get { return _color1; } set { ChangeProperty(ref _color1, value); } }
		public Color Color2 { get { return _color2; } set { ChangeProperty(ref _color2, value); } }
		public RenderTexture DistanceTexture { get { return _distanceTexture; } set { ChangePropertyRef(ref _distanceTexture, value); } }

		private float _spread = 0.5f;
		private float _power = 1f;
		private float _angle = 135f;
		private float _distance = 8f;
		private Color _color1 = Color.black;
		private Color _color2 = Color.black;
		private RenderTexture _distanceTexture;

		private Material _material;
		private RenderTexture _rt;
		private RenderTexture _sourceTexture;

		private bool _materialsDirty = true;
		private FilterBase _parentFilter = null;
		
		internal const string ShaderId = "Hidden/ChocDino/UIFX/SoftShadow";

		static class ShaderProp
		{
			public static readonly int SourceAlpha = Shader.PropertyToID("_SourceAlpha");
			public static readonly int Spread = Shader.PropertyToID("_Spread");
			public static readonly int Power = Shader.PropertyToID("_Power");
			public static readonly int Length = Shader.PropertyToID("_Length");
			public static readonly int Angle = Shader.PropertyToID("_Angle");
			public static readonly int ColorFront = Shader.PropertyToID("_ColorFront");
			public static readonly int ColorBack = Shader.PropertyToID("_ColorBack");
			public static readonly int DistanceTex = Shader.PropertyToID("_DistanceTex");
		}

		private SoftShadow() { }

		public SoftShadow(FilterBase parentFilter)
		{
			Debug.Assert(parentFilter != null);
			_parentFilter = parentFilter;
		}

		private void ChangeProperty<T>(ref T backing, T value) 	where T : struct
		{ 
			if (ObjectHelper.ChangeProperty(ref backing, value))
			{
				backing = value;
				_materialsDirty = true;
			}
		}

		private void ChangeProperty(ref Color backing, Color value)
		{
			if (backing != value)
			{
				backing = value;
				_materialsDirty = true;
			}
		}

		protected void ChangePropertyRef<T>(ref T backing, T value) where T : class
		{
			if (backing != value)
			{
				backing = value;
				_materialsDirty = true;
			}
		}

		private static Vector2 AngleToOffset(float angle, Vector2 scale)
		{
			return new Vector2(Mathf.Sin(-angle * Mathf.Deg2Rad) * scale.x, Mathf.Cos(-angle * Mathf.Deg2Rad + Mathf.PI) * scale.y);
		}

		public bool GetAdjustedBounds(ref Vector2Int leftDown, ref Vector2Int rightUp)
		{
			float maxDistance = _distance * _parentFilter.ResolutionScalingFactor;
			if (maxDistance != 0f)
			{
				// NOTE: We negate the offsets because they are going from the end of the shadow to the start
				Vector2 offset = -AngleToOffset(_angle, new Vector2(maxDistance, maxDistance));
				//offset.x = Mathf.Abs(offset.x);
				//offset.y = Mathf.Abs(offset.y);
				offset.x = maxDistance * Mathf.Max(0.6f, _spread * 1f);
				offset.y = maxDistance * Mathf.Max(0.6f, _spread * 1f);
				leftDown += new Vector2Int(Mathf.CeilToInt(offset.x), Mathf.CeilToInt(offset.y));
				rightUp += new Vector2Int(Mathf.CeilToInt(offset.x), Mathf.CeilToInt(offset.y));
				//leftDown += new Vector2Int(Mathf.CeilToInt(Mathf.Abs(Mathf.Min(0f, offset.x))), Mathf.CeilToInt(Mathf.Abs(Mathf.Min(0f, offset.y))));
				//rightUp += new Vector2Int(Mathf.CeilToInt(Mathf.Max(0f, offset.x)), Mathf.CeilToInt(Mathf.Max(0f, offset.y)));

				return true;
			}
			return false;
		}

		public RenderTexture Process(RenderTexture sourceTexture)
		{
			Debug.Assert(sourceTexture != null);

			RenderTexture prevRT = RenderTexture.active;

			SetupResources(sourceTexture);

			if (_materialsDirty)
			{
				UpdateMaterials();
			}

			Graphics.Blit(_sourceTexture, _rt, _material);
			_rt.IncrementUpdateCount();

			RenderTexture.active = prevRT;

			return _rt;
		}

		public void FreeResources()
		{
			FreeShaders();
			FreeTextures();
		}

		void SetupResources(RenderTexture sourceTexture)
		{
			if (_sourceTexture != null)
			{
				bool sourceTextureSizeChanged = (sourceTexture == null) || ((_sourceTexture.width != sourceTexture.width) || (_sourceTexture.height != sourceTexture.height));
				if (sourceTextureSizeChanged)
				{
					FreeTextures();
					_materialsDirty = true;
				}
			}
			if (_sourceTexture == null && sourceTexture != null)
			{
				CreateTextures(sourceTexture);
			}
			if (_sourceTexture != sourceTexture)
			{
				_materialsDirty = true;
				_sourceTexture = sourceTexture;
			}
			if (_material == null)
			{
				CreateShaders();
			}
		}

		private float GetScaledDistance(float distance)
		{
			float resolutionScale = _parentFilter.RenderSpace == FilterRenderSpace.Canvas ? 1f : _parentFilter.ResolutionScalingFactor;
			resolutionScale = _parentFilter.ResolutionScalingFactor;
			return distance * resolutionScale;
		}

		void UpdateMaterials()
		{
			float resolutionScale = _parentFilter.ResolutionScalingFactor;//_parentFilter.RenderSpace == FilterRenderSpace.Canvas ? 1f : _parentFilter.ResolutionScalingFactor;
			float maxDistance = Mathf.Abs(_distance * resolutionScale);
			float pivotNorm = (0.5f + 1.0f) * 0.5f;
			float startT = MathUtils.Lerp3(1f, 0f, 0f, pivotNorm);
			float endT = MathUtils.Lerp3(1f, 1f, 0f, pivotNorm);
			float startDistance = maxDistance * startT;
			float endDistance = maxDistance * endT;
			float distance = (endDistance - startDistance);

			_material.SetInt(ShaderProp.Length, Mathf.CeilToInt(distance));
			_material.SetVector(ShaderProp.Angle, AngleToOffset(_angle, Vector2.one));
			_material.SetColor(ShaderProp.ColorFront, _color1);
			_material.SetColor(ShaderProp.ColorBack, _color2);
			_material.SetFloat(ShaderProp.Spread, _spread);
			_material.SetFloat(ShaderProp.Power, _power);
			_material.SetTexture(ShaderProp.DistanceTex, _distanceTexture);

			_materialsDirty = false;
		}

		static Material CreateMaterialFromShader(string shaderName)
		{
			Material result = null;
			Shader shader = Shader.Find(shaderName);
			if (shader != null)
			{
				result = new Material(shader);
				result.hideFlags = HideFlags.DontSave;
			}
			return result;
		}

		void CreateShaders()
		{
			_material = CreateMaterialFromShader(ShaderId);
			Debug.Assert(_material != null);
			_materialsDirty = true;
		}

		void CreateTextures(RenderTexture sourceTexture)
		{
			Debug.Assert(sourceTexture.width > 0 && sourceTexture.height > 0);
			int w = sourceTexture.width / 1;
			int h = sourceTexture.height / 1;

			RenderTextureFormat format = sourceTexture.format;
			if ((Filters.PerfHint & PerformanceHint.UseMorePrecision) != 0)
			{
				// TODO: create based on the input texture format, but just with more precision
				format = RenderTextureFormat.ARGBHalf;
			}

			_rt = RenderTexture.GetTemporary(w, h, 0, format, RenderTextureReadWrite.Linear);
			_rt.SetDebugName("SoftShadow");
		}

		void FreeShaders()
		{
			ObjectHelper.Destroy(ref _material);
		}

		void FreeTextures()
		{
			RenderTextureHelper.ReleaseTemporary(ref _rt);
			_sourceTexture = null;
		}
	}
}