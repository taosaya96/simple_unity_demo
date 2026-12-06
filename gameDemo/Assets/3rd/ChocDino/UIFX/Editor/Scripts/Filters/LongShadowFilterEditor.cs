//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(LongShadowFilter), true)]
	[CanEditMultipleObjects]
	internal class LongShadowFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo = 
				new AboutInfo(s_aboutHelp, "UIFX - Long Shadow Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/long-shadow-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo } );

		private static readonly GUIContent Content_LongShadow = UIFXLocalization.Content("Long Shadow");
		private static readonly GUIContent Content_Distance = UIFXLocalization.Content("Distance");

		private SerializedProperty _propMethod;
		private SerializedProperty _propAngle;
		private SerializedProperty _propDistance;
		private SerializedProperty _propStepSize;
		private SerializedProperty _propColor1;
		private SerializedProperty _propUseBackColor;
		private SerializedProperty _propColor2;
		private SerializedProperty _propPivot;
		private SerializedProperty _propSourceAlpha;
		private SerializedProperty _propCompositeMode;
		private SerializedProperty _propStrength;
		private SerializedProperty _propRenderSpace;
		private SerializedProperty _propExpand;

		protected override void OnEnable()
		{
			_propMethod = VerifyFindProperty("_method");
			_propSourceAlpha = VerifyFindProperty("_sourceAlpha");
			_propAngle = VerifyFindProperty("_angle");
			_propDistance = VerifyFindProperty("_distance");
			_propStepSize = VerifyFindProperty("_stepSize");
			_propColor1 = VerifyFindProperty("_colorFront");
			_propUseBackColor = VerifyFindProperty("_useBackColor");
			_propColor2 = VerifyFindProperty("_colorBack");
			_propPivot = VerifyFindProperty("_pivot");
			_propCompositeMode = VerifyFindProperty("_compositeMode");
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

			GUILayout.Label(Content_Distance, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			EnumAsToolbar(_propMethod);
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_LongShadow, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;

			UIFXLocalization.PropertyField(_propAngle);
			UIFXLocalization.PropertyField(_propDistance);
			if (_propMethod.enumValueIndex == (int)LongShadowMethod.Normal)
			{
				UIFXLocalization.PropertyField(_propStepSize);
			}

			UIFXLocalization.PropertyField(_propColor1);
			UIFXLocalization.PropertyField(_propUseBackColor);
			if (_propUseBackColor.boolValue)
			{
				EditorGUI.indentLevel++;
				UIFXLocalization.PropertyField(_propColor2);
				EditorGUI.indentLevel--;
			}
			UIFXLocalization.PropertyField(_propPivot);
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Apply, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			UIFXLocalization.PropertyField(_propSourceAlpha);
			EnumAsToolbar(_propCompositeMode);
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
