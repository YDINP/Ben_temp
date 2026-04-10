

namespace TEMP.Slot.HoneyBeeFestival {
    public class Panel_HBFFreeSpinStartPopup : Panel_FreeSpinStartPopup {

        protected override void CallTransition() {
        }

        protected override void CloseComplete() {
            if (null != _onCloseAction) _onCloseAction();
        }
    }
}