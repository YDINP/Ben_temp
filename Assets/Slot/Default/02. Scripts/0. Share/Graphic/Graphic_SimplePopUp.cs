using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;

namespace TEMP.Slot {
    public class Graphic_SimplePopUp : MonoBehaviour {
        [Header("Sound Control")]
        [SerializeField]
        protected bool useDefaultSound = true;

        public enum PopUpAnimationType {
            None,
            Bounce,
            CuteBounce,
            FromBottom,
            FadeInOut,
            RightToLeft,
            LeftToRight,
            BottomToUp,
        }
        [Header("PopUp Animation")]
        [SerializeField]
        protected PopUpAnimationType popUpAnimationType = PopUpAnimationType.Bounce;

        [SerializeField]
        protected Transform animationTarget;
        public Transform AnimationTarget { get { return this.animationTarget; } }

        protected bool _isPopUpShow = false;
        public bool IsPopUpShow { get { return _isPopUpShow; } }

        protected virtual void Awake() {
            if (animationTarget == null) {
                Debug.LogError("팝업 애니메이션 대상을 지정해야 합니다.");
            }
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.InputEscape, InputEscape);
        }

        protected virtual void InputEscape() {
            if (_isPopUpShow && transform.GetSiblingIndex() == transform.parent.childCount - 1) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.InputEscapeEnd);
                Hide();
            }
        }

        private void OnDisable() {
            _isPopUpShow = false;
            gameObject.SetActive(false);
        }

        #region Interface
        public virtual void SetTargetPos(Vector2 pos) {
            animationTarget.transform.position = pos;
        }

        public virtual void Show(UnityAction callback = null) {
            if (true == _isPopUpShow) {
                return;
            }

            _isPopUpShow = true;
            ShowAnimation(callback);
        }

        public void Toggle() {
            if (false == _isPopUpShow) {
                Show();
            } else {
                Hide();
            }
        }

        public virtual void Hide(UnityAction callback = null) {
            if (false == _isPopUpShow) {
                return;
            }

            _isPopUpShow = false;
            HideAnimation(callback);
        }
        #endregion


        #region Private
        protected virtual void ShowAnimation(UnityAction callback) {
            animationTarget.gameObject.SetActive(true);
            animationTarget.DOKill();

            PlaySound_OnShow();

            switch (popUpAnimationType) {
                case PopUpAnimationType.None:
                    animationTarget.localScale = Vector3.one;
                    callback?.Invoke();
                    break;
                case PopUpAnimationType.Bounce:
                    animationTarget.localScale = Vector3.zero;
                    animationTarget.DOScale(1.1f, 0.2f).SetUpdate(true).OnComplete(() => {
                        animationTarget.DOScale(1f, 0.1f).SetUpdate(true).OnComplete(() => {
                            callback?.Invoke();
                        });
                    });
                    break;
                case PopUpAnimationType.CuteBounce:
                    animationTarget.localScale = Vector3.zero;
                    animationTarget.DOScale(1.1f, 0.2f).SetUpdate(true).OnComplete(() => {
                        animationTarget.DOScale(1f, 0.1f).SetUpdate(true);
                    });
                    animationTarget.rotation = Quaternion.identity;
                    animationTarget.Rotate(0, 0, -30);
                    animationTarget.DORotate(Vector3.zero, 0.5f).SetEase(Ease.OutElastic).SetUpdate(true).OnComplete(() => {
                        callback?.Invoke();
                    });
                    break;
                case PopUpAnimationType.FromBottom: {
                        RectTransform rt = animationTarget.GetComponent<RectTransform>();
                        rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -Screen.height * 2);
                        rt.DOKill();
                        rt.DOAnchorPosY(0, 0.5f).OnComplete(() => {
                            callback?.Invoke();
                        });
                        break;
                    }
                case PopUpAnimationType.FadeInOut: {
                        CanvasGroup cg = animationTarget.GetComponent<CanvasGroup>();
                        cg.DOKill();
                        cg.alpha = 0;
                        cg.DOFade(1, 0.5f).OnComplete(() => {
                            callback?.Invoke();
                        });
                        break;
                    }
                case PopUpAnimationType.RightToLeft: {
                        RectTransform rt = animationTarget.GetComponent<RectTransform>();
                        Canvas rootCanvas = null;
                        foreach (var can in rt.GetComponentsInParent(typeof(Canvas))) {
                            rootCanvas = can as Canvas;
                        }
                        rt.anchoredPosition = new Vector2((rootCanvas.transform as RectTransform).sizeDelta.x * 2, rt.anchoredPosition.y);
                        rt.DOAnchorPosX(0, 0.5f).OnComplete(() => {
                            callback?.Invoke();
                        });
                        break;
                    }
                case PopUpAnimationType.LeftToRight: {
                        RectTransform rt = animationTarget.GetComponent<RectTransform>();
                        Canvas rootCanvas = null;
                        foreach (var can in rt.GetComponentsInParent(typeof(Canvas))) {
                            rootCanvas = can as Canvas;
                        }
                        rt.anchoredPosition = new Vector2(-(rootCanvas.transform as RectTransform).sizeDelta.x * 2, rt.anchoredPosition.y);
                        rt.DOAnchorPosX(0, 0.5f).OnComplete(() => {
                            callback?.Invoke();
                        });
                        break;
                    }
                case PopUpAnimationType.BottomToUp: {
                        RectTransform rt = animationTarget.GetComponent<RectTransform>();
                        rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -(rt.root as RectTransform).sizeDelta.x * 2);
                        rt.DOAnchorPosY(0, 0.5f).OnComplete(() => {
                            callback?.Invoke();
                        });
                        break;
                    }
            }
        }

        protected virtual void HideAnimation(UnityAction callback) {
            PlaySound_OnHide();

            switch (popUpAnimationType) {
                case PopUpAnimationType.None:
                    animationTarget.localScale = Vector3.zero;
                    callback?.Invoke();
                    animationTarget.gameObject.SetActive(false);
                    break;
                case PopUpAnimationType.Bounce:
                case PopUpAnimationType.CuteBounce:
                    animationTarget.DOScale(1.1f, 0.1f).SetUpdate(true).OnComplete(() => {
                        animationTarget.DOScale(0f, 0.2f).SetUpdate(true).OnComplete(() => {
                            callback?.Invoke();
                            animationTarget.gameObject.SetActive(false);
                        });
                    });
                    break;
                case PopUpAnimationType.FromBottom:
                    animationTarget.GetComponent<RectTransform>().DOAnchorPosY(-Screen.height * 2, 0.5f).OnComplete(() => {
                        callback?.Invoke();
                        animationTarget.gameObject.SetActive(false);
                    });
                    break;
                case PopUpAnimationType.FadeInOut: {
                        CanvasGroup cg = animationTarget.GetComponent<CanvasGroup>();
                        cg.DOKill();
                        cg.DOFade(0, 0.5f).OnComplete(() => {
                            callback?.Invoke();
                            animationTarget.gameObject.SetActive(false);
                        });
                        break;
                    }
                case PopUpAnimationType.RightToLeft: {
                        RectTransform rt = animationTarget.GetComponent<RectTransform>();
                        Canvas rootCanvas = null;
                        foreach (var can in rt.GetComponentsInParent(typeof(Canvas))) {
                            rootCanvas = can as Canvas;
                        }
                        rt.DOAnchorPosX((rootCanvas.transform as RectTransform).sizeDelta.x * 2, 0.5f).OnComplete(() => {
                            callback?.Invoke();
                            animationTarget.gameObject.SetActive(false);
                        });
                        break;
                    }
                case PopUpAnimationType.LeftToRight: {
                        RectTransform rt = animationTarget.GetComponent<RectTransform>();
                        Canvas rootCanvas = null;
                        foreach (var can in rt.GetComponentsInParent(typeof(Canvas))) {
                            rootCanvas = can as Canvas;
                        }
                        rt.DOAnchorPosX(-(rootCanvas.transform as RectTransform).sizeDelta.x * 2, 0.5f).OnComplete(() => {
                            callback?.Invoke();
                            animationTarget.gameObject.SetActive(false);
                        });
                        break;
                    }
                case PopUpAnimationType.BottomToUp:
                    (animationTarget.transform as RectTransform).DOAnchorPosY(-(animationTarget.root as RectTransform).sizeDelta.x * 2, 0.5f).OnComplete(() => {
                        callback?.Invoke();
                        animationTarget.gameObject.SetActive(false);
                    });
                    break;
            }
        }
        #endregion

        #region SoundOverride
        protected virtual void PlaySound_OnShow() {
        }
        protected virtual void PlaySound_OnHide() {
        }
        #endregion
    }
}