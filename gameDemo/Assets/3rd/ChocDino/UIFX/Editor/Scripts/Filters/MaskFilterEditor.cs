//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(MaskFilter), true)]
	[CanEditMultipleObjects]
	internal class MaskFilterEditor : FilterBaseEditor
	{
		private static readonly AboutInfo s_aboutInfo = 
				new AboutInfo(s_aboutHelp, "UIFX - Mask Filter\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/filters/mask-filter/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo } );

		private SerializedProperty _propMask;
		private SerializedProperty _propInvertMask;
		private SerializedProperty _propStrength;

		protected override void OnEnable()
		{
			_propMask = VerifyFindProperty("_mask");
			_propInvertMask = VerifyFindProperty("_invertMask");
			_propStrength = VerifyFindProperty("_strength");
			base.OnEnable();
		}

		public override void OnInspectorGUI()
		{
			s_aboutToolbar.OnGUI();

			serializedObject.Update();

			UIFXLocalization.PropertyField(_propMask);
			UIFXLocalization.PropertyField(_propInvertMask);
			DrawStrengthProperty(_propStrength);

			serializedObject.ApplyModifiedProperties();
		}
	}
}
