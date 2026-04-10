
namespace TEMP.Slot {
    public struct PlayerData {
        public string Id;
        public string NickName;
        public int UserIdx;
        public ulong GameMoney;
        public string Token;

        public void Clear() {
            Id = string.Empty;
            NickName = string.Empty;
            GameMoney = 0;
        }
    }
    public class SlotPlayer {

        public PlayerData m_PlayerData;

        public void Initialize(PlayerData data) {
            m_PlayerData.Id = data.Id;
            m_PlayerData.NickName = data.NickName;
            m_PlayerData.UserIdx = data.UserIdx;
            m_PlayerData.GameMoney = data.GameMoney;
            m_PlayerData.Token = data.Token;
        }

        /// <summary>
        /// 현재 보유중인 게임 머니를 반환합니다. 
        /// </summary>
        /// <returns></returns>
        public ulong GetGameMoney() { return m_PlayerData.GameMoney; }
    }
}