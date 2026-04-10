using UnityEngine.Events;

namespace TEMP.Data {
    public enum ServerType {
        API = 44,
        SLOT = 45,
    }

    public class NetworkInfo {
        public ServerType serverType;
        public int port;
        public string address;
        public bool isDebug;

        public NetworkInfo(ServerType serverType, int port, string address, bool isDebug) {
            this.serverType = serverType;
            this.port = port;
            this.address = address;
            this.isDebug = isDebug;
        }

        public string GetAddress(string s) {
            return address + ":" + port + "/" + s;
        }
    }
    public class ServerData {
        public int Idx;
        public int Kind;
        public string Name;
        public string Domain;
        public int Port;
    }

    public class PopupData {
        public string context;
        public UnityAction okcb;
        public UnityAction anicb;
        public UnityAction cancleCb;

        public PopupData(string context, UnityAction okcb = null, UnityAction cancleCb = null, UnityAction anicb = null) {
            this.context = context;
            this.okcb = okcb;
            this.cancleCb = cancleCb;
            this.anicb = anicb;
        }
    }

    public enum eErrorSymbol {
        SUCCESS = 0,
        PARAMETERERROR = 1, //파라미터 값 오류
        DBERROR = 2, //디비에서 문제 발생 (파라미터 오류 혹은 프로시져 오류)
        NOUSERIDX = 3, //해당 유저 인덱스가 없습니다.
        DUPLICATE = 4, //해당 요청은 아직 처리 중입니다.
        NOTOKENINSERVER = 5, //로그인 토큰 값이 일치하지 않습니다.
        NOGUESTUSER = 6, // 게스트 유저가 아님
        ALREADYUSERID = 7, //이미 사용중인 아이디
        OTHERLOGIN = 9, //외부에서 접속하였습니다.
        INAPPINVALIDATE = 10, //인앱 영수증 검증 실패
        NOCOUPON = 11, //없는 쿠폰 번호입니다.
        ALREADYUSE = 12, //쿠폰을 이미 사용하였습니다.
        OVERTIME = 13, //쿠폰 기간을 초과하였습니다.
        NOSHOPIDX = 14, //매장 번호가 없습니다.
        ALREADYSHOPIDX = 15, //이미 매장 번호가 있습니다.
        OVERCHANGEMAX = 16, //일일 한도 변화 할 수 있는 제한이 초과하였습니다.
        NOPRIZEINFO = 17, // 상품 정보가 없습니다.
        OVERTODAYLIMIT = 18, //이미 한도를 초과하여 변경할 수 없습니다.
        DUPLICATEINAPP = 19, //중복된 영수증으로 구매를 요청하였습니다.
        NOTOURNAMENT = 20, //없는 토너먼트 정보입니다.
        OVERMMONTHLY = 21, //한달 결제금액을 초과하였습니다.
        NOTYETATTERM = 23, //아직 약관에 동의하지 않았습니다.
        DUPLICATENICK = 1998, //닉네임이 겹코인니다.
        OVERLICK = 1999, //12자를 초과하였습니다.
        SWEARNICK = 2000, //비속어가 포함된 닉네임입니다.
        PLAYINGOTHERGAME = 2001, // 다른 게임을 하고 있습니다.
        ALREADYATTENDANCE = 2008, //이미 출석한 유저입니다.
        NOGEM = 7312, // 보석 부족
        NOGEMSHIOP = 7313, // 해당 상점 인덱스가 없음
        BLOCKIP = 9996, //해당 IP에서는 할 수 없습니다,.
        IAPPURCHASEFAIL = 9995,     // IAP 구매 도중 실패
        MAINTENANCE = 9997, //점검 중입니다.
        NOURL = 9998,
        UNKNOWN = 9999,
        // -
        HTTPERROR = -1,             // Http 에러
        NETWORKERROR = -2,          // Network 에러
        JSONPARSEERROR = -3,        // Json 파싱 에러
    }
}
