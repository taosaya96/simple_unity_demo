//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;

namespace ChocDino.UIFX.Demos
{
    public class Demo01RopBlend : MonoBehaviour
    {
        [SerializeField, Range(0f, 10f)] float _duration = 1f;
        [SerializeField] ROPBlendFilter[] _blends;

        private System.Array _blendModes;
        private float _timer;

		private void Awake()
		{
            _blendModes = System.Enum.GetValues(typeof(ROPBlendMode));
            Randomise();
        }

        void Randomise()
        {
            // Select a random blend mode (but not the last two).
            foreach (var filter in _blends)
            {
                filter.BlendMode = (ROPBlendMode)_blendModes.GetValue(Random.Range(0, _blendModes.Length - 2));
            }
        }

		void Update()
        {
            if (_timer >= _duration)
            {
                Randomise();

                _timer -= _duration;
                if (_timer >= _duration)
                {
                    _timer = 0f;
				}
			}
            _timer += Time.deltaTime;
        }
    }
}