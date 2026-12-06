//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(SoftShadowFilter), true)]
	[CanEditMultipleObjects]
	internal class SoftShadowFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo =
				new AboutInfo(s_aboutHelp, "UIFX - Soft Shadow Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								//new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/long-shadow-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo });

#if UIFX_BETA

		private static readonly GUIContent Content_SoftShadow = UIFXLocalization.Content("Soft Shadow");

		private SerializedProperty _propAngle;
		private SerializedProperty _propDistance;
		private SerializedProperty _propSpread;
		private SerializedProperty _propSoftness;
		private SerializedProperty _propPower;
		private SerializedProperty _propColor;
		private SerializedProperty _propStrength;
		private SerializedProperty _propRenderSpace;
		private SerializedProperty _propExpand;

		protected override void OnEnable()
		{
			_propAngle = VerifyFindProperty("_angle");
			_propDistance = VerifyFindProperty("_distance");
			_propSpread = VerifyFindProperty("_spread");
			_propSoftness = VerifyFindProperty("_softness");
			_propPower = VerifyFindProperty("_power");
			_propColor = VerifyFindProperty("_color");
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

			GUILayout.Label(Content_SoftShadow, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			UIFXLocalization.PropertyField(_propAngle);
			UIFXLocalization.PropertyField(_propDistance);
			UIFXLocalization.PropertyField(_propSpread);
			UIFXLocalization.PropertyField(_propSoftness);
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Color, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			UIFXLocalization.PropertyField(_propPower);
			UIFXLocalization.PropertyField(_propColor);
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
#else
		public override void OnInspectorGUI()
		{
			s_aboutToolbar.OnGUI();
			ShowBetaMessage();
		}
#endif
	}
}
