//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.EventSystems;

namespace ChocDino.UIFX
{
	/// <summary>
	/// </summary>
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(CanvasRenderer))]
	[HelpURL("https://www.chocdino.com/products/unity-assets/")]
	[AddComponentMenu(FilterBase.AddComponentsSourcesPath + "UIFX - Composite Layer", 150)]
	public partial class CompositeLayer : MaskableGraphic, ICompositeParent, IMaterialModifier//, IMeshModifier,
	{
		[SerializeField] Transform _overrideRoot = null;
		[SerializeField] Graphic[] _childGraphics = null;

		private static List<Graphic> _scratchGraphicList = new List<Graphic>(16);
		private static List<Graphic> _scratchAddedGraphics = new List<Graphic>(16);
		private Transform _childRoot;
		private List<ICompositeChild> _childList = new List<ICompositeChild>(8);

		internal List<ICompositeChild> ChildList { get => _childList; }

		public Transform Root { get => _overrideRoot; set { SetRoot(value, false); } }

		public override Texture mainTexture => _composite.GetTexture();

		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterUsedShaders()
		{
			ShaderUsageRegistry.Register(nameof(CompositeLayer), "Composite Layer", ShaderUsageCategory.Sources, new[]
			{
				DefaultBlendShaderPath
			});
		}
		#endif
		
		private Transform GetOverrideRoot()
		{
			if (_overrideRoot != null)
			{
				return _overrideRoot;
			}
			return this.transform;
		}

		private void SetRoot(Transform newRoot, bool delayDestroy)
		{
			if (newRoot == null)
			{
				newRoot = this.transform;
			}
			if (newRoot != _childRoot)
			{
				ChangeRoot(newRoot, delayDestroy);
			}
		}

		private void ChangeRoot(Transform root, bool delayDestroy)
		{
			Debug.Assert(root != null);
			Debug.Assert(root != _childRoot);

			// First remove the previous children from this layer
			if (_childRoot != null && _childList != null)
			{
				foreach (var child in _childList)
				{
					child.SetCompositeParent(null);
					RemoveCompositeChild(child, delayDestroy);
				}
			}

			if (root != this.transform)
			{
				_overrideRoot = root;
			}

			BuildChildList();
		}

		public void BuildChildList()
		{
			_childRoot = GetOverrideRoot();
			_childRoot.GetComponentsInChildren<Graphic>(true, _scratchGraphicList);

			// If any previous children are no longer children then remove them.
			if (_childGraphics != null && _childGraphics.Length == _childList.Count)
			{
				for (int i = 0; i < _childGraphics.Length; i++)
				{
					// This graphic has been removed
					if (!_scratchGraphicList.Contains(_childGraphics[i]))
					{
						RemoveCompositeChild(_childList[i], false);
						_childList[i] = null;
					}
				}
			}
		
			_childList.Clear();
			_scratchAddedGraphics.Clear();
			foreach (Graphic graphic in _scratchGraphicList)
			{
				// Skip components that are on this gameObject
				if (graphic.gameObject != this.gameObject)
				{
					if (AddChildToLayer(graphic))
					{
						_scratchAddedGraphics.Add(graphic);
					}
				}
			}

			int childCount = _childList.Count;
			if (_childGraphics == null || _childGraphics.Length != childCount)
			{
				_childGraphics = new Graphic[childCount];
			}

			for (int i = 0; i < childCount; i++)
			{
				_childGraphics[i] = _scratchAddedGraphics[i];
			}
		}

#if UIFX_TMPRO
		private static readonly string TextMeshProGraphicTypeName = "TMPro.TextMeshProUGUI";
		private static readonly string TextMeshProSubMeshTypeName = "TMPro.TMP_SubMeshUI";
		private static readonly string FilterStackTextMeshProFullTypeName = "ChocDino.UIFX.FilterStackTextMeshPro, ChocDino.UIFX.TMP";
		private static readonly System.Type s_filterStackTextMeshProType = System.Type.GetType(FilterStackTextMeshProFullTypeName, false);
		private static System.Type _cachedTMProType;
		private static bool _hasLookedUpTMPType;

		private static bool IsTMProOrSubclass(object obj)
		{
			if (obj == null) return false;

			// Look up the type exactly once across all loaded assemblies
			if (!_hasLookedUpTMPType)
			{
				#if UNITY_6000_4_OR_NEWER
				var allAssemblies = UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies();
				#else
				var allAssemblies = System.AppDomain.CurrentDomain.GetAssemblies();
				#endif
				foreach (var assembly in allAssemblies)
				{
					_cachedTMProType = assembly.GetType(TextMeshProGraphicTypeName);
					if (_cachedTMProType != null) break;
				}
				_hasLookedUpTMPType = true;
			}

			// If TMPro isn't in the project, safely skip
			if (_cachedTMProType == null) return false;

			// Blazing fast type check that supports all derived classes
			return _cachedTMProType.IsAssignableFrom(obj.GetType());
		}
#endif

		private bool AddChildToLayer(Graphic graphic)
		{
			var child = graphic.gameObject.GetComponent<ICompositeChild>();
			if (child == null)
			{
#if UIFX_TMPRO
				if (IsTMProOrSubclass(graphic))
				{
					if (s_filterStackTextMeshProType != null)
					{
						child = graphic.gameObject.AddComponent(s_filterStackTextMeshProType) as ICompositeChild;
					}
				}
				// Skip TMP submeshes
				else if (graphic.GetType().FullName.StartsWith(TextMeshProSubMeshTypeName, System.StringComparison.Ordinal))
				{
					return false;
				}
#endif
				if (child == null)
				{
					child = graphic.gameObject.AddComponent<CompositeLayerChild>();
				}
			}

			// If it already has a parent and it's not this, then if that parent is enabled and has a higher depth then don't assign this
			bool isExistingParentDominant = false;
			var existingParent = child.GetCompositeParent();
			if (existingParent != null)
			{
				var existingLayer = existingParent as CompositeLayer;
				if (existingLayer.isActiveAndEnabled && existingLayer.canvasRenderer.absoluteDepth > this.canvasRenderer.absoluteDepth)
				{
					isExistingParentDominant = true;
				}
			}

			if (!isExistingParentDominant)
			{
				child.SetCompositeParent(this);
				_childList.Add(child);
				return true;
			}
			return false;
		}

		protected override void Awake()
		{
			this.useLegacyMeshGeneration = false;
			base.Awake();
		}

		void CreateDisplayMaterial()
		{
			if (_displayMaterial == null)
			{
				string shaderPath = DefaultBlendShaderPath;
				if (!string.IsNullOrEmpty(shaderPath))
				{
					var shader = Shader.Find(shaderPath);
					if (shader)
					{
						_displayMaterial = new Material(shader);
						_displayMaterial.hideFlags = HideFlags.DontSave;
						_displayMaterial.SetDebugName("Filter-DisplayMaterial");
						Debug.Assert(_displayMaterial != null);
					}
				}
			}
		}

		// NOTE: This only gets called when immediate children change.
		void OnTransformChildrenChanged()
		{
			BuildChildList();
		}

		protected override void OnEnable()
		{
			// TODO: For some reason with FilterStackTextMeshPro, having this optimisation causes rendering artifacts.
			// The texture updates correctly, but in the editor (Scene and Game views) the previous frame is shown..
			//_rectAdjustOptions.roundToNextMultiple = 128;

			BuildChildList();
			CreateDisplayMaterial();
			//Canvas.preWillRenderCanvases += OnPreWillRenderCanvas;
			Canvas.willRenderCanvases += OnWillRenderCanvas;
			MarkDirty(null, false);
			base.OnEnable();
		}

		protected override void OnDisable()
		{
			ObjectHelper.Destroy(ref _displayMaterial);
			_composite.FreeResources();
			Canvas.willRenderCanvases -= OnWillRenderCanvas;
			//Canvas.preWillRenderCanvases -= OnPreWillRenderCanvas;
			//MarkDirty(null, false);
			foreach (var child in _childList)
			{
				if (child != null)
				{
					child.SetCompositeParent(null);
				}
			}
			//RenderChildren();
			SetVerticesDirty();
			base.OnDisable();
		}

		protected override void OnDestroy()
		{
			foreach (var child in _childList)
			{
				RemoveCompositeChild(child, false);
			}
			_childList = null;
			_childGraphics = null;
			base.OnDestroy();
		}

		private static void RemoveCompositeChild(ICompositeChild compositeChild, bool delayDestroy)
		{
			if (compositeChild != null)
			{
#if UIFX_TMPRO
				// Don't destroy FilterStackTextMeshPro.
				// TODO: We could destroy it if it contains no filters.
				if (compositeChild.GetType() == s_filterStackTextMeshProType)
				{
					return;
				}
#endif
				ObjectHelper.Destroy(compositeChild as Component, delayDestroy);
			}
		}

#if UNITY_EDITOR
		protected override void Reset()
		{
			base.Reset();
			SetAllDirty();
		}

		protected override void OnValidate()
		{
			base.OnValidate();
			if (this.isActiveAndEnabled)
			{
				if (GetOverrideRoot() != _childRoot)
				{
					// NOTE: Can't call DestroyImmediate() from OnValidate so set delayDestroy.
					ChangeRoot(GetOverrideRoot(), delayDestroy: true);
				}
				SetAllDirty();
			}
		}
#endif

		public void MarkDirty(ICompositeChild child, bool force)
		{
			if (_isRenderingChildren)
			{
				return;
			}

			//Debug.Log(Time.frameCount + " <color=blue>MarkDirty</color> " + this.name, this);
			_isRenderDirty = true;

			// We need to force OnPopulateMesh() to be called so that output geometry is generated.
			if (!CanvasUpdateRegistry.IsRebuildingGraphics())
			{
				SetVerticesDirty();
			}

#if UNITY_EDITOR
			if (!Application.isPlaying)
			{
				// NOTE: We have to call RecordObject() to force Unity to call Update() and OnPopulateMesh() etc in cases when
				// this GameObject is not selected. This can happen when a child is selected and being modified, the FilterLayer will not 
				// be updated.  This is only needed in edit mode. This was a problem with FilterStackTextMeshPro and toggling the filters on/off
				// (and also with FillGRadientFilter toggling the Shape enum),
				// as this component calls MarkDirty() from WillRenderCanvases() which happens after Update(), so we have to force it.
				UnityEditor.Undo.RecordObject(this, string.Empty);
				if (!force)
				{
					//this.SetVerticesDirty();
					//UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
					UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
				}
			}
#endif
		}

		public bool IsFilterEnabled()
		{
			return this.isActiveAndEnabled;
		}
	}
}