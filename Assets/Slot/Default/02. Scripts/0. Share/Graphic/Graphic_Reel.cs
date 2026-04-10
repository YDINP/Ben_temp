using DG.Tweening;
using TEMP.Sound;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TEMP.Slot {
    public enum eSpreadBounceStatus {
        None = 0,
        NormalBouncing = 1,
        BounceWaiting = 2,
        SkipInBouncing = 3,         // 릴이 1개라도 멈추기 시작하였을 때 스킵을 누르면 바로 스킵
        SkipContinuously = 4,       // 즉시 스킵이 아닌, 이미 스킵이 눌러져 있어서 부드럽게 스킵되는 상태
    }
    /// <summary>
    /// 슬롯 내 릴을 컨트롤 합니다.
    /// 릴에 포함된 심볼을 관리하게 됩니다. (연출 재생, 스핀, 바운스 등등..)
    /// </summary>
    public class Graphic_Reel : MonoBehaviour {
        /// <summary>
        /// 최초 셋팅되는 심볼을 랜덤하게 배치합니다.
        /// </summary>
        public bool RandomInitSymbol = true;

        /// <summary>
        /// 최초 화면 로드 시, 셋팅되어야하는 심볼들의 리스트입니다.
        /// TODO : 베팅 기록이 있는 유저가 접속한 경우, 가장 최신 기록을 불러와서 해당 심볼 기록으로 바꿔줘야 합니다.
        /// </summary>
        public string[] SymbolInitNames;

        /// <summary>
        /// 해당 릴이 화면에서 보이는 심볼의 갯수입니다.
        /// 주의할 점은 Master_Slot.Varaible에 있는 Height과는 다를 수 있다는 점이고, Master_Slot.Variable.Height는 이 스크립트내에서는 접근하면 안됩니다. (릴 번호에 따라 RowCount가 다를 수도 있고, 특수케이스가 많기 때문에)
        /// </summary>
        public int RowCount = 3;

        /// <summary>
        /// 심볼 하나의 높이입니다. 해당 높이만큼 간격을 두고 심볼을 배치하게 됩니다.
        /// </summary>
        public float symbolHeight = 2.54f;

        /// <summary>
        /// 제일 하단의 심볼위치를 배정합니다. 보통은 -symbolHeight/2 가 들어갔을 때 큰 문제는 없습니다.
        /// </summary>
        public float symbolStartPos = -1.27f;

        /// <summary>
        /// 스핀 시, 릴이 움직이는 속도를 조정합니다.
        /// 슬롯마다 그 느낌을 살리기 위한 속도가 다르기 때문에 세부적으로 조정하도록 합니다.
        /// </summary>
        public float symbolMoveSpeed = 20;

        /// <summary>
        /// 스핀 시도 시, 심볼이 어디까지 올라갔다가 내려갈지에 대한 바운스 높이입니다.
        /// 간헐적으로 반동 자체를 주지 않는 경우도 있으니, 슬롯마다 세부적으로 조정해야합니다.
        /// </summary>
        public float symbolStartBounceHeight = 2;

        /// <summary>
        /// 스핀이 완료되어 결과 심볼들이 원하는 위치에 도착한 뒤, 어디까지 내려갔다 다시 돌아올지에 대한 바운스 높이입니다.
        /// Turbo 모드일 때는 /2 값으로 계산됩니다.
        /// 결과 바운스에 대해서도 슬롯마다 세부적으로 조정해야될 필요가 있습니다.
        /// </summary>
        public float symbolEndBounceHeight = 4f;

        /// <summary>
        /// 심볼 시작 시 바운스에 대해서, 시간을 설정합니다.
        /// Turbo일 경우 /2 값으로 계산됩니다.
        /// </summary>
        public float symbolStartBounceTime = 0.1f;

        /// <summary>
        /// 심볼 도착 시 바운스에 대해서, 시간을 설정합니다.
        /// </summary>
        public float symbolEndBounceTime = 0.1f;

        /// <summary>
        /// 화면 바깥쪽에 만들어질 추가 심볼에 대한 갯수입니다.
        /// TODO : 원래 의도는 2개를 디폴트로 하되, 연출적인 문제로 더 늘리고 싶을 경우 수치를 조정할 수 있게 한 것이나 현재 수치 변경 시 작동 비정상적인 버그가 있음. (수정 예정)
        /// </summary>
        public int defaultAddInReelSymbolCnt = 2;

        /// <summary>
        /// 이 릴과 다음 릴 사이의 멈추는 간격 타이머.
        /// GetWaitNextReelStop 에서 사용중.
        /// </summary>
        public float StopNextReelTimer = 0.3f;

        /// <summary>
        /// 각 심볼 하나하나 떨어질때의 간격. default : 0.05 초 간격으로 각각의 심볼이 떨어지기 시작
        /// </summary>
        protected readonly float SYMBOL_SPREAD_ACTION_TIMER = 0.05f;

        /// <summary>
        /// 각 심볼이 바닥까지 떨어질때의 시간. default: 0.1 초만에 심볼은 목표한 바닥 + 바운스 되는 위치까지 떨어진다.
        /// </summary>
        protected readonly float SYMBOL_SPREAD_DROP_TIMER = 0.2f;

        /// <summary>
        /// 각 심볼이 바운스되는 시간. default: 0.07 초 만에 심볼은 바운스된 위치에서 적절한 위치로 되돌아온다.
        /// </summary>
        protected readonly float SYMBOL_SPREAD_BOUNCE_TIMER = 0.07f;

        protected eSpreadBounceStatus _spreadBounceStatus = eSpreadBounceStatus.None;
        public eSpreadBounceStatus SpreadBounceStatus {
            get { return _spreadBounceStatus; }
        }

        protected Tween[] _spreadTweenList;

        /// <summary>
        /// 현재 릴의 정보를 기반으로 만들어진 심볼을 전부 담고 있습니다.
        /// 스핀 도중, 다음 심볼의 정보를 가지고 해당 변수에 접근하여 심볼을 빼갑니다. 물론, 범위를 벗어난 심볼의 반환도 이쪽으로 이뤄집니다.
        /// 한 릴의 모든 정보를 담고 있기에, 보여줘야하는 릴의 타입이 변경될 경우 (Normal -> Free 등) 내용물 변경이 이뤄질 수도 있습니다.
        /// </summary>
        protected string[] _reelSymbolList = null;

        /// <summary>
        /// 스핀을 계속적으로 돌려주는 코루틴입니다.
        /// </summary>
        protected Coroutine _spinCoroutine = null;

        /// <summary>
        /// 스핀을 멈추는 코루틴입니다.
        /// </summary>
        protected Coroutine _stopSpinRoutine = null;

        /// <summary>
        /// 현재 릴이 가지고 있는 스핀타입의 정보입니다.
        /// 현재 릴 타입 = 새로요청온 타입 이 같은 경우에는 릴 정보를 갱신하지 않습니다.
        /// </summary>
        protected eSpinType _currentSpinType = eSpinType.None;

        /// <summary>
        /// 특정 타이밍의 요청으로 그 때 당시의 릴 정보를 저장해둔 변수입니다.
        /// 보통은 프리스핀 진입 전 상황을 저장하고, 진입 후 다시 되돌릴 때 사용할 수 있습니다. (사용 안하는 케이스도 많습니다)
        /// </summary>
        protected string[] _snapShotList;

        /// <summary>
        /// 현재 릴의 상태입니다.
        /// None, Spining, WaitForStop, WillEnd 4종류가 존재합니다.
        /// 각 상태에 따라, 중간 스킵 요청이 들어왔을 때의 대응이 달라질 수 있습니다.
        /// 혹은 연출 재생에서도 상태에 따라 컨트롤됩니다.
        /// </summary>
        protected eReelStatus _reelStatus = eReelStatus.None;
        public eReelStatus ReelStatus {
            get { return _reelStatus; }
        }

        /// <summary>
        /// 한번 스핀했을 때 당첨된 결과의 심볼들 (화면에 보여지는 심볼들만 포함됩니다)
        /// </summary>
        protected Object_Symbol[] _resultSymbolList = new Object_Symbol[] { };
        public virtual Object_Symbol[] ResultSymbolList {
            get { return _resultSymbolList.ToArray(); }
        }

        /// <summary>
        /// 스핀이 정지할 때 만들어진 모든 심볼들 (_resultSymbolList를 포함하고 있고, 화면 바깥쪽 심볼들까지 포함된 개념입니다)
        /// </summary>
        protected Object_Symbol[] _stopResultSymbolList = new Object_Symbol[] { };

        /// <summary>
        /// 특정한 이유로 결과 심볼들의 object symbol 을 저장해놓을 필요가 있을 때 사용할 버퍼.
        /// restore 하거나 _resultSymbolList 가 초기화될 때 같이 초기화 된다.
        /// </summary>
        protected Object_Symbol[] _backupSymbolList;
        public virtual Object_Symbol[] BackupSymbolList {
            get { return _backupSymbolList; }
        }

        /// <summary>
        /// 초기 바운스 트윈을 저장합니다.
        /// 스킵 시 바운스 트윈을 바로 중단합니다.
        /// TODO : 아마 오브젝트를 담는 것으로 바꿔야할듯?
        /// </summary>
        protected Tween[] spinTween;

        /// <summary>
        /// 스킵요청이 들어온 경우 해당 릴의 상태값을 스킵으로 바꾸어, 그에 대한 대응을 해줍니다.
        /// 스킵 -> 스킵 관련함수 실행 이런 느낌이 아니라, 스킵 -> 스킵 변수 true
        /// 기존에 돌던 로직에서 skip일 경우에 대한 분기점 체크의 흐름
        /// </summary>
        protected bool isSkip = false;
        public virtual bool IsSkip {
            get { return isSkip; }
        }

        public virtual void SetSkip() {
            if (ReelStatus != eReelStatus.None) isSkip = true;
        }

        /// <summary>
        /// OnSkipAllSpinReel 을 통해 setskip 을 한 순간 호출되는 함수
        /// </summary>
        public virtual void OnClickSkip() {
            SetSkip();
        }

        /// <summary>
        /// Skip과 비슷하게 작동되는 Burning 상태입니다.
        /// </summary>
        protected bool isburning = false;
        public virtual bool IsBurning {
            get { return isburning; }
        }
        public virtual void SetBurningReel(bool active) {
            isburning = active;
        }

        protected int minTargetIdx = 0;

        /// <summary>
        /// 현재 릴의 인덱스를 반환합니다. (node내의 자식 번호가 곧 나의 인덱스입니다.)
        /// </summary>
        /// <returns>릴의 인덱스</returns>
        public virtual int ReelIndex() {
            return transform.GetSiblingIndex() + Master_SlotGameBase.instance.Status.HorizontalReelCount;
        }

        /// <summary>
        /// 릴을 바꿔주는 과정에서 _reelSymbolList에 새로운 심볼들을 넣어줍니다.
        /// 여기서 기본적으로 새로운 노드들의 활성화가 false로 바뀌기 때문에, 추후 관련 심볼을 별도로 꺼내 쓸 때, active = true로 바꿔줘야 한다는 부분을 놓치는 경우가 많으니 체크 필요
        /// </summary>
        protected virtual void AddReelSymbolList(string symbol) {
            // Create a new array with increased size
            string[] newArray = new string[_reelSymbolList.Length + 1];

            // Copy the elements to the new array, starting from index 1
            Array.Copy(_reelSymbolList, 0, newArray, 1, _reelSymbolList.Length);

            // Insert the new symbol at the beginning
            newArray[0] = symbol;
        }

        /// <summary>
        /// 특정 심볼을 릴 내부에서 외부로 옮깁니다. (릴 내에 있으면, 스핀할 때 같이 돌면서 계산되기 때문에 영향이 없는 쪽으로 뺍니다)
        /// 만약 해당 심볼이 기존 reelSymbolList에 없던 심볼이라면 (기존 릴에 없던 피쳐 등으로 인해 새롭게 추가된 심볼) 완전히 제거하여, 리소스에 반환합니다.
        /// </summary>
        protected virtual void ReturnRootParent(Object_Symbol symbol) {
            if (null == symbol) {
                return;
            }

            int resultIdx = Array.IndexOf(_resultSymbolList, symbol);
            int showIdx = Array.IndexOf(_stopResultSymbolList, symbol);
            if (resultIdx != -1) _resultSymbolList[resultIdx] = null;
            if (showIdx != -1) _stopResultSymbolList[showIdx] = null;

            Global_ResourceManager.ReturnResourcePrefab(symbol, symbol.gameObject.name);
            return;

            //symbol.transform.SetParent(transform.parent); //일단 부모쪽에 셋팅합니다.
            //symbol.gameObject.SetActive(false);

            //if (!_reelSymbolList.Contains(symbol.GetSymbolName())) {
            //    Global_ResourceManager.ReturnResourcePrefab(symbol, symbol.gameObject.name);
            //}
        }

        /// <summary>
        /// 릴에 심볼을 추가합니다.
        /// 심볼을 추가할 때 아래서부터 위로 쌓이는 형식이므로 사용할 때 생각이 필요합니다.
        /// </summary>
        protected virtual void PushSymbol(Object_Symbol symbol, float nextAddHeight) {
            if (null == symbol) {
                return;
            }

            // 내 밑으로 parent 를 바꿔줌
            symbol.transform.SetParent(transform);

            // 포지션 조정
            symbol.transform.localPosition = GetPushedSymbolPosition(nextAddHeight);
            symbol.transform.localScale = Vector3.one;

            // 제일 위로 올림
            symbol.OnSymbolToTop();
            symbol.gameObject.SetActive(true);
        }

        /// <summary>
        /// PushSymbol 에서 들어온 symbol 에 대해 포지션을 지정해줄때 사용하는 함수.
        /// </summary>
        protected virtual Vector3 GetPushedSymbolPosition(float nextAddHeight) {
            //지금 들어온건 제일 위에 쌓아준다.
            if (transform.childCount == 1) {
                return new Vector3(0, (symbolStartPos + nextAddHeight * (transform.childCount - 1)));
            } else {
                return new Vector3(0, (transform.GetChild(0).localPosition.y + nextAddHeight));
            }
        }

        /// <summary>
        /// 이 릴의 심볼들을 특정한 심볼 리스트로 교체해줍니다.
        /// 예를 들어 노말 -> 프리릴로 변경
        /// 심볼을 추가할 때 아래서부터 위로 쌓이는 형식임에 주의하자.
        /// </summary>
        public virtual void ChangeReel(string[] targetSymbols, eSpinType spinType) {
            if (CantChangeReelType(spinType)) {
                return;
            }

            _currentSpinType = spinType;

            if (_stopResultSymbolList != null) {
                for (int i = 0; i < _stopResultSymbolList.Length; i++) {
                    if (_stopResultSymbolList[i] == null) continue;
                    _stopResultSymbolList[i].transform.SetParent(transform);
                }
            }

            // Get the children of the current GameObject
            Transform[] children = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++) {
                children[i] = transform.GetChild(i);
            }

            // Sort the children based on their Y positions
            Array.Sort(children, (a, b) => b.localPosition.y.CompareTo(a.localPosition.y));

            // Update the sibling index of each child
            for (int i = 0; i < children.Length - 1; i++) {
                children[i].SetSiblingIndex(i);
            }

            //저장 끝
            ClearSymbol();

            _reelSymbolList = targetSymbols;

            if (transform.childCount >= defaultAddInReelSymbolCnt + RowCount) return;

            //딱 필요한 크기만큼만 내 자식으로 불러와서 보여줍니다.
            for (int idx = RowCount + defaultAddInReelSymbolCnt - 1; idx >= 0; idx--) {
                PushSymbol(GetReelSymbol(idx), symbolHeight);
            }
        }

        /// <summary>
        /// 특정 경우에는 릴 타입이 바뀌어도 릴을 교체하지 않을 수도 있기에, 상속받아 처리합니다.
        /// </summary>
        /// <param name="spinType"> spinType 현재 바뀌어야할 릴 타입</param>
        /// <returns>true : 릴타입이 바뀌지 않습니다. false : 릴 타입을 변경합니다.</returns>
        protected virtual bool CantChangeReelType(eSpinType spinType) {
            return spinType == _currentSpinType;
        }

        /// <summary>
        /// 현재 들고 있는 릴의 정보를 모두 초기화합니다.
        /// </summary>
        protected virtual void ClearSymbol() {
            /*
if (_reelSymbolList == null) {
    _reelSymbolList = new string[0];
    return;
}

int reelSymbolListLength = _reelSymbolList.Length;

for (int i = reelSymbolListLength - 1; i >= 0; i--) {
    Object_Symbol symbol = GetReelSymbol(i);

    if (Array.IndexOf(_stopResultSymbolList, symbol) != -1) {
        continue;
    }

    // Assuming Global_ResourceManager.ReturnResourcePrefab is a method to return the resource
    Global_ResourceManager.ReturnResourcePrefab(symbol);
}

// Clear the _reelSymbolList array
*/
            _reelSymbolList = new string[0];
        }

        /// <summary>
        /// 스핀이 멈췄는지에 대한 플래그로, SymbolSpinRoutine이 스핀이 멈추라는 명령이 들어오더라도 혹시나 잔류하여 재생됨을 막기 위한 안전 장치입니다.
        /// </summary>
        protected bool stopSpin = false;

        /// <summary>
        /// 스핀을 시작하여, 계속해서 릴이 돌 수 있도록 코루틴을 재생합니다.
        /// </summary>
        /// <returns>바운스에 걸리는 시간을 반환하여, 최소한의 대기시간을 걸 수 있도록 합니다.</returns>
        public virtual float StartSpin() {
            if (_spinCoroutine != null)
                StopCoroutine(_spinCoroutine);

            _reelStatus = eReelStatus.Spinning;
            stopSpin = false;

            if (Master_SlotGameBase.instance.isTumble && Master_SlotGameBase.instance.Variable.IsTumble.Length != 0 && Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn]) {
                return 0;
            } else {
                StopAllAnimation();
                _spinCoroutine = StartCoroutine(SymbolSpinRoutine());

                return Master_SlotGameBase.instance.Variable.TurboSpin ? symbolStartBounceTime / 2 : symbolStartBounceTime;
            }
        }

        /// <summary>
        /// 심볼을 계속 돌려주는 루틴입니다.
        /// 바운스 연출 후에, 무한루프를 통해 심볼을 움직입니다.
        /// </summary>
        protected virtual IEnumerator SymbolSpinRoutine() {
            // Get the children of the current GameObject
            Transform[] children = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++) {
                children[i] = transform.GetChild(i);
            }

            float bounceTime = Master_SlotGameBase.instance.Variable.TurboSpin ? symbolStartBounceTime / 2 : symbolStartBounceTime;
            //노말, 터보 모드, 스페이스바일 때는 반등을 줍니다. 오직 퀵스핀일때는 반등을 주지 않습니다. 단, 피쳐 내에서는 반등을 줘야합니다. (스페이스바 눌리지 않은 경우에는)
            if (CheckStartBounce()) {
                for (int i = _stopResultSymbolList.Length - 1; i >= 0; i--) {
                    if (_stopResultSymbolList[i] != null) _stopResultSymbolList[i].transform.SetParent(transform);
                }

                spinTween = new Tween[children.Length];
                for (int i = 0; i < children.Length; i++) {
                    spinTween[i] = TweenBounce(bounceTime, children[i]);
                }
                if (!Master_SlotGameBase.instance.Variable.IsForceSkip())
                    yield return new WaitForSeconds(bounceTime);
            } else {
                //0번째 심볼은 릴 위에 아직 머물러야하기 때문에 대기합니다. 심볼 생성 기준점을 잡아주기 위함
                for (int i = _stopResultSymbolList.Length - 1; i >= 1; i--) {
                    if (_stopResultSymbolList[i] != null) _stopResultSymbolList[i].transform.SetParent(transform);
                }
            }

            if (Master_SlotGameBase.instance.Variable.IsForceSkip())
                yield return new WaitForSeconds(bounceTime);

            while (true) {
                SymbolMovementProcessWithPostMove();
                yield return null;
            }
        }

        protected virtual Tween TweenBounce(float bounceTime, Transform child) {
            return child.DOLocalMove(new Vector3(child.localPosition.x, child.localPosition.y + symbolStartBounceHeight, 0), bounceTime);
        }

        /// <summary>
        /// 바운스를 할지 안할지에 대한 여부를 적용합니다. 보통 터보모드 등일 경우에는 초기 바운스를 하지 않을 수도 있습니다.
        /// 슬롯마다 다를 수 있기에 상속받차 처리합니다.
        /// </summary>
        /// <returns>true : 바운스를 합니다 false : 바운스를 하지 않습니다.</returns>
        protected virtual bool CheckStartBounce() {
            return !Master_SlotGameBase.instance.Variable.QuickSpin || (Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() && !Master_SlotGameBase.instance.Variable.SpacebarDown);
        }

        /// <summary>
        /// 릴 타입(가로릴 or 세로릴)에 따른 node Position의 x값을 반환할 것인지 y값을 반환할 것인지
        /// </summary>
        /// <returns>기본적으로 y값으로 반환한다. ( 가로릴의 경우 x값을 반환 )</returns>
        protected virtual int GetNodePositionAxis(Transform node) {
            return (int)node.localPosition.y;
        }

        /// <summary>
        /// 릴 타입(가로/세로 릴)에 따른 node의 Position Vec3값을 반환합니다.
        /// 가로일경우 x값에 , 세로일경우 y값에 position을 더합니다.
        /// </summary>
        /// <param name="position"> 인자값으로 받은 node의 포지션(x/y)에 추가할 수치 </param>
        protected virtual Vector3 GetNodeVec3Axis(Transform node, float position) {
            return new Vector3(node.localPosition.x, node.localPosition.y + position);
        }

        /// <summary>
        /// 1 프레임당 이 릴에 있는 심볼들을 옮겨주는 프로세스
        /// 사실 코루틴 내의 작동이 반드시 1프레임이라는 보장이 없는 듯, 다만 그래도 모든 릴이 같은 로직을 통해 돌기 때문에 1프레임이 아니여도 크게 상관없음
        /// 기준점을 초과시 반환하고, 기준갯수보다 더 적어진 경우 새롭게 심볼을 생성합니다.
        /// </summary>
        protected virtual void SymbolMovementProcessWithPostMove() {
            // Get the children of the current GameObject
            Transform[] children = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++) {
                children[i] = transform.GetChild(i);
            }

            float position = (symbolMoveSpeed * 0.016f);
            bool makeNextSymbol = false;

            //하나씩 돌려줘야 한다.
            for (int childIdx = children.Length - 1; 0 <= childIdx; childIdx--) {
                Transform child = children[childIdx];

                //먼저 현재 위치를 기반으로 계산을 하고 그 뒤에 옮겨준다.
                if (GetNodePositionAxis(child) < ReturnCheckPosition(child)) {
                    ReturnRootParent(child.GetComponent<Object_Symbol>());
                    if (transform.childCount < (RowCount * 2 < 10 ? 10 : RowCount * 2)) {
                        makeNextSymbol = true;
                    }
                }

                //포지션 계산 후에 움직인다.
                child.localPosition = GetNodeVec3Axis(child, -position);
            }

            if (makeNextSymbol) MakeNextSymbol(children[0]);
        }

        /// <summary>
        /// 기준점이 될 만한 포인트를 반환합니다. 보통 릴에서는 시작 지점이 곧 반환지점이 되는게 정상이지만
        /// 릴의 갯수가 계속 바뀌는 등의 특별한 슬롯에서는 꼭 해당 값이 정답이 아닐 수 있습니다.
        /// </summary>
        /// <param name="node"> 특별한 계산이 필요한 경우에 사용할 타겟이 된 심볼 </param>
        /// <returns>반환 지점이 될 높이 y의 값</returns>
        protected virtual float ReturnCheckPosition(Transform node) {
            return symbolStartPos;
        }

        /// <summary>
        /// 새로운 심볼을 꺼내와 릴에 넣어주며, 기본적으로 움직이는 연출을 재생시킵니다.
        /// </summary>
        /// <param name="node"> 릴을 추가하기 위한 기준점이 되는 노드. (보통은 릴의 최상단의 심볼), 이 노드 다음 심볼을 불러와야되기 때문에 필요합니다. </param>
        /// <returns>새롭게 생성된 심볼</returns>
        protected virtual Object_Symbol MakeNextSymbol(Transform node) {
            Object_Symbol currentSymbol = node.GetComponent<Object_Symbol>();
            int currentSymbolIdx = Array.IndexOf(_reelSymbolList, currentSymbol);

            if (currentSymbolIdx == -1) {
                currentSymbolIdx = Mathf.FloorToInt(UnityEngine.Random.Range(0, _reelSymbolList.Length));
            }

            //바운스가 동작하지 않은 경우, 기존 제일 위의 심볼을 다시 이 릴에 편입시킴으로써, 제일 위에 심볼을 추가적으로 만들면서 내려보냅니다.
            if (_stopResultSymbolList.Length > 0 && _stopResultSymbolList[0] != null &&
                _stopResultSymbolList[0].transform.parent != transform) {
                _stopResultSymbolList[0].transform.SetParent(transform);
            }

            int nextSymbolIdx = (currentSymbolIdx - 1 + _reelSymbolList.Length) % _reelSymbolList.Length;

            var symbol = GetReelSymbol(nextSymbolIdx);
            PushSymbol(symbol, CalNextSymbolAddHeight(node));
            symbol.PlayMoveAnim();

            return symbol;
        }

        /// <summary>
        /// 릴 스핀이 멈춘 후 가로릴이 있는 경우 세로릴의 상단에 위치하기 때문에 ResultSymbolList의 0번째 부터 가로릴의 결과값을 넣어주도록 합니다.
        /// </summary>
        public virtual void InsertHorizontalResultSymbol(Graphic_Reel[] horizontal_reel) {
            for (int idx = 0; idx < horizontal_reel.Length; idx++) {
                int reelIndex = ReelIndex();  // Assuming ReelIndex is a method in your class

                if (reelIndex < Master_SlotGameBase.instance.Status.HorizontalReelCount) {
                    Debug.LogError("Invalid ReelIndex");  // Handle the error as needed
                    return;
                }

                int symbolsToAddIndex = reelIndex - Master_SlotGameBase.instance.Status.HorizontalReelCount;

                // Resize the _resultSymbolList array if necessary
                if (_resultSymbolList == null || _resultSymbolList.Length < idx + 1) {
                    //Array.Resize(ref _resultSymbolList, idx + 1);
                }

                // Assuming horizontal_reel[idx]._resultSymbolList is an array of Object_Symbol
                _resultSymbolList[idx] = horizontal_reel[idx]._resultSymbolList[symbolsToAddIndex];
            }
        }

        /// <summary>
        /// 턴이 종료된 후 다음 스핀을 시작하기에 앞서 세로릴에 결과값이 들어가있던 부분을 삭제하도록 합니다.
        /// </summary>
        public virtual void RemoveHorizontalResultSymbol(int horizontal_reel_length) {
            for (int idx = 0; idx < horizontal_reel_length; idx++) {
                // Check if the index is within the bounds of the array
                if (idx < _resultSymbolList.Length) {
                    // Remove the element at the specified index
                    for (int removeIdx = idx; removeIdx < _resultSymbolList.Length - 1; removeIdx++) {
                        _resultSymbolList[removeIdx] = _resultSymbolList[removeIdx + 1];
                    }

                    // Resize the array to remove the last element
                    Array.Resize(ref _resultSymbolList, _resultSymbolList.Length - 1);
                }
            }
        }

        /// <summary>
        /// 다음 심볼의 위치에 더해줄 값을 구합니다. (기본 값은 symbolHeight)
        /// 특정 슬롯에서는 고정된 값이 아닐 수 있습니다.
        /// </summary>
        /// <param name="node"> 심볼 높이를 계산하기 위해 필요한 현재 노드 </param>
        /// <returns>심볼의 높이</returns>
        protected virtual float CalNextSymbolAddHeight(Transform node) {
            return symbolHeight;
        }

        /// <summary>
        /// 현재 릴에서 보여지고 있는 심볼들을 반환하는 함수.
        /// </summary>
        protected virtual Object_Symbol[] GetDisplayingSymbols() {
            List<Object_Symbol> rv = new List<Object_Symbol>();

            foreach (Object_Symbol symbol in _resultSymbolList) {
                if (symbol != null) {
                    rv.Add(symbol);
                }
            }

            return rv.ToArray();
        }

        /// <summary>
        /// 스핀을 멈추는 부분을 담당합니다.
        /// 다 멈춘 후에는 다음 릴이 멈출 수 있도록 이벤트를 호출합니다.
        /// </summary>
        /// <param name="topIdx"> 멈춰야할 릴의 Idx번호입니다. (제일 위의 Idx값이 대표로 하나만 들어옵니다) </param>
        public virtual void StopSpin(int topIdx) {
            if (_stopSpinRoutine != null) StopCoroutine(_stopSpinRoutine);
            _stopSpinRoutine = StartCoroutine(NextReelStop(topIdx));
        }

        /// <summary>
        /// 릴을 멈추기 위한 절차를 진행합니다.
        /// 일단 혹시 모를 바운스 tween을 중지. 자식들의 위치값과 SiblingIdx를 정렬. spin루틴의 정지.
        /// </summary>
        /// <param name="topIdx"> topIdx 멈춰야할 릴의 Idx번호입니다. (제일 위의 Idx값이 대표로 하나만 들어옵니다) </param>
        protected virtual IEnumerator NextReelStop(int topIdx) {
            _reelStatus = eReelStatus.WaitForStop;

            if (GetWaitNextReelStopCheck()) {
                yield return new WaitForSeconds(GetWaitNextReelStop());
            }

            _reelStatus = eReelStatus.WillEnd;

            stopSpin = true;

            //스핀 루틴부터 멈춤
            if (spinTween != null) {
                for (int i = 0; i < spinTween.Length; i++) {
                    spinTween[i]?.Kill();
                }
            }

            for (int i = 0; i < _resultSymbolList.Length; i++) {
                if (_resultSymbolList[i] != null) _resultSymbolList[i].transform.SetParent(transform);
            }

            // Get the children of the current GameObject
            Transform[] temp_children = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++) {
                temp_children[i] = transform.GetChild(i);
            }

            Transform[] children = SortChildren(temp_children);

            for (int i = 0; i < children.Length - 1; i++) {
                children[i].SetSiblingIndex(i);
            }

            if (_spinCoroutine != null)
                StopCoroutine(_spinCoroutine);

            if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn]) {
                StartCoroutine(TumbleRoutine(topIdx));
            } else StartCoroutine(SymbolStopRoutine(topIdx));

            bool isSkip = this.isSkip;
            if (GetWaitNextReelStopCheck()) {
                yield return new WaitForSeconds(GetWaitBetweenStopAndNextReel());
            }

            //완전히 멈추기 전에 다음 릴이 멈출 수 있도록 이벤트를 실행시켜줍니다. 이래야 훨씬 자연스러운 진행이 가능합니다.
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnNextReelStop, isSkip);
        }

        protected virtual bool GetWaitNextReelStopCheck() {
            //메가웨이 + 텀블 상황에서는 릴 사이의 간격을 계산하지 않습니다.
            if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn] && Master_SlotGameBase.instance.Status.GameRule == eSlotRule.MegaWayGame) {
                return false;
            }
            return (!isSkip && ReelIndex() != 0) || isburning;
        }

        /// <summary>
        /// 자식 노드들을 정렬하여 반환하는 함수.
        /// </summary>
        protected virtual Transform[] SortChildren(Transform[] children) {
            Array.Sort(children, (a, b) => b.localPosition.y.CompareTo(a.localPosition.y));
            return children;
        }

        /// <summary>
        /// 릴을 실제로 멈추기 위해 대기해야하는 시간을 반환합니다.
        /// 버닝상태일 경우에는 버닝 연출 시간만큼 더 대기해야하기 때문에, 슬롯마다 버닝연출에 따라 시간을 조정해줘야될 수 있습니다.
        /// </summary>
        /// <returns> 정지 명령 이후 대기하는 시간 반환 </returns>
        protected virtual float GetWaitNextReelStop() {
            // 텀블은 모든 릴이 같이 내려옵니다.
            if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn]) return 0;
            return isburning ? 3f : StopNextReelTimer;
        }

        /// <summary>
        /// 릴 완전 멈춤 루틴이 호출되고, 다음 릴에 멈춤 지시 내리기 전까지 대기가 필요한 경우.
        /// </summary>
        protected virtual float GetWaitBetweenStopAndNextReel() {
            return isburning ? 0 : 0;
        }

        protected virtual void MakeSymbolList(int topIdx, int maxTargetIdx) {
            _resultSymbolList = new Object_Symbol[RowCount];

            if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.LineGame)
                _stopResultSymbolList = new Object_Symbol[maxTargetIdx - minTargetIdx];
            else if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame)
                _stopResultSymbolList = new Object_Symbol[RowCount];
            else if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.MegaWayGame)
                _stopResultSymbolList = new Object_Symbol[maxTargetIdx - minTargetIdx];

            for (int makeIdx = maxTargetIdx; makeIdx > minTargetIdx; makeIdx--) {
                MakeSymbol(topIdx, makeIdx);
            }
        }

        /// <summary>
        /// 스핀을 멈추기 위해서 일단, 결과 심볼을 만들어 낸 뒤, 다시 스핀을 돌립니다.
        /// 그리고 결과 심볼이 원하는 위치에 도달하였을 때 스핀을 멈추고 바운스, 사운드 등을 처리한 뒤 정지를 완료합니다.
        /// </summary>
        /// <param name="topIdx"> topIdx 멈춰야할 릴의 Idx번호입니다. (제일 위의 Idx값이 대표로 하나만 들어옵니다) </param>
        protected virtual IEnumerator SymbolStopRoutine(int topIdx) {
            InitSymbolListData();

            int maxTargetIdx = RowCount - 1 + defaultAddInReelSymbolCnt / 2;
            minTargetIdx = (Master_SlotGameBase.instance.Variable.IsForceSkip() ? 0 : -1 * (defaultAddInReelSymbolCnt / 2)) - defaultAddInReelSymbolCnt;

            MakeSymbolList(topIdx, maxTargetIdx);

            //결과 심볼에 뭔가 처리를 해야 하는 경우
            ResultSymbolPostProcess();

            //돌다가 새롭게 셋팅된 심볼이 한계점을 돌파할 때까지 돌립니다.
            while (SymbolMovementProcessWithPreMove()) {
                yield return null;
            }

            // 추가 처리
            yield return SymbolPostMoveRoutine();

            //결과 심볼 셋팅후의 이벤트를 실행합니다.
            ResultSymbolEndEvent();

            //바운스를 해줍니다.
            ResultSymbolBounce();

            //하나씩 맞추면서 멈춰준다.
            ResultSymoblAfterProcess();

            //릴 멈춤 사운드
            PlayStopSound();

            //심볼 appear 애니메이션 재생
            var appearTime = PlayAppearSymbols();

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ReelEndBounce, ReelIndex(), isSkip);

            yield return new WaitForSeconds(symbolEndBounceTime);

            //심볼들은 제자리에 들어갔다.
            OnReelInPlace();

            if (!isSkip) yield return new WaitForSeconds(appearTime - symbolEndBounceTime < 0 ? 0 : appearTime - symbolEndBounceTime);

            //멈추기 끝
            ReelEndEvent();
        }

        /// <summary>
        /// SymbolMovementProcessWithPreMove 이후 추가적인 처리가 필요할 때 상속 후 구현
        /// 평소엔 아무것도 하지 않는다.
        /// </summary>
        protected virtual IEnumerator SymbolPostMoveRoutine() {
            if (!Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn])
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
        /// 아무릴도 바운스가 들어가지 않았다면 이 함수를 통해 즉시스킵이 아닌 부드러운 스킵으로 넘어옴
        /// </summary>
        public void OnSkipContinuously() {
            if (ReelStatus == eReelStatus.None) {
                return;
            }

            switch (_spreadBounceStatus) {
                case eSpreadBounceStatus.None:
                    _spreadBounceStatus = eSpreadBounceStatus.SkipContinuously;
                    break;
            }
        }

        /// <summary>
        /// spread bounce 에서는 시작하는 순간 stopresult 에 추가된 심볼 말고는 모두 필요 없으므로 전부 풀을 반환해준다.
        /// </summary>
        protected void PreProcessOnSpreadSymbol() {
            Transform[] children = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++) {
                children[i] = transform.GetChild(i);
            }


            for (int childIdx = children.Length - 1; 0 <= childIdx; childIdx--) {
                Transform child = children[childIdx];

                if (false == _stopResultSymbolList.Contains(child.GetComponent<Object_Symbol>())) {
                    ReturnRootParent(child.GetComponent<Object_Symbol>());
                }
            }
        }


        /// <summary>
        /// 이 함수는 모든 릴중에 단 한개라도 바운스 도중에 skip 이 발생하였을 때 들어옴..
        /// 바운스 도중에 skip 이 들어온 경우엔, tween 을 멈추고 바로 재정렬을 해줘야 함
        /// </summary>
        public void OnSkipBounceImmediately() {

            // 릴이 대기상태면 어차피 아무것도 안해야 함.
            if (ReelStatus == eReelStatus.None) {
                return;
            }

            switch (_spreadBounceStatus) {
                case eSpreadBounceStatus.None:
                    // 현재 아무상태 아니고 릴도 대기상태가 아니라면 skipped 으로 상태를 올려주기만 함.
                    _spreadBounceStatus = eSpreadBounceStatus.SkipInBouncing;
                    break;

                case eSpreadBounceStatus.NormalBouncing:
                case eSpreadBounceStatus.BounceWaiting:
                    // 현재 바운스중일때는 트윈을 모두 삭제하고 위치조정을 바로 해줌..
                    for (int symbolIdx = _resultSymbolList.Length - 1; 0 <= symbolIdx; symbolIdx--) {
                        if (_spreadTweenList[symbolIdx] != null) {
                            _spreadTweenList[symbolIdx].Kill();
                            _spreadTweenList[symbolIdx] = null;
                        }

                        if (null != _resultSymbolList[symbolIdx]) {
                            _resultSymbolList[symbolIdx].transform.localPosition = new Vector3(0, symbolStartPos + symbolHeight * (_resultSymbolList.Length - symbolIdx - 1));
                        }
                    }

                    _spreadBounceStatus = eSpreadBounceStatus.SkipInBouncing;
                    break;

                case eSpreadBounceStatus.SkipInBouncing:
                case eSpreadBounceStatus.SkipContinuously:
                    // 이미 무언가 스킵이 예약되어있으면 아무것도 하지 않음.
                    break;

                default:
                    break;
            }
        }

        protected virtual Object_Symbol MakeSymbol(int topIdx, int makeIdx) {
            //1. topIdx 기준으로 내가 만들어야 할 심볼 Idx를 구합니다. TODO : topIdx말고 그냥 hitSymbolString으로 찾아오면 좀 더 정확함
            int makeSymbolIdx = (topIdx + makeIdx + _reelSymbolList.Length) % _reelSymbolList.Length;

            //TODO :: 좀 애매함.. 이름으로 찾아와서 동일한걸 만드는데, 클론데이터를 적용시킬수가없음..
            //2. 내가 만들려고 하는 오브젝트를 심볼리스트에서 찾아옵니다.
            //Object_Symbol targetobj = GetReelSymbol(makeSymbolIdx);

            //3. 해당 오브젝트를 복사해옵니다.
            Object_Symbol result = Global_ResourceManager.GetObjectSymbol().GetComponent<Object_Symbol>();
            result.OnChangeGraphic(_reelSymbolList[makeSymbolIdx], makeSymbolIdx);

            //4. 복사한 오브젝트를 릴 제일 위에 배치합니다.
            PushSymbol(result, symbolHeight);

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

        protected virtual int GetTumbleHitCount() {
            Global_SlotVariable variable = Master_SlotGameBase.instance.Variable;
            return (variable.TopEachTurn[variable.CurrentTurn - 1][ReelIndex()] - variable.TopEachTurn[variable.CurrentTurn][ReelIndex()] + _reelSymbolList.Length) % _reelSymbolList.Length;
        }

        protected virtual int GetTumbleTargetIdx(int hitCount) {
            Global_SlotVariable variable = Master_SlotGameBase.instance.Variable;
            return (variable.TopEachTurn[variable.CurrentTurn][ReelIndex()] + minTargetIdx + hitCount + _reelSymbolList.Length) % _reelSymbolList.Length;
        }

        protected virtual int[] SetResultSymbolListTumble() {
            int[] tumbledTargetIdx = new int[_resultSymbolList.Length];

            int tumbleIdx = 0;
            // 아래칸이 부서져서 떨어지는 애들만 골라가지고 index 저장
            for (int idx = 0; idx < _resultSymbolList.Length; idx++) {
                int stopSymbolIdx = _resultSymbolList.Length - idx - (1 - defaultAddInReelSymbolCnt / 2);

                if (_resultSymbolList[idx] != _stopResultSymbolList[stopSymbolIdx]) {
                    tumbledTargetIdx[tumbleIdx++] = idx;
                }

                _resultSymbolList[idx] = _stopResultSymbolList[stopSymbolIdx];
            }

            return tumbledTargetIdx;
        }

        protected virtual IEnumerator TumbleRoutine(int topIdx) {
            // 터진 갯수
            int HitCount = GetTumbleHitCount();

            // StopResultList 맨위 TopIdx
            int TargetIdx = GetTumbleTargetIdx(HitCount);

            //히트만큼 심볼 생성
            List<Object_Symbol> newSymbolArr = new List<Object_Symbol>();
            for (int i = 0; i < HitCount; i++) {
                newSymbolArr.Add(MakeTumbleSymbol(TargetIdx, -i, HitCount));
            }

            SetResultSymbolSortTumbleLine();

            int[] tumbledTargetIdx = SetResultSymbolListTumble();

            //결과 심볼에 뭔가 처리를 해야 하는 경우
            ResultSymbolPostProcess();

            //일반적인 스핀이 아닌 히트된 심볼의 빈칸으로 릴의 나머지 심볼들이 아래로 채워지는 연출
            yield return Tumble_SymbolMovementProcessWithPreMove(tumbledTargetIdx);

            //하나씩 맞추면서 멈춰준다.
            ResultSymoblAfterProcess();

            //결과 심볼 셋팅후의 이벤트를 실행합니다.
            ResultSymbolEndEvent();

            //텀블에서 어피어 사운드 재생 조건을 실행합니다.
            PlayTumbleAppearSymbols(tumbledTargetIdx, newSymbolArr);

            //멈추기 끝
            ReelEndEvent();
        }

        /// <summary>
        /// 텀블 되면서 내려올 심볼들의 위치를 맞춘다.
        /// ex ) 빅베스메가웨이 바주카 피쳐 시 모든심볼이 텀블되면서 row가 달라도 같은높이로 떨어지기 때문에 내려오기 전 위치조정을 해줍니다.
        /// </summary>
        protected virtual void SetResultSymbolSortTumbleLine() { }

        /// <summary>
        /// tumble routine 에서 make symbol 시도시 호출되는 함수
        /// HitCount 가 필요한 경우가 있어 따로 정의한다.
        /// </summary>
        protected virtual Object_Symbol MakeTumbleSymbol(int topIdx, int makeIdx, int hitCount) {
            //1. topIdx 기준으로 내가 만들어야 할 심볼 Idx를 구합니다. TODO : topIdx말고 그냥 hitSymbolString으로 찾아오면 좀 더 정확함
            int makeSymbolIdx = (topIdx + makeIdx + _reelSymbolList.Length) % _reelSymbolList.Length;

            //2. 해당 오브젝트를 복사해옵니다.
            Object_Symbol result = Global_ResourceManager.GetObjectSymbol().GetComponent<Object_Symbol>();

            string symbolName = _reelSymbolList[makeSymbolIdx];

            result.OnChangeGraphic(symbolName, makeSymbolIdx);

            //3. 복사한 오브젝트를 릴 제일 위에 배치합니다.
            PushSymbolFromTumble(result, symbolHeight * (Master_SlotGameBase.instance.Status.Height - makeIdx));

            //4. 결과 심볼은 별도로 관리해야 하기 때문에 _resultSymbolList에 담아줍니다.
            MakeResultSymbol(makeIdx, result);

            for (int i = 0; i < _stopResultSymbolList.Length; i++) {
                if (_stopResultSymbolList[i] == null) {
                    _stopResultSymbolList[i] = result;
                    break;
                }
            }

            return result;
        }
        protected void PushSymbolFromTumble(Object_Symbol symbol, float nextAddHeight) {
            if (null == symbol) {
                return;
            }

            // 내 밑으로 parent 를 바꿔줌
            symbol.transform.SetParent(transform);

            //지금 들어온건 제일 위에 쌓아준다.
            symbol.transform.localPosition = new Vector3(0, symbolStartPos + (symbolHeight * RowCount) + nextAddHeight);
            symbol.transform.localScale = Vector3.one;

            // 제일 위로 올림
            symbol.OnSymbolToTop();
            symbol.gameObject.SetActive(true);
        }

        protected void SymbolSpreadBounceProcess(int symbolIdx, bool playDropSound = false) {
            // 바운싱 도중에 스킵이 일어나면 tween 없이 바로 제자리로 세팅
            if (_spreadBounceStatus == eSpreadBounceStatus.SkipInBouncing) {
                _resultSymbolList[symbolIdx].transform.localPosition = new Vector3(0, symbolStartPos + symbolHeight * (_resultSymbolList.Length - symbolIdx - 1));
                return;
            }

            _spreadTweenList[symbolIdx] = _resultSymbolList[symbolIdx].transform.DOLocalMove(new Vector3(0, symbolStartPos + symbolHeight * (_resultSymbolList.Length - symbolIdx - 1) - symbolEndBounceHeight, 0), SYMBOL_SPREAD_DROP_TIMER * 2).SetEase(Ease.InQuad).OnComplete(() => {
                if (true == playDropSound) {
                    PlayStopSound();
                }
                _resultSymbolList[symbolIdx].transform.DOLocalMove(new Vector3(0, symbolStartPos + symbolHeight * (_resultSymbolList.Length - symbolIdx - 1), 0), SYMBOL_SPREAD_BOUNCE_TIMER);
            });
        }
        /// <summary>
        /// 릴이 완전히 멈췄음을 이벤트로 알리고, 릴의 상태를 초기화합니다.
        /// </summary>
        protected virtual void ReelEndEvent() {
            //멈추기 끝
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnStopEachReel, ReelIndex(), isSkip);

            _reelStatus = eReelStatus.None;
            _spreadBounceStatus = eSpreadBounceStatus.None;
            isburning = false;
            isSkip = false;
        }

        /// <summary>
        /// 결과 심볼의 셋팅이 완료되었을 때 발생해야할 이벤트를 재생합니다.
        /// </summary>
        protected virtual void ResultSymbolEndEvent() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.EndReelBurning);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.NextReelBurningVFX, ReelIndex() - Master_SlotGameBase.instance.Status.HorizontalReelCount);
        }

        /// <summary>
        /// 결과 심볼 도착 후, 마지막 바운스 연출을 추가합니다.
        /// 슬롯마다 역시 바운스 연출이 다를 수 있기에 상속받아 처리합니다.
        /// </summary>
        protected virtual void ResultSymbolBounce() {
            switch (Master_SlotGameBase.instance.slotRule) {
                case eSlotRule.LineGame:
                case eSlotRule.WayGame:
                    for (int i = 0; i < transform.childCount; i++)
                        transform.GetChild(i).DOLocalMove(new Vector3(transform.GetChild(i).localPosition.x, symbolStartPos + symbolHeight * (transform.childCount - i - 1), 0), symbolEndBounceTime).SetEase(Ease.InBack);

                    break;
                case eSlotRule.MegaWayGame:
                    for (int i = 0; i < gameObject.transform.childCount; i++) {
                        int temp = i;

                        Transform child = gameObject.transform.GetChild(temp);
                        child.DOLocalMove(new Vector3(0, symbolStartPos + symbolHeight * (gameObject.transform.childCount - temp - 1) + symbolEndBounceHeight), symbolEndBounceHeight).OnComplete(() => {
                            child.DOLocalMove(new Vector3(0, symbolStartPos + symbolHeight * (gameObject.transform.childCount - temp - 1)), symbolEndBounceTime).SetEase(Ease.OutBounce);
                        });
                    }
                    break;
            }
        }

        /// <summary>
        /// 릴 내의 보관중이던 임시 데이터를 초기화합니다.
        /// 새롭게 결과 심볼이 생성되어야하기 때문에 그렇습니다.
        /// </summary>
        protected virtual void InitSymbolListData() {
            _resultSymbolList = new Object_Symbol[] { };
            _backupSymbolList = new Object_Symbol[] { };
            _stopResultSymbolList = new Object_Symbol[] { };
        }

        /// <summary>
        /// 결과 값에 알맞는 데이터를 넣어주도록 합니다.
        /// 생각보다 상속할 경우가 많은데, 이는 실제 TopIdx 기준으로 결과값을 보여주는 경우보다 특정 상황으로 인해 별도의 값을 찾아서 넣어줘야하는 경우가 많기 때문입니다.
        /// </summary>
        /// <param name="makeIdx">현재 만들고 있는 결과 심볼의 Idx (0 ~ RowCount 사이의 값은 화면에 보이는 심볼이며 그 외의 값은 화면에 보이지 않는 추가 생성 심볼입니다)</param>
        /// <param name="result">아직 MaskGraphic이 없는 기본 ReelList에서 갓 만들어진 심볼. 결과값을 MaskGraphic에 추가해줍니다.</param>
        protected virtual void MakeResultSymbol(int makeIdx, Object_Symbol result) {
            if (makeIdx >= 0 && makeIdx < RowCount && Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn] == false) {
                _resultSymbolList[makeIdx] = result;
                result.OnPutOnMaskGraphic(Master_SlotGameBase.instance.Variable.CurrentTurnResultSymbolName(ReelIndex())[makeIdx]);
            } else {
                result.OnPutOnMaskGraphic(result.GetSymbolName());
            }
            result.MaskGraphicSymbol().SetSymbolLayer(RowCount - makeIdx, ReelIndex());
        }

        /// <summary>
        /// 심볼 스탑을 위해 1프레임단위로 움직입니다. (1프레임 아닐 수 있음)
        /// 마지막 간극을 제거하기 위해, 딱 원하는 위치로 조정한 상태로 마무리합니다.
        /// </summary>
        protected virtual bool SymbolMovementProcessWithPreMove() {
            // Get the children of the current GameObject

            float position = symbolMoveSpeed * 0.016f;
            bool moveEnd = false;

            //SKIP일 경우 최하단까지 무조건 내려버립니다.
            do {
                Transform[] children = new Transform[transform.childCount];
                for (int i = 0; i < transform.childCount; i++) {
                    children[i] = transform.GetChild(i);
                }

                for (int childIdx = children.Length - 1; 0 <= childIdx; childIdx--) {
                    Transform child = children[childIdx];

                    //포지션 계산 전에 움직인다.
                    child.localPosition = GetNodeVec3Axis(child, -position);

                    if (moveEnd) continue;

                    //목표 타겟 노드일 경우에는, 그 위치가 다를 수 있습니다.
                    if (_stopResultSymbolList[0] == child.GetComponent<Object_Symbol>() && GetNodePositionAxis(child) < ResultSymbolStopPos(child)) {
                        float compare = CalEndBounceCompare(child);
                        child.localPosition = GetNodeVec3Axis(child, compare);
                        position -= compare;
                        moveEnd = true;

                        //타겟 노드를 처리하는 과정에서 그보다 아래 있는 노드가 조건에 맞지 않았을 수 있기에, 강제로 없애버립니다.
                        for (int j = childIdx + 1; j < children.Length - 1; j++) {
                            ReturnRootParent(children[j].GetComponent<Object_Symbol>());
                        }
                    } else if (!_stopResultSymbolList.Contains(child.GetComponent<Object_Symbol>()) && GetNodePositionAxis(child) < symbolStartPos) {
                        ReturnRootParent(child.GetComponent<Object_Symbol>());
                    }
                }

                if (moveEnd) break;
            } while (isSkip);

            return !moveEnd;
        }

        /// <summary>
        /// 캐스캐이딩(텀블) 연출입니다. 일반적인 스핀이 아닌 히트된 심볼의 빈칸으로 릴의 나머지 심볼들이 아래로 채워지는 형식입니다.
        /// 주의 : defaultAddInReelSymbolCnt 이 2가 아닌 경우에 대한 대응이 되어있지 않음
        /// </summary>
        protected virtual IEnumerator Tumble_SymbolMovementProcessWithPreMove(int[] tumbledTargetIdx) {
            Object_Symbol[] children = _stopResultSymbolList;

            float tumbleTimer = 0.25f;
            int length = _stopResultSymbolList.Length;

            for (int childIdx = 0; childIdx < children.Length; childIdx++) {
                float epsilon = 0.01f; // 소수점 2자리까지의 오차 범위를 설정

                bool areEqual = Math.Abs(_stopResultSymbolList[childIdx].transform.localPosition.y - (symbolStartPos + CalNextSymbolAddHeight(_stopResultSymbolList[childIdx].transform) * childIdx)) < epsilon;

                int idx = childIdx;

                if (areEqual) {
                    _stopResultSymbolList[idx].transform.DOLocalMove(new Vector3(0, ResultSymbolStopPos(_stopResultSymbolList[idx].transform) + CalNextSymbolAddHeight(_stopResultSymbolList[idx].transform) * idx), 0);
                    continue;
                }

                //TODO : Cocos의 "Smooth"와 비슷한 Easing을 제작해야된다. 해결방안 : -0.2f값을 추가
                _stopResultSymbolList[idx].transform.DOLocalMove(new Vector3(0, -0.2f + ResultSymbolStopPos(_stopResultSymbolList[idx].transform) + CalNextSymbolAddHeight(_stopResultSymbolList[idx].transform) * idx - symbolEndBounceHeight), tumbleTimer - SYMBOL_SPREAD_BOUNCE_TIMER).SetEase(Ease.OutExpo).OnComplete(() => {
                    _stopResultSymbolList[idx].transform.DOLocalMove(new Vector3(0, ResultSymbolStopPos(_stopResultSymbolList[idx].transform) + CalNextSymbolAddHeight(_stopResultSymbolList[idx].transform) * idx), SYMBOL_SPREAD_BOUNCE_TIMER);
                });
            }

            PlayTumbleDropSound();

            yield return new WaitForSeconds(0.2f);

            // appear 연출 다시 재생.. 텀블시 appear 이 아닌 다른 연출이 필요하면 임의로 재정의 필요
            foreach (int index in tumbledTargetIdx) {
                _resultSymbolList[index].MaskGraphicSymbol().PlayAppear();
            }

            yield return new WaitForSeconds(tumbleTimer - 0.2f);
        }

        /// <summary>
        /// 텀블된 후 심볼이 내려올 때 Drop사운드를 출력하는 함수
        /// </summary>
        protected virtual void PlayTumbleDropSound() {
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_TumbleDrop);
        }

        /// <summary>
        /// 심볼이 멈추는 위치.
        /// 기본 값은 symbolStartPos 이지만, 특정 상황에서는 특수한 값으로 처리되어야 할 수 있습니다.
        /// </summary>
        /// <returns>심볼이 멈추는 y위치</returns>
        protected virtual float ResultSymbolStopPos(Transform node) {
            return symbolStartPos;
        }

        /// <summary>
        /// 마지막 심볼 위치 통과 후, 바운스를 위해 현재 위치에 얼마나 더 더해줄지에 대한 값을 구합니다.
        /// </summary>
        protected virtual float CalEndBounceCompare(Transform child) {
            return ResultSymbolStopPos(child) - GetNodePositionAxis(child) - (Master_SlotGameBase.instance.Variable.TurboSpin ? symbolEndBounceHeight / 2 : symbolEndBounceHeight);
        }

        /// <summary>
        /// 결과 심볼들에게 미리 처리해야될 것들이 있으면 이곳에서 전부 처리합니다.
        /// 여기서 '미리'의 기준은 심볼이 실제로 등장하기 전 대기 상태임을 의미합니다.
        /// </summary>
        protected virtual void ResultSymbolPostProcess() {
        }

        /// <summary>
        /// 결과 심볼에 후처리가 필요한 것들을 처리합니다.
        /// 여기서 '후'의 기준은 스핀이 다 돌고 화면에 보이고 있는 상태를 의미합니다.
        /// 기본적으로 마스크없는 노드로 부모를 바꾸어 노드 밖으로 결과 심볼들이 보일 수 있도록 합니다. (연출 재생 상황에서 릴 안쪽으로 나오지 않게 하기 위함)
        /// </summary>
        protected virtual void ResultSymoblAfterProcess() {
        }

        /// <summary>
        /// 결과 심볼들이 다양한 로직들이 끝나고 정말로 제자리에 안착했을 때 호출됩니다.
        /// </summary>
        protected virtual void OnReelInPlace() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnReelInPlace, ReelIndex(), isSkip);
        }

        /// <summary>
        /// 릴이 들고 있는 심볼의 그래픽을 랜덤하게 바꿉니다.
        /// </summary>
        public virtual void RandomReelSymbol() {
            if (transform.childCount == 0) return;

            GameObject[] children = new GameObject[transform.childCount];
            for (int i = 0; i < children.Length; i++) {
                children[i] = transform.GetChild(i).gameObject;
            }

            foreach (var symbol in children) {
                symbol.GetComponent<Object_Symbol>().OnPutOnMaskGraphic(Global_ResourceManager.GetRandomSymbolName());
            }
        }

        /// <summary>
        /// 현재 재생되고 있는 심볼들의 애니메이션을 Idle 로 돌린다.
        /// Idle로 되돌린다는 것이 단순 애니메이션을 Idle로 재생하는 것 뿐아니라, 애니메이션의 상태값을 전부 초기화하는 의미도 포함하고 있습니다.
        /// </summary>
        public virtual void StopAllAnimation() {
            foreach (Object_Symbol symbol in _resultSymbolList) {
                symbol?.PlayIdleAnim();
            }
        }

        /// <summary>
        /// hit 상태값을 false로 바꿔주는 역할을 합니다.
        /// </summary>
        public virtual void PlayNoHit() {
            foreach (Object_Symbol symbol in _resultSymbolList) {
                symbol?.PlayNoHit();
            }
        }

        /// <summary>
        /// 모든 결과 심볼의 disable 애니메이션 재생
        /// </summary>
        public virtual void PlayDisableSymbolsAll() {
            for (int idx = 0; idx < _resultSymbolList.Length; idx++) {
                _resultSymbolList[idx]?.PlayDimAnim();
            }
        }

        /// <summary>
        /// 히트되지 못한 심볼들의 Disable 애니메이션을 재생
        /// </summary>
        public virtual void PlayDisableSymbols(bool[] bitArray) {
            //내가 돌고있으면 히트애니메이션을 보여줄 일이 없다.
            if (_reelStatus == eReelStatus.Spinning) {
                return;
            }

            for (int idx = 0; idx < _resultSymbolList.Length; idx++) {
                if ((false == bitArray[idx] || idx >= bitArray.Length) && _resultSymbolList[idx] != null) {
                    _resultSymbolList[idx]?.PlayDimAnim();
                }
            }
        }

        /// <summary>
        /// bitarray 를 토대로 적절한 심볼들에 hit 애니메이션을 플레이해줌.
        /// </summary>
        public virtual float PlayHitSymbols(bool[] bitArray) {
            //내가 돌고있으면 히트애니메이션을 보여줄 일이 없다.
            if (_reelStatus == eReelStatus.Spinning) {
                return 0;
            }

            float rv = 0;
            List<string> symbolName = new List<string>();

            for (int idx = 0; idx < bitArray.Length; idx++) {
                if (true == bitArray[idx] && _resultSymbolList[idx] != null) {
                    rv = Math.Max(_resultSymbolList[idx].PlayHitAnim(), rv);
                    symbolName.Add(_resultSymbolList[idx].GetSymbolName());
                }
            }

            if (0 < symbolName.Count) {
                PlayHitSound(symbolName);
            }

            return rv;
        }

        /// <summary>
        /// 심볼 이름을 토대로 적절한 심볼들에 hit 애니메이션 플레이
        /// </summary>
        public virtual float PlayHitSymbolsWithName(bool playDimAnim, string symbolName) {
            //내가 돌고있으면 히트애니메이션을 보여줄 일이 없다.
            if (_reelStatus == eReelStatus.Spinning) {
                return 0;
            }

            float rv = 0;
            List<string> symbolNameList = new List<string>();

            for (int idx = 0; idx < _resultSymbolList.Length; idx++) {
                if (null != _resultSymbolList[idx] && symbolName == _resultSymbolList[idx].GetSymbolName()) {
                    rv = Math.Max(_resultSymbolList[idx].PlayHitAnim(), rv);
                    symbolNameList.Add(symbolName);
                } else if (null != _resultSymbolList[idx]) {
                    if (playDimAnim) _resultSymbolList[idx].PlayDimAnim();
                }
            }

            if (null != symbolNameList && 0 < symbolNameList.Count) {
                PlayHitSound(symbolNameList);
            }

            return rv;
        }

        public virtual float PlayHitSymbolTumble(bool[] bitArray, Graphic_Reel[] horizontal_reel = null) {
            float rv = 0;

            int tumbleCnt = 0;
            for (int idx = (horizontal_reel != null) ? horizontal_reel.Length : 0; idx < _resultSymbolList.Length; idx++) {
                if (bitArray.Length > idx && bitArray[idx] && _resultSymbolList[idx] != null) {
                    rv = _resultSymbolList[idx].PlayTumbleEffect();
                    tumbleCnt++;
                    _stopResultSymbolList[_resultSymbolList.Length - idx - (1 - defaultAddInReelSymbolCnt / 2)] = null;
                }
            }

            _stopResultSymbolList = _stopResultSymbolList.Where(el => el != null).ToArray();
            Array.Resize(ref _stopResultSymbolList, _stopResultSymbolList.Length + tumbleCnt);

            return rv;
        }

        public virtual void ReturnHitSymbolTumble(bool[] bitArray, Graphic_Reel[] horizontal_reel = null) {
            for (int idx = (horizontal_reel != null) ? horizontal_reel.Length : 0; idx < _resultSymbolList.Length; idx++) {
                if (bitArray.Length > idx && bitArray[idx] && _resultSymbolList[idx] != null) {
                    Global_ResourceManager.ReturnResourcePrefab(_resultSymbolList[idx]);
                    _resultSymbolList[idx] = null;
                }
            }
        }
        /// <summary>
        /// 인자로 들어온 symbol name 에 맞는 사운드 재생
        /// </summary>
        protected virtual void PlayHitSound(List<string> symbolName) { }

        /// <summary>
        /// 심볼 이름을 토대로 적절한 심볼들에 특수 애니메이션 플레이
        /// </summary>
        public virtual float PlaySpecialAnimSymbolsWithName(string symbolName, int index) {
            //내가 돌고있으면 히트애니메이션을 보여줄 일이 없다.
            if (_reelStatus == eReelStatus.Spinning) {
                return 0;
            }

            float rv = 0;

            for (int idx = 0; idx < _resultSymbolList.Length; idx++) {
                if (null != _resultSymbolList[idx] && symbolName == _resultSymbolList[idx].GetSymbolName()) {
                    rv = Math.Max(_resultSymbolList[idx].PlaySpecialAnim(index), rv);
                }
            }

            return rv;
        }

        protected virtual float PlayAppearSymbols() {
            if (Master_SlotGameBase.instance.Variable.IsForceSkip()) return 0;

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

        /// <summary>
        /// 텀블 시에 특정 연출 / 사운드 등이 재생될 때 사용합니다.
        /// </summary>
        /// <param name="tumbledTargetIdx">텀블이 진행되는 심볼의 자리 인덱스</param>
        /// <param name="newSymbolArr">새롭게 만들어진 심볼 배열</param>
        protected virtual void PlayTumbleAppearSymbols(int[] tumbledTargetIdx, List<Object_Symbol> newSymbolArr) { }

        /// <summary>
        /// 인자로 들어온 symbol name 에 맞는 사운드 재생
        /// </summary>
        public virtual void PlayAppearSound(List<string> symbolName) { }

        /// <summary>
        /// 이 릴이 멈췄을 때 사운드 재생
        /// </summary>
        protected virtual void PlayStopSound() {
            if (isSkip) {
                return;
            }
            Master_SlotGameBase.instance.Sound.PlaySFX(Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin ? eSlot_Sound.SFX_NM_FreeSpinStop : eSlot_Sound.SFX_NM_NormalSpinStop);
        }

        /// <summary>
        /// 이 함수가 호출된 시점의 결과 리스트를 저장합니다.
        /// </summary>
        public virtual void SaveSnapShot() {
            _snapShotList = new string[_stopResultSymbolList.Length];

            if (null == _stopResultSymbolList || _stopResultSymbolList.Length <= 0) {
                Object_Symbol[] displaySymbol = GetDisplayingSymbols();
                _snapShotList = new string[displaySymbol.Length];

                for (int idx = 0; idx < displaySymbol.Length; idx++) {
                    _snapShotList[idx] = displaySymbol[idx].GetSymbolName();
                }
            } else {
                for (int idx = 0; idx < _stopResultSymbolList.Length; idx++) {
                    _snapShotList[idx] = _stopResultSymbolList[idx].GetSymbolName();
                }
            }
        }

        /// <summary>
        /// 마지막으로 저장한 스냅샷대로 결과를 씌워줍니다.
        /// 사실 거의 쓰이지 않습니다. TODO : 추후 필요 시 복구
        /// </summary>
        public virtual void LoadSnapShot() {
            //for (int idx = 0; idx < _stopResultSymbolList.Length; idx++) {
            //    if (null != _stopResultSymbolList[idx]) {
            //        _stopResultSymbolList[idx].ClearMaskSymbol();
            //        _stopResultSymbolList[idx].OnPutOnMaskGraphic(_snapShotList[idx]);
            //        if (_resultSymbolList.Contains(_stopResultSymbolList[idx])) {
            //            _stopResultSymbolList[idx].SetResultLayer();
            //            _stopResultSymbolList[idx].PlayAppearAnim();
            //        }
            //    }
            //}
        }

        /// <summary>
        /// 최초 1회 보여주기용 릴을 셋팅합니다.
        /// </summary>
        public virtual void InitMaskSymbol() {
            int InitSymbolIndex = 1;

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

            for (int i = defaultAddInReelSymbolCnt - 1; i < defaultAddInReelSymbolCnt - 1 + RowCount; i++) {
                _resultSymbolList[resultSymbolIdx++] = initSymbols[i];
                _resultSymbolList[resultSymbolIdx - 1].OnPutOnMaskGraphic(SymbolInitNames[InitSymbolIndex++]);
                _resultSymbolList[resultSymbolIdx - 1].MaskGraphicSymbol().SetSymbolLayer(-i, ReelIndex());
            }

            _stopResultSymbolList[stopSymbolIdx++] = initSymbols[defaultAddInReelSymbolCnt + RowCount - 1];
            for (int i = _resultSymbolList.Length - 1; i >= 0; i--) {
                _stopResultSymbolList[stopSymbolIdx++] = _resultSymbolList[i];
            }
            _stopResultSymbolList[stopSymbolIdx++] = initSymbols[defaultAddInReelSymbolCnt - 2];

            _stopResultSymbolList[_stopResultSymbolList.Length - 1].OnPutOnMaskGraphic(SymbolInitNames[0]);
            _stopResultSymbolList[0].OnPutOnMaskGraphic(SymbolInitNames[SymbolInitNames.Length - 1]);
        }

        /// <summary>
        /// 릴 리스트에 있는 심볼과 동일한 심볼을 만들어 반환합니다. 
        /// </summary>
        public virtual Object_Symbol GetReelSymbol(int index) {
            var symbol = Global_ResourceManager.GetObjectSymbol().GetComponent<Object_Symbol>();
            symbol.OnChangeGraphic(_reelSymbolList[index], index);

            return symbol;
        }

        /// <summary>
        /// 임시로 resultSymbol을 backupSymbol로 저장합니다.
        /// </summary>
        public virtual void BackupSymbols(int rowIdx) {
            _resultSymbolList[rowIdx].transform.SetParent(transform);
            _backupSymbolList[rowIdx] = _resultSymbolList[rowIdx];
            _resultSymbolList[rowIdx] = null;
        }

        /// <summary>
        /// backupSymbol로 다시 되돌립니다.
        /// </summary>
        public virtual void RestoreBackupSymbols() {
            for (int idx = 0; idx < _backupSymbolList.Length; idx++) {
                if (null != _backupSymbolList[idx]) {
                    _resultSymbolList[idx] = _backupSymbolList[idx];
                }
            }

            _backupSymbolList = new Object_Symbol[] { };
        }

        /// <summary>
        /// 각 심볼들의 마스크 심볼을 전부 초기화합니다.
        /// </summary>
        public virtual void ResetMaskSymbol() {
            //foreach (Object_Symbol symbol in _reelSymbolList) {
            //    symbol.ClearMaskSymbol();
            //}
        }
    }
}
