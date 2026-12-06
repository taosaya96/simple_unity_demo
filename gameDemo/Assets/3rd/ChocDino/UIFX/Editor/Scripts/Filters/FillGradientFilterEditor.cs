//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(FillGradientFilter), true)]
	[CanEditMultipleObjects]
	internal class FillGradientFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo = 
				new AboutInfo(s_aboutHelp, "UIFX - Fill Gradient Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/fill-gradient-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo } );

		private static readonly GUIContent Content_Area = UIFXLocalization.Content("Area");
		private static readonly GUIContent Content_Space = UIFXLocalization.Content("Space");
		private static readonly GUIContent Content_Radius = UIFXLocalization.Content("Radius");
		private static readonly GUIContent Content_Scale = UIFXLocalization.Content("Repeat");
		private static readonly GUIContent Content_ScaleCenter = UIFXLocalization.Content("Repeat Pivot");
		private static readonly GUIContent Content_CenterX = UIFXLocalization.Content("Center X");
		private static readonly GUIContent Content_CenterY = UIFXLocalization.Content("Center Y");
		private static readonly GUIContent Content_Offset = UIFXLocalization.Content("Offset");
		private static readonly GUIContent Content_Angle = UIFXLocalization.Content("Angle");
		private static readonly GUIContent Content_Wrap = UIFXLocalization.Content("Wrap");
		private static readonly GUIContent Content_Shape = UIFXLocalization.Content("Shape");
		private static readonly GUIContent Content_Dither = UIFXLocalization.Content("Dither");
		private static readonly GUIContent Content_Transform = UIFXLocalization.Content("Transform");
		private static readonly GUIContent Content_Animation = UIFXLocalization.Content("Animation");
		private static readonly GUIContent Content_ColorLerp = UIFXLocalization.Content("Color Lerp");
		private static readonly GUIContent Content_ColorSpace = UIFXLocalization.Content("ColorSpace");
		private static readonly GUIContent Content_BlendGamma = UIFXLocalization.Content("Blend Gamma");

		private static readonly string s_warnRequiresScreenRenderSpace = "FillSpace of Screen requires RenderSpace also set to Screen.";

		private SerializedProperty _propGradient;
		private SerializedProperty _propGradientShape;
		private SerializedProperty _propDiagonalFlip;
		private SerializedProperty _propGradientCenterX;
		private SerializedProperty _propGradientCenterY;
		private SerializedProperty _propGradientRadius;
		private SerializedProperty _propUseSquareAspectRatio;
		private SerializedProperty _propGradientLinearAngle;
		private SerializedProperty _propFillSpace;
		private SerializedProperty _propGradientScale;
		private SerializedProperty _propGradientScaleCenter;
		private SerializedProperty _propGradientOffset;
		private SerializedProperty _propScrollDeltaTime;
		private SerializedProperty _propScrollSpeed;
		private SerializedProperty _propGradientWrap;
		private SerializedProperty _propGradientColorSpace;
		private SerializedProperty _propGradientLerp;
		private SerializedProperty _propGradientDither;
		private SerializedProperty _propBlendMode;
		private SerializedProperty _propBlendModeForceGammaSpace;
		private SerializedProperty _propStrength;
		private SerializedProperty _propRenderSpace;

		public override bool RequiresConstantRepaint()
		{
			var fill = this.target as FillGradientFilter;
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
				var fill = obj as FillGradientFilter;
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
			_propGradient = VerifyFindProperty("_gradient");
			_propGradientShape = VerifyFindProperty("_gradientShape");
			_propDiagonalFlip = VerifyFindProperty("_diagonalFlip");
			_propGradientCenterX = VerifyFindProperty("_gradientCenterX");
			_propGradientCenterY = VerifyFindProperty("_gradientCenterY");
			_propGradientRadius = VerifyFindProperty("_gradientRadius");
			_propUseSquareAspectRatio = VerifyFindProperty("_useSquareAspectRatio");
			_propFillSpace = VerifyFindProperty("_fillSpace");
			_propGradientScale = VerifyFindProperty("_gradientScale");
			_propGradientScaleCenter = VerifyFindProperty("_gradientScaleCenter");
			_propGradientOffset = VerifyFindProperty("_gradientOffset");
			_propScrollDeltaTime = VerifyFindProperty("_scrollDeltaTime");
			_propScrollSpeed = VerifyFindProperty("_scrollSpeed");
			_propGradientLinearAngle = VerifyFindProperty("_gradientLinearAngle");
			_propGradientWrap = VerifyFindProperty("_gradientWrap");
			_propGradientLerp = VerifyFindProperty("_gradientLerp");
			_propGradientColorSpace = VerifyFindProperty("_gradientColorSpace");
			_propGradientDither = VerifyFindProperty("_gradientDither");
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
			var fill = this.target as FillGradientFilter;

			if (OnInspectorGUI_Check(filter))
			{
				return;
			}

			{
				GUILayout.Label(Content_Shape, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				EnumWithButtons(_propGradientShape, Content_Shape);
				if ((GradientShape)_propGradientShape.enumValueIndex == GradientShape.Diagonal)
				{
					UIFXLocalization.PropertyField(_propDiagonalFlip);
				}
				if ((GradientShape)_propGradientShape.enumValueIndex == GradientShape.Linear)
				{
					UIFXLocalization.PropertyField(_propGradientLinearAngle, Content_Angle);
				}
				else if ((GradientShape)_propGradientShape.enumValueIndex == GradientShape.Radial ||
						(GradientShape)_propGradientShape.enumValueIndex == GradientShape.Conic)
				{
					UIFXLocalization.PropertyField(_propGradientCenterX, Content_CenterX);
					UIFXLocalization.PropertyField(_propGradientCenterY, Content_CenterY);
				}
				if ((GradientShape)_propGradientShape.enumValueIndex == GradientShape.Radial)
				{
					UIFXLocalization.PropertyField(_propGradientRadius, Content_Radius);
					UIFXLocalization.PropertyField(_propUseSquareAspectRatio);
				}
				EditorGUI.indentLevel--;
			}

			{
				GUILayout.Label(Content_Gradient, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				UIFXLocalization.PropertyField(_propGradient);
				EditorGUILayout.BeginHorizontal();
				EditorGUILayout.PrefixLabel(Content_SpaceCharacter);
				if (GUILayout.Button(Content_Reverse))
				{
					var g = GetGradient(_propGradient);
					GradientUtils.Reverse(g);
					SetGradient(_propGradient, g);
				}
				EditorGUILayout.EndHorizontal();
				EnumAsToolbar(_propGradientLerp, Content_ColorLerp);
				EditorGUI.BeginDisabledGroup((GradientLerp)_propGradientLerp.enumValueIndex == GradientLerp.Step);
				EnumAsToolbar(_propGradientColorSpace, Content_ColorSpace);
				EditorGUI.EndDisabledGroup();
				EnumAsToolbar(_propGradientWrap, Content_Wrap);
				UIFXLocalization.PropertyField(_propGradientDither, Content_Dither);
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
				EditorGUI.indentLevel--;
			}
			{
				GUILayout.Label(Content_Transform, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				UIFXLocalization.PropertyField(_propGradientScale, Content_Scale);
				UIFXLocalization.PropertyField(_propGradientScaleCenter, Content_ScaleCenter);
				UIFXLocalization.PropertyField(_propGradientOffset, Content_Offset);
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
									var fillInstance = obj as FillGradientFilter;
									fillInstance.IsPreviewScroll = false;
									fillInstance.ResetScroll();
								}
							}
							else
							{
								foreach (var obj in this.targets)
								{
									var fillInstance = obj as FillGradientFilter;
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
