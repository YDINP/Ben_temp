using TEMP.Data;
using TEMP.Network;
using Newtonsoft.Json.Linq;
using UnityEngine;
using TEMP.Sound;
using static TEMP.Slot.Global_SlotCommonData;
using System.Collections;
using System.Net;

namespace TEMP.Slot {
    /// <summary>
    /// 데이터 흐름을 통제하는 주체
    /// 각 오브젝트에서 슬롯에 관한 정보에 접근하기 위해서는 반드시 해당 스크립트를 거쳐야 합니다.
    /// 상위 -> 하위로 데이터를 전달하는 구조로 이뤄지기 때문에 필요한 정보를 사전에 만들어서 전달해야하고, 하위에서 발생한 이벤트로 상위가 움직여야할 때는 이벤트 시스템을 활용합니다.
    /// <br></br>
    /// <br></br>
    /// %주의% 하위 에서 상위로 역주행하는 구조가 절대 생기지 않도록 합니다. 그래야, 유지보수를 할 수 있습니다. 상위에서 하위로 전달하는 데이터 구조를 단순 변수가 아닌 class를 활용하게 되면, 추가 데이터가 필요할 때 상속 등을 활용하여 유연하게 대처할 수 있습니다.
    /// </summary>
    [DefaultExecutionOrder(-10000)]
    public class Master_SlotGameBase : MonoBehaviour {
        public static string slot_version;
        public static Master_SlotGameBase instance;


        public SlotPlayer player = new SlotPlayer();

        /// <summary>
        /// 슬롯 번호
        /// </summary>
        [SerializeField]
        public int slot_number = 0;

        /// <summary>
        /// 선택지가 있는 슬롯일 경우, TRUE로 체크하여 사용합니다.
        /// </summary>
        [SerializeField]
        public bool has_select = false;

        /// <summary>
        /// 텀블 슬롯인 경우, TRUE로 체크하여 사용합니다.
        /// </summary>
        public bool isTumble = false;

        ///
        /// 셀렉트가 존재하는 슬롯에서 치트사용 시 셀렉트 화면을 자동으로 넘어가도록 합니다.
        ///
        public bool AutoTest = false;

        /// <summary>
        /// 리플레이 보기 전용 모드로 변경시 사용됩니다.
        /// </summary>
        public bool isReplayMode = false;

        /// <summary>
        /// 가로 릴의 갯수를 입력합니다.
        /// </summary>
        public int horizontal_reel_count = 0;

        public eSlotRule slotRule = eSlotRule.None;

        public Panel_Reel panel_reel;


        protected EventSystem_Slot _event = new EventSystem_Slot();
        public EventSystem_Slot Event {
            get => _event;
        }

        protected Global_SlotStatus _status = null;
        public Global_SlotStatus Status {
            get => _status;
        }

        protected Global_SlotVariable _variable;
        public Global_SlotVariable Variable {
            get => _variable;
        }

        [SerializeField]
        protected Global_Sound sound;
        public Global_Sound Sound { get => sound; }

        /// <summary>
        /// True 시 화면전환 로직을 잠군다
        /// </summary>
        [SerializeField]
        public bool LockOrientation = false;

        long tempPaySum = 0;

        protected virtual void Awake() {
            instance = this;

            //TODO : WOW 프로젝트내의 유저 정보에 접근하여 슬롯에서 사용할 플레이어로 치환하여 사용합니다.
            player.Initialize(new PlayerData() { UserIdx = Master_TempScene.useridx, NickName = "TEST", Token = "TOKEN", Id = "test001", GameMoney = 100000000000000 });

            _event.RegisterEvent(eSlotEventType.NoHitEvent, NoHitEvent);
            _event.RegisterEvent(eSlotEventType.OnSkipStopComplete, OnSkipStopComplete);
            _event.RegisterEvent(eSlotEventType.OnCompleteGameActive, OnCompleteGameActive);

            InitVariable();
#if UNITY_STANDALONE || UNITY_EDITOR
            StartCoroutine(CheckInputKey());
#endif
#if UNITY_WEBGL && !UNITY_EDITOR
            isReplayMode = WebGLBridge.isReplayModeCheck;
#endif
        }

        /// <summary>
        /// 최초 각 슬롯별 데이터로 인스턴스를 생성합니다.
        /// ex) A 슬롯일 경우 A Varaible 데이터구조체로 선언합니다.
        /// </summary>
        protected virtual void InitVariable() {
            _variable = new Global_SlotVariable();
        }

        protected virtual void Start() {
            Init();
        }

        private bool spacebarDown = false;
        private bool spacebarPress = false;
        private float spaceBarDownTimer = 0;
        private float spacebarSkipTime = 0;

        IEnumerator CheckInputKey() {
            while (true) {
                // KEY_PRESSING 이벤트가 동시입력이 안되는 것 같아서 업데이트쪽으로 이동
                if (spacebarPress) {
                    spacebarDown = true;
                }

                if (!spacebarPress) {
                    spacebarDown = false;
                    spaceBarDownTimer = 0;
                    _variable.SpacebarDown = false;
                }

                if (_variable.SpacebarDown) {
                    spacebarSkipTime += Time.deltaTime;
                    if (spacebarSkipTime > 0.2) {
                        spacebarSkipTime = 0;
                        //_event.CallEvent(eSlotEventType.TrySpacebarSkipBtn);
                    }
                }

                if (spacebarDown && !_variable.IsShowPopup) {
                    if (spaceBarDownTimer >= 1.4) {
                        _variable.CanShowQuickSpinPanel = false;
                        _variable.SpacebarDown = true;
                    }
                    spaceBarDownTimer += 0.0166f; //끊김 등의 발생할 때는 deltaTime이 비정상적으로 들어올 수 있음
                }
                yield return null;
            }
        }

#if UNITY_STANDALONE || UNITY_EDITOR
        protected virtual void Update() {
            /// Condition :: 치트 입력과정과 스페이스바를 같이 사용하고 있어서, 동시 작동을 방지하는 예외 
            if (Panel_Cheat.isActiveCheatWindow) return;

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) {
                spacebarPress = true;
                if (_variable.IsShowBuyFeaturePopup) {
                    _event.CallEvent(eSlotEventType.OnClickAnyScreenClick);
                } else
                    _event.CallEvent(eSlotEventType.TrySpacebarSkipBtn);
                spacebarPress = false;
            }

            //if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.Return)) {
            //    spacebarPress = false;
            //}
        }
#endif

        /// <summary>
        /// 최초 슬롯에 필요한 데이터를 로드합니다.
        /// </summary>
        protected virtual void Init() {
            TR.Send(TRSlot.Init(player.m_PlayerData.UserIdx, slot_number, player.m_PlayerData.Token, InitResponse));

            instance.Sound.PlayBGM(eSlot_Sound.BGM_Stay);
        }
        /// <summary>
        /// 서버에서 Init 관련 데이터가 콜백되었습니다.        
        /// </summary>
        protected virtual void InitResponse(JToken result) {
            if (result["errorcode"] != null) {
                //Global_EventSystem.CallParam1(eEventType.ShowErrorNotice, result["errorcode"] as eErrorCode);
                return;
            }

            BetInit rv = ParseInitData(result);
            //TODO : 돈 처리는 슬롯 서버가 아니라, WOW 패킷에서 처리할 가능성이 높습니다.
            player.m_PlayerData.GameMoney = (ulong)rv.currentmoney;

            InitStatus(rv);
            panel_reel.Init(rv);

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Grand, rv.share_jackpot[2], true);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Mega, rv.share_jackpot[1], true);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Major, rv.share_jackpot[0], true);

            //슬롯 로딩이 끝났다는 실질적인 이벤트입니다. 이 이벤트 호출 전에는 슬롯 관련 동작이 이뤄질 수 없습니다. ex) 스핀 등.
            _event.CallEvent(eSlotEventType.OnInitialized);

            StartCoroutine(CheckProgressGame());
        }

        protected virtual void InitMoney(JToken result) {
            BetInit rv = ParseInitData(result);
            //TODO : 돈 처리는 슬롯 서버가 아니라, WOW 패킷에서 처리할 가능성이 높습니다.
            player.m_PlayerData.GameMoney = (ulong)rv.currentmoney;

            _event.CallEvent(eSlotEventType.ShowCurrentCredit);
        }

        /// <summary>
        /// 각 슬롯별 Init 데이터를 처리해야할 경우 상속받아 처리합니다.
        /// 슬롯마다 스페셜하게 존재하는 Init데이터가 존재할 수 있기 때문입니다.
        /// </summary>        
        protected virtual BetInit ParseInitData(JToken result) {
            return TR.TryParseJObject<BetInit>(result);
        }

        /// <summary>
        /// 서버에서 보내온 Init 데이터를 셋팅합니다.
        /// 각 슬롯별로 상속받아 데이터구조를 선언합니다.
        /// </summary>       
        protected virtual void InitStatus(BetInit data) {
            _status = new Global_SlotStatus(data, slotRule, isTumble);
        }

        /// <summary>
        /// 현재 보유 금액이 배팅할 수 있는 금액인지 체크합니다.
        /// </summary>
        public virtual bool CheckEnoughMoney() {
            long totalbet = _variable.Antebet ? _variable.GetTotalAnteBetCoinValue() : _variable.GetTotalBetCoinValue();

            if (player.m_PlayerData.GameMoney < (ulong)totalbet) {
                _event.CallEvent(eSlotEventType.OneButtonT1, new PopupData(ConstVar.NOMONEY));
                NotEnoughCallback();
                return false;
            }

            return true;
        }

        /// <summary>
        /// 현재 베팅이 가능한 상태인지를 체크합니다.
        /// <br> 베팅이 돌고 있는 경우에대한 중복 베팅 방지 처리가 주 역할입니다. </br>
        /// </summary>
        public virtual bool CheckPossibleTryBet() {
            if (Variable.IsCanSpin == false)
                Debug.Log(ConstVar.SLOT_SPINCANCEL);
            //    _event.CallEvent(eSlotEventType.OneButtonT1, new PopupData(ConstVar.ALREADYGAMING));

            return Variable.IsCanSpin;
        }

        /// <summary>
        /// 금액이 부족하다 판단되었을 때 업데이트할 내용들을 실행합니다.
        /// </summary>
        protected virtual void NotEnoughCallback() {
            _variable.AutoSpinCount = 0;
            _event.CallEvent(eSlotEventType.OnUpdateAuto);
            _event.CallEvent(eSlotEventType.OnUpdateAutoCount);
            _event.CallEvent(eSlotEventType.OnGameEnd);
        }

        #region 스핀 버튼 동작
        /// <summary>
        /// Bottom UI 의 스핀 버튼이 눌렸을 때 호출됩니다.
        /// 슬롯 로직의 시작 부분입니다.
        /// </summary>        
        public virtual bool Bet() {
            if (CheckEnoughMoney() == false) return false;

            if (CheckPossibleTryBet() == false) return false;

            Variable.IsCanSpin = false;

            //배팅이 동작하면, 게임이 새로 시작되기 때문에 슬롯 게임 관련 변수를 초기화합니다.
            _variable.Init();

            _event.CallEvent(eSlotEventType.OnUpdateAuto);
            _event.CallEvent(eSlotEventType.OnUpdateAutoCount);

            //베팅 전처리 (ex. 릴 잔재 처리 후 릴 스핀을 돌림)
            Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Normal);

            //TryBet은 최초 스핀 버튼 1회 클릭 시에만 처리해줘야할 부분들을 넣어줍니다.
            _event.CallEvent(eSlotEventType.TryBet);

            //OnPreBetting은 게임 도중에도 여러번 호출될 수 있는 이벤트입니다.
            _event.CallEvent(eSlotEventType.OnPreBetting);

            TR.Send(TRSlot.Bet(player.m_PlayerData.UserIdx, slot_number, player.m_PlayerData.Token, _variable.GetBPL(), _variable.GetCoinValue(), _variable.Antebet, BetResponse));

            return true;
        }

        /// <summary>
        /// 서버에서 배팅 응답 결과 콜백함수입니다.
        /// 각 슬롯 별로 정해진 규격대로 JSON DATA를 파싱하고, 해당 데이터를 Variable에 주입한 뒤 해당 데이터를 기반으로 슬롯이 돌기 시작합니다.
        /// </summary>        
        public virtual void BetResponse(JToken result) {
            if (result["errorcode"] != null) {
                //Global_EventSystem.CallParam1(eEventType.ShowErrorNotice, result["errorcode"] as eErrorCode);
                return;
            }

            BetResult rv = ParseBetResult(result);
            //player.m_PlayerData.GameMoney = (ulong)rv.currentmoney;

            _variable.Init();
            _variable.SetBetResult(result, rv);
            tempPaySum = rv.paysum;

            if (has_select && rv.select)
                rv.currentmoney = (long)Master_SlotGameBase.instance.player.GetGameMoney() - Master_SlotGameBase.instance.Variable.GetTotalBetCoinValue();
            else
                rv.currentmoney = (long)Master_SlotGameBase.instance.player.GetGameMoney() - Master_SlotGameBase.instance.Variable.GetTotalBetCoinValue() + rv.paysum;
            player.m_PlayerData.GameMoney = (ulong)rv.currentmoney;

            _event.CallEvent(eSlotEventType.OnBetReply);
        }

        /// <summary>
        /// 슬롯별로 데이터 기준이 다르기 때문에 각각 상속받아 처리합니다.
        /// </summary>        
        protected virtual BetResult ParseBetResult(JToken result) {
            return TR.TryParseJObject<BetResult>(result);
        }

        public virtual void FeatureBet(int itemId) {
            long totalbet = _variable.GetTotalBetCoinValue() * _status.GetBuyFeatureCost();

            if (player.m_PlayerData.GameMoney < (ulong)totalbet) {
                _event.CallEvent(eSlotEventType.OneButtonT1, new PopupData(ConstVar.NOMONEY));
                NotEnoughCallback();
                return;
            }

            if (CheckPossibleTryBet() == false) return;
            Variable.IsCanSpin = false;

            //배팅이 동작하면, 게임이 새로 시작되기 때문에 슬롯 게임 관련 변수를 초기화합니다.
            _variable.Init();

            //베팅 전처리 (ex. 릴 잔재 처리 후 릴 스핀을 돌림)
            Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Normal);

            //TryBet은 최초 스핀 버튼 1회 클릭 시에만 처리해줘야할 부분들을 넣어줍니다.
            _event.CallEvent(eSlotEventType.TryBet);

            //OnPreBetting은 게임 도중에도 여러번 호출될 수 있는 이벤트입니다.
            _event.CallEvent(eSlotEventType.OnPreBetting);

            TR.Send(TRSlot.FeatureBet(player.m_PlayerData.UserIdx, slot_number, player.m_PlayerData.Token, _variable.GetBPL(), _variable.GetCoinValue(), itemId, totalbet, FeatureBetResponse));
        }

        public virtual void FeatureBonusBet(int itemId) {
            long totalbet = _variable.GetTotalBetCoinValue() * _status.GetBuyFeatureCost();

            if (player.m_PlayerData.GameMoney < (ulong)totalbet) {
                _event.CallEvent(eSlotEventType.OneButtonT1, new PopupData(ConstVar.NOMONEY));
                NotEnoughCallback();
                return;
            }

            if (CheckPossibleTryBet() == false) return;
            Variable.IsCanSpin = false;

            //배팅이 동작하면, 게임이 새로 시작되기 때문에 슬롯 게임 관련 변수를 초기화합니다.
            _variable.Init();

            //베팅 전처리 (ex. 릴 잔재 처리 후 릴 스핀을 돌림)
            Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Normal);

            //TryBet은 최초 스핀 버튼 1회 클릭 시에만 처리해줘야할 부분들을 넣어줍니다.
            _event.CallEvent(eSlotEventType.TryBet);

            //OnPreBetting은 게임 도중에도 여러번 호출될 수 있는 이벤트입니다.
            _event.CallEvent(eSlotEventType.OnPreBetting);

            TR.Send(TRSlot.FeatureBonusBet(player.m_PlayerData.UserIdx, slot_number, player.m_PlayerData.Token, _variable.GetBPL(), _variable.GetCoinValue(), itemId, totalbet, FeatureBetResponse));
        }


        protected virtual void FeatureBetResponse(JToken result) {
            if (result["errorcode"] != null) {
                //Global_EventSystem.CallParam1(eEventType.ShowErrorNotice, result["errorcode"] as eErrorCode);
                return;
            }

            BetResult rv = ParseBetResult(result);
            //player.m_PlayerData.GameMoney = (ulong)rv.currentmoney;

            _variable.Init();
            _variable.SetBetResult(result, rv);
            tempPaySum = rv.paysum;

            if (has_select)
                rv.currentmoney = (long)Master_SlotGameBase.instance.player.GetGameMoney() - rv.buytb;
            else
                rv.currentmoney = (long)Master_SlotGameBase.instance.player.GetGameMoney() - rv.buytb + rv.paysum;
            player.m_PlayerData.GameMoney = (ulong)rv.currentmoney;

            _event.CallEvent(eSlotEventType.OnBetReplyFeature);
        }

        public virtual void Select(int select) {
            if (Variable.IsCheatData)
                _event.CallEvent(eSlotEventType.OnSelectReply);
            else
                TR.Send(TRSlot.Select(player.m_PlayerData.UserIdx, slot_number, player.m_PlayerData.Token, _variable.BplIndex, _variable.GetCoinValue(), select, SelectResponse));
        }

        protected virtual void SelectResponse(JToken result) {
            if (result["errorcode"] != null) {
                //Global_EventSystem.CallParam1(eEventType.ShowErrorNotice, result["errorcode"] as eErrorCode);
                return;
            }

            BetResult rv = TR.TryParseJObject<BetResult>(result);
            //player.m_PlayerData.GameMoney = (ulong)rv.currentmoney;

            int currentTurn = _variable.CurrentTurn;
            _variable.Init(currentTurn); //select에 대한 리스폰스의 경우 현재 Turn을 유지해줘야 합니다.
            _variable.SetBetResult(result, rv);

            rv.currentmoney = (long)Master_SlotGameBase.instance.player.GetGameMoney() + rv.paysum;
            player.m_PlayerData.GameMoney = (ulong)rv.currentmoney;

            _event.CallEvent(eSlotEventType.OnSelectReply);
        }

        /// <summary>
        /// 클라이언트 게임이 정상적으로 끝났을 경우 END를 호출해줍니다.
        /// <br> 네트워크 상태가 불안정하여 재시도를 할경우 retry가 포함되며 해당 내용이 서버에 가면 이전 베팅 정보를 넘겨받음</br>
        /// <br> End를 통해서 게임이 정상적으로 끝났음을 알려야지, 중복된 베팅 정보를 받지않을 수 있음.</br>
        /// </summary>
        public virtual void End() {
            TR.Send(TRSlot.End(player.m_PlayerData.UserIdx, slot_number, player.m_PlayerData.Token, EndResponse));

            if (isReplayMode) {
                TR.Send(TRSlot.Init(player.m_PlayerData.UserIdx, slot_number, player.m_PlayerData.Token, InitMoney));
            }

#if UNITY_WEBGL && !UNITY_EDITOR
            if (Master_SlotGameBase.instance.isReplayMode == true) {
                string url = Application.absoluteURL;
                
                if (!url.Contains("value="))
                    Master_SlotGameBase.instance.isReplayMode = false;
            }
#else
            if (Master_SlotGameBase.instance.isReplayMode == true) {
                Master_SlotGameBase.instance.isReplayMode = false;
            }
#endif
        }

        protected virtual void EndResponse(JToken result) {

        }

        protected virtual IEnumerator CheckProgressGame() {
            yield return new WaitForEndOfFrame();

            instance.Event.CallEvent(eSlotEventType.OnCompleteGameActive);
        }

        #endregion

        #region 이벤트 콜백
        protected virtual void NoHitEvent() {
            spacebarSkipTime = 1;
        }

        protected virtual void OnSkipStopComplete() { }

        protected virtual void OnCompleteGameActive() {
            if (Master_SlotGameBase.instance.isReplayMode) {
                ReplayData.GetReplay();
                return;
            }
            if (instance.has_select && instance.Status.ProgressGame != null) {
                instance.Event.CallEvent(eSlotEventType.OnPreBetting);

                instance.Variable.Init();
                instance.Variable.SetBetResult(instance.Status.originProgressGame, instance.Status.ProgressGame);

                instance.Event.CallEvent(eSlotEventType.OnBetReplyProgressgame);
                instance.Event.CallEvent(eSlotEventType.OnProgressInfoClear);
            }
        }
        #endregion

        private void OnApplicationQuit() {
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLBridge.Instance.GameEnd();
#endif
        }
    }
}