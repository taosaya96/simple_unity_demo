//--------------------------------------------------------------------------//
// Copyright 2023-2025 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEditor;

namespace ChocDino.UIFX.Editor
{
	[CustomEditor(typeof(CompositeLayerChild), true)]
	[CanEditMultipleObjects]
	internal class CompositeLayerChildEditor : BaseEditor
	{
		private static readonly AboutInfo s_aboutInfo = 
				new AboutInfo(s_aboutHelp, "UIFX - Composite Layer Child\n© Chocolate Dinosaur Ltd", "uifx-icon")
				{
					sections = new AboutSection[]
					{
						new AboutSection("Asset Guides")
						{
							buttons = new AboutButton[]
							{
								new AboutButton("Components Reference", "https://www.chocdino.com/products/uifx/components/sources/composite-layer/"),
							}
						},
						s_sectionReviewBundles,
						s_sectionSupport,
					}
				};

		private static readonly AboutToolbar s_aboutToolbar = new AboutToolbar(new AboutInfo[] { s_upgradeFromStarterBundle, s_upgradeFromIndieBundle, s_aboutInfo } );

		private SerializedProperty _propCompositeLayer;

		void OnEnable()
		{
			_propCompositeLayer = VerifyFindProperty("_compositeParentGo");
		}

		public override void OnInspectorGUI()
		{
			s_aboutToolbar.OnGUI();

			GUI.enabled = false;
			UIFXLocalization.PropertyField(_propCompositeLayer);
			GUI.enabled = true;

			foreach (CompositeLayerChild compositeLayerChild in this.targets)
			{
				if (!CompositeLayerChild.IsLastUIComponentOnGameObject(compositeLayerChild))
				{
					EditorGUILayout.HelpBox(string.Format("This component must be the last UI component on the GameObject '{0}', otherwise incorrect rendering will occur. Please change component ordering to fix this.", compositeLayerChild.gameObject.name), MessageType.Error, true);
					break;
				}
			}
		}
	}
}
