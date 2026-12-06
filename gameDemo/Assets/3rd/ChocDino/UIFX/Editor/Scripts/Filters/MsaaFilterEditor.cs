//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(MSAAFilter), true)]
	[CanEditMultipleObjects]
	internal class MSAAFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo =
				new AboutInfo(s_aboutHelp, "UIFX - MSAA Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/msaa-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo });

		private static readonly GUIContent Content_MSAALevel = UIFXLocalization.Content("MSAA Level");

		private SerializedProperty _propMsaaLevel;
		private SerializedProperty _propRenderSpace;

		protected override void OnEnable()
		{
			_propMsaaLevel = VerifyFindProperty("_msaaLevel");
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

			EnumAsToolbar(_propMsaaLevel, Content_MSAALevel);
			EnumAsToolbarCompact(_propRenderSpace);

			if (OnInspectorGUI_Baking(filter))
			{
				return;
			}

			FilterBaseEditor.OnInspectorGUI_Debug(filter);

			serializedObject.ApplyModifiedProperties();
		}
	}
}
