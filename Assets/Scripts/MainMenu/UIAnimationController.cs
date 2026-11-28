using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DoorQuiz.UI
{
    /// <summary>
    /// Small unscaled-time scale animation used by buttons, toggles, and sliders.
    /// </summary>
    public sealed class UIAnimationController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float hoverScale = 1.025f;
        [SerializeField] private float pressedScale = 0.98f;
        [SerializeField] private float transitionSpeed = 14f;

        private RectTransform target;
        private Selectable selectable;
        private float targetScale = 1f;

        private void Awake()
        {
            target = transform as RectTransform;
            selectable = GetComponent<Selectable>();
        }

        private void Update()
        {
            if (target == null)
            {
                return;
            }

            if (selectable != null && !selectable.IsInteractable())
            {
                targetScale = 1f;
            }

            float current = target.localScale.x;
            float next = Mathf.Lerp(current, targetScale, Time.unscaledDeltaTime * transitionSpeed);
            target.localScale = Vector3.one * next;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (selectable != null && !selectable.IsInteractable())
            {
                return;
            }

            targetScale = hoverScale;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetScale = 1f;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (selectable != null && !selectable.IsInteractable())
            {
                return;
            }

            targetScale = pressedScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (selectable != null && !selectable.IsInteractable())
            {
                targetScale = 1f;
                return;
            }

            targetScale = hoverScale;
        }
    }
}
