using Spine.Unity;
using System;
using System.Collections;
using UnityEngine;
namespace TEMP.Slot {
    public class Panel_ScreenTransition : MonoBehaviour {
        [SerializeField]
        protected Animator animationController = null;
        [SerializeField]
        protected SkeletonAnimation spine = null;

        [SerializeField]
        protected float WaitAniTime = 0.5f;

        [SerializeField]
        protected string spineName_Start = "open";
        [SerializeField]
        protected string spineName_Loop = "loop";
        [SerializeField]
        protected string spineName_End = "close";

        [SerializeField]
        [Tooltip("프리스핀 종료후 노멀 스핀으로 전환 할 스파인 이름")]
        protected string spineName_Finish = "finish";
        protected Action _onEndFunc = null;
        protected bool waitEndTransition = true;

        protected virtual void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, Action>(eSlotEventType.ShowTransition, ShowTransition);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnSelectReply, EndTransition);
        }

        protected virtual void ShowTransition(Action onEndFunc) {
            _onEndFunc = onEndFunc;
            if (Master_SlotGameBase.instance.has_select) {
                StartCoroutine(CheckReelDimComplete_Select());
            } else {
                StartCoroutine(CheckReelDimComplete());
            }
        }

        #region 일반 슬롯 진행
        /// <summary>
        /// 적절한 DIM 절정 타이밍에 콜백을 호출하여, 화면 전환을 시도합니다.
        /// </summary>
        protected virtual IEnumerator CheckReelDimComplete() {
            yield return new WaitForSeconds(WaitAniTime);
            animationController.SetTrigger("open");
            if (Master_SlotGameBase.instance.Variable.IsPrevLastTurn() || Master_SlotGameBase.instance.Variable.IsLastTurn()) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.LoadSnapShot);
            }
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeSpinType, Master_SlotGameBase.instance.Variable.IsPrevLastTurn() || Master_SlotGameBase.instance.Variable.IsLastTurn() ? eSpinType.Normal : Master_SlotGameBase.instance.Variable.NextSpinType());
        }

        /// <summary>
        ///  어떤 경우던 이벤트가 완전히 끝난 경우 콜백을 진행합니다.
        /// </summary>
        protected virtual void TransitionComplete() {
            if (Master_SlotGameBase.instance.has_select) return;
            if (null != _onEndFunc) _onEndFunc();
        }
        #endregion

        #region SELECT 슬롯 진행
        /// <summary>
        /// 셀렉트 리스폰이 들어온 경우 상태값을 변경함.
        /// </summary>
        protected virtual void EndTransition() {
            waitEndTransition = false;
        }

        protected virtual void CompleteRoutine_Start() {
            animationController.SetBool("open", true);
            if (spine != null) {
                if (!Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature()) {
                    spine.AnimationState.SetAnimation(0, spineName_Start, false);
                    spine.AnimationState.AddAnimation(0, spineName_Loop, true, 0);
                } else {
                    spine.AnimationState.SetAnimation(0, spineName_Finish, false);
                }
            }
        }

        protected virtual void CompleteRoutine_Result() {
            if (spine != null && !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature()) {
                spine.AnimationState.SetAnimation(0, spineName_End, false);
            }
            if (null != _onEndFunc) _onEndFunc();
            if (Master_SlotGameBase.instance.Variable.IsPrevLastTurn() || Master_SlotGameBase.instance.Variable.IsLastTurn()) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.LoadSnapShot);
                waitEndTransition = true;
            }
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeSpinType, Master_SlotGameBase.instance.Variable.IsPrevLastTurn() || Master_SlotGameBase.instance.Variable.IsLastTurn() ? eSpinType.Normal : Master_SlotGameBase.instance.Variable.NextSpinType());
        }

        protected virtual void CompleteRoutine_Finish() {
            animationController.SetBool("open", false);
        }

        protected virtual IEnumerator CheckReelDimComplete_Select() {
            CompleteRoutine_Start();

            yield return new WaitForSeconds(WaitAniTime);

            // 셀렉트 리스폰 응답이 올때까지 대기 
            while (waitEndTransition) yield return null;

            CompleteRoutine_Result();

            // 연출이 완료된 후 처리 (트랜지션 비활성화) 
            yield return new WaitForSeconds(1f);

            CompleteRoutine_Finish();
        }
        #endregion
    }
}