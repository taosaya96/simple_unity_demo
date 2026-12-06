//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;

namespace ChocDino.UIFX
{
	/// <summary>
	/// The shape of tile.
	/// </summary>
	public enum WipeTilesShape
	{
		Square,
		Diamond,
		Circle,
	}

	[System.Serializable]
	public class WipeTiles : WipeBase
	{
		[SerializeField] WipeTilesShape _shape;
		[SerializeField, Min(0f)] float _size = 8f;
		[SerializeField, Min(0f)] float _cascade = 1f;
		[Tooltip("The clockwise angle. Range is [0..360]. Default is 135.0")]
		[SerializeField, Range(0, 360f)] float _cascadeAngle = 135f;
		[SerializeField, Min(1f)] float _softness = 1f;

		public WipeTilesShape Shape { get => _shape; set { if (_shape != value) { _shape = value; SignalDirty(); } } }
		public float Size { get => _size; set { if (_size != value) { _size = value; SignalDirty(); } } }
		public float Cascade { get => _cascade; set { if (_cascade != value) { _cascade = value; SignalDirty(); } } }

		/// <summary>The clockwise angle. Range is [0..360]. Default is 135.0</summary>
		public float CascadeAngle { get => _cascadeAngle; set { if (_cascadeAngle != value) { _cascadeAngle = value; SignalDirty(); } } }		public float Softness { get { return _softness; } set { if (_softness != value) { _softness = value; SignalDirty(); } } }
		
		private const string ShaderPath = "Hidden/ChocDino/UIFX/Blend-Wipe-Tiles";
		protected override string GetShaderPath() { return ShaderPath; }

		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterUsedShaders()
		{
			ShaderUsageRegistry.Register(nameof(WipeFilter), "Wipe", ShaderUsageCategory.Filters, new[]
			{
				ShaderPath
			});
		}
		#endif

		static class ShaderProp
		{
			public readonly static int Softness = Shader.PropertyToID("_Softness");
			public readonly static int Size = Shader.PropertyToID("_Size");
			public readonly static int Cascade = Shader.PropertyToID("_CascadeFactor");
		}
		static class ShaderKeyword
		{
			public const string ShapeSquare = "SHAPE_SQUARE";
			public const string ShapeDiamond = "SHAPE_DIAMOND";
			public const string ShapeCircle = "SHAPE_CIRCLE";
		}

		private Vector2 GetDirection()
		{
			return new Vector2(Mathf.Sin(-_cascadeAngle * Mathf.Deg2Rad), Mathf.Cos(-_cascadeAngle * Mathf.Deg2Rad + Mathf.PI));
		}

		public override void CopyFrom(WipeBase source)
		{
			base.CopyFrom(source);
			if (source is WipeTiles sourceWipe)
			{
				this.Size = sourceWipe.Size;
				this.Cascade = sourceWipe.Cascade;
				this.CascadeAngle = sourceWipe.CascadeAngle;
				this.Softness = sourceWipe.Softness;
			}
		}

		internal override void Apply(Material material, float resolutionFactor)
		{
			material.SetFloat(ShaderProp.Softness, _softness * resolutionFactor);
			material.SetFloat(ShaderProp.Size, _size * resolutionFactor);

			Vector2 cascadeOffset = GetDirection() * _cascade * resolutionFactor;
			material.SetVector(ShaderProp.Cascade, cascadeOffset);

			material.DisableKeyword(ShaderKeyword.ShapeSquare);
			material.DisableKeyword(ShaderKeyword.ShapeDiamond);
			material.DisableKeyword(ShaderKeyword.ShapeCircle);
			switch (_shape)
			{
				case WipeTilesShape.Square:
					material.EnableKeyword(ShaderKeyword.ShapeSquare);
					break;
				case WipeTilesShape.Diamond:
					material.EnableKeyword(ShaderKeyword.ShapeDiamond);
					break;
				case WipeTilesShape.Circle:
					material.EnableKeyword(ShaderKeyword.ShapeCircle);
					break;
			}
		}
	}
}