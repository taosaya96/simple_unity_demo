//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;

namespace ChocDino.UIFX.Demos
{
	public class Demo01Wipe : MonoBehaviour
	{
		[SerializeField] GameObject _examplesParent = null;
		[SerializeField] WipeFilter _wipe= null;
		[SerializeField] float _duration = 2f;
		[SerializeField] bool _loop = true;
		[SerializeField] bool _shuffle = true;

		private WipeFilter[] _examples;
		private int[] _indices;
		private int _exampleIndex = 0;
		private float _time = 0f;
		private float _direction = 1f;

		void Awake()
		{
			Debug.Assert(_wipe != null);
			_examples = _examplesParent.GetComponentsInChildren<WipeFilter>(true);
		}

		void OnEnable()
		{
			if (_shuffle)
			{
				MathUtils.CreateRandomIndices(ref _indices, _examples.Length);
			}
			_exampleIndex = 0;

			foreach (var wipe in _examples)
			{
				if (wipe != _wipe)
				{
					wipe.enabled = false;
					wipe.Strength = 0f;
				}
			}
			_wipe.enabled = true;
			_wipe.Strength = 1f;

			_wipe.BeginPropertyChange();
			NextWipe();
			_wipe.EndPropertyChange();
		}

		void Update()
		{
			_time += Time.deltaTime;

			_wipe.BeginPropertyChange();

			if (_direction < 0f)
			{
				_wipe.Strength = 1f - (Mathf.Clamp01(_time / _duration));
			}
			else
			{
				_wipe.Strength = (Mathf.Clamp01(_time / _duration));
			}

			if (_time > _duration)
			{
				_exampleIndex = (_exampleIndex + 1);
				if (!_loop && _exampleIndex >= _examples.Length)
				{
					Application.Quit();
					Debug.Break();
				}
				_exampleIndex %= _examples.Length;
				NextWipe();
				_direction *= -1f;
			}

			_wipe.EndPropertyChange();
		}

		private void CopyWipe(WipeFilter src, WipeFilter dst)
		{
			dst.InvertDirection = src.InvertDirection;
			dst.SetWipe(src.WipeInstance);
		}

		private void StartDissolve()
		{
			_wipe.InvertDirection = (Random.value < 0.5f) ? true : false;
			_time = 0f;
		}

		private void NextWipe()
		{
			if (_shuffle)
			{
				int exampleIndex = _indices[_exampleIndex];
				if (_examples[exampleIndex] == _wipe)
				{
					_exampleIndex = (_exampleIndex + 1) % _examples.Length;
					exampleIndex = _indices[_exampleIndex];
				}
				CopyWipe(_examples[exampleIndex], _wipe);
			}
			else
			{
				if (_examples[_exampleIndex] == _wipe)
				{
					_exampleIndex = (_exampleIndex + 1) % _examples.Length;
				}
				CopyWipe(_examples[_exampleIndex], _wipe);
			}
			StartDissolve();
		}
	}
}