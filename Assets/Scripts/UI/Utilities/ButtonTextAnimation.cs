using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.Utilities
{
    public class ButtonTextAnimation : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Vector4 defaultMargins;
        [SerializeField] private Vector4 pressedMargins;
        [SerializeField] private TextMeshProUGUI text;

        private void Awake() => OnPointerUp(null);

        public void OnPointerDown(PointerEventData eventData) => text.margin = pressedMargins;

        public void OnPointerUp(PointerEventData eventData) => text.margin = defaultMargins;
    }
}
