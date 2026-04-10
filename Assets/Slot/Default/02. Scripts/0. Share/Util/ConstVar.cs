public class ConstVar {
    public static string INTERNET_ERROR = "인터넷 연결을 확인해주세요.";
    public static string PARAMETER_ERROR = "파라미터가 잘못 전달되었습니다.";
    public static string SINGUPSUCCESS = "회원가입에 성공하였습니다.";
    public static string IDCHECKFAIL = "이미 존재하는 아이디입니다.";
    public static string ADULT_SUCCESS_WAIT = "성인 인증을 완료한 뒤에 확인을 눌러주세요.";
    public static string ALREADYUSEID = "이미 존재하는 아이디입니다.";
    public static string SERVER_ERROR = "서버 점검 중입니다.";
    public static string WEB_ERROR = "서버 통신 에러";
    public static string SERVERLIST_NULL = "서버리스트를 갱신하지 못하여 접속에 실패하였습니다.";
    public static string PW_DIFF = "입력한 두 암호가 다릅니다.";
    public static string PW_NOTVALIDATE = "암호는 8~15자리 영문, 숫자, 특수문자 조합이어야 합니다.";
    public static string PHONE_DIFF = "폰 번호의 형식이 맞지 않습니다.";
    public static string NOMONEY = "게임을 진행하기 위한 코인이 부족합니다.\n계속 플레이하기 위해서 상점에서\n코인을 구매하시기 바랍니다.";
    public static string NOTICKET = "티켓이 부족합니다.";
    public static string NOGOLD = "게임을 진행하기 위한 골드가 부족합니다.";
    public static string WATH_RESERVE = "다음 라운드에 관전 모드로 바뀝니다.";
    public static string ROOMMOVE_RESERVE = "다음 라운드에 다른 테이블로 이동됩니다.";
    public static string ADDON_RESERVE = "다음 라운드에 코인이 추가됩니다.";
    public static string ADDON_GOLD_RESERVE = "다음 라운드에 골드가 추가됩니다.";
    public static string ROOM_DESTROY = "참여 중인 테이블이 종료되었습니다.";
    public static string NOHISTORY = "히스토리가 없습니다.\n게임을 진행해주세요.";
    public static string SAMENICK = "같은 닉네임이 존재합니다.";
    public static string PLAYINGOTHERGAME = "토너먼트 등록 혹은 진행 중이면 닉네임을 변경할 수 없습니다.";
    public static string NOTOURNAMENT = "없는 토너먼트 정보를 요청하였습니다.";
    public static string NOJEWLY = "보석이 부족합니다.";
    public static string IAPPURCHASEFAIL = "인앱 구매에 실패하였습니다.";
    public static string REALBUY = "정말로 구매하시겠습니까?";
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
    public static string VERSIONDIFF = "업데이트가 필요합니다.\n런쳐를 재실행해주세요.";
#elif UNITY_IOS
	public static string VERSIONDIFF = "업데이트가 필요합니다.";
#elif UNITY_ANDROID
	public static string VERSIONDIFF = "업데이트가 필요합니다.\n<color=yellow>스토어에 업데이트 버튼이 나오지 않는 경우</color>\n우측 상단 닉네임 -> 앱 및 기기 관리에서\n업데이트 확인 가능";
#endif
    public static string LOGINFAIL = "로그인에 실패하였습니다.";
    public static string LOGINFAIL_LOBBY = "로비 로그인에 실패하였습니다.";
    public static string LOGINFAIL_HOLDEM = "홀덤 로그인에 실패하였습니다.";
    public static string LOGINFAIL_TOURNAMENT = "토너먼트 로그인에 실패하였습니다.";
    public static string NOCOUPON = "없는 쿠폰 번호입니다.";
    public static string ALREADYUSE = "이미 사용한 쿠폰입니다.";
    public static string OVERTIME = "사용 기간이 초과하였습니다.";
    public static string NOPRIZEINFO = "등록된 상금 정보가 없습니다.";
    public static string OVERTODAYLIMIT = "이미 손실 금액을 초과하였습니다.\n나중에 다시 변경해주세요.";
    public static string USEDCOUPON = "쿠폰이 사용되었습니다.";
    public static string NOSHOP = "없는 매장 코드입니다.";
    public static string OVERMMONTHLY = "월 결제 한도 50만원을 초과하였습니다.\n월 결제 한도는 매월 1일 초기화됩니다.";
    public static string DUPLICATEINAPP = "중복된 영수증으로 구매를 요청하였습니다.";
    public static string ALREADYSHOP = "이미 매장 등록이 된 유저입니다.";
    public static string SUCCESSUPDATESHOP = "매장 등록에 성공하였습니다!";
    public static string REALLOGOUT = "정말 로그아웃 하시겠습니까?";
    public static string REALDLETE = "정말 계정을 삭제하시겠습니까?\n\n삭제된 정보는 복원이 불가능하며\n30일동안 같은 정보로 재가입이 불가능합니다.";
    public static string OVERMAXCHANGE = "더 이상 일일 한도를 변경할 수 없습니다.";
    public static string OVERINPUTTEXT = "더 이상 입력 할 수 없습니다.";
    public static string PLAYINGHOLDEMGAME = "홀덤 게임중에는 다른 테이블 게임을 진행 할 수 없습니다.";
    public static string RAKEBACKSUCCESS = "성공적으로 출금되었습니다.";

    public static string POSDIFF = "좌석값이 잘못되었습니다.";
    public static string ALREADYUSER = "해당 좌석에 이미 유저가 있습니다.";
    public static string OVERTIMEGAME = "시간이 초과하였습니다.";
    public static string OBSERVEERROR = "관전 상태 예약 중입니다.";
    public static string ALREADYGAMING = "이미 게임 중 입니다.";
    public static string NOSEAT = "좌석이 없습니다.";
    public static string ALREADYEND = "이미 게임이 끝났습니다.";
    public static string OVERMAXMONEY = "일일 손실 한도머니를 초과하였습니다.";
    public static string TOUR_REGISTER_OVERLIMIT = "사용 가능한 참가비용 한도를 초과하였습니다.";
    public static string INPUTERROR = "잘못된 값이 입력되었습니다.";
    public static string INPUTZERO = "잘못된 0값이 입력되었습니다.";

    public static string GAME_EXIT = "게임을 종료하시겠습니까?";
    public static string PARSING_ERROR = "데이터가 잘못되었습니다.";
    public static string GAME_MULTIPROCESSEXIT = "현재 {0}개의 테이블에서 게임이 진행중입니다.\n게임을 종료하시겠습니까?";

    public static string WRONG_TIME = "등록시간이 아닙니다.";
    public static string ALREADY_REGISTER = "이미 등록한 토너먼트입니다.";
    public static string WRONG_TOURNAMENT = "잘못된 토너먼트입니다.";
    public static string OVER_USER = "최대인원 초과로 등록이 불가능합니다.";
    public static string CANCLE_FAIL = "등록 취소에 실패하였습니다.";
    public static string REMAIN_MINUTE = " 뒤에 토너먼트가 시작합니다.";
    public static string SOON_START = "잠시 후에 등록한 토너먼트가 시작합니다.";
    public static string ENDTOURNAMENT = "해당 토너먼트가 종료되어 참여할수 없습니다.";
    public static string TOUR_REENTRY_COUNTOVER = "재등록 가능한 횟수를 초과하였습니다.";
    public static string ALREADY_TOURNAMENT = "이미 참가중인 토너먼트입니다.";

    public static string OTHER_LOGIN = "다른 곳에서 로그인하였습니다.";
    public static string OVER_MAXGAMES = "테이블이 꽉 차 토너먼트에 참여할 수 없습니다.\n 방을 정리해주세요.";
    public static string MINUSER = "등록 인원 수 미달로 인해\n토너먼트 등록이 취소 되었습니다.";
    public static string REMAIN_1MINUTES = "1분 전에는 등록을 취소하실 수 없습니다.";
    public static string TOUR_RENTRY_FAIL = "토너먼트 재등록에 실패하였습니다.";
    public static string TOUR_RENTRY_TIMEOVER = "재등록 가능한 시간을 초과하였습니다.";

    public static string FAILADDON = "애드온에 실패하였습니다.";

    public static string FAILADDON_NOMONEY = "코인이 부족하여 애드온에 실패하였습니다.";
    public static string FAILADDON_NOGOLD = "골드가 부족하여 애드온에 실패하였습니다.";
    public static string CANCELREBUY = "보유한 칩이 리바이 가능한 기준을 초과하여\n리바이가 취소되었습니다.";
    public static string CANCELREBUY_TIME = "리바이 가능한 시간이 초과하여\n리바이가 취소되었습니다.";
    public static string CANCELREBUY_NOMONEY = "코인이 부족하여 리바이에 실패하였습니다.";
    public static string CANCELREBUY_NOGOLD = "골드가 부족하여 리바이에 실패하였습니다.";


    public static string CANTBUY = "해당 플랫폼에서는 결제를 진행할 수 없습니다.";
    public static string RETRY = "서버에 재접속을 시도하시겠습니까?";
    public static string NOUSERINFO = "없는 아이디입니다.";

    public static string NOTERMNOGAME = "약관에 동의하지 않으시면 게임을 진행하실 수 없습니다.\n게임을 종료하시겠습니까?";
    public static string NEEDADULT = "넥스트 포커는 본인인증이 필요한 서비스 입니다.\n본인 인증을 완료해주세요.";

    public static string NOMATCHROOMNUM = "해당 방은 존재하지 않습니다.";
    public static string NOMATCHTOURNAMENT = "해당 토너먼트가 존재하지 않습니다.";

    public static string FAILEDJOININTOROOM = "방 접속에 실패하였습니다.";

    public static string NOMATCHNOTICE = "존재하지 않는 공지입니다.";

    public static string NETWORK_WAIT = "네트워크가 불안정합니다.";
    public static string LOBBY_RECONNECTING = "로비서버 재접속 시도중입니다.";

    public static string WEBVIEWBLOCK = "웹뷰 인풋 방지 팝업";
    public static string TOURRELOGINBLOCK = "토너먼트 재로그인 인풋 방지 팝업";
    public static string IAPBLOCK = "인앱 결제가 진행 중입니다.";
    public static string LOBBYTCPLOGINBLOCK = "로비 로그인 중입니다.";
    public static string HOLDEMTCPLOGINBLOCK = "로그인 중입니다.";
    public static string LOGINMODULEBLOCK = "로그인 모듈을 로딩 중입니다.";
    public static string TCPERRORBLOCK = "TCP 재접속 네트워크 체크 인풋 방지 팝업";
    public static string BOOKINGREADYBLOCK = "BookingReady 체크 인풋 방지 팝업";
    public static string TRBLOCK = "네트워크 통신 대기 중입니다.";
    public static string BACCARAT_ROOM_MAKE = "바카라 방 정보 로딩중입니다.";
    public static string ALREADY_PARTICIPATING = "이미 참가 중인 방입니다.";
    public static string BACCARAT_ROOM_OUT_WARN = "지금 나가시면 배팅한 금액을 잃을 수 있습니다.\n그래도 나가시겠습니까?";

    public static string BACCARAT_CONNECT_ERROR = "예기치 못한 상황으로 접속을 종료합니다.";

    // ---- Insurance ---- //
    public static string INSURANCE_PAYOUT = "All-in 보험 Payout";

    // ------------------- //

    // ------- Slot ------- //
    public static string SLOT_SPINCANCEL = "중복으로 베팅을 시도하여 베팅이 취소되었습니다.";

    // ------------------- //
}
