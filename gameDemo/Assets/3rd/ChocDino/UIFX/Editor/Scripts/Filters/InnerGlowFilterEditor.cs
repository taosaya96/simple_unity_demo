//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(InnerGlowFilter), true)]
	[CanEditMultipleObjects]
	internal class InnerGlowFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo =
				new AboutInfo(s_aboutHelp, "UIFX - Inner GLow Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								//new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/fill-color-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo });

#if UIFX_BETA

		private static readonly GUIContent Content_Glow = UIFXLocalization.Content("Glow");
		private static readonly GUIContent Content_Mode = UIFXLocalization.Content("Mode");
		private static readonly GUIContent Content_Contour = UIFXLocalization.Content("Contour");

		private SerializedProperty _propDownsample;
		private SerializedProperty _propSize;
		private SerializedProperty _propChoke;
		private SerializedProperty _propNoise;
		private SerializedProperty _propOpacity;
		private SerializedProperty _propFillMode;
		private SerializedProperty _propContourCurve;
		private SerializedProperty _propGradientTexture;
		private SerializedProperty _propColor;
		private SerializedProperty _propGradient;
		private SerializedProperty _propStrength;
		private SerializedProperty _propRenderSpace;

		protected override void OnEnable()
		{
			_propDownsample = VerifyFindProperty("_downSample");
			_propSize = VerifyFindProperty("_size");
			_propChoke = VerifyFindProperty("_choke");
			_propNoise = VerifyFindProperty("_noise");
			_propOpacity = VerifyFindProperty("_opacity");
			_propFillMode = VerifyFindProperty("_fillMode");
			_propContourCurve = VerifyFindProperty("_contourCurve");
			_propGradientTexture = VerifyFindProperty("_gradientTexture");
			_propColor = VerifyFindProperty("_color");
			_propGradient = VerifyFindProperty("_gradient");
			_propStrength = VerifyFindProperty("_strength");
			_propRenderSpace = VerifyFindProperty("_renderSpace");
			base.OnEnable();
		}

		public override void OnInspectorGUI()
		{
			s_aboutToolbar.OnGUI();

			serializedObject.Update();

			var filter = this.target as FilterBase;

			if (OnInspectorGUI_Check(filter))
			{
				return;
			}
		
			{
				GUILayout.Label(Content_Glow, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				UIFXLocalization.PropertyField(_propSize);
				UIFXLocalization.PropertyField(_propChoke);
				UIFXLocalization.PropertyField(_propContourCurve, Content_Contour);
				EnumAsToolbar(_propDownsample);
				EditorGUI.indentLevel--;
			}
			{
				GUILayout.Label(Content_Fill, EditorStyles.boldLabel);
				EditorGUI.indentLevel++;
				UIFXLocalization.PropertyField(_propFillMode, Content_Mode);
				switch ((InnerGlowFillMode) _propFillMode.enumValueIndex)
				{
					case InnerGlowFillMode.Color:
					UIFXLocalization.PropertyField(_propColor);
					break;
					case InnerGlowFillMode.Gradient:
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
					break;
					case InnerGlowFillMode.GradientTexture:
					UIFXLocalization.PropertyField(_propGradientTexture);
					break;
				}
				UIFXLocalization.PropertyField(_propNoise);
				UIFXLocalization.PropertyField(_propOpacity);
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

			FilterBaseEditor.OnInspectorGUI_Debug(this.target as FilterBase);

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
