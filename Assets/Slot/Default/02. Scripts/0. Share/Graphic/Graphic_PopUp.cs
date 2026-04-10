using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.Events;

namespace TEMP.Slot {
    public class Graphic_PopUp : Graphic_SimplePopUp {
        public enum DimAnimationType { None, Linear }

        [Header("Other")]
        [SerializeField]
        protected DimAnimationType dimAnimationType = DimAnimationType.Linear;

        [SerializeField]
        protected Image dimObject;
        [SerializeField]
        protected GameObject inputBlocker;

        protected Color originalDimColor = Color.clear;

        protected override void Awake() {
            base.Awake();

            if (inputBlocker == null) {
                Debug.LogError("애니메이션 도중 입력을 방지하는 오브젝트가 있어야합니다.");
            }
            if (dimObject != null) dimObject.transform.SetAsFirstSibling();
            inputBlocker.transform.SetAsLastSibling();
            originalDimColor = dimObject != null ? dimObject.color : Color.clear;
        }

        protected override void ShowAnimation(UnityAction callback = null) {
            if (dimObject != null) {
                dimObject.gameObject.SetActive(true);
                dimObject.color = Color.clear;
                dimObject.DOColor(originalDimColor, 0.3f).SetUpdate(true);
            }

            //미스클릭 방지
            inputBlocker.SetActive(true);
            transform.SetAsLastSibling();

            base.ShowAnimation(() => {
                inputBlocker.SetActive(false);
                callback?.Invoke();
            });
        }

        protected override void HideAnimation(UnityAction callback = null) {
            if (dimObject != null) {
                dimObject.gameObject.SetActive(false);
                dimObject.DOColor(Color.clear, 0.3f).SetUpdate(true);
            }

            //미스클릭 방지
            inputBlocker.SetActive(true);

            base.HideAnimation(() => {
                transform.SetAsFirstSibling();
                inputBlocker.SetActive(false);
                callback?.Invoke();
            });
        }

        #region SoundOverride
        protected override void PlaySound_OnShow() {
            if (useDefaultSound == false) { return; }

            if (popUpAnimationType == PopUpAnimationType.Bounce) {
                //Master_SlotGameBase.instance.Sound.PlaySFX_Global(UI_Sound.Click);
            }
        }
        protected override void PlaySound_OnHide() {
            if (useDefaultSound == false) { return; }

            if (popUpAnimationType == PopUpAnimationType.Bounce) {
                //Master_SlotGameBase.instance.Sound.PlaySFX_Global(UI_Sound.Click);
            }
        }
        #endregion
    }
}