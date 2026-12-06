//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(DoomMeltFilter), true)]
	[CanEditMultipleObjects]
	internal class DoomMeltFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo =
				new AboutInfo(s_aboutHelp, "UIFX - Doom Melt Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/doom-melt-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo } );

#if UIFX_BETA

		private static readonly GUIContent Content_Setup = UIFXLocalization.Content("Setup");
		private static readonly GUIContent Content_Time = UIFXLocalization.Content("Time");

		private SerializedProperty _propRandomSeed;
		private SerializedProperty _propColumnWidth;
		private SerializedProperty _propStepSize;
		private SerializedProperty _propTime;
		private SerializedProperty _propStrength;
		private SerializedProperty _propRenderSpace;

		protected override void OnEnable()
		{
			_propRandomSeed = VerifyFindProperty("_randomSeed");
			_propColumnWidth = VerifyFindProperty("_columnWidth");
			_propStepSize = VerifyFindProperty("_stepSize");
			_propTime = VerifyFindProperty("_time");

			_propStrength  = VerifyFindProperty("_strength");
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

			GUILayout.Label(Content_Setup, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			UIFXLocalization.PropertyField(_propRandomSeed);
			UIFXLocalization.PropertyField(_propColumnWidth);
			UIFXLocalization.PropertyField(_propStepSize);
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Time, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			UIFXLocalization.PropertyField(_propTime);
			EditorGUI.indentLevel--;

			GUILayout.Label(Content_Apply, EditorStyles.boldLabel);
			EditorGUI.indentLevel++;
			DrawFilterRenderSpaceControl(_propRenderSpace);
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
