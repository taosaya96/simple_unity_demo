using UnityEngine;
using UnityEngine.EventSystems;

namespace GameDemo
{
    public sealed class TetrisRepeatButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public int direction;
        private int pointer = int.MinValue;
        private float remaining;
        public void OnPointerDown(PointerEventData data)
        {
            if (pointer != int.MinValue || TetrisGame.Instance == null || !TetrisGame.Instance.CanControl) return;
            pointer = data.pointerId; remaining = .18f; Act();
        }
        public void OnPointerUp(PointerEventData data) { if (data.pointerId == pointer) pointer = int.MinValue; }
        public void OnPointerExit(PointerEventData data) => OnPointerUp(data);
        private void OnDisable() { pointer = int.MinValue; }
        private void Update()
        {
            if (pointer == int.MinValue) return;
            if (TetrisGame.Instance == null || !TetrisGame.Instance.CanControl) { pointer = int.MinValue; return; }
            if ((remaining -= Time.unscaledDeltaTime) > 0) return;
            Act(); remaining = direction == 0 ? .045f : .07f;
        }
        private void Act()
        {
            if (direction == 0) TetrisGame.Instance.SoftDrop();
            else TetrisGame.Instance.Move(direction);
        }
    }
}
