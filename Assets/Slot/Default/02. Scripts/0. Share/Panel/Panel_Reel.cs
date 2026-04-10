using TEMP.Sound;
using System;
using System.Collections;
using UnityEngine;
using static TEMP.Slot.Global_SlotCommonData;
using Spine.Unity;

namespace TEMP.Slot {
    /// <summary>
    /// 거의 대부분의 스핀 싸이클을 관리하는 스크립트입니다.
    /// Graphic_Reel을 컨트롤 하기 때문에, 전반적인 슬롯을 관리할 수 밖에 없는 위치입니다.
    /// </summary>
    public class Panel_Reel : MonoBehaviour {
        /// <summary>
        /// 단일 히트 라인 표시할 때 1라인 표시 후, 빈 공간 대기 하는 시간으로 사용되거나
        /// 혹은, 이런 경우는 거의 드물겠지만 히트연출 도중 히트 대기 시간이 심볼에 없는 경우 디폴트로 넣어주는 히트 대기시간입니다. (보통, 초창기 셋팅이 안된 상태에서 발생할 수 있음)
        /// 슬롯마다 컨트롤 할 일이 크지는 않을 것으로 보이나, 특별하게 1라인 표시 후 빈 공간 표시 대기 시간이 다른 경우에 변경해줍니다.
        /// </summary>
        [SerializeField]
        protected float DefaultWaitingTime = 0.5f;

        /// <summary>
        /// 히트라인 연출 처리 후 그 다음 히트 연출 돌기 전의 대기 시간입니다.
        /// 멀티라인 히트 경우 만약 라인이 3개 히트되었다면, 1라인 히트 대기 후 잠시 대기 후 다음 2라인 히트 표시 그 시간을 조정합니다.
        /// 슬롯마다 컨트롤 할 일이 크지는 않을 것으로 보이나, 특별하게 1라인 표시 후 빈 공간 표시 대기 시간이 다른 경우에 변경해줍니다.
        /// </summary>
        [SerializeField]
        protected float NextHitWaitingTime = 0.5f;

        /// <summary>
        /// 심볼들을 실제로 가지고 있고 릴의 움직임을 컨트롤하는 Graphic_Reel입니다.
        /// 자세한 정보는 Graphic_Reel을 참고합니다.
        /// </summary>
        [SerializeField]
        protected Graphic_Reel[] ReelList;

        /// <summary>
        /// 엔진에 탑제된 공통 기능 (특정 심볼 고정)
        /// 심볼이 고정되는 릴이 있을 경우 사용됩니다.
        /// </summary>
        [SerializeField]
        protected Graphic_FixReel[] FixReelList;

        /// <summary>
        /// 엔진에 탑제된 공통 기능 (가로 릴 기능)
        /// 가로 릴이 존재하는 경우 사용됩니다.
        /// </summary>
        [SerializeField]
        protected Graphic_Reel[] Horizontal_ReelList;

        /// <summary>
        /// true일 경우, 히트하지 않은 심볼의 DIM 애니메이션을 재생합니다.
        /// 특정 슬롯에서 히트 안된 심볼의 DIM 처리가 필요한 경우 true로 체크하면 됩니다.
        /// </summary>
        [SerializeField]
        protected bool PlayDimAnim = false;

        /// <summary>
        /// true일 경우 일정 시간 대기 후, 유저 스핀이 없는 경우 인트로 사운드로 돌아갑니다.
        /// 해당 함수 오버라이드를 통해 인트로가 아니라 다른 사운드가 재생될 수도 있습니다.
        /// </summary>
        [SerializeField]
        protected bool PlayIntroSound = false;

        /// <summary>
        /// 오토플레이 시 다음 스핀 대기 시간을 설정합니다.
        /// </summary>
        [SerializeField]
        protected float waitNextAutoSpinTime = 1;

        /// <summary>
        /// 오토플레이 시 다음 스핀 대기 시간을 설정합니다.
        /// </summary>
        [SerializeField]
        protected float waitFastNextAutoSpinTime = 1;

        /// <summary>
        /// 빅윈 이상 당첨 시 화면 중앙에 표시되는 스파인 연출입니다.
        /// </summary>
        [SerializeField]
        private SkeletonGraphic centerAni;

        /// <summary>
        /// 스핀 멈추기 기다리는 루틴, 바운스를 기다린 뒤에 멈추도록 명령합니다.
        /// 스킵이 들어올 경우 바로 멈춰야합니다.
        /// </summary>
        protected Coroutine _stopReelRoutine = null;

        /// <summary>
        /// 스킵아니고 정상적으로 멈출 때 작동하는 루틴
        /// 역시나 스킵이 들어오면 바로 스탑해줍니다.
        /// </summary>
        protected Coroutine _stopSpinReelRoutine = null;

        /// <summary>
        /// 모든 릴이 멈추면 재생되는 루틴
        /// 스핀 마지막의 거의 핵심적인 루틴이라고 볼 수 있습니다.
        /// 히트 연출 LOOP를 이 루틴이 가지고 있기 때문에, 히트 연출을 멈춰야할 경우 이 루틴을 컨트롤해야 합니다.
        /// </summary>
        protected Coroutine _onEndAllReelRoutine = null;

        /// <summary>
        /// 각 릴이 멈췄는지를 체크합니다.
        /// ReelList 의 길이에 맞춰서 선언되어야 합니다.
        /// </summary>
        protected bool[] _isCheckSpinEnd;

        /// <summary>
        /// 히트애니메이션에 쓰일 수 있는 히트정보
        /// 히트 LOOP 를 돌 때 히트 당시의 정보를 참조해야하기 때문에 로컬 변수로써 관리됩니다. (혹시 초기화될 때 다른 데이터 참조하는 오류 방지)
        /// </summary>
        protected SlotHitInfo[][] _slotHitInfo = null;

        /// <summary>
        /// 특정 시간 대기 후, 인트로 사운드 재생을 위한 로직입니다
        /// 사용안하는 슬롯들도 존재할 수 있습니다.
        /// </summary>
        protected Coroutine introSoundRoutine;

        /// <summary>
        /// 서버 통신 전 혹은 프리스핀 전 사전 스핀을 시작하는 루틴입니다.
        /// 의미없이 회전만 꾸준히 하게 됩니다.
        /// 통신의 응답이 오거나, 프리스핀의 경우 자연스럽게 바로 스핀을 멈추는 로직을 실행하면서 해당 루틴을 정지하도록 합니다.
        /// </summary>
        protected Coroutine spinRoutine;

        /// <summary>
        /// 스킵버튼을 눌렀을 때 true로 변경시켜, 스킵에 관련된 로직에 전달할 때 사용합니다.
        /// 다음 스핀에서 false로 다시 바꿔줍니다.
        /// </summary>
        protected bool isClickSkipBtn = false;

        /// <summary>
        /// 빅윈 존재 유무 등을 체크하여 다음 턴 진행 여부를 결정합니다.
        /// </summary>
        protected Coroutine nextTurnCheckRotine = null;

        /// <summary>
        /// 스킵이 지속적으로 들어올 때 생길 수 있는 문제가 있어, 추가된 변수입니다.
        /// </summary>
        protected bool WaitSkipTerm = false;

        /// <summary>
        /// 릴이 최초 스핀 시, 바운스를 하고 돌아가는데 그 때 걸리는 시간을 저장합니다.
        /// 바운스가 완료된 후에 스킵이 가능해지기 때문에 필요합니다.
        /// </summary>
        protected float startBounceTime = 0;

        protected bool hasWinDesciptionEnd = false;

        protected bool hasWinAnimationEnd = false;

        /// <summary>
        /// 다음 턴을 넘어갈 수 있는지 없는지에 대한 플래그 변수입니다.
        /// true일 경우에는 다음 턴으로 넘어가지 않으며, false일 때 다음 턴으로 넘어갈 수 있습니다.
        ///
        /// 기본 함수에서는
        /// OnTurnAnimationEnd 에서 true로 바꿔서 중복되어 턴이 넘어가지 않도록 안전장치를 걸어주고
        /// OnAllSpinEnd에서 false로 다시 바꾸어 다음 턴으로 넘어갈 수 있는 상황을 만들어 줍니다.
        /// </summary>
        protected bool checkNextTurn = false;

        /// <summary>
        /// [HPE사운드] 현재 재생중인 또는 마지막에 재생된 스핀 사운드를 담고 있습니다.
        /// </summary>
        protected Data_SoundID SpinSound;

        protected virtual void Awake() {
            #region UI 콜백
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnChangeCoinValue, OnChangeCoinValue);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickStopBtn, OnClickStopBtn);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, SlotWinInfo>(eSlotEventType.OnWinDesciptionEnd, OnWinDesciptionEnd); //당첨금이 없으면 바로 끝납니다.
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.WinAnimationSkip, WinAnimationSkip);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.EndBigwinPopup, EndBigwinPopup);
            #endregion

            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eSpinType>(eSlotEventType.OnChangeSpinType, OnChangeReel);
            //TODO : 스냅샷 기능 필요 없을 수도 있음
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.LoadSnapShot, LoadSnapShot);

            #region 상위 (Master) 스크립트에서 발생하는 이벤트
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.TryBet, TryBet);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnBetReply, OnBetReply);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnBetReplyFeature, OnBetReply);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnBetReplyProgressgame, OnBetReply);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnPreBetting, OnPreBetting);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnProgressInfoClear, OnProgressInfoClear);
            #endregion

            #region 하위 (Graphic) 스크립트에서 발생하는 이벤트
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, int, bool>(eSlotEventType.OnStopEachReel, OnStopEachReel);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, int, bool>(eSlotEventType.OnReelInPlace, OnReelInPlace);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, int, bool>(eSlotEventType.ReelEndBounce, ReelEndBounce);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, bool>(eSlotEventType.OnNextReelStop, ReelStop);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, int>(eSlotEventType.NextReelBurningVFX, NextReelBurningVFX);
            #endregion
        }

        #region 외부에서 호출하는 public 함수
        /// <summary>
        /// 해당 씬 최초 진입 시, INIT 데이터 수령 후 노말 릴과 가장 첫 화면에 보여줘야 하는 심볼을 셋팅해줍니다.
        /// TODO : 추후, 이전 결과를 보여줘야하는 로직을 추가할 때는 이전 데이터를 기반으로 셋팅해주도록 합니다.
        /// </summary>
        public virtual void Init(BetInit betInitData) {
            //릴 심볼부터 초기화
            OnChangeReel(eSpinType.Normal);

            foreach (Graphic_Reel h_reel in Horizontal_ReelList) {
                h_reel.InitMaskSymbol();
            }

            foreach (Graphic_Reel reel in ReelList) {
                reel.InitMaskSymbol();
            }

            SetDataSize();
        }

        /// <summary>
        /// 초기 데이터를 기반으로 패널릴 내에서 데이터 정보를 설정해줍니다.
        /// </summary>
        public virtual void SetDataSize() {
            _isCheckSpinEnd = new bool[Horizontal_ReelList.Length + Master_SlotGameBase.instance.Status.Width];
        }
        #endregion

        #region UI (Bottom 및 프리스핀 및 보너스 팝업 등) 기반 이벤트

        #region OnChangeCoinValue
        /// <summary>
        /// 코인가치가 바뀌었을 경우에는 재생 중이던 히트 연출이 전부 멈춰야합니다.
        /// TODO : EndAllReelStopProcess 을 대신 쓰면 안되는 것인지 확인을 해봐야될 듯.
        /// </summary>
        protected virtual void OnChangeCoinValue() {
            if (_onEndAllReelRoutine != null) {
                StopCoroutine(_onEndAllReelRoutine);
                _slotHitInfo = null;
                StopAllAnimation();
            }
        }
        #endregion

        #region OnClickStopBtn
        /// <summary>
        /// SKIP 버튼을 눌렀을 때 들어옴.
        /// </summary>
        protected virtual void OnClickStopBtn() {
            if (WaitSkipTerm) return;

            isClickSkipBtn = true;

            // 가로릴이 있는 슬롯이 스페이스바를 누르면서 터보에 진입했을 시 무한스핀이 되는 현상을 막기위함
            if (Horizontal_ReelList.Length > 0 && !_isCheckSpinEnd[Horizontal_ReelList.Length - 1]) {
                return;
            }

            //공통적으로 텀블 상황일 경우에는 스킵이 작동하지 않습니다.
            if (Master_SlotGameBase.instance.Status.IsTumble && Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn] == true) {
                return;
            }

            //스핀중인 코루틴들을 전부 꺼주자. 스킵의 경우 독불장군처럼 바로 멈춰줘야 합니다.
            if (_stopReelRoutine != null) StopCoroutine(_stopReelRoutine);
            if (_stopSpinReelRoutine != null) StopCoroutine(_stopSpinReelRoutine);
            if (spinRoutine != null) StopCoroutine(spinRoutine);
            StartCoroutine(WaitSkipCoolTime());
            OnSkipAllSpinReel();
        }

        /// <summary>
        /// 스킵 대기 시간 코루틴
        /// </summary>
        protected virtual IEnumerator WaitSkipCoolTime() {
            WaitSkipTerm = true;
            yield return new WaitForSeconds(Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() ? 0.4f : 0.2f);
            WaitSkipTerm = false;
        }

        /// <summary>
        /// SKIP 버튼을 눌렀을때는 한번에 멈춰줘야 한다.
        /// 만약 SKIP 상황에서도 멈추지 않는 릴이 있다면 상속받아 처리해줄 수 있습니다.
        /// </summary>
        protected virtual void OnSkipAllSpinReel() {
            for (int reelIdx = 0; reelIdx < Master_SlotGameBase.instance.Status.Width; reelIdx++) ReelList[reelIdx].OnClickSkip();

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnNextReelStop, isClickSkipBtn);
        }
        #endregion

        #region LoadSnapShot
        /// <summary>
        ///  현재 릴의 상태를 저장합니다.
        /// 추후 다시 해당 상태로 되돌려할 때 사용하기 위함입니다.
        /// 예를 들어 프리스핀이 끝난 후, 프리스핀 진입 전으로 되돌아가야할 경우 등이 있습니다.
        /// 다만, 생각보다 그렇지 않은 슬롯들이 더 많습니다.
        /// </summary>
        protected virtual void SaveSnapShot() {
            foreach (var reel in ReelList) {
                reel.SaveSnapShot();
            }
        }


        /// <summary>
        ///  SaveSnapShot했던 시점의 스냅샷을 불러와 셋팅합니다.
        ///  예를 들어 프리스핀이 끝난 후, 프리스핀 진입 전으로 되돌아가야할 경우 등이 있습니다.
        ///  다만, 생각보다 그렇지 않은 슬롯들이 더 많습니다.
        /// </summary>
        protected virtual void LoadSnapShot() {
            foreach (Graphic_Reel reel in ReelList) {
                reel.LoadSnapShot();
            }
        }
        #endregion

        #region OnWinDesciptionEnd
        /// <summary>
        /// 당첨금 상승 연출이 끝났음을 알립니다.
        /// 해당 함수 호출 이후, 들어오는 히트애니메이션 완료가 들어오면 다음 턴으로 넘어가게 됩니다.
        /// </summary>
        /// <param name="info"></param>
        protected virtual void OnWinDesciptionEnd(SlotWinInfo info) {
            nextTurnCheckRotine = StartCoroutine(CheckBigwinAndNexTurn(info));
        }

        /// <summary>
        /// 빅윈이 있을 경우, 빅윈의 종료되는데 걸리는 시간만큼은 추가 대기를 해줘야합니다. (당첨금 상승 완료 후에도 연출은 지속되고 있기 때문)
        /// 그 이후 당첨금 연출이 종료되었다고 알려줍니다.
        /// </summary>
        protected virtual IEnumerator CheckBigwinAndNexTurn(SlotWinInfo info) {
            if (info.BigWinIndex > 0) {
                yield return new WaitForSeconds(GetBigWinEndAnimationTime());
                var (hasFeature, symbolName) = UseFeatureAnimation();
                if (hasFeature) yield return FeatureHit(true, symbolName);
            } else if (isClickSkipBtn) {
                bool isPass = true;

                if (Master_SlotGameBase.instance.Variable.TotalTurnCount > 1) isPass = false;
                else if (Master_SlotGameBase.instance.Variable.RemainAutoSpinCount() && info.Prize == 0) isPass = false;

                if (!isPass) yield return new WaitForSeconds(0.5f);
            }

            CheckNextTurn(IsNoWaitHitAnimation(info) ? eCheckNextTurnType.ForceNextTurn : eCheckNextTurnType.WinDescriptionEnd);
        }

        /// <summary>
        /// 기본적으로 빅윈 연출 마지막 시간만큼 기다리도록 합니다.
        /// 해당 시간이 너무 짧을 경우, 빅윈 도중 다음 스핀이 될 수 있으며
        /// 해당 시간이 너무 길 경우, 빅윈이 끝나도 한참 기다린 후에 다음 스핀이 시작될 것입니다.
        /// </summary>
        protected virtual float GetBigWinEndAnimationTime() {
            return 3f;
        }

        /// <summary>
        /// 피쳐 히트시 특별한 사운드를 재생합니다.
        /// </summary>
        protected virtual void PlayFeatureHitSound(string name) { }

        /// <summary>
        /// 특정한 피쳐 애니메이션 재생 루틴입니다.
        /// </summary>
        protected virtual IEnumerator OnFeatureSymbolHitRoutine() {
            yield break;
        }

        /// <summary>
        /// 빅윈이 아닌 상황에서, 히트가 안되었거나, 다음 스핀이 남아 있음에도 강제로 다음 턴으로 넘겨야할 때를 체크합니다.
        /// TODO : 솔직히 의도를 잘 모르겠음 위 경우에는 그냥 다 ForceNextTurn 보내도 무방한거 아닌가 싶은데.. 테스트 필요
        /// </summary>
        /// <returns></returns>
        protected virtual bool ForceNextTurnWhenNoHitCondition() {
            return false;
        }

        protected virtual bool IsLoopFeatureSymbol(SlotWinInfo winInfo) {
            return !Master_SlotGameBase.instance.Status.HasFeatureSymbolPay(winInfo.HitFeatureSymbolName) && winInfo.HitFeature && !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature();
        }

        /// <summary>
        /// 빅윈이 끝난 후, 애니메이션을 기다리지 않아도 되는 케이스를 입력합니다.
        /// </summary>
        /// <returns>true면 Force를 넘겨 히트애니메이션과 관계없이 바로 다음 턴을 시작합니다. false면 WinDescriptionEnd을 넘겨 다음 히트애니메이션이 끝날 때까지 기다린 후에 다음 턴을 시작합니다.</returns>
        protected virtual bool IsNoWaitHitAnimation(SlotWinInfo info) {
            return info.BigWinIndex > 0 || info.Prize == 0; //|| info.HitFeature;
        }

        /// <summary>
        /// 다음 턴으로 넘어갈 수 있는 모든 조건이 만족되었습니다.
        /// 조건에 따라 다음 턴을 실행할 수 있고, 마지막 턴일 경우 게임을 종료하도록 합니다.
        /// </summary>
        protected virtual void OnTurnAnimationEnd() {
            checkNextTurn = true;

            hasWinDesciptionEnd = false;
            hasWinAnimationEnd = false;

            //TODO : 프리스핀 진입 시에는 오토스핀 횟수 자체를 없애긴하는데.. 굳이 그런 로직을 넣었어야 하나 싶긴함. 기회되면 수정
            if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn] == false) Master_SlotGameBase.instance.Variable.DecreaseAutoSpinCount();
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAuto);

            //턴 개수 한개 늘림
            Master_SlotGameBase.instance.Variable.AddTurn();

            //남은 턴이 없으면 그대로 끝, 아니면 계속 진행
            if (Master_SlotGameBase.instance.Variable.CurrentTurn < Master_SlotGameBase.instance.Variable.TotalTurnCount) {
                OnGameStart();
            } else {
                GamePostProcess();
            }
        }

        /// <summary>
        /// 모든 게임이 끝난 후 후처리 작업을 진행합니다.
        /// 스핀 갯수를 늘려서 퀵스핀 패널 / 인트로 사운드 루틴 재생 / 다음 오토스핀 시작
        /// </summary>
        protected virtual void GamePostProcess() {
            Global_SlotCommonData.BetResult result = Master_SlotGameBase.instance.Variable.BetResult;

            Master_SlotGameBase.instance.Variable.TotalSpinCnt++;
            Master_SlotGameBase.instance.Variable.IsCheatData = false;


            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Grand, result.after_share_jackpot[2], false);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Mega, result.after_share_jackpot[1], false);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Major, result.after_share_jackpot[0], false);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Mini, true);
            OnGameEnd();

            if (Master_SlotGameBase.instance.Variable.RemainAutoSpinCount()) {
                StopAllAnimation();
                //다음 오토게임을 진행하려 함
                StartCoroutine(WaitAndTryAutoStart());
            }
        }

        /**
         * 모든 스핀이 끝났을 때의 처리 로직입니다.
         * 오토스핀이 완료되었을 때 창을 다시 띄워주거나, API를 보내거나 합니다.
         * 해당 부분은 상속받아서 처리해야될 것이 없을 거라고 판단 protected로 선언하였습니다.
         */
        protected void OnGameEnd() {
            if (nextTurnCheckRotine != null)
                StopCoroutine(nextTurnCheckRotine);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnGameEnd);
            Master_SlotGameBase.instance.End();
            //if (Master_SlotGameBase.Variable.AutoSpinEnd) {
            //    Master_SlotGameBase.Variable.AutoSpinEnd = false;
            //    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowAutoPlayPopup);
            //}
        }

        /**
         * 다음 오토스핀 시작에 대기시간이 필요할 경우 체크하여 다음 스핀을 시작할 수 있도록 합니다.
         */
        protected virtual IEnumerator WaitAndTryAutoStart() {
            if (!Master_SlotGameBase.instance.Variable.TurboSpin && Master_SlotGameBase.instance.Variable.ResultSum == 0) {
                if (Master_SlotGameBase.instance.Variable.QuickSpin) {
                    if (waitFastNextAutoSpinTime > 0) {
                        yield return new WaitForSeconds(waitFastNextAutoSpinTime);
                    }
                } else {
                    if (waitNextAutoSpinTime > 0) {
                        yield return new WaitForSeconds(waitNextAutoSpinTime);
                    }
                }
            }
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TryStartAuto);
        }
        #endregion

        #region WinAnimationSkip
        /// <summary>
        /// TODO : 왜 이게 필요한지 잘 모르겠음.. 이유가 있어서 추가했을 텐데
        /// </summary>
        protected void WinAnimationSkip() {
            isClickSkipBtn = true;
        }
        #endregion

        #region EndBigwinPopup
        /// <summary>
        /// 빅윈이 끝난 경우, 히트 루프를 멈춰야 합니다.
        /// </summary>
        protected virtual void EndBigwinPopup() {
            isClickSkipBtn = true;
            if (!Master_SlotGameBase.instance.Variable.IsPrevLastTurn()) EndAllReelStopProcess();
        }
        #endregion

        #endregion

        #region OnChangeReel
        /// <summary>
        /// 프리스핀 등의 릴 구성이 바뀌는 경우 호출하여, 기존에 가지고 있던 릴 정보를 버리고, 신규 릴 정보를 가지고 스핀을 할 수 있도록 합니다.
        /// 여기서 릴 매칭이 정상적으로 되지 않으면 서버에서 보내주는 심볼 정보와 클라의 심볼 정보 매칭이 정상적으로 되지 않아 표시에 문제가 생길 수 있습니다.
        /// </summary>
        protected virtual void OnChangeReel(eSpinType spinType) {
            string[][] targetSymbolList = CheckCurrentReel(spinType);

            for (int reelIdx = 0; reelIdx < ReelList.Length; reelIdx++) {
                ReelList[reelIdx].ChangeReel(targetSymbolList[reelIdx], spinType);
            }

            if (Master_SlotGameBase.instance.Status.Horizontal_reel_SymbolList == null) return;

            string[][] targetHorizontalSymbolList = CheckCurrentHorizontalReel(spinType);

            for (int h_reelIdx = 0; h_reelIdx < Horizontal_ReelList.Length; h_reelIdx++) {
                Horizontal_ReelList[h_reelIdx].ChangeReel(targetHorizontalSymbolList[h_reelIdx], spinType);
            }
        }

        /// <summary>
        /// 현재 슬롯이 가지고 있는 릴의 종류를 체크하여 반환합니다.
        /// 슬롯마다 가지고 있는 릴의 종류가 다를 수 있기에 릴의 종류에 따라 대응할 수 있도록 합니다.
        /// </summary>
        protected virtual string[][] CheckCurrentReel(eSpinType spinType) {
            if (Master_SlotGameBase.instance.Variable.Antebet && Master_SlotGameBase.instance.Status.AntebetSymbolList != null) return Master_SlotGameBase.instance.Status.AntebetSymbolList;
            else return Master_SlotGameBase.instance.Status.NormalSymbolList;
        }

        /// <summary>
        /// 현재 슬롯이 가지고 있는 릴의 종류를 체크하여 반환합니다.
        /// 슬롯마다 가지고 있는 릴의 종류가 다를 수 있기에 릴의 종류에 따라 대응할 수 있도록 합니다.
        /// CheckCurrentReel의 가로 릴 변형입니다.
        /// </summary>
        /// <param name="spinType">spinType 변해야 하는 스핀의 릴 타입</param>
        /// <returns>최초 INIT에서 받아온 각 릴의 string 정보</returns>
        protected virtual string[][] CheckCurrentHorizontalReel(eSpinType spinType) {
            return Master_SlotGameBase.instance.Status.Horizontal_reel_SymbolList;
        }
        #endregion

        #region 상위 (Master) 스크립트에서 발생하는 이벤트

        #region TryBet
        /// <summary>
        /// 베팅 시도를 했습니다.
        /// 스핀 버튼이 눌렸을 때 1회만 호출보장되는 이벤트입니다.
        /// </summary>
        protected virtual void TryBet() { }
        #endregion

        #region OnBetReply
        /// <summary>
        /// 서버로부터 BET의 응답을 받았을 때 호출됩니다. (현재까지는 BET / FEATURE 구매 응답 2종류입니다.)
        /// 바로 스핀을 멈추고, 응답의 결과를 보여줄 수 있도록 진행합니다.
        /// </summary>
        protected virtual void OnBetReply() {
            OnGameStart();
        }

        /// <summary>
        /// 각 릴을 멈추기 전, 간단하게 기다려야하는 경우 처리합니다.
        /// 주의 : 멈추기 전에 어떤 행위를 해야하는 경우에는 BeforeStopAnimRoutine을 상속받아 처리하면 됩니다. 여기서 처리하는 것은 의도되지 않았습니다.
        /// </summary>
        protected virtual IEnumerator StopReelRoutine() {
            yield return PlayCenterAni();

            if (!Master_SlotGameBase.instance.Variable.IsForceSkip()) {
                //기본 대기시간
                yield return new WaitForSeconds(startBounceTime * ReelList.Length);
            }
            
            OnStopAllSpinReel();
        }
        protected virtual IEnumerator PlayCenterAni() {
            if (centerAni == null) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnCanSkipSpin);
                yield break;
            }

            int currentTurn = Master_SlotGameBase.instance.Variable.CurrentTurn;
            TurnData turnData = Master_SlotGameBase.instance.Variable.BetResult.turn[currentTurn];
            long prize = turnData.prize;

            // 텀블 슬롯인 경우 해당 턴이후 텀블 포함한 당첨금의 합계로 중앙연출 재생 체크를 한다.
            if (Master_SlotGameBase.instance.isTumble) {
                int addTurn = 0;
                while (true) {
                    addTurn++;
                    if (Master_SlotGameBase.instance.Variable.BetResult.turn.Length <= currentTurn + addTurn)
                        break;

                    if (Master_SlotGameBase.instance.Variable.BetResult.turn[currentTurn + addTurn].exitgame)
                        break;

                    if (!Master_SlotGameBase.instance.Variable.BetResult.turn[currentTurn + addTurn].istumble)
                        break;

                    if (!Master_SlotGameBase.instance.Variable.BetResult.turn[currentTurn + addTurn].istumbleend) {
                        prize += Master_SlotGameBase.instance.Variable.BetResult.turn[currentTurn + addTurn].prize;
                    } else {
                        break;
                    }
                }
            }

            if (prize >= Master_SlotGameBase.instance.Variable.GetTotalBet() * TEMP.Slot.Global_SlotCommonData.SlotWinInfo._bigWinThreshold[0] && !turnData.istumble && centerAni != null) {
                yield return new WaitForSeconds(0.5f);
                centerAni.gameObject.SetActive(true);
                centerAni.AnimationState.SetAnimation(0, "CenterAni", false);
                PlayCenterAniSound();
                yield return new WaitForSeconds(3f);

                centerAni.gameObject.SetActive(false);
            } 
        }
        protected virtual void PlayCenterAniSound() { }
        /// <summary>
        /// 스핀을 멈추도록 명령을 내립니다.
        /// </summary>
        protected virtual void OnStopAllSpinReel() {
            _stopSpinReelRoutine = StartCoroutine(StopSpinReelRoutine());
        }

        /// <summary>
        /// 릴을 실제로 멈추기 전 처리해야 할 피쳐가 존재할 경우 처리하고, 릴을 하나씩 멈추도록 이벤트를 호출합니다.
        /// </summary>
        protected virtual IEnumerator StopSpinReelRoutine() {
            if (WaitBounceTime()) yield return new WaitForSeconds(startBounceTime);
            if (CheckBeforeStopAnimation()) yield return BeforeStopAnimRoutine();

            if (IsForceSkipReelStop() && spinRoutine != null) StopCoroutine(spinRoutine);
            if (!CheckSpecialFeature()) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnCanSkipSpin);

            //하나를 멈춘다.
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnNextReelStop, IsForceSkipReelStop());
        }

        protected virtual bool WaitBounceTime() {
            return Master_SlotGameBase.instance.Variable.IsForceSkip();
            //return false;
        }

        /// <summary>
        /// 보통의 경우, 스핀을 바로 멈추지 않고 처리할 로직이 있다는 것 = 스킵이 불가능함을 의미하기 때문에 일맥상통하여 기본값을 CheckSpecialFeature로 처리합니다.
        /// 슬롯마다 예외사항이 있을 수 있기에 상속받아 처리합니다.
        /// </summary>
        /// <returns>true : 릴 스탑 전, 로직을 실행합니다. false : 기다리지 않고 바로 스핀을 멈춥니다.</returns>
        protected virtual bool CheckBeforeStopAnimation() {
            return CheckSpecialFeature();
        }

        /// <summary>
        /// 기본적으로는 릴 스탑 전 처리할 로직은 따로 없으나, 릴 멈추기 전에 특별한 피쳐가 있을 경우 상속받아 처리합니다.
        /// ex) 도그하우스메가웨이 / 핫피에스타 등 릴 스탑 전, 와일드의 처리가 필요한 경우 등이 있습니다.
        /// </summary>
        protected virtual IEnumerator BeforeStopAnimRoutine() {
            yield break;
        }

        #endregion

        #region OnProgressInfoClear
        protected virtual void OnProgressInfoClear() {
            hasWinDesciptionEnd = false;
            hasWinAnimationEnd = false;
            checkNextTurn = false;
        }
        #endregion

        #endregion

        #region 하위 (Graphic) 스크립트에서 발생하는 이벤트

        #region OnStopEachReel
        /// <summary>
        /// 한 릴이 멈췄을 때 호출됩니다.
        /// </summary>
        /// <param name="reelIdx">reelIdx 멈춘 릴의 인덱스</param>
        /// <param name="isSkip">스킵으로 멈추었는지에 대한 여부</param>
        protected void OnStopEachReel(int reelIdx, bool isSkip) {
            //멈춘곳의 플래그를 올려줌
            _isCheckSpinEnd[reelIdx] = true;

            //모든 릴이 멈췄는지를 체크합니다.
            for (int idx = 0; idx < Master_SlotGameBase.instance.Status.Width + Horizontal_ReelList.Length; idx++) {
                if (false == _isCheckSpinEnd[idx]) {
                    return;
                }
            }

            OnAllSpinEnd(isSkip);
        }

        /// <summary>
        /// 모든 릴이 멈췄기에 그 다음 절차를 진행합니다. (히트 여부 체크, 피쳐 당첨 여부 체크 등등..)
        /// </summary>
        protected virtual void OnAllSpinEnd(bool isSkip) {
            //모든 릴이 멈췄는지를 체크합니다.
            for (int idx = 0; idx < Master_SlotGameBase.instance.Status.Width + Horizontal_ReelList.Length; idx++) {
                if (false == _isCheckSpinEnd[idx]) {
                    return;
                }
            }

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnAllSpinEnd);
            checkNextTurn = false;
            _onEndAllReelRoutine = StartCoroutine(OnEndAllReel());
        }

        /// <summary>
        /// 모든 릴이 멈췄기 때문에 멈춘 이후의 로직을 실행합니다.
        /// 히트 전처리, 빅윈 여부 체크, 피쳐 여부 체크, 히트 루프 연출 전 1회성 히트 재생
        /// 마지막으로 히트 연출 루프 루틴을 실행합니다.
        /// 이 부분은 히트 처리의 핵심적인 흐름을 그대로 담고 있기 때문에, 슬롯마다 상속받을 경우 아주 조심해야합니다.(진짜 특별한 슬롯이 아니라면 상속하는 것을 피하도록 합니다.)
        /// </summary>
        protected virtual IEnumerator OnEndAllReel() {
            int currentTurn = Master_SlotGameBase.instance.Variable.CurrentTurn;

            bool isTumble = Master_SlotGameBase.instance.isTumble && Master_SlotGameBase.instance.Variable.IsTumble.Length > 0 && !Master_SlotGameBase.instance.Variable.IsPrevLastTurn() && Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn + 1];

            // 가로릴이 있을 경우 세로릴의 결과값에 넣어준다.
            InsertHorizontalReelResultSymbol();

            //히트 전처리 ex)연출용 심볼 -> 실제 결과 심볼로 교체
            yield return OnPrehitRoutine();

            //빅윈 정보
            _slotHitInfo = Master_SlotGameBase.instance.Variable.HitInfo;

            (bool, string) featureAni = UseFeatureAnimation();
            bool hasFeature = featureAni.Item1;
            string symbolName = featureAni.Item2;

            bool hasHit = null != _slotHitInfo[currentTurn] && 0 != _slotHitInfo[currentTurn].Length;

            SlotWinInfo winInfo = GetTurnTotalWinInfo(hasFeature, symbolName);
            CheckBigWinSkip(hasFeature, symbolName, winInfo, isTumble);

            if (ExitGameConditionWhenTumble()) {
                OnShowHitResult(winInfo);
                yield break;
            }

            yield return PlayBigwinHit(winInfo);

            if (!hasHit) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.NoHitEvent);
            } else {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.HitEvent);
            }

            if (hasFeature && winInfo.BigWinIndex == 0) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.FeatureHit);
                yield return FeatureHit(true, symbolName);
            }

            if (hasHit && Master_SlotGameBase.instance.Variable.IsCurrentTumble()) {
                // 첫 히트 후 텀블이 진행된 뒤 히트되는 경우 인지하는 시간이 필요하여 딜레이를 추가
                yield return new WaitForSeconds(0.5f);
            }

            //텀블인 경우, 히트연출이 나올 때 다른 팝업들이 전부 꺼집니다. 히트 연출이 나오기 전에 호출되어야 합니다.
            if (hasHit && isTumble) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
            }

            //히트 결과 당첨금 / 빅윈 등의 연출을 재생
            OnShowHitResult(winInfo);

            bool nextTurnIsEnd = Master_SlotGameBase.instance.Variable.CurrentTurn + 1 == Master_SlotGameBase.instance.Variable.TotalTurnCount;
            bool waitNextSpin = Master_SlotGameBase.instance.Variable.RemainAutoSpinCount();

            if (true == hasHit) {
                //일반 스핀 1회 후 그대로 스핀이 마감되었다면 (추가적인 행위를 할 것이 없다면), 바로 상황을 종료시켜야 합니다.
                if (ForceNextTurnWhenHitCondition(winInfo, nextTurnIsEnd, waitNextSpin)) {
                    if (currentTurn == Master_SlotGameBase.instance.Variable.CurrentTurn)
                        CheckNextTurn(eCheckNextTurnType.ForceNextTurn); //연출 나오기전에 풀어줍니다. (마지막)
                }

                if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.MegaWayGame) {
                    yield return OnHitAnimationRoutine(Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn], winInfo, winInfo.BigWinIndex > 0 ? false : true);
                } else {
                    yield return OnHitAnimationRoutine(Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn].IsMultiHit ? Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn] : Master_SlotGameBase.instance.Variable.HitInfo[currentTurn][0], winInfo, winInfo.BigWinIndex > 0 ? false : true);
                }

                if (isTumble) {
                    yield return PlayTumbleAnimation();
                }

                if (!checkNextTurn && winInfo.BigWinIndex <= 0) {
                    if (currentTurn == Master_SlotGameBase.instance.Variable.CurrentTurn)
                        CheckNextTurn(eCheckNextTurnType.HitAnimationEnd);
                }
            }

            //히트된게 없거나 윈영역만 표기해줘야 한다면 여기서 turn end 시켜준다.
            if ((!hasHit || !nextTurnIsEnd) && winInfo.BigWinIndex <= 0) {
                if (Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature()) {
                    yield return new WaitForSeconds(0.5f);
                }
                if (currentTurn == Master_SlotGameBase.instance.Variable.CurrentTurn)
                    CheckNextTurn(ForceNextTurnWhenNoHitCondition() ? eCheckNextTurnType.ForceNextTurn : eCheckNextTurnType.HitAnimationEnd);
            }

            //텀블일 때는 히트애니메이션 루프를 돌 이유가 없습니다.
            if (isTumble == false) {
                yield return HitAnimationLoop(currentTurn, winInfo);
            } else {
                if (currentTurn == Master_SlotGameBase.instance.Variable.CurrentTurn)
                    CheckNextTurn(eCheckNextTurnType.HitAnimationEnd);
            }
        }

        /// <summary>
        /// 가로릴의 결과 심볼들을 각 세로릴에 맞게 ResultSymbolList의 0번째부터 넣어줍니다.
        /// </summary>
        protected virtual void InsertHorizontalReelResultSymbol() {
            for (int reelIdx = 0; reelIdx < ReelList.Length; reelIdx++) {
                ReelList[reelIdx].InsertHorizontalResultSymbol(Horizontal_ReelList);
            }
        }

        /// <summary>
        /// 히트 처리 전에 해줘야 될 로직들이 전부 포함되면 됩니다.
        /// 예를 들어, 가려진 심볼이 등장했다가 공개되어야 하는 경우 / 특정한 조건에 의해 등장 이후 위치가 옮겨진다거나 하는 등...
        /// </summary>
        protected virtual IEnumerator OnPrehitRoutine() {
            yield break;
        }

        /// <summary>
        /// OnEndAllReel 에서, 현재 턴에서 획득한 total wininfo 를 받을때 사용
        /// 특정 경우에 현재 Turn의 모든 윈 정보를 가지고 계산하는 것이 아니고, 히트 중에서 계산을 따로 뺴서 해야되는 경우 별도로 상속받아 처리할 수 있습니다.
        /// 예를 들어 판다포츈2의 경우 골드심볼 금액을 빼고 보여주게 됩니다.
        /// </summary>
        protected virtual SlotWinInfo GetTurnTotalWinInfo(bool hasFeature, string hitFeatureSymbolName) {
            Global_SlotVariable variable = Master_SlotGameBase.instance.Variable;
            int currentTurn = Master_SlotGameBase.instance.Variable.CurrentTurn;

            // TODO :: Json으로 빠른 스킵을 진행했을때 현재의 CurrentTurn이 1개가 늘어난 상태에서 오는 문제가 있음. 
            // 히스토리도 같은 로직으로 돌아가는진 모르겠음... 증상 체크시에는 치트만 생기는 이슈라 일단 보류..
            if (variable.IsTumble[currentTurn] && Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn].Prize == 0) {
                long TumbleAmountPrize = 0;
                for (int turnIdx = currentTurn - 1; turnIdx >= 0; turnIdx--) {
                    if (variable.TurnTotalHit[turnIdx].Prize == 0 || (variable.CurrentSpinType() == eSpinType.FreeSpin && turnIdx == 0)) break;
                    TumbleAmountPrize += variable.TurnTotalHit[turnIdx].Prize;
                }

                if (TumbleAmountPrize > Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn].Prize) {
                    TumbleAmountPrize = Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn].Prize;
                }
                // 텀블했을 때 빅윈의 최소 조건이 만족되면 텀블 전 첫 히트부터 텀블이 끝난 턴까지의 금액 합산해서 빅윈금액으로 표시
                if (TumbleAmountPrize >= variable.GetTotalBet() * Global_SlotCommonData.SlotWinInfo._bigWinThreshold[0]) return SlotWinInfo.CalculateWinInfo(variable.GetTotalBet(), TumbleAmountPrize, hasFeature, hitFeatureSymbolName, currentTurn);
            }
            return SlotWinInfo.CalculateWinInfo(Master_SlotGameBase.instance.Variable.GetTotalBet(), Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn].Prize, hasFeature, hitFeatureSymbolName, currentTurn);
        }

        /// <summary>
        /// 빅윈을 생략해야하는 경우가 있을 경우 사용하나, 거의 대부분 생략하는 경우는 없는 것으로 보입니다.
        /// 사용 시 정말 생략되는게 맞는지 심도깊은 체크가 필요해 보입니다.
        /// </summary>
        protected virtual void CheckBigWinSkip(bool hasFeature, string symbolName, SlotWinInfo winInfo, bool istumble = false) {
            if (istumble) winInfo.BigWinIndex = 0;
        }

        /// <summary>
        /// Tumble시에 exitgame 이 존재할경우 중간에 return 때려버리는 조건...
        /// </summary>
        protected virtual bool ExitGameConditionWhenTumble() {
            int currentTurn = Master_SlotGameBase.instance.Variable.CurrentTurn;
            return Master_SlotGameBase.instance.isTumble && Master_SlotGameBase.instance.Variable.Exitgame[currentTurn];
        }

        /// <summary>
        /// 히트 결과 애니메이션 재생 부분 (하단 당첨금/빅윈같은거)
        /// </summary>
        protected virtual void OnShowHitResult(SlotWinInfo winInfo) {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowWinArea, winInfo);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowBigWinPopupAndWinArea, winInfo);
        }

        /// <summary>
        /// 빅윈 진입 전, 전조 사운드와 전체 히트 연출 1회를 재생합니다.
        /// </summary>
        protected virtual IEnumerator PlayBigwinHit(SlotWinInfo winInfo) {
            if (winInfo.BigWinIndex > 0) {
                Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.BigWinHit);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
                yield return OnHitAnimationRoutine(Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.CurrentTurn], winInfo, true);
            }
        }

        /// <summary>
        /// OnEndAllReel 에서, 현재가 마지막 턴이고, 당첨된 빅윈이 없고, 피쳐가 아닌 경우 CheckNextTurn 에 ForceNextTurn 을 해야 하는 조건.
        /// 임의의 추가조건이 필요할 경우 상속해 구현
        /// </summary>
        protected virtual bool ForceNextTurnWhenHitCondition(SlotWinInfo winInfo, bool nextTurnIsEnd, bool waitNextSpin) {
            return winInfo.BigWinIndex <= 0 && !winInfo.HitFeature && nextTurnIsEnd && !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() && !waitNextSpin;
        }

        /// <summary>
        /// 히트가 된 심볼의 텀블 애니메이션 연출을 실행합니다. 연출이 진행된 후 심볼이 바닥에 닿는 사운드를 출력합니다.
        /// </summary>
        protected virtual IEnumerator PlayTumbleAnimation() {
            float rv = 0;

            for (int h_reelIdx = 0; h_reelIdx < Horizontal_ReelList.Length; h_reelIdx++) {
                bool[] bitArray = new bool[] { };
                for (int i = 0; i < Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.CurrentTurn].BitwiseHitPos.Length; i++) {
                    if (Global_SlotCommonData.ToBooleanArray(Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.CurrentTurn].BitwiseHitPos[i])[0] == true) bitArray[i] = true;
                    else bitArray[i] = false;
                }
                Horizontal_ReelList[h_reelIdx].PlayHitSymbolTumble(bitArray);
            }

            for (int reelIdx = 0; reelIdx < ReelList.Length; reelIdx++) {
                bool[] bitArray = Global_SlotCommonData.ToBooleanArray(Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.CurrentTurn].BitwiseHitPos[reelIdx]);

                rv = Math.Max(rv, ReelList[reelIdx].PlayHitSymbolTumble(bitArray, Horizontal_ReelList));
            }

            if (0 < rv) {
                OnPlayTumbleCrashSound();
            }

            StartCoroutine(PlayTumbleDropSound(TumbleDropSoundDelay()));

            PlayTumbleSound();
            yield return new WaitForSeconds(rv);

            for (int reelIdx = 0; reelIdx < ReelList.Length; reelIdx++) {
                bool[] bitArray = Global_SlotCommonData.ToBooleanArray(Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.CurrentTurn].BitwiseHitPos[reelIdx]);
                ReelList[reelIdx].ReturnHitSymbolTumble(bitArray, Horizontal_ReelList);
            }
        }

        /// <summary>
        /// 텀블이 있을 경우 재생합니다.
        /// </summary>
        protected virtual void PlayTumbleSound() {
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_TumbleHit);
        }

        protected virtual void OnPlayTumbleCrashSound() { }

        protected virtual IEnumerator PlayTumbleDropSound(float delay) {
            yield return new WaitForSeconds(delay);
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_TumbleDrop);
        }
        protected virtual float TumbleDropSoundDelay() {
            Global_SlotVariable variable = Master_SlotGameBase.instance.Variable;
            if (!variable.IsLastTurn() && variable.IsTumble[variable.CurrentTurn + 1] && variable.TurnTotalHit[variable.CurrentTurn + 1].Prize >= variable.GetTotalBet() * Global_SlotCommonData.SlotWinInfo._bigWinThreshold[0])
                return 4.7f;
            return 0.75f;
        }

        /// <summary>
        /// 사전에 수동으로 재생해줘야하는 로직이 전부 끝나고 자동으로 돌아가는 히트 루프 연출 부분입니다.
        /// </summary>
        protected virtual IEnumerator HitAnimationLoop(int currentTurn, SlotWinInfo winInfo) {
            while (true) {
                if (_slotHitInfo == null) {
                    break;
                }

                if (Master_SlotGameBase.instance.Variable.BigwinOn) {
                    yield return OnHitAnimationRoutine(Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn], winInfo);
                    CheckNextTurn(eCheckNextTurnType.HitAnimationEnd);
                    continue;
                }

                if (IsWaitLoop()) {
                    yield return new WaitForSeconds(WaitLoopTime());
                    continue;
                }

                if (!Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn].IsMultiHit) {
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateDescription);
                    yield return new WaitForSeconds(DefaultWaitingTime);
                }

                //피쳐 진입 내에서는 라인별 히트를 굳이 재생하지 않습니다.
                if (IsShowLineInfo(winInfo, currentTurn)) {
                    if (null == _slotHitInfo) {
                        yield break;
                    }

                    int length = _slotHitInfo[currentTurn].Length;

                    for (int idx = 0; idx < length; idx++) {
                        if (null == _slotHitInfo) {
                            yield break;
                        }

                        if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.MegaWayGame) {
                            if (Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn].IsMultiHit) {
                                yield return OnHitAnimationRoutine(_slotHitInfo[currentTurn][idx], winInfo);
                            } else {
                                yield return OnHitAnimationRoutine(Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn], winInfo);
                            }
                        } else {
                            yield return OnHitAnimationRoutine(_slotHitInfo[currentTurn][idx], winInfo);
                        }

                        CheckNextTurn(eCheckNextTurnType.HitAnimationEnd);
                    }
                }

                //피쳐 히트 상황에서는 Total연출은 재생하지 않습니다.
                if (Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn].IsMultiHit && !winInfo.HitFeature) {
                    yield return OnHitAnimationRoutine(Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn], winInfo);
                    CheckNextTurn(eCheckNextTurnType.HitAnimationEnd);
                }

                if (IsLoopFeatureSymbol(winInfo)) {
                    yield return FeatureHit(false, winInfo.HitFeatureSymbolName);
                    CheckNextTurn(eCheckNextTurnType.HitAnimationEnd);
                }
            }
        }

        protected virtual bool IsWaitLoop() {
            return false;
        }

        protected virtual float WaitLoopTime() {
            return 0;
        }

        protected virtual bool IsShowLineInfo(SlotWinInfo winInfo, int currentTurn) {
            return winInfo.HitFeature || !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() || !Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn].IsMultiHit;
        }

        /// <summary>
        /// 텀블일 때는 HitAnimationEnd를 계속 호출해줍니다.
        /// TODO : 텀블일 때 WHILE로 호출하는 로직 제거 필요...
        /// </summary>
        protected IEnumerator TumbleHitLoopRoutine() {
            while (true) {
                yield return new WaitForSeconds(DefaultWaitingTime);
                CheckNextTurn(eCheckNextTurnType.HitAnimationEnd);
            }
        }
        #endregion

        #region OnReelInPlace
        /// <summary>
        /// 릴에서 심볼 움직임이 멈춤.
        /// 특정 상황에서는 버닝이 멈추도록 한번 더 호출해줍니다.
        /// </summary>
        protected virtual void OnReelInPlace(int reelIdx, bool isSkip) {
            if (isClickSkipBtn || reelIdx + 1 >= ReelList.Length + Horizontal_ReelList.Length) {
                Master_SlotGameBase.instance.Sound.StopHPE(SpinSound);

                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.EndReelBurning);
                return;
            }
        }
        #endregion

        #region ReelEndBounce
        /// <summary>
        /// 릴의 도착은 완료되었음. 바운스 시작 상황
        /// </summary>
        /// <param name="reelIdx">reelIdx 멈춘 릴의 인덱스</param>
        protected virtual void ReelEndBounce(int reelIdx, bool isSkip) {
            if (isSkip && reelIdx == Master_SlotGameBase.instance.Status.Width - 1) IsSkipComplete();
        }

        /// <summary>
        /// 스킵이 전부 완료되었을 때 재생되는 별도의 사운드가 있어 재생합니다.
        /// 슬롯마다 특별한 사운드가 존재할 경우 상속받아 처리합니다.
        /// </summary>
        protected virtual void IsSkipComplete() {
            Master_SlotGameBase.instance.Sound.PlaySFX(Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin ? eSlot_Sound.SFX_NM_FreeTurboSpinStop : eSlot_Sound.SFX_NM_TurboSpinStop);
        }
        #endregion

        #region ReelStop
        /// <summary>
        /// 현재 멈출 수 있는 가장 가까운 릴부터 멈추도록 명령을 내립니다.
        /// </summary>
        /// <param name="isSkip"> isSkip 스킵 여부</param>
        protected virtual void ReelStop(bool isSkip) {
            Global_SlotVariable rv = Master_SlotGameBase.instance.Variable;
            bool isPlaySkipSound = false;

            for (int reelIdx = 0; reelIdx < Horizontal_ReelList.Length; reelIdx++) {
                //이미 멈출애들 빼고 멈춰준다.
                if (Horizontal_ReelList[reelIdx].ReelStatus == eReelStatus.WillEnd) {
                    continue;
                }

                if (true == _isCheckSpinEnd[reelIdx]) {
                    continue;
                }
                if (isClickSkipBtn) {
                    Horizontal_ReelList[reelIdx].SetSkip();
                    Horizontal_ReelList[reelIdx].SetBurningReel(false);
                } else if (isSkip) Horizontal_ReelList[reelIdx].SetSkip();

                Horizontal_ReelList[reelIdx].StopSpin(rv.TopEachTurn[rv.CurrentTurn][reelIdx]);
                return; //여기서 return 되는 이유는, 릴이 다음 릴을 멈출 수 있도록 다시 이벤트를 넣어주기 때문입니다. 여기서 릴 멈추는 부분을 대기하지 않고 이벤트에 의지합니다.
            }

            for (int reelIdx = 0; reelIdx < Master_SlotGameBase.instance.Status.Width; reelIdx++) {
                //이미 멈출애들 빼고 멈춰준다.
                if (ReelList[reelIdx].ReelStatus == eReelStatus.WillEnd) {
                    continue;
                }

                if (true == _isCheckSpinEnd[reelIdx + Horizontal_ReelList.Length]) {
                    continue;
                }

                //실제로 멈추는 명령을 내리기 전에, 릴의 속성에 대한 설정을 해주는 단계입니다.
                //스킵, 버닝 등 릴이 멈추기 전에 알아야 되는 값들을 릴에 할당해줍니다.
                if (isClickSkipBtn) {
                    ReelList[reelIdx].SetSkip();
                    ReelList[reelIdx].SetBurningReel(false);
                } else if (CheckIsBurning(reelIdx) && !(Master_SlotGameBase.instance.Variable.TurboSpin && (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.Normal || Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.None)) && !Master_SlotGameBase.instance.Variable.SpacebarDown) {
                    if (isSkip && !isClickSkipBtn) {
                        isPlaySkipSound = true;
                    }

                    ReelList[reelIdx].SetBurningReel(true);
                } else if (isSkip) {
                    ReelList[reelIdx].SetSkip();
                }

                ReelList[reelIdx].StopSpin(rv.TopEachTurn[rv.CurrentTurn][reelIdx + Horizontal_ReelList.Length]);

                if (reelIdx == Master_SlotGameBase.instance.Status.Width - 1) {
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnSkipStopComplete);
                }

                // 여기서 BREAK가 되는 이유는, 릴이 다음 릴을 멈출 수 있도록 다시 이벤트를 넣어주기 때문입니다. 여기서 릴 멈추는 부분을 대기하지 않고 이벤트에 의지합니다.
                break;
            }

            if (true == isPlaySkipSound) {
                Master_SlotGameBase.instance.Sound.PlaySFX(Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin ? eSlot_Sound.SFX_NM_FreeTurboSpinStop : eSlot_Sound.SFX_NM_TurboSpinStop);
            }
        }
        #endregion

        #region NextReelBurningVFX
        /// <summary>
        /// 들어온 릴 번호의 다음 번호의 버닝 여부를 체크하여 버닝 연출을 재생합니다.
        /// </summary>
        /// <param name="reelIdx">reelIdx 현재 멈추는데 성공한 릴의 번호</param>
        protected void NextReelBurningVFX(int reelIdx) {
            if (reelIdx == ReelList.Length - 1) return;

            if (CheckIsBurning(reelIdx + 1) && !(Master_SlotGameBase.instance.Variable.TurboSpin && (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.Normal || Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.None)) && !Master_SlotGameBase.instance.Variable.SpacebarDown) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowReelBurning, reelIdx + 1);
        }
        #endregion

        #endregion

        #region 공통으로 사용하는 로직 (다른 함수에서로부터 참조가 2개 이상인 경우)
        /// <summary>
        /// 현재 턴이 0보다 클 경우 들어오면, 로직 전에 PreBetting을 호출하여 릴을 강제로 돌려줍니다. (릴이 멈춘 상태일 것이기 때문)
        /// </summary>
        protected virtual void OnGameStart() {
            if (Master_SlotGameBase.instance.Variable.CurrentTurn != 0) OnPreBetting();
            TryTurnStart();
        }

        /// <summary>
        /// 본격적인 턴에 대한 처리가 시작됩니다.
        /// </summary>
        protected virtual void TryTurnStart() {
            isClickSkipBtn = false;
            _slotHitInfo = null;
            _isCheckSpinEnd = new bool[Horizontal_ReelList.Length + Master_SlotGameBase.instance.Status.Width];

            //플래그부터 전부 내려주자. 단, 예외사항일 경우엔 스핀을 하지 않았기 때문에 true를 넣어줍니다.
            for (int idx = 0; idx < Horizontal_ReelList.Length; idx++) {
                _isCheckSpinEnd[idx] = CheckSpinException_horizontal(idx);
            }

            //플래그부터 전부 내려주자. 단, 예외사항일 경우엔 스핀을 하지 않았기 때문에 true를 넣어줍니다.
            for (int idx = 0; idx < Master_SlotGameBase.instance.Status.Width; idx++) {
                _isCheckSpinEnd[idx + Horizontal_ReelList.Length] = CheckSpinException(idx);
            }

            PrevStartSetting();
            StopAllAnimation();
            _stopReelRoutine = StartCoroutine(StopReelRoutine());
        }

        /// <summary>
        /// 턴 정보를 받은 직후, 패널 릴내에서 설정해줘야하는 데이터들을 설정해줍니다. 
        /// </summary>
        protected virtual void PrevStartSetting() { }


        /// <summary>
        /// 서버 베팅 요청 보내기 전, 스핀을 돌고 있게 하는 처리입니다.
        /// 서버 응답이 늦어지더라도 릴은 계속해서 돌고 있어야 하기 때문에 그렇습니다.
        /// 다만 TURN이 1회로 끝나지 않고 더 길어진 경우 (ex. 프리스핀) 에는 강제로 1회씩 호출해줘야 자연스럽게 슬롯이 작동합니다.
        /// </summary>
        protected virtual void OnPreBetting() {
            //히트 연출 돌고 있는 걸 멈춥니다.
            StopAllAnimation();
            if (introSoundRoutine != null) {
                StopCoroutine(introSoundRoutine);
                introSoundRoutine = null;
            }

            //슬롯이 돌도록 합니다.
            spinRoutine = StartCoroutine(Spin());
        }

        /// <summary>
        /// 릴에게 스핀을 돌게 하는 명령을 내립니다.
        /// 아주 간단하지만, 예외 사항 체크가 많기 때문에 슬롯마다 관련 함수 오버라이딩을 적절하게 할 수 있도록 해야 합니다.
        /// </summary>
        protected virtual IEnumerator Spin() {
            isClickSkipBtn = false;
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnSpinStart);

            //재생 전 혹시나 무한 재생되고 있는 높이 없도록 체크.
            Master_SlotGameBase.instance.Sound.StopHPE(SpinSound);
            SpinSound = Master_SlotGameBase.instance.Sound.PlayHPE(Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin ? eSlot_Sound.SFX_NM_FreeSpinLooping : eSlot_Sound.SFX_NM_NormalSpinLooping);

            // 세로 릴에 들어간 가로릴의 결과 심볼값을 초기화합니다. ()
            for (int i = 0; i < ReelList.Length; i++) {
                ReelList[i].RemoveHorizontalResultSymbol(Horizontal_ReelList.Length);
            }

            //빠른 스핀일 경우 같이 돌고, 일반 스핀일 경우에는 순서대로 진행되어야 합니다.
            for (int idx = 0; idx < Horizontal_ReelList.Length; idx++) {
                if (CheckSpinException_horizontal(idx)) continue;
                startBounceTime = Horizontal_ReelList[idx].StartSpin();
                if (Master_SlotGameBase.instance.Variable.IsForceSkip()) continue;
                yield return new WaitForSeconds(startBounceTime / 3);
            }

            //빠른 스핀일 경우 같이 돌고, 일반 스핀일 경우에는 순서대로 진행되어야 합니다.
            for (int idx = 0; idx < ReelList.Length; idx++) {
                if (CheckSpinException(idx)) continue;
                startBounceTime = ReelList[idx].StartSpin();
                if (Master_SlotGameBase.instance.Variable.IsForceSkip()) continue;
                yield return new WaitForSeconds(startBounceTime / 3);
            }

            //결과 데이터를 받기전에 스킵이 요청 된 경우가 존재하여, 결과를 받을때까지 기다립니다. 
            while (Master_SlotGameBase.instance.Variable.TotalTurnCount == 0) {
                yield return null;
            }

            //모든 릴이 바운스 완료 = 스킵 가능
            if (!CheckSpecialFeature()) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnCanSkipSpin);
        }

        /// <summary>
        /// 바운스가 끝났다하여 스킵이 전부 가능한 것이 아니라, 특정 슬롯에 따라 스킵이 안될 수도 있습니다.
        /// 예를 들어 스핀 진입 후, 특정 피쳐로 인해 해당 피쳐가 끝날 때까지 기다려야하는 상황 등에서 피쳐를 체크할 때 사용합니다.
        /// 주의 : true을 만약 반환했다면, 적절한 타이밍에 스킵이 가능하도록 해당 위치에 Global_EventSystem.Call(eEventType.OnCanSkipSpin); 을 꼭 넣어줘야 합니다. 안넣을시 스킵이 안 됨
        /// ex) 도그하우스메가웨이 : 레이닝 / 스틱키는 스핀 직후 와일드 등장하는 피쳐이기 때문에 바로 스킵을 할 수 없습니다.
        /// </summary>
        /// <returns>true일 경우 스킵 가능 이벤트를 호출하지 않습니다. false일 경우에는 스킵가능하다는 이벤트를 실행합니다.</returns>
        protected virtual bool CheckSpecialFeature() {
            return false;
        }

        /// <summary>
        /// 다음 스핀을 강제로 스킵해야할 경우 상속받아 처리합니다.
        /// ex) 빅배스보난자메가웨이 바주카 상황
        /// </summary>
        protected virtual bool IsForceSkipReelStop() {
            //return false;
            return Master_SlotGameBase.instance.Variable.IsForceSkip();
        }

        /// <summary>
        /// 각 변수들을 플래그로 세워 다음 턴을 실제로 넘어갈지 말지를 컨트롤합니다.
        /// </summary>
        /// <param name="checkType">Force, hit, Desciption 3개 중 하나가 넘어오며, 그에 따라 처리합니다.</param>
        protected virtual void CheckNextTurn(eCheckNextTurnType checkType) {
            if (checkNextTurn) return;

            if (hasWinDesciptionEnd && checkType == eCheckNextTurnType.HitAnimationEnd) {
                hasWinAnimationEnd = true;
            } else if (checkType == eCheckNextTurnType.WinDescriptionEnd) {
                hasWinDesciptionEnd = true;
            }

            if (checkType == eCheckNextTurnType.ForceNextTurn || (hasWinAnimationEnd && hasWinDesciptionEnd)) {
                OnTurnAnimationEnd();
                return;
            }
        }

        /// <summary>
        /// 피쳐 당첨 시에 최초 히트에 대한 처리
        /// </summary>
        protected virtual IEnumerator FeatureHit(bool playSound, string symbolName) {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
            if (playSound) PlayFeatureHitSound(symbolName);
            yield return OnFeatureSymbolHitRoutine();
        }

        /// <summary>
        /// 릴을 완전히 초기화하기 위한 절차입니다.
        /// 릴의 애니메이션 정지하는 로직 외 다른 초기화는 전부 이곳에서 이뤄집니다.
        /// </summary>
        protected virtual void EndAllReelStopProcess() {
            if (_onEndAllReelRoutine != null) {
                StopCoroutine(_onEndAllReelRoutine);
                _onEndAllReelRoutine = null;
                _slotHitInfo = null;
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateDescription);
            }
        }

        /// <returns>true일 경우 스핀 요청을 하지 않고 건너뜁니다. false일 경우에는 정상적으로 스핀합니다.</returns>
        protected virtual bool CheckSpinException_horizontal(int reelIdx) {
            // 텀블일 시 스핀을 돌지않는 예외처리에 들어갑니다
            if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn] == false) return false;

            return Master_SlotGameBase.instance.Variable.TopEachTurn[Master_SlotGameBase.instance.Variable.CurrentTurn - 1][reelIdx] == Master_SlotGameBase.instance.Variable.TopEachTurn[Master_SlotGameBase.instance.Variable.CurrentTurn][reelIdx];
        }

        /// <summary>
        /// 스핀을 돌지 않는 예외케이스가 있을 경우 체크합니다.
        /// 예를 들어 고정된 심볼이 존재하고, 릴 내에 가득 찼을 경우 스핀을 하지 않는다면 건너뛰면 됩니다.
        /// </summary>
        /// <param name="reelIdx">릴의 인덱스 번호입니다.</param>
        /// <returns>true일 경우 스핀 요청을 하지 않고 건너뜁니다. false일 경우에는 정상적으로 스핀합니다.</returns>
        protected virtual bool CheckSpinException(int reelIdx) {
            //길이가 0인 경우는, 아직 배팅 결과가 오지 않았거나 텀블이 아닌 경우입니다.
            if (Master_SlotGameBase.instance.isTumble == false || Master_SlotGameBase.instance.Variable.IsTumble.Length == 0) return false;

            // 텀블일 시 스핀을 돌지않는 예외처리에 들어갑니다
            if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn] == false) return false;

            // 이전 턴에 히트(텀블)가 된 릴만 스핀을 돌립니다.
            if (Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.CurrentTurn - 1].BitwiseHitPos[reelIdx] == 0) return true;

            return false;
        }

        /// <summary>
        /// 해당 릴이 버닝인지 아닌지를 체크합니다.
        /// </summary>
        protected virtual bool CheckIsBurning(int reelIdx) {
            return false;
        }

        /// <summary>
        /// 피쳐 당첨 여부를 체크합니다.
        /// </summary>
        /// <returns>(당첨 여부, 당첨된 심볼의 이름)</returns>
        protected virtual (bool, string) UseFeatureAnimation() {
            return (false, null);
        }

        /// <summary>
        /// 릴에 재생되고 있는 히트 애니메이션 등을 멈춥니다.
        /// 보통 다음 스핀에 진입할 때 초기화를 위해 호출됩니다.
        /// </summary>
        protected virtual void StopAllAnimation() {
            EndAllReelStopProcess();

            foreach (Graphic_Reel reel in ReelList) {
                reel.StopAllAnimation();
            }
        }

        /// <summary>
        /// 릴별 히트 애니메이션 재생을 시도합니다.
        /// 라인 당 하단 UI 표시 등도 바꿔줘야 하기 때문에 민감하며, 상속받을 경우 세부적으로 잘 다뤄줘야 합니다.
        /// </summary>
        protected virtual IEnumerator OnHitAnimationRoutine(SlotHitInfo hitinfo, SlotWinInfo winInfo, bool isFirstHitRoutine = false) {
            if (HitAnimationSkipCondition(hitinfo, winInfo)) {
                HitAnimationSkipProcess(hitinfo, winInfo, isFirstHitRoutine);
                yield return new WaitForSeconds(NextHitWaitingTime);
                yield break;
            }

            OnStartHitAnimation(hitinfo, isFirstHitRoutine, winInfo);
            float hitAnimTime = 0;

            for (int reelIdx = 0; reelIdx < ReelList.Length; reelIdx++) {
                float animTimer = 0;

                if (null == hitinfo) {
                    break;
                }

                if (reelIdx < hitinfo.BitwiseHitPos.Length) {
                    //히트가 된게 있냐부터 체크
                    if (0 == hitinfo.BitwiseHitPos[reelIdx]) {
                        if (PlayDimAnim) ReelList[reelIdx].PlayDisableSymbolsAll();
                        continue;
                    }

                    bool[] bitArray = ToBooleanArray(hitinfo.BitwiseHitPos[reelIdx]);
                    animTimer = PlayHitSymbols(reelIdx, bitArray);
                    if (PlayDimAnim) PlayDisableSymbols(reelIdx, bitArray);
                } else {
                    //히트정보가 없으면 전부 히트안됨처리
                    if (PlayDimAnim) ReelList[reelIdx].PlayDisableSymbolsAll();
                }

                hitAnimTime = Math.Max(hitAnimTime, animTimer);
            }

            PlayTotalHitSound(hitinfo, isFirstHitRoutine);

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.WinDescription, hitinfo, winInfo);

            if (0 == hitAnimTime) {
                hitAnimTime = DefaultWaitingTime;
            }

            yield return new WaitForSeconds(hitAnimTime);

            for (int reelIdx = 0; reelIdx < ReelList.Length; reelIdx++) {
                ReelList[reelIdx].PlayNoHit();
            }

            HitAnimationSpecialReel();

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateDescription);
            yield return new WaitForSeconds(NextHitWaitingTime);
        }

        /// <summary>
        /// 히트 연출을 재생하지 않고, 건너뛰어야하는 조건을 체크합니다.
        /// 터보나 스페이스바를 누르고 있는 경우에는 히트 연출을 건너뛰는게 맞으나,
        /// </summary>
        protected virtual bool HitAnimationSkipCondition(SlotHitInfo hitinfo, SlotWinInfo winInfo) {
            return (hitinfo.IsMultiHit && winInfo.HitFeature && !Master_SlotGameBase.instance.Status.IsTumble) || ((Master_SlotGameBase.instance.Variable.TurboSpin || Master_SlotGameBase.instance.Variable.SpacebarDown) && !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() && winInfo.BigWinIndex <= 0 && !(!Master_SlotGameBase.instance.Variable.IsPrevLastTurn() && Master_SlotGameBase.instance.Status.IsTumble && Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn + 1]));
        }

        /// <summary>
        /// OnHitAnimationRoutine 에서, hitanimation 이 skip 조건일 때 동작해주는 부분
        /// </summary>
        protected virtual void HitAnimationSkipProcess(SlotHitInfo hitinfo, SlotWinInfo winInfo, bool isFirstHitRoutine) {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.WinDescription, hitinfo, winInfo);
        }

        /// <summary>
        /// 히트애니메이션을 재생하기 전에 셋팅해줘야 될 것들을 넣어줍니다.
        /// 대표적으로는 히트 라인을 표시하는 LINE을 표시해준다거나 하는 등이 있겠습니다.
        /// </summary>
        protected virtual void OnStartHitAnimation(SlotHitInfo hitinfo, bool isFirstHitRoutine, SlotWinInfo winInfo) {
        }

        /// <summary>
        /// 릴에게 심볼들이 히트 애니메이션을 재생하도록 명령합니다.
        /// </summary>
        /// <param name="reelIdx">reelIdx 릴의 인덱스</param>
        /// <param name="bitArray">bitArray 히트 연출을 재생시킬 위치 boolean</param>
        /// <returns>히트 재생 연출의 시간 (이만큼 대기해야 히트 연출 재생이 보장됩니다.)</returns>
        protected virtual float PlayHitSymbols(int reelIdx, bool[] bitArray) {
            return ReelList[reelIdx].PlayHitSymbols(bitArray);
        }

        /// <summary>
        /// 릴에게 심볼들이 DIM 애니메이션을 재생하도록 명령합니다.
        /// (단 이것은 에디터 상 설정값에 따라 호출될수도, 안될수도 있습니다)
        /// </summary>
        protected void PlayDisableSymbols(int reelIdx, bool[] bitArray) {
            ReelList[reelIdx].PlayDisableSymbols(bitArray);
        }

        /// <summary>
        /// 토탈힛 될 때의 전용 사운드를 재생합니다.
        /// </summary>
        /// <param name="hitinfo">히트 정보</param>
        /// <param name="isFirstHitRoutine">isFirstHitRoutine true일 경우 최초 1회 때를 의미합니다. false일 경우는 그 뒤 반복 연출에서 들어오는 것을 의미합니다.</param>
        protected virtual void PlayTotalHitSound(SlotHitInfo hitinfo, bool isFirstHitRoutine = false) { }

        /// <summary>
        /// 일반 릴 위치 상 위에 존재하는 경우, 별도로 같이 재생을 넣어줘야 됩니다.
        /// 이런 스페셜 릴이 있는 슬롯의 경우 상속받아서 애니메이션 재생에 신경쓰도록 합니다.
        /// </summary>
        protected virtual void HitAnimationSpecialReel() { }
        #endregion
    }
}