using DG.Tweening;
using System;
using UnityEngine;
using static TEMP.Slot.ThunderOfOlympus.SoundLibrary_ThunderOfOlympus;
using System.Collections;
using System.Collections.Generic;

namespace TEMP.Slot.ThunderOfOlympus {

    public class Graphic_ThunderOfOlympusReel : Graphic_Reel {
        [SerializeField]
        protected Panel_ThunderOfOlympusReel ParentReel = null;

        List<Tween> postSpinMoveTweenList = new List<Tween>();

        protected override void MakeSymbolList(int topIdx, int maxTargetIdx) {
            _resultSymbolList = new Object_Symbol[RowCount];
            _stopResultSymbolList = new Object_Symbol[RowCount];

            for (int makeIdx = maxTargetIdx; makeIdx >= minTargetIdx; makeIdx--) {
                MakeSymbol(topIdx, makeIdx);
            }
        }

        protected override Object_Symbol MakeSymbol(int topIdx, int makeIdx) {
            //1. topIdx 기준으로 내가 만들어야 할 심볼 Idx를 구합니다. TODO : topIdx말고 그냥 hitSymbolString으로 찾아오면 좀 더 정확함
            int makeSymbolIdx = (topIdx + makeIdx + _reelSymbolList.Length) % _reelSymbolList.Length;

            //2. 내가 만들려고 하는 오브젝트를 심볼리스트에서 찾아옵니다.
            //Object_Symbol targetobj = GetReelSymbol(makeSymbolIdx);

            //3. 해당 오브젝트를 복사해옵니다.
            Object_Symbol result = Global_ResourceManager.GetObjectSymbol().GetComponent<Object_Symbol>();
            result.OnChangeGraphic(_reelSymbolList[makeSymbolIdx], makeSymbolIdx);

            //4. 복사한 오브젝트를 릴 제일 위에 배치합니다.
            PushSymbolFromTumble(result, symbolHeight * (Master_SlotGameBase.instance.Status.Height - makeIdx));

            //5. 결과 심볼은 별도로 관리해야 하기 때문에 _resultSymbolList에 담아줍니다.
            MakeResultSymbol(makeIdx, result);

            //result.MaskGraphicSymbol()?.CloneData(targetobj.GraphicSymbol());

            for (int i = 0; i < _stopResultSymbolList.Length; i++) {
                if (_stopResultSymbolList[i] == null) {
                    _stopResultSymbolList[i] = result;
                    break;
                }
            }

            return result;
        }

        Coroutine postSpinMoveCo;
        /// <summary>
        /// 텀블 스핀은 무한 회전하면 안되고 화면에 존재하는 심볼이 전부 사라지면 서버 응답을 대기합니다.
        /// </summary>
        protected override void SymbolMovementProcessWithPostMove() {
            if (Master_ThunderOfOlympus.instance.Variable.IsForceSkip()) {
                // Get the children of the current GameObject
                Transform[] children = new Transform[transform.childCount];

                //이미 모든 심볼이 다 사라졌습니다.
                if (children.Length == 0) return;

                for (int i = 0; i < transform.childCount; i++) {
                    children[i] = transform.GetChild(i);
                }

                float position = (symbolMoveSpeed * 0.016f);

                //하나씩 돌려줘야 한다.
                for (int childIdx = children.Length - 1; 0 <= childIdx; childIdx--) {
                    Transform child = children[childIdx];

                    //포지션 계산 후에 움직인다.
                    child.localPosition = GetNodeVec3Axis(child, -position);
                }
            } else {
                if (postSpinMoveCo == null)
                    postSpinMoveCo = StartCoroutine(PostMoveCoroutine());
            }
        }

        protected IEnumerator PostMoveCoroutine() {
            for (int symbolIdx = _resultSymbolList.Length - 1; 0 <= symbolIdx; symbolIdx--) {
                if (_spreadBounceStatus == eSpreadBounceStatus.SkipInBouncing) {
                    _resultSymbolList[symbolIdx].transform.localPosition = new Vector3(0, symbolHeight * (-symbolIdx - 1));
                    yield break;
                }

                postSpinMoveTweenList.Add(_resultSymbolList[symbolIdx].transform.DOLocalMove(new Vector3(0, symbolHeight * (-symbolIdx - 1), 0), SYMBOL_SPREAD_DROP_TIMER * 1.75f).SetEase(Ease.InCubic));
                yield return new WaitForSeconds(SYMBOL_SPREAD_ACTION_TIMER);
            }
        }

        protected override float ReturnCheckPosition(Transform node) {
            return symbolStartPos - symbolHeight;
        }

        /// <summary>
        /// GOO 는 defaultAddInReelSymbolCnt 이 0 이다!
        /// </summary>
        public override void InitMaskSymbol() {
            var initSymbols = GetComponentsInChildren<Object_Symbol>();

            // 최초 셋팅되는 보여주기 릴 리스트를 랜덤하게 바꿉니다. 
            if (RandomInitSymbol) {
                for (int i = 0; i < SymbolInitNames.Length; i++) {
                    SymbolInitNames[i] = Master_SlotGameBase.instance.Status.NormalSymbolList[ReelIndex()][UnityEngine.Random.Range(0, Master_SlotGameBase.instance.Status.NormalSymbolList[ReelIndex()].Length)];
                }
            }

            int resultSymbolIdx = 0;
            _resultSymbolList = new Object_Symbol[RowCount];

            int stopSymbolIdx = 0;
            _stopResultSymbolList = new Object_Symbol[_resultSymbolList.Length + 2];

            int InitSymbolIndex = 0;

            for (int idx = (defaultAddInReelSymbolCnt / 2); idx < (defaultAddInReelSymbolCnt / 2) + RowCount; idx++) {
                if (idx < 0) {
                    continue;
                }
                _resultSymbolList[resultSymbolIdx++] = initSymbols[idx];
                _resultSymbolList[resultSymbolIdx - 1].OnPutOnMaskGraphic(SymbolInitNames[InitSymbolIndex++]);
            }

            for (int idx = defaultAddInReelSymbolCnt + RowCount - 1; idx >= 0; idx--) {
                _stopResultSymbolList[stopSymbolIdx++] = _resultSymbolList[idx];
            }

            foreach (Object_Symbol symbol in _resultSymbolList) {
                if (symbol.GetSymbolName() == "M0") {
                    (symbol.GetCurrentSymbol() as Graphic_ThunderOfOlympusMultiply).SetMultiply(UnityEngine.Random.Range(2, 9));
                }
            }
        }

        protected override void ResultSymbolEndEvent() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.NextReelBurningVFX, ReelIndex() - Master_SlotGameBase.instance.Status.HorizontalReelCount);
        }

        /// <summary>
        /// GOO 에서는 결과심볼 생성 후 multiply 심볼이 있다면 해당 심볼들에게 배율을 입력해줘야 한다.
        /// </summary>
        protected override void ResultSymbolPostProcess() {
            base.ResultSymbolPostProcess();


            //if (Master_ThunderOfOlympus.instance.Variable.GetSymbolReel(ReelIndex(), new string[] { "M0", "M1", "M2", "M3", "M4" }) > 0 && !Master_SlotGameBase.instance.Variable.IsCurrentTumble()) {
            //    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowReelBurning, ReelIndex());
            //}

            for (int i = 0; i < _resultSymbolList.Length; i++) {
                long multi = (Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable).GetMulAmount(ReelIndex(), i, Master_SlotGameBase.instance.Status.Width);

                if (multi <= 0) {
                    continue;
                }

                if ((_resultSymbolList[i].MaskGraphicSymbol() as Graphic_ThunderOfOlympusSymbol).SetMultiply(multi)) {
                    if (null != ParentReel) {
                        ParentReel.OnMultiplySymbolAppear(_resultSymbolList[i]);
                    }
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowReelBurning, ReelIndex());
                }
            }
        }
        protected override float PlayAppearSymbols() {
            float rv = 0;
            List<string> symbolName = new List<string>();

            for (int idx = 0; idx < _resultSymbolList.Length; idx++) {
                if (_resultSymbolList[idx] != null) {
                    float timer = _resultSymbolList[idx].PlayAppearAnim();
                    rv = Math.Max(timer, rv);

                    if (0 < timer) {
                        symbolName.Add(_resultSymbolList[idx].GetSymbolName());
                    }
                }
            }

            if (null != symbolName && 0 < symbolName.Count) {
                PlayAppearSound(symbolName);
            }

            return rv;
        }
        public Object_Symbol GetResultSymbol(int index) {
            return _resultSymbolList[index];
        }

        /// <summary>
        /// 특정한 index 의 resultsymbollist 에 있는 심볼의 hit 애니메이션을 재생한다.
        /// </summary>
        /// <param name="symbolIdx"></param>
        public float PlayHitSymbolIndex(int symbolIdx) {
            float rv = 0;
            List<string> symbolName = new List<string>();

            if (_resultSymbolList[symbolIdx] != null) {
                rv = Math.Max(_resultSymbolList[symbolIdx].PlayHitAnim(), rv);
                symbolName.Add(_resultSymbolList[symbolIdx].GetSymbolName());
            }

            if (0 < symbolName.Count) {
                PlayHitSound(symbolName);
            }

            return rv;
        }

        /// <summary>
        /// GOO 에서는 multiply 심볼만 제외하고 idle animation 재생시켜야 한다.
        /// </summary>
        public override void StopAllAnimation() {
            foreach (Object_Symbol symbol in _resultSymbolList) {
                if (null == symbol) {
                    continue;
                }

                //if (true == symbol.MaskGraphicSymbol().symbolName.StartsWith("M")) {
                //    continue;
                //}

                symbol.PlayIdleAnim();
            }
        }

        /// <summary>
        /// GOO 에서는 multiply 심볼만 제외하고 idle animation 재생시켜야 한다.
        /// </summary>
        public override void PlayNoHit() {
            //foreach (Object_Symbol symbol in _resultSymbolList) {
            //    if (null == symbol) {
            //        continue;
            //    }

            //    if (true == symbol.MaskGraphicSymbol().symbolName.StartsWith("M")) {
            //        continue;
            //    }

            //    symbol.PlayNoHit();
            //}
        }

        protected override void PlayTumbleDropSound() { }
        /// <summary>
        /// 릴 멈춤 외 스캐터 등장 사운드 출력 필요
        /// </summary>
        protected override void PlayStopSound() {
            base.PlayStopSound();

            // 터보모드일 땐 아래의 행위를 하지 않음.
            if (true == Master_SlotGameBase.instance.Variable.TurboSpin || true == Master_SlotGameBase.instance.Variable.SpacebarDown) {
                return;
            }

            bool isHasS1 = false;

            // 이 릴에서 S1 이 존재한가 먼저 체크.
            for (int i = 0; i < _resultSymbolList.Length; i++) {
                if (_resultSymbolList[i].GetSymbolName() == "S1") {
                    isHasS1 = true;
                    break;
                }
            }

            if (isHasS1 == false) {
                return;
            }

            // 스캐터 당첨 기대감이 있는지 체크
            int s1SymbolCount = 0;

            for (int i = 0; i <= ReelIndex(); i++) {
                s1SymbolCount += Master_SlotGameBase.instance.Variable.GetSymbolReel(i, new string[] { "S1" });
            }

            // 최소 일반은 릴 6개중 4개, 프리스핀은 릴 6개중 3개 출현해야 프리스핀 획득
            if (s1SymbolCount < ReelIndex() - (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin ? 2 : 1)) {
                return;
            }

            switch (s1SymbolCount) {
                case 1:
                    Master_SlotGameBase.instance.Sound.PlaySFX(GOO_Sound.SCATTER_APPEAR_1);
                    break;

                case 2:
                    Master_SlotGameBase.instance.Sound.PlaySFX(GOO_Sound.SCATTER_APPEAR_2);
                    break;

                case 3:
                    Master_SlotGameBase.instance.Sound.PlaySFX(GOO_Sound.SCATTER_APPEAR_3);
                    break;

                case 4:
                    Master_SlotGameBase.instance.Sound.PlaySFX(GOO_Sound.SCATTER_APPEAR_4);
                    break;

                case 5:
                    Master_SlotGameBase.instance.Sound.PlaySFX(GOO_Sound.SCATTER_APPEAR_5);
                    break;

                case 6:
                    Master_SlotGameBase.instance.Sound.PlaySFX(GOO_Sound.SCATTER_APPEAR_6);
                    break;
            }
        }

        /// <summary>
        /// GOO 에서는 피쳐가 바뀌더라도 changereel 을 하지 않음!!
        /// 그래서 _reelSymbolList 에 들어가있는 심볼 개수와 수식에서 계산하는 GetTumbleHitCount 등과 간극이 있을 수 있다.
        /// 따라서 이 함수를 통해 적절히 재조정 해줄 필요가 있다.
        /// </summary>
        protected override int GetTumbleHitCount() {
            ThunderOfOlympusVariable variable = Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable;
            int reelLength = _reelSymbolList.Length;

            if (variable.CurrentSpinType() == eSpinType.FreeSpin) {
                reelLength = Master_SlotGameBase.instance.Status.FreeSymbolList[ReelIndex()].Length;
            }

            switch (variable.GameReelType[variable.CurrentTurn]) {
                case "reelbuyfree":
                    reelLength = (Master_SlotGameBase.instance.Status as ThunderOfOlympusStatus).BuyFreeSymbolList[ReelIndex()].Length;
                    break;

                case "reelantebet":
                    reelLength = Master_SlotGameBase.instance.Status.AntebetSymbolList[ReelIndex()].Length;
                    break;

                case "reelfreeantebet":
                    reelLength = Master_SlotGameBase.instance.Status.AntebetFreeSymbolList[ReelIndex()].Length;
                    break;
            }

            return (variable.TopEachTurn[variable.CurrentTurn - 1][ReelIndex()] - variable.TopEachTurn[variable.CurrentTurn][ReelIndex()] + reelLength) % reelLength;
        }

        protected override int GetTumbleTargetIdx(int hitCount) {
            ThunderOfOlympusVariable variable = Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable;
            int reelLength = _reelSymbolList.Length;

            if (variable.CurrentSpinType() == eSpinType.FreeSpin) {
                reelLength = Master_SlotGameBase.instance.Status.FreeSymbolList[ReelIndex()].Length;
            }
            return (variable.TopEachTurn[variable.CurrentTurn][ReelIndex()] + minTargetIdx + hitCount - 1 + reelLength) % reelLength;
        }


        /// <summary>
        /// PB 에서는 처음 init 시에 심볼 이름이 M0 으로 되어있는 것들이 그때그때 능동적으로 다른 심볼 이름으로 바뀜
        /// 그래서 이 프로세스의 3번 행동 에서 때에 따른 적절한 이름으로 다시받아야함.
        /// </summary>
        protected override Object_Symbol MakeTumbleSymbol(int topIdx, int makeIdx, int hitCount) {
            //1. topIdx 기준으로 내가 만들어야 할 심볼 Idx를 구합니다. TODO : topIdx말고 그냥 hitSymbolString으로 찾아오면 좀 더 정확함
            int makeSymbolIdx = (topIdx + makeIdx + _reelSymbolList.Length) % _reelSymbolList.Length;

            //2. 내가 만들려고 하는 오브젝트를 심볼리스트에서 찾아옵니다.
            //Object_Symbol targetobj = GetReelSymbol(makeSymbolIdx);

            //3. 해당 오브젝트를 복사해옵니다.
            Object_Symbol result = Global_ResourceManager.GetObjectSymbol().GetComponent<Object_Symbol>();

            ThunderOfOlympusVariable variable = Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable;

            // length 와 idx 의 차이 때문에 1 을 빼야 함.
            int hitsymbolIdx = hitCount + makeIdx - 1;

            // [주의] 엔진 처럼 심볼 리스트에서 가져오기에는 멀티 심볼의 종류가 맞지않아서 결과를 가져다가 바꿔줘야함. 
            string symbolName = variable.SymbolString()[variable.CurrentTurn][hitsymbolIdx * Master_SlotGameBase.instance.Status.Width + ReelIndex()].ToUpper();

            result.OnChangeGraphic(symbolName, makeSymbolIdx);

            //4. 복사한 오브젝트를 릴 제일 위에 배치합니다.
            PushSymbolFromTumble(result, symbolHeight * (Master_SlotGameBase.instance.Status.Height - makeIdx));

            //5. 결과 심볼은 별도로 관리해야 하기 때문에 _resultSymbolList에 담아줍니다.
            MakeResultSymbol(makeIdx, result);

            //result.MaskGraphicSymbol().CloneData(targetobj.GraphicSymbol());

            for (int i = 0; i < _stopResultSymbolList.Length; i++) {
                if (_stopResultSymbolList[i] == null) {
                    _stopResultSymbolList[i] = result;
                    break;
                }
            }

            return result;
        }
        public override void OnClickSkip() {
            base.OnClickSkip();
            if (postSpinMoveCo != null) {
                StopCoroutine(postSpinMoveCo);
                postSpinMoveCo = null;
            }
            //스핀 루틴부터 멈춤
            if (postSpinMoveTweenList != null) {
                for (int i = 0; i < postSpinMoveTweenList.Count; i++) {
                    postSpinMoveTweenList[i]?.Kill();
                }
            }
        }
        /// <summary>
        /// PB의 stop routine 시 애니메이션은 일반 슬롯과 다르게 바운스가 각 result 심볼마다 따로따로 들어간다
        /// 그래서 재정의해 애니메이션 대응을 새로 한다.
        /// </summary>
        protected override IEnumerator SymbolStopRoutine(int topIdx) {
            postSpinMoveCo = null;

            InitSymbolListData();

            int maxTargetIdx = RowCount - 1 + defaultAddInReelSymbolCnt / 2;
            minTargetIdx = (Master_SlotGameBase.instance.Variable.IsForceSkip() ? 0 : -1 * (defaultAddInReelSymbolCnt / 2)) - defaultAddInReelSymbolCnt;

            MakeSymbolList(topIdx, maxTargetIdx);

            //결과 심볼에 뭔가 처리를 해야 하는 경우
            ResultSymbolPostProcess();

            // 심볼 전처리 필요
            PreProcessOnSpreadSymbol();

            // SymbolPostMoveRoutine 에서 spread bounce 로직이 돌아감!!
            yield return SymbolPostMoveRoutine();

            //결과 심볼 셋팅후의 이벤트를 실행합니다.
            ResultSymbolEndEvent();

            //하나씩 맞추면서 멈춰준다.
            ResultSymoblAfterProcess();

            //심볼 appear 애니메이션 재생
            float appearTime = PlayAppearSymbols();

            yield return new WaitForSeconds(symbolEndBounceTime);

            //심볼들은 제자리에 들어갔다.
            OnReelInPlace();

            if (!isSkip) yield return new WaitForSeconds(appearTime - symbolEndBounceTime < 0 ? 0 : appearTime - symbolEndBounceTime);

            //멈추기 끝
            ReelEndEvent();
        }


        protected override IEnumerator SymbolPostMoveRoutine() {
            if (!Master_SlotGameBase.instance.isTumble)
                yield break;

            // 터보, 퀵스핀 관련 대응부터 해주자
            if (!Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() && (Master_SlotGameBase.instance.Variable.TurboSpin || Master_SlotGameBase.instance.Variable.QuickSpin)) {
                OnSkipContinuously();
            }

            switch (_spreadBounceStatus) {
                case eSpreadBounceStatus.None:
                    // 스킵이 아닌 일반 상태라면 tween 을 제작해줌..
                    _spreadBounceStatus = eSpreadBounceStatus.NormalBouncing;
                    _spreadTweenList = new Tween[_resultSymbolList.Length];
                    for (int symbolIdx = _resultSymbolList.Length - 1; 0 <= symbolIdx; symbolIdx--) {
                        SymbolSpreadBounceProcess(symbolIdx, symbolIdx == _resultSymbolList.Length - 1);
                        yield return new WaitForSeconds(SYMBOL_SPREAD_ACTION_TIMER);
                    }

                    _spreadBounceStatus = eSpreadBounceStatus.BounceWaiting;

                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ReelEndBounce, ReelIndex(), isSkip);
                    break;

                case eSpreadBounceStatus.SkipInBouncing:
                    // 스킵된 상태면 위치만 조정해줌..
                    for (int symbolIdx = _resultSymbolList.Length - 1; 0 <= symbolIdx; symbolIdx--) {
                        _resultSymbolList[symbolIdx].transform.localPosition = new Vector3(0, symbolStartPos + symbolHeight * (_resultSymbolList.Length - symbolIdx - 1));
                    }

                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ReelEndBounce, ReelIndex(), isSkip);

                    // 마지막 드랍까지 1회 기다림.
                    yield return new WaitForSeconds(SYMBOL_SPREAD_DROP_TIMER);
                    break;

                case eSpreadBounceStatus.SkipContinuously:
                    _spreadTweenList = new Tween[_resultSymbolList.Length];
                    // 사전 스킵된 상태면 심볼별 대기 없이 바로 전부 내려줌.
                    for (int symbolIdx = _resultSymbolList.Length - 1; 0 <= symbolIdx; symbolIdx--) {
                        SymbolSpreadBounceProcess(symbolIdx);
                    }

                    yield return new WaitForSeconds(SYMBOL_SPREAD_DROP_TIMER);
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ReelEndBounce, ReelIndex(), isSkip);
                    break;
            }

            // _spreadBounceStatus 가 SpreadBounceStatus.None 으로 초기화되는 곳은 여기가 아닌 ReelEndEvent 이다!!
        }

        /// <summary>
        /// 릴 완전 종료시에 spreadbounce 상태도 초기화 시킨다.
        /// </summary>
        protected override void ReelEndEvent() {
            base.ReelEndEvent();
            _spreadBounceStatus = eSpreadBounceStatus.None;
        }

        /// <summary>
        /// spread bounce 연출상 무조건 바운스를 한다. 하지 않는 경우는 없다
        /// </summary>
        protected override bool CheckStartBounce() {
            return true;
        }

        /// <summary>
        /// PB 에서는 turbo 시 시작 바운스 시간을 따로 줄이지 않는다.
        /// </summary>
        protected float GetSpinStartBounceTime() {
            return symbolStartBounceTime;
        }

        /// <summary>
        /// PB 에서는 텀블시 릴 사이 간격을 0.1 초로 조정해준다.
        /// </summary>
        protected override float GetWaitNextReelStop() {
            if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn]) {
                return 0.05f;
            }

            return SYMBOL_SPREAD_DROP_TIMER * 0.5f;
        }

    }
}
