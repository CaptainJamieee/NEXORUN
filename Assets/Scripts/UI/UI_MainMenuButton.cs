using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(Button))]
    public class UI_MainMenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public bool hovered = false;
        public event Action Triggered;

        [SerializeField] private TextMeshProUGUI _tmp;
        private Button _button;
        private RectTransform _rect;
        
        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            _button = GetComponent<Button>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {   
            if (!_button.enabled) return;

            hovered = true;
            _rect.DOSizeDelta(new(3,0.4f), 0.05f, false);
            _tmp.DOColor(new(1,1,1), 0.05f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {   
            if (!_button.enabled) return;

            hovered = false;
            _rect.DOSizeDelta(new(2.8f,0.35f), 0.05f, false);
            _tmp.DOColor(new(0.6f,0.6f,0.6f), 0.05f);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_button.enabled) return;

            Triggered?.Invoke();
        }

        public void Hide(float speed = 0.1f)
        {   
            _button.enabled = false;
            _rect.DOSizeDelta(new(0,0.4f), speed, false);
            _tmp.enabled = false;
        }

        public void Show(float speed = 0.1f)
        {
            _rect.DOSizeDelta(new(2.8f, 0.4f), speed, false).OnComplete(() =>
            {
                _tmp.enabled = true;
                _button.enabled = true; 
            });
        }
    }
}
