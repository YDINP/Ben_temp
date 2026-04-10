using DG.Tweening;
using TEMP.Sound;
using System;
using UnityEngine;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Panel_FiveBeastsOfMythBg : Panel_BG {

        [SerializeField]
        protected GameObject Left_Btn_Content = null;
        [SerializeField]
        protected Animator[] ani_title;

        protected override void Awake() {
            base.Awake();
            Master_SlotGameBase.instance.Event.RegisterEvent<eFiveBeastsOfMythSlotEventType, Action>(eFiveBeastsOfMythSlotEventType.Select_FreeGame_in, OnMoveLeftBtnContent);
            Master_SlotGameBase.instance.Event.RegisterEvent(eFiveBeastsOfMythSlotEventType.PlayTitleLight, PlayTitleLight);
        }

        protected override void OnChangeSpinType(eSpinType spinType) {
            if (_currentSpinType == spinType) {
                return;
            }

            base.OnChangeSpinType(spinType);

            switch (spinType) {
                case eSpinType.Normal:
                    foreach (var obj in NormalBgList) {
                        obj.GetComponent<CanvasGroup>().DOFade(1, 0.5f);
                    }
                    foreach (var obj in FreeBgList) {
                        obj.GetComponent<CanvasGroup>().DOFade(0, 0.5f);
                    }

                    //Left_Btn_Content.transform.DOMove(Vector3.zero, 0.5f);
                    break;
                case eSpinType.FreeSpin:
                    foreach (var obj in NormalBgList) {
                        obj.GetComponent<CanvasGroup>().DOFade(0, 0.5f);
                    }
                    foreach (var obj in FreeBgList) {
                        obj.GetComponent<CanvasGroup>().DOFade(1, 0.5f);
                    }
                    break;
            }
        }

        protected void OnMoveLeftBtnContent(Action action) {
            //Left_Btn_Content.transform.DOMove(new Vector3(-500, 0, 0), 0.5f)
            //     .SetDelay(1f);
        }

        protected override void PlaySound(eSpinType spinType) {
            switch (spinType) {
                case eSpinType.Normal:
                    Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Normal);
                    break;
                case eSpinType.FreeSpin:
                    Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_FreeGames);
                    break;
            }
        }
        protected void PlayTitleLight() {
            foreach (var ani in ani_title) {
                if (ani.isActiveAndEnabled)
                    ani.Play("I_Title_Light", 0, 0);
            }
        }
    }
}
