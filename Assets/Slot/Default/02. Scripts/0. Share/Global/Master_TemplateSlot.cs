namespace TEMP.Slot {
    public class Master_TemplateSlot : Master_SlotGameBase {
        /// <summary>
        /// override : 프리스핀 변수로 선언해야합니다.
        /// </summary>
        protected override void InitVariable() {
            _variable = new Global_FreespinVariable();
        }
    }
}
