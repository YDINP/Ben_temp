
namespace TEMP.Slot {
    /// <summary>
    /// 메가웨이 슬롯인 경우에 사용합니다.
    /// </summary>
    public class Master_MegaWaySlot : Master_SlotGameBase {
        protected override void InitVariable() {
            _variable = new Global_MegaWayVariable();
        }
    }
}
