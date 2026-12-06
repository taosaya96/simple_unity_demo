//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(GlowFilter), true)]
	[CanEditMultipleObjects]
	internal class GlowFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo = 
				new AboutInfo(s_aboutHelp, "UIFX - Glow Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/glow-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo } );

		private static readonly GUIContent Content_CustomInside = UIFXLocalization.Content("Custom Inside");
		private static readonly GUIContent Content_AlphaThreshold = UIFXLocalization.Content("Alpha Threshold");
		private static readonly GUIContent Content_Min = UIFXLocalization.Content("Min");
		private static readonly GUIContent Content_Max = UIFXLocalization.Content("Max");
		private static readonly GUIContent Content_Shape = UIFXLocalization.Content("Shape");
		private static readonly GUIContent Content_Falloff = UIFXLocalization.Content("Falloff");
		private static readonly GUIContent Content_Distance = UIFXLocalization.Content("Distance");
		private static readonly GUIContent Content_Mode = UIFXLocalization.Content("Mode");
		private static readonly GUIContent Content_Curve = UIFXLocalization.Content("Curve");
		private static readonly GUIContent Content_Energy = UIFXLocalization.Content("Energy");
		private static readonly GUIContent Content_Power = UIFXLocalization.Content("Power");
		private static readonly GUIContent Content_Gamma = UIFXLocalization.Content("Gamma");
		private static readonly GUIContent Content_Offset = UIFXLocalization.Content("Offset");

		private SerializedProperty _propAlphaMin;
		private SerializedProperty _propAlphaMax;
		private SerializedProperty _propEdgeSide;
		private SerializedProperty _propDistanceShape;
		private SerializedProperty _propMaxDistance;
		private SerializedProperty _propReuseDistanceMap;
		private SerializedProperty _propFalloffMode;
		private SerializedProperty _propExpFalloffEnergy;
		private SerializedProperty _propExpFalloffPower;
		private SerializedProperty _propExpFalloffOffset;
		private SerializedProperty _propExpCustomInside;
		private SerializedProperty _propExpInsideFalloffEnergy;
		private SerializedProperty _propExpInsideFalloffPower;
		private SerializedProperty _propFalloffCurve;
		private SerializedProperty _propFalloffCurveGamma;
		private SerializedProperty _propFillMode;
		private SerializedProperty _propColor;
		private SerializedProperty _propGradient;
		private SerializedProperty _propGradientTexture;
		private SerializedProperty _propGradientOffset;
		private SerializedProperty _propGradientGamma;
		private SerializedProperty _propGradientReverse;
		private SerializedProperty _propBlur;
		private SerializedProperty _propSourceAlpha;
		private SerializedProperty _propAdditive;
		private SerializedProperty _propNoiseScale;
		private SerializedProperty _propStrength;
		private SerializedProperty _propRenderSpace;
		private SerializedProperty _propExpand;

		protected override void OnEnable()
		{
			_propAlphaMin = VerifyFindProperty("_alphaMin");
			_propAlphaMax = VerifyFindProperty("_alphaMax");

			_propDistanceShape = VerifyFindProperty("_distanceShape");
			_propMaxDistance = VerifyFindProperty("_maxDistance");
			_propEdgeSide = VerifyFindProperty("_edgeSide");
			_propBlur = VerifyFindProperty("_blur");
			_propReuseDistanceMap = VerifyFindProperty("_reuseDistanceMap");

			_propFalloffMode = VerifyFindProperty("_falloffMode");
			_propExpFalloffEnergy = VerifyFindProperty("_expFalloffEnergy");
			_propExpFalloffPower = VerifyFindProperty("_expFalloffPower");
			_propExpCustomInside = VerifyFindProperty("_expCustomInside");
			_propExpInsideFalloffEnergy = VerifyFindProperty("_expInsideFalloffEnergy");
			_propExpInsideFalloffPower = VerifyFindProperty("_expInsideFalloffPower");
			_propExpFalloffOffset = VerifyFindProperty("_expFalloffOffset");
			_propFalloffCurve = VerifyFindProperty("_falloffCurve");
			_propFalloffCurveGamma = VerifyFindProperty("_falloffCurveGamma");

			_propFillMode = VerifyFindProperty("_fillMode");
			_propColor = VerifyFindProperty("_color");
			_propGradient = VerifyFindProperty("_gradient");
			_propGradientTexture = VerifyFindProperty("_gradientTexture");
			_propGradientOffset = VerifyFindProperty("_gradientOffset");
			_propGradientGamma = VerifyFindProperty("_gradientGamma");
			_propGradientReverse = VerifyFindProperty("_gradientReverse");

			_propAdditive = VerifyFindProperty("_additive");
			_propNoiseScale = VerifyFindProperty("_noiseScale");
			_propSourceAlpha = VerifyFindProperty("_sourceAlpha");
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

			GUILayout.Label(Content_AlphaThreshold, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			UIFXLocalization.PropertyField(_propAlphaMin, Content_Min);
			UIFXLocalization.PropertyField(_propAlphaMax, Content_Max);
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Distance, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			EnumAsToolbar(_propEdgeSide);
			EnumAsToolbar(_propDistanceShape, Content_Shape);
			UIFXLocalization.PropertyField(_propMaxDistance);
			UIFXLocalization.PropertyField(_propBlur);
			UIFXLocalization.PropertyField(_propReuseDistanceMap);
			if (_propReuseDistanceMap.boolValue && _propRenderSpace.enumValueIndex == (int)FilterRenderSpace.Screen)
			{
				EditorGUILayout.HelpBox("If you are changing the transform of this object, it will not update correctly because Render Space is set to Screen. If you aren't doing any transforms then you can ignore this message, otherwise consider disabling it or changing the Render Space property to Canvas.", MessageType.Warning, true);
			}
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Falloff, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			EnumAsToolbarCompact(_propFalloffMode, Content_Mode);
			if (_propFalloffMode.enumValueIndex == (int)GlowFalloffMode.Exponential)
			{
				UIFXLocalization.PropertyField(_propExpFalloffEnergy, Content_Energy);
				UIFXLocalization.PropertyField(_propExpFalloffPower, Content_Power);
				UIFXLocalization.PropertyField(_propExpFalloffOffset, Content_Offset);
				if (_propEdgeSide.enumValueIndex == (int)EdgeSide.Both)
				{
					UIFXLocalization.PropertyField(_propExpCustomInside, Content_CustomInside);
					if (_propExpCustomInside.boolValue)
					{
						UIFXLocalization.PropertyField(_propExpInsideFalloffEnergy, Content_Energy);
						UIFXLocalization.PropertyField(_propExpInsideFalloffPower, Content_Power);
					}
				}
			}
			else
			{
				UIFXLocalization.PropertyField(_propFalloffCurve, Content_Curve);
				// Show a warning if curve key values of out of sensible range.
				// NOTE: We have to detect whether the curve window has focus currently, otherwise if the HelpBox() appears
				// while dragging curve keys, it can cause the keys to not update.
				if (!EditorHelper.IsEditingCurve())
				{
					if (_propFalloffCurve.animationCurveValue.HasOutOfRangeValues(0f, 1f, 0f))
					{
						EditorGUILayout.HelpBox("Some curve points are outside of the range [0..1]. This might be fine, or could lead to unexpected results.", MessageType.Warning, true);
					}
				}
				UIFXLocalization.PropertyField(_propFalloffCurveGamma, Content_Gamma);
			}
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Fill, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			EnumAsToolbar(_propFillMode, Content_Mode);
			if (_propFillMode.enumValueIndex == (int)GlowFillMode.Color)
			{
				UIFXLocalization.PropertyField(_propColor);
			}
			if (_propFillMode.enumValueIndex == (int)GlowFillMode.Texture)
			{
				UIFXLocalization.PropertyField(_propGradientTexture, Content_Texture);
				UIFXLocalization.PropertyField(_propGradientOffset, Content_Offset);
				UIFXLocalization.PropertyField(_propGradientGamma, Content_Gamma);
				UIFXLocalization.PropertyField(_propGradientReverse, Content_Reverse);
			}
			else if (_propFillMode.enumValueIndex == (int)GlowFillMode.Gradient)
			{
				UIFXLocalization.PropertyField(_propGradient);
				UIFXLocalization.PropertyField(_propGradientOffset, Content_Offset);
				UIFXLocalization.PropertyField(_propGradientGamma, Content_Gamma);
				UIFXLocalization.PropertyField(_propGradientReverse, Content_Reverse);
			}
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Apply, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			UIFXLocalization.PropertyField(_propNoiseScale);
			UIFXLocalization.PropertyField(_propAdditive);
			UIFXLocalization.PropertyField(_propSourceAlpha);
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
