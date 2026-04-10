using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot {
    public class Panel_TumbleRecord : MonoBehaviour {
        public string[] ExceptSymbolList;

        [SerializeField]
        private ScrollRect _scrollView;

        [SerializeField]
        private GameObject _tumbleRecordPrefab;

        private float _contentHeight = 0;
        private float _contentPosY = 0;

        /// <summary>
        /// 한번 페이지가 넘어가기 시작한 경우 추가로 생겨난 애들은 무조건 페이지를 내려줘야하기때문에 해당 유무를 체크하는 상태값.
        /// </summary>
        private bool checkSixCount = false;

        [SerializeField]
        private List<RectTransform> blocks = new List<RectTransform>();

        // 텀블연출 등의 시간이 줄어들 경우 이 상수들로 연출을 더 빠르게 조정할 수 있다.
        private readonly float CONTENT_STACK_TIMER = 0.3f;
        private readonly float CONTENT_DROP_TIMER = 0.3f;
        private readonly float CONTENT_CLEAR_TIMER = 0.3f;

        /// <summary>
        /// 패널 시작시 세팅이 적절한지 검증하고 초기화 필요한 부분을 해준다.
        /// </summary>
        protected virtual void Awake() {
            _contentHeight = 44;

            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnAddTumbleRecord, OnAddTumbleRecord);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnGameEnd, OnGameEnd);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClearTumbleRecord, OnClearTumbleRecord);
            _contentPosY = _scrollView.content.transform.localPosition.y;
        }

        /// <summary>
        /// 블록을 만들기 직전 블록들을 내려줘서 공간을 확보하기위해 현재 보여지고 있는 블록수를 나타냄.
        /// <br>(주의 :: 실시간으로 화면에 보여주는 블록 수를 나타내는것은 아님)</br>
        /// </summary>
        /// <returns></returns>
        protected int GetActiveCount() {
            // 페이지가 넘어가기 시작한 이후부터는 무조건 가득 채워지기때문에 6개 고정입니다. 
            return !checkSixCount ? blocks.Count : 6;
        }

        /// <summary>
        /// 텀블 기록 추가 요청이 오면, 알아서 master variable 을 보고 hitinfo를 찾아내어 추가한다.
        /// </summary>
        public void OnAddTumbleRecord() {
            SlotHitInfo[] targetInfos = Master_SlotGameBase.instance.Variable.HitInfo[Master_SlotGameBase.instance.Variable.CurrentTurn];

            List<SlotHitInfo> hitInfos = new List<SlotHitInfo>();

            // targetinfo 중에서 일부 심볼은 기록을 남겨선 안되기에.. 여기서 틀어막자
            for (int idx = 0; idx < targetInfos.Length; idx++) {
                string symbolName = "";

                foreach (string name in targetInfos[idx].HitSymbols) {
                    if (name != "") {
                        symbolName = name.ToUpper();
                        break;
                    }
                }

                if (true == ExceptSymbolList.Contains(symbolName)) {
                    continue;
                }

                hitInfos.Add(targetInfos[idx]);
            }

            StartCoroutine(AddRecordRoutine(hitInfos));
        }

        /// <summary>
        /// 게임이 끝난 상황에서 텀블이 6개를 넘었으면, 스크롤이 가능해야합니다.
        /// </summary>
        protected virtual void OnGameEnd() {
            int count = GetActiveCount();

            if (count <= 6) return;

            _scrollView.vertical = true;
            _scrollView.content.GetComponent<VerticalLayoutGroup>().enabled = true;
            StartCoroutine(ScrollNormalized());
        }

        /// <summary>
        /// 스크롤의 현재 보여주는 위치를 갱신합니다. 
        /// </summary>
        /// <returns></returns>
        protected IEnumerator ScrollNormalized() {
            yield return new WaitForEndOfFrame();

            _scrollView.verticalNormalizedPosition = 1;
        }

        public void OnClearTumbleRecord() {
            ClearRecord();
        }

        /// <summary>
        /// 인자로 recording 필요한 hitinfo list 를 넘겨줘야함
        /// </summary>
        public IEnumerator AddRecordRoutine(List<SlotHitInfo> hitInfos) {
            int count = GetActiveCount();
            int addCount = hitInfos.Count;

            //만들어야할 블록 수와 현재 만들어진 블록수의 합이 6개를 초과하는 경우, 페이지를 오버하기때문에 그 차이만큼 페이지를 내려줍니다. 
            if (count + addCount > 6) {
                checkSixCount = true;
                int dropCount = (count + addCount) - 6;

                #region 블록을 내려서 공간을 확보하는 로직
                for (int idx = 0; idx < blocks.Count; idx++) {
                    // -contentheight 위치까지 쭉 내려준다.
                    blocks[idx].DOAnchorPos(new Vector3(0, -_contentHeight * dropCount, 0), CONTENT_DROP_TIMER).SetRelative(true);
                }
                #endregion

                // 블록을 내리는 동안 새로운 블록을 만들어넣으면 문제가 생길 수 있어서, 다 내려갈때까지 기다립니다. 
                yield return new WaitForSeconds(CONTENT_DROP_TIMER);

                #region 블록을 새로 만들어서 추가하는 로직
                for (int infoIdx = 0; infoIdx < addCount; infoIdx++) {
                    TryStackContent(hitInfos[infoIdx], 6 - addCount + infoIdx);
                }
                #endregion
            } else { // 페이지의 여유공간이 있어서, 그냥 블록을 만들어주는 경우. 
                checkSixCount = false;

                #region 블록을 새로 만들어서 추가하는 로직
                for (int infoIdx = 0; infoIdx < addCount; infoIdx++) {
                    TryStackContent(hitInfos[infoIdx], blocks.Count);
                }
                #endregion
            }

            yield return new WaitForSeconds(CONTENT_STACK_TIMER + 0.01f);
        }

        /// <summary>
        /// 컨텐츠를 단 1개 추가시켜주는 함수
        /// </summary>
        protected bool TryStackContent(SlotHitInfo hitInfo, int currentCount) {
            GameObject child = Instantiate(_tumbleRecordPrefab, _scrollView.content).gameObject;
            blocks.Add(child.GetComponent<RectTransform>());

            // 정보 업데이트
            child.SetActive(true);
            (child.transform as RectTransform).anchoredPosition = new Vector3(0, 6 * _contentHeight, 0);
            child.GetComponent<Graphic_TumbleRecord>().OnUpdate(hitInfo);

            // 해당되는 위치까지 내려준다.
            (child.transform as RectTransform).DOAnchorPos(new Vector3(0, ((currentCount) + 0.5f) * _contentHeight, 0), CONTENT_STACK_TIMER).SetEase(Ease.OutBounce);


            // 정상 추가
            return true;
        }

        /// <summary>
        /// 모든 contents 들을 아래쪽으로 치워주는 연출 재생.
        /// </summary>
        public void ClearRecord() {
            _scrollView.content.GetComponent<VerticalLayoutGroup>().enabled = false;
            _scrollView.vertical = false;
            _scrollView.content.localPosition = new Vector3(_scrollView.content.localPosition.x, _contentPosY, 0);

            for (int idx = 0; idx < _scrollView.content.childCount; idx++) {
                int temp = idx;
                RectTransform child = _scrollView.content.transform.GetChild(temp) as RectTransform;
                child.anchoredPosition = new Vector2(0.5f, 0.5f);
                child.anchorMin = new Vector2(0.5f, 0.5f);
                child.anchorMax = new Vector2(0.5f, 0.5f);
                child.DOAnchorPos(new Vector2(0, (idx + 0.5f) * _contentHeight), 0);
            }

            for (int idx = 0; idx < _scrollView.content.childCount; idx++) {
                int temp = idx;
                RectTransform child = _scrollView.content.transform.GetChild(temp) as RectTransform;

                // -contentheight 위치까지 쭉 내려준다.
                child.DOAnchorPos(new Vector3(0, -_contentHeight * (_scrollView.content.childCount - temp), 0), CONTENT_CLEAR_TIMER).SetEase(Ease.InQuad).OnComplete(() => {
                    Destroy(child.gameObject);
                });
            }
            checkSixCount = false;
            blocks.Clear();
        }
    }
}