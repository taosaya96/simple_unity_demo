//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(FillTextureFilter), true)]
	[CanEditMultipleObjects]
	internal class FillTextureFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo = 
				new AboutInfo(s_aboutHelp, "UIFX - Fill Texture Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/fill-texture-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo } );

		private static readonly GUIContent Content_Area = UIFXLocalization.Content("Area");
		private static readonly GUIContent Content_Space = UIFXLocalization.Content("Space");
		private static readonly GUIContent Content_Scale = UIFXLocalization.Content("Scale");
		private static readonly GUIContent Content_Rotate = UIFXLocalization.Content("Rotate");
		private static readonly GUIContent Content_Offset = UIFXLocalization.Content("Offset");
		private static readonly GUIContent Content_FitMode = UIFXLocalization.Content("Fit Mode");
		private static readonly GUIContent Content_WrapMode = UIFXLocalization.Content("Wrap Mode");
		private static readonly GUIContent Content_Transform = UIFXLocalization.Content("Transform");
		private static readonly GUIContent Content_Animation= UIFXLocalization.Content("Animation");
		private static readonly GUIContent Content_BlendGamma = UIFXLocalization.Content("Blend Gamma");

		private static readonly string s_warnRequiresScreenRenderSpace = "FillSpace of Screen requires RenderSpace also set to Screen.";

		private SerializedProperty _propTexture;
		private SerializedProperty _propTextureWrapMode;
		private SerializedProperty _propColor;
		private SerializedProperty _propFillSpace;
		private SerializedProperty _propRelativeToTexture;
		private SerializedProperty _propTextureScaleMode;
		private SerializedProperty _propPivot;
		private SerializedProperty _propTextureRotate;
		private SerializedProperty _propTextureScale;
		private SerializedProperty _propTextureOffset;
		private SerializedProperty _propScrollDeltaTime;
		private SerializedProperty _propScrollSpeed;
		//private SerializedProperty _propTextureScale;
		private SerializedProperty _propSourceAlpha;
		private SerializedProperty _propBlendMode;
		private SerializedProperty _propBlendModeForceGammaSpace;
		private SerializedProperty _propStrength;
		private SerializedProperty _propRenderSpace;

		public override bool RequiresConstantRepaint()
		{
			var fill = this.target as FillTextureFilter;
			if (!fill.isActiveAndEnabled) return false;
			if (fill.Strength <= 0f) return false;
			if (fill.IsPreviewScroll && fill.HasScrollSpeed())
			{
				EditorApplication.QueuePlayerLoopUpdate();
				return true;
			}
			return false;
		}

		void OnDisable()
		{
			foreach (var obj in this.targets)
			{
				var fill = obj as FillTextureFilter;
				// NOTE: fill can be null if it has been destroyed
				if (fill != null)
				{
					fill.IsPreviewScroll = false;
					fill.ResetScroll();
				}
			}
		}

		protected override void OnEnable()
		{
			_propTexture = VerifyFindProperty("_texture");
			_propTextureWrapMode = VerifyFindProperty("_textureWrapMode");
			_propColor = VerifyFindProperty("_color");
			_propFillSpace = VerifyFindProperty("_fillSpace");
			_propRelativeToTexture = VerifyFindProperty("_relativeToTexture");
			_propTextureScaleMode = VerifyFindProperty("_textureScaleMode");
			_propTextureRotate = VerifyFindProperty("_textureRotation");
			_propPivot = VerifyFindProperty("_pivot");
			_propTextureScale = VerifyFindProperty("_textureScale");
			_propTextureOffset = VerifyFindProperty("_textureOffset");
			_propScrollDeltaTime = VerifyFindProperty("_scrollDeltaTime");
			_propScrollSpeed = VerifyFindProperty("_scrollSpeed");
			//_propTextureScale = VerifyFindProperty("_textureScale");
			_propSourceAlpha = VerifyFindProperty("_sourceAlpha");
			_propBlendMode = VerifyFindProperty("_blendMode");
			_propBlendModeForceGammaSpace = VerifyFindProperty("_blendModeForceGammaSpace");
			_propStrength  = VerifyFindProperty("_strength");
			_propRenderSpace = VerifyFindProperty("_renderSpace");
			base.OnEnable();
		}

		public override void OnInspectorGUI()
		{
			s_aboutToolbar.OnGUI();

			serializedObject.Update();

			var filter = this.target as FilterBase;
			var fill = this.target as FillTextureFilter;

			if (OnInspectorGUI_Check(filter))
			{
				return;
			}
			
			{
				GUILayout.Label(Content_Fill, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				UIFXLocalization.PropertyField(_propTexture);
				EnumAsToolbar(_propTextureWrapMode, Content_WrapMode);
				UIFXLocalization.PropertyField(_propColor);
				EditorGUI.indentLevel--;
			}
			{
				GUILayout.Label(Content_Area, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				EnumAsToolbarCompact(_propFillSpace, Content_Space);
				if (_propRenderSpace.intValue != (int)FilterRenderSpace.Screen && _propFillSpace.intValue == (int)FillSpace.Screen)
				{
					EditorGUILayout.HelpBox(s_warnRequiresScreenRenderSpace, MessageType.Warning, true);
					EditorGUILayout.Space();
				}
				UIFXLocalization.PropertyField(_propRelativeToTexture);
				if (!_propRelativeToTexture.boolValue)
				{
					UIFXLocalization.PropertyField(_propTextureScaleMode, Content_FitMode);
				}
				EditorGUI.indentLevel--;
			}
			{
				GUILayout.Label(Content_Transform, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				EnumWithButtons(_propPivot);
				UIFXLocalization.PropertyField(_propTextureScale, Content_Scale);
				UIFXLocalization.PropertyField(_propTextureRotate, Content_Rotate);
				UIFXLocalization.PropertyField(_propTextureOffset, Content_Offset);
				EditorGUI.indentLevel--;
			}
			{
				GUILayout.Label(Content_Animation, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				{
					EnumAsToolbarCompact(_propScrollDeltaTime);
					GUILayout.BeginHorizontal();
					UIFXLocalization.PropertyField(_propScrollSpeed);
					if (!EditorApplication.isPlaying)
					{
						if (ToggleButton(fill.IsPreviewScroll, Content_Stop, Content_Preview))
						{
							if (fill.IsPreviewScroll)
							{
								foreach (var obj in this.targets)
								{
									var fillInstance = obj as FillTextureFilter;
									fillInstance.IsPreviewScroll = false;
									fillInstance.ResetScroll();
								}
							}
							else
							{
								foreach (var obj in this.targets)
								{
									var fillInstance = obj as FillTextureFilter;
									fillInstance.IsPreviewScroll = true;
								}
							}
							EditorApplication.QueuePlayerLoopUpdate();
						}
					}
					GUILayout.EndHorizontal();
				}
				EditorGUI.indentLevel--;
			}
			{
				GUILayout.Label(Content_Apply, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				UIFXLocalization.PropertyField(_propSourceAlpha);
				EnumWithButtons(_propBlendMode);
				EditorGUI.BeginDisabledGroup(_propBlendMode.intValue < (int)FillBlendMode.Darken);
				UIFXLocalization.PropertyField(_propBlendModeForceGammaSpace, Content_BlendGamma);
				EditorGUI.EndDisabledGroup();
				DrawFilterRenderSpaceControl(_propRenderSpace);
				DrawStrengthProperty(_propStrength);
				EditorGUI.indentLevel--;
			}

			if (OnInspectorGUI_Baking(filter))
			{
				return;
			}

			FilterBaseEditor.OnInspectorGUI_Debug(this.target as FilterBase);

			serializedObject.ApplyModifiedProperties();
		}
	}
}
