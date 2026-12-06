//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(BlurDirectionalFilter), true)]
	[CanEditMultipleObjects]
	internal class BlurDirectionalFilterEditor : FilterBaseEditor
	{
		internal static readonly AboutInfo s_aboutInfo =
				new AboutInfo(s_aboutHelp, "UIFX - Blur Directional Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/blur-directional-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo } );

		private static readonly GUIContent Content_FadeCurve = UIFXLocalization.Content("Fade Curve");
		private static readonly GUIContent Content_Blur = UIFXLocalization.Content("Blur");
		private static readonly GUIContent Content_Angle = UIFXLocalization.Content("Angle");
		private static readonly GUIContent Content_Length = UIFXLocalization.Content("Length");
		private static readonly GUIContent Content_Power = UIFXLocalization.Content("Power");
		private static readonly GUIContent Content_Intensity = UIFXLocalization.Content("Intensity");

		private SerializedProperty _propAngle;
		private SerializedProperty _propLength;
		private SerializedProperty _propSide;
		private SerializedProperty _propWeights;
		private SerializedProperty _propWeightsPower;
		private SerializedProperty _propDither;
		private SerializedProperty _propApplyAlphaCurve;
		private SerializedProperty _propAlphaCurve;
		private SerializedProperty _propTintColor;
		private SerializedProperty _propPower;
		private SerializedProperty _propIntensity;
		private SerializedProperty _propBlend;
		private SerializedProperty _propStrength;
		private SerializedProperty _propRenderSpace;
		private SerializedProperty _propExpand;

		protected override void OnEnable()
		{
			_propAngle = VerifyFindProperty("_angle");
			_propLength = VerifyFindProperty("_length");
			_propSide = VerifyFindProperty("_side");
			_propWeights = VerifyFindProperty("_weights");
			_propWeightsPower = VerifyFindProperty("_weightsPower");
			_propDither = VerifyFindProperty("_dither");
			_propApplyAlphaCurve = VerifyFindProperty("_applyAlphaCurve");
			_propAlphaCurve = VerifyFindProperty("_alphaCurve");
			_propTintColor = VerifyFindProperty("_tintColor");
			_propPower = VerifyFindProperty("_power");
			_propIntensity = VerifyFindProperty("_intensity");
			_propBlend = VerifyFindProperty("_blend");
			_propStrength = VerifyFindProperty("_strength");
			_propRenderSpace = VerifyFindProperty("_renderSpace");
			_propExpand = VerifyFindProperty("_expand");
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

			GUILayout.Label(Content_Blur, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			PropertyReset_Slider(_propAngle, Content_Angle, 0f, 360f, 135f);
			PropertyReset_Slider(_propLength, Content_Length, -512f, 512f, 64f);
			EnumAsToolbarCompact(_propSide);
			EnumAsToolbarCompact(_propWeights);
			if (_propWeights.enumValueIndex == (int)BlurDirectionalWeighting.Falloff)
			{
				EditorGUI.indentLevel++;
				UIFXLocalization.PropertyField(_propWeightsPower);
				EditorGUI.indentLevel--;
			}
			UIFXLocalization.PropertyField(_propDither);
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Apply, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			UIFXLocalization.PropertyField(_propApplyAlphaCurve, Content_FadeCurve);
			if (_propApplyAlphaCurve.boolValue)
			{
				EditorGUI.indentLevel++;
				UIFXLocalization.PropertyField(_propAlphaCurve);
				// Show a warning if curve key values of out of sensible range.
				// NOTE: We have to detect whether the curve window has focus currently, otherwise if the HelpBox() appears
				// while dragging curve keys, it can cause the keys to not update.
				if (!EditorHelper.IsEditingCurve())
				{
					if (_propAlphaCurve.animationCurveValue != null && _propAlphaCurve.animationCurveValue.HasOutOfRangeValues(0f, 1f, 0f, 1f))
					{
						EditorGUILayout.HelpBox("Some curve points are outside of the range [0..1]. This might be fine, or could lead to unexpected results.", MessageType.Warning, true);
					}
				}
				EditorGUI.indentLevel--;
			}
			UIFXLocalization.PropertyField(_propTintColor);
			EditorGUI.indentLevel++;
			PropertyReset_Slider(_propPower, Content_Power, 0f, 4f, 1f);
			PropertyReset_Slider(_propIntensity, Content_Intensity, 0f, 8f, 1f);
			EditorGUI.indentLevel--;
			EnumAsToolbar(_propBlend);
			DrawFilterRenderSpaceControl(_propRenderSpace);
			EnumAsToolbarCompact(_propExpand);
			DrawStrengthProperty(_propStrength);
			EditorGUI.indentLevel--;

			if (OnInspectorGUI_Baking(filter))
			{
				return;
			}

			FilterBaseEditor.OnInspectorGUI_Debug(filter);

			serializedObject.ApplyModifiedProperties();
		}
	}
}
