//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(EdgeLightingFilter), true)]
	[CanEditMultipleObjects]
	internal class EdgeLightingFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo = 
				new AboutInfo(s_aboutHelp, "UIFX - Edge Lighting Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/drop-shadow-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo } );

		private static readonly GUIContent Content_Light = UIFXLocalization.Content("Light");
		private static readonly GUIContent Content_Blur = UIFXLocalization.Content("Blur");
		private static readonly GUIContent Content_Shadow = UIFXLocalization.Content("Shadow");
		private static readonly GUIContent Content_Enabled = UIFXLocalization.Content("Enabled");
		private static readonly GUIContent Content_InnerShadow = UIFXLocalization.Content("Inner Shadow");
		private static readonly GUIContent Content_DropShadow = UIFXLocalization.Content("Drop Shadow");
		private static readonly GUIContent Content_Distance = UIFXLocalization.Content("Distance");

		private SerializedProperty _propBlur;
		private SerializedProperty _propAngle;
		private SerializedProperty _propDistance;
		private SerializedProperty _propLightColor;

		private SerializedProperty _propShadowEnabled;
		private SerializedProperty _propShadowColor;
		private SerializedProperty _propDropShadowEnabled;
		private SerializedProperty _propShadowBlur;
		private SerializedProperty _propShadowDistance;
		private SerializedProperty _propStrength;
		private SerializedProperty _propRenderSpace;
		private SerializedProperty _propExpand;

		protected override void OnEnable()
		{
			_propBlur = VerifyFindProperty("_blur");
			_propAngle = VerifyFindProperty("_angle");
			_propDistance = VerifyFindProperty("_distance");
			_propLightColor = VerifyFindProperty("_lightColor");
			_propShadowEnabled = VerifyFindProperty("_innerShadowEnabled");
			_propShadowColor = VerifyFindProperty("_shadowColor");
			_propDropShadowEnabled = VerifyFindProperty("_dropShadowEnabled");
			_propShadowBlur = VerifyFindProperty("_dropShadowBlur");
			_propShadowDistance = VerifyFindProperty("_dropShadowDistance");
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

			GUILayout.Label(Content_Light, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			UIFXLocalization.PropertyField(_propAngle);
			UIFXLocalization.PropertyField(_propDistance);
			UIFXLocalization.PropertyField(_propBlur);
			UIFXLocalization.PropertyField(_propLightColor, Content_Color);
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Shadow, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			UIFXLocalization.PropertyField(_propShadowColor, Content_Color);
			UIFXLocalization.PropertyField(_propShadowEnabled, Content_InnerShadow);
			UIFXLocalization.PropertyField(_propDropShadowEnabled, Content_DropShadow);
			if (_propDropShadowEnabled.boolValue)
			{
				EditorGUI.indentLevel++;
				UIFXLocalization.PropertyField(_propShadowDistance, Content_Distance);
				UIFXLocalization.PropertyField(_propShadowBlur, Content_Blur);
				EditorGUI.indentLevel--;
			}
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Apply, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			EnumAsToolbarCompact(_propRenderSpace);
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
