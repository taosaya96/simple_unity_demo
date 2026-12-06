//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

#if UNITY_2021_1_OR_NEWER
	#define UNITY_TRUE_INT_SHADER_SUPPORT
#endif

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ChocDino.UIFX
{
	/// <summary>
	/// </summary>
	[AddComponentMenu(FilterBase.AddComponentsFiltersPath + "UIFX - Shader Filter (beta)")]
	public class ShaderFilter : FilterBase
	{
		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterUsedShaders()
		{
			ShaderUsageRegistry.Register(nameof(ShaderFilter), "Shader", ShaderUsageCategory.Filters, new[]
			{
				Compositor.CompositeShaderPath, FilterBase.ResolveShaderPath
			});
		}
		#endif

#if UIFX_BETA

		[SerializeField] Shader _shader = null;
		[SerializeField] bool _dynamicUpdate = false;

		[SerializeField] Shader _savedShader = null;
		[SerializeField] List<ShaderProperty> _shaderProperties = new List<ShaderProperty>();

		public Shader Shader { get => _shader; set { if (ChangePropertyRef(ref _shader, value)) { OnShaderChanged(); } } }
		public bool DynamicUpdate { get => _dynamicUpdate; set { _dynamicUpdate = value; } }

		internal Shader SavedShader { get => _savedShader; }
		internal List<ShaderProperty> ShaderProperties { get => _shaderProperties; }

		protected override string GetDisplayShaderPath()
		{
			if (_shader != null)
			{
				return _shader.name;
			}
			return null;
		}

		protected override bool DoParametersModifySource()
		{
			if (base.DoParametersModifySource())
			{
				if (!_shader) return false;
				return true;
			}
			return false;
		}

		protected override void Awake()
		{
			this.Expand = FilterExpand.None;
			base.Awake();
		}

		#if UNITY_EDITOR
		protected override void OnValidate()
		{
			OnShaderChanged();
			ApplyPropertiesToMaterial();
			base.OnValidate();
		}
		#endif

		protected override void OnEnable()
		{
			// Allow _displayMaterial to be created so we can build our properties list.
			base.OnEnable();

			// Apply properties here otherwise when leaving play mode Unity will revert to default values.
			ApplyPropertiesToMaterial(); 
		}
		
		internal void OnShaderChanged()
		{
			if (_displayMaterial != null)
			{
				if (_displayMaterial.shader != _shader)
				{
					ObjectHelper.Destroy(_displayMaterial);
					BuildShaderProperties();
				}
			}
			
			if (_displayMaterial == null)
			{
				if (_shader != null)
				{
					_displayMaterial = new Material(_shader);
					BuildShaderProperties();
				}
			}

			//base.OnValidate();
		}

		protected override void Update()
		{
			if (_dynamicUpdate && DoParametersModifySource())
			{
				// TOOD: Should only update if we're not the last component, or we're part of parent rendering.
				GraphicComponent.SetMaterialDirty();
			}
			base.Update();
		}

		private void BuildShaderProperties()
		{
			if (_shader != _savedShader)
			{
				if (_shader == null)
				{
					_savedShader = null;
					_shaderProperties.Clear();
				}
				else if (_displayMaterial)
				{
					_shaderProperties.Clear();
					int count = _shader.GetPropertyCount();
					for (int i = 0; i < count; i++)
					{
						var name = _shader.GetPropertyName(i);
						if (!IsInternalUIShaderProperty(name))
						{
							var id = _shader.GetPropertyNameId(i);
							var type = _shader.GetPropertyType(i);

							if (type == ShaderPropertyType.Float || type == ShaderPropertyType.Range)
							{
								_shaderProperties.Add(new ShaderProperty(name, _displayMaterial.GetFloat(id)));
							}
							if (type == ShaderPropertyType.Vector)
							{
								_shaderProperties.Add(new ShaderProperty(name, _displayMaterial.GetVector(id)));
							}
							else if (type == ShaderPropertyType.Texture)
							{
								_shaderProperties.Add(new ShaderProperty(name, _displayMaterial.GetTexture(id)));
							}
							else if (type == ShaderPropertyType.Color)
							{
								_shaderProperties.Add(new ShaderProperty(name, _displayMaterial.GetColor(id)));
							}
#if UNITY_TRUE_INT_SHADER_SUPPORT
							else if (type == ShaderPropertyType.Int)
							{
								_shaderProperties.Add(new ShaderProperty(name, _displayMaterial.GetInt(id)));
							}
#endif
						}
					}
					_savedShader = _shader;
				}
			}
		}

		static readonly string[] s_internalUiShaderPropNames = { "_MainTex", "_ResultTex", "_SourceTex", "_StencilComp", "_Stencil", "_StencilOp", "_StencilWriteMask", "_StencilReadMask", "_UseUIAlphaClip", "_ColorMask" };

		internal static bool IsInternalUIShaderProperty(string name)
		{
			return System.Array.Exists(s_internalUiShaderPropNames, element => string.Equals(element, name, System.StringComparison.OrdinalIgnoreCase));
		}

		public void ApplyPropertiesToMaterial()
		{
			if (_displayMaterial == null) return;

			foreach (var prop in _shaderProperties)
			{
				if (string.IsNullOrEmpty(prop.name)) continue;

				if (prop.id == 0)
				{
					prop.id = Shader.PropertyToID(prop.name);
				}

				switch (prop.type)
				{
					case ShaderPropertyType.Float:
						_displayMaterial.SetFloat(prop.id, prop.floatValue);
						break;
					case ShaderPropertyType.Color:
						_displayMaterial.SetColor(prop.id, prop.colorValue);
						break;
					case ShaderPropertyType.Vector:
						_displayMaterial.SetVector(prop.id, prop.vectorValue);
						break;
					case ShaderPropertyType.Texture:
						_displayMaterial.SetTexture(prop.id, prop.textureValue);
						break;
#if UNITY_TRUE_INT_SHADER_SUPPORT
					case ShaderPropertyType.Int:
						_displayMaterial.SetInt(prop.id, prop.intValue);
						break;
#endif
				}
			}
		}

		[System.Serializable]
		public class ShaderProperty
		{
			public ShaderProperty(string name, float value)
			{
				this.name = name;
				type = ShaderPropertyType.Float;
				floatValue = value;
			}
			public ShaderProperty(string name, Vector4 value)
			{
				this.name = name;
				type = ShaderPropertyType.Vector;
				vectorValue = value;
			}
			public ShaderProperty(string name, Color value)
			{
				this.name = name;
				type = ShaderPropertyType.Color;
				colorValue = value;
			}
			public ShaderProperty(string name, Texture value)
			{
				this.name = name;
				type = ShaderPropertyType.Texture;
				textureValue = value;
			}

			[System.NonSerialized] public int id;
			public string name;
			public ShaderPropertyType type;

			// Fields for holding values. Only one will be used based on 'type'.
			public float floatValue = 0f;
			public Color colorValue = Color.white;
			public Vector4 vectorValue = Vector4.zero;
			public Texture textureValue = null;
			public int intValue = 0;
		}
#endif
	}
}