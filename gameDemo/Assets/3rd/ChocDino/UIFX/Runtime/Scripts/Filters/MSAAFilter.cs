//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;

namespace ChocDino.UIFX
{
	public enum MsaaLevel
	{
		[InspectorName("None")]
		Disabled = 0,

		[InspectorName("2x")]
		X2 = 2,

		[InspectorName("4x")]
		X4 = 4,

		[InspectorName("8x")]
		X8 = 8
	}

	/// <summary>
	/// Render the parent Graphic using MSAA - this is most useful for rendering meshes or SVG (via SVGImage component).
	/// </summary>
	[DisallowMultipleComponent]
	[AddComponentMenu(FilterBase.AddComponentsFiltersPath + "UIFX - MSAA Filter", 100)]
	public class MSAAFilter : FilterBase
	{
		[SerializeField] MsaaLevel _msaaLevel = MsaaLevel.X4;
		
		/// <summary></summary>
		public MsaaLevel MsaaLevel { get { return _msaaLevel; } set { ChangePropertyEnum(ref _msaaLevel, value); } }

		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterUsedShaders()
		{
			ShaderUsageRegistry.Register(nameof(MSAAFilter), "MSAA", ShaderUsageCategory.Filters, new []
			{
				Compositor.CompositeShaderPath, FilterBase.ResolveShaderPath, FilterBase.DefaultBlendShaderPath
			});
		}
		#endif

		protected override bool DoParametersModifySource()
		{
			if (base.DoParametersModifySource())
			{
				if (_msaaLevel == MsaaLevel.Disabled) return false;
				return true;
			}
			return false;
		}

		protected override void OnEnable()
		{
			_expand = FilterExpand.None;
			base.OnEnable();
		}

		protected override int GetMSAALevel()
		{
			return (int)_msaaLevel;
		}
	}
}