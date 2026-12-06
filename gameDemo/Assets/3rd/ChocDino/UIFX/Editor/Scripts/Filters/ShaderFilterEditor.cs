//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

#if UNITY_2021_1_OR_NEWER
	#define UNITY_TRUE_INT_SHADER_SUPPORT
#endif

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(ShaderFilter), true)]
	[CanEditMultipleObjects]
	internal class ShaderFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo = 
				new AboutInfo(s_aboutHelp, "UIFX - Shader Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								//new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/mip-map-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo } );

#if UIFX_BETA

		private static readonly GUIContent Content_Material = UIFXLocalization.Content("Material");
		private static readonly GUIContent Content_Find = UIFXLocalization.Content("Find");

		private SerializedProperty _propShader;
		private SerializedProperty _propSavedShader;
		private SerializedProperty _propShaderProperties;
		private SerializedProperty _propDynamicUpdate;
		private SerializedProperty _propRenderSpace;
		private SerializedProperty _propStrength;
		private static GenericMenu _shaderMenu;

		protected override void OnEnable()
		{
			_propShader = VerifyFindProperty("_shader");
			_propSavedShader = VerifyFindProperty("_savedShader");
			_propShaderProperties = VerifyFindProperty("_shaderProperties");
			_propDynamicUpdate = VerifyFindProperty("_dynamicUpdate");
			_propRenderSpace = VerifyFindProperty("_renderSpace");
			_propStrength = VerifyFindProperty("_strength");
			base.OnEnable();
		}

		public void UpdateShaderNames()
		{
			if (_shaderMenu == null)
			{
				List<string> _shaderNames;
				GUIContent[] _shaderNameGUIContents;

				// Find all shaders
				var shaderList = (Shader[])Resources.FindObjectsOfTypeAll(typeof(Shader));
				_shaderNames = shaderList.Select(n => n.name).ToList();

				// Filter out shaders marked as 'Hidden' and auto generated internal sub shaders
				_shaderNames = _shaderNames.Where(s => !string.IsNullOrEmpty(s) && !s.Contains("__") && !s.Contains("Hidden") && s.Contains("UIFX/Custom")).ToList();

				// Add "None"
				_shaderNames.Insert(0, "None");

				// Generates gui content for popup
				_shaderNameGUIContents = _shaderNames.Select(s => UIFXLocalization.Content(s.Replace('/', '-'))).ToArray();

				_shaderMenu = new GenericMenu();
				for (int i = 0; i < _shaderNames.Count; i++)
				{
					_shaderMenu.AddItem(_shaderNameGUIContents[i], false, OnShaderSelected, _shaderNames[i]);
				}
			}
		}

		void OnShaderSelected(object data)
		{
			var shaderName = (string)data;
			Shader newShader = null;
			if (!string.IsNullOrEmpty(shaderName))
			{
				newShader = Shader.Find(shaderName);
			}

			_propShader.objectReferenceValue = newShader;

			serializedObject.ApplyModifiedProperties();
			foreach (ShaderFilter filterTarget in this.targets)
			{
				if (filterTarget != null)
				{
					filterTarget.OnShaderChanged();
				}
			}

			serializedObject.Update();
			OnEnable();
		}

		public override void OnInspectorGUI()
		{
			s_aboutToolbar.OnGUI();

			serializedObject.Update();

			var filter = this.target as ShaderFilter;

			if (OnInspectorGUI_Check(filter))
			{
				return;
			}

			{
				GUILayout.Label(Content_Material, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				EditorGUILayout.BeginHorizontal();
				EditorGUI.BeginChangeCheck();
				UIFXLocalization.PropertyField(_propShader);
				if (EditorGUI.EndChangeCheck())
				{
					serializedObject.ApplyModifiedProperties();
					foreach (ShaderFilter filterTarget in this.targets)
					{
						filterTarget.OnShaderChanged();
					}
					serializedObject.Update();
				}
				{
					if (GUILayout.Button(UIFXLocalization.Text("Find"), GUILayout.ExpandWidth(false)))
					{
						UpdateShaderNames();
						_shaderMenu.ShowAsContext();
					}
					/*int shaderIndex = -1;
					if (_propShader.objectReferenceValue != null)
					{
						Shader shader = (Shader)_propShader.objectReferenceValue;
						Debug.Log(shader.name);
						shaderIndex = _shaderNames.FindIndex(x => x == shader.name);
					}
					EditorGUI.BeginChangeCheck();
					int newShaderIndex = EditorGUILayout.Popup(shaderIndex, _shaderNameGUIContents, GUILayout.ExpandWidth(false));
					if (EditorGUI.EndChangeCheck())
					{
						var shaderName = _shaderNames[newShaderIndex];
						Shader newShader = null;
						if (!string.IsNullOrEmpty(shaderName))
						{
							newShader = Shader.Find(shaderName);
						}
						_propShader.objectReferenceValue = newShader;
						serializedObject.ApplyModifiedProperties();
						foreach (ShaderFilter filterTarget in this.targets)
						{
							filterTarget.OnShaderChanged();
						}
						serializedObject.Update();
					}*/
				}
				EditorGUILayout.EndHorizontal();

				if (!_propSavedShader.hasMultipleDifferentValues)
				{
					if (filter.SavedShader == filter.Shader)
					{
						var shader = filter.SavedShader;
						if (shader && true)
						{
							UIFXLocalization.PropertyField(_propDynamicUpdate);
							EditorGUI.BeginChangeCheck();
							for (int i = 0; i < _propShaderProperties.arraySize; i++)
							{
								var child = _propShaderProperties.GetArrayElementAtIndex(i);
								var nameProp = child.FindPropertyRelative("name");
								var index = shader.FindPropertyIndex(nameProp.stringValue);
								if (index >= 0)
								{
									var name = UIFXLocalization.Content(shader.GetPropertyDescription(index));
									var propType = shader.GetPropertyType(index);
									switch (propType)
									{
										case ShaderPropertyType.Float:
											{
												var floatProp = child.FindPropertyRelative("floatValue");
												UIFXLocalization.PropertyField(floatProp, name);
											}
											break;
										case ShaderPropertyType.Range:
											{
												var floatProp = child.FindPropertyRelative("floatValue");
												Vector2 limits = shader.GetPropertyRangeLimits(index);
												EditorGUILayout.Slider(floatProp, limits.x, limits.y, name);
											}
											break;
										case ShaderPropertyType.Color:
											{
												var colorProp = child.FindPropertyRelative("colorValue");
												UIFXLocalization.PropertyField(colorProp, name);
											}
											break;
										case ShaderPropertyType.Vector:
											{
												var vectorProp = child.FindPropertyRelative("vectorValue");
												EditorGUI.BeginChangeCheck();
												EditorGUI.showMixedValue = vectorProp.hasMultipleDifferentValues;
												var newValue = EditorGUILayout.Vector4Field(name.text, vectorProp.vector4Value);
												EditorGUI.showMixedValue = false;
												if (EditorGUI.EndChangeCheck())
												{
													vectorProp.vector4Value = newValue;
												}
											}
											break;
										case ShaderPropertyType.Texture:
											{
												var textureProp = child.FindPropertyRelative("textureValue");
												UIFXLocalization.PropertyField(textureProp, name);
											}
											break;
										#if UNITY_TRUE_INT_SHADER_SUPPORT
										case ShaderPropertyType.Int:
											{
												var intProp = child.FindPropertyRelative("intValue");
												UIFXLocalization.PropertyField(intProp, name);
											}
											break;
										#endif
									}
								}
							}
							if (EditorGUI.EndChangeCheck())
							{
								serializedObject.ApplyModifiedProperties();
								foreach (ShaderFilter filterTarget in this.targets)
								{
									filterTarget.ApplyPropertiesToMaterial();
								}
								serializedObject.Update();
							}
						}
					}
				}
				EditorGUI.indentLevel--;
			}

			{
				GUILayout.Label(Content_Apply, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				DrawFilterRenderSpaceControl(_propRenderSpace);
				DrawStrengthProperty(_propStrength);
				EditorGUI.indentLevel--;
			}

			if (OnInspectorGUI_Baking(filter))
			{
				return;
			}

			serializedObject.ApplyModifiedProperties();
		}
#else
		public override void OnInspectorGUI()
		{
			s_aboutToolbar.OnGUI();
			ShowBetaMessage();
		}
#endif
	}
}
