using TMPro;
using UnityEngine;


namespace TEMP.Slot.ThunderOfOlympus {
    public class Graphic_ThunderOfOlympusSymbol : Graphic_Symbol {
        [SerializeField]
        protected Graphic_NumericText[] MultiplyLabel;

        [SerializeField]
        private float TumbleAnimTimer = 1f;

        //    @property(sp.Skeleton)
        //protected TumbleSpine: sp.Skeleton = null;

        [SerializeField]
        private string TumbleAnimationName = "";

        [SerializeField]
        protected string AppearAnimationName = "";

        //    @property(sp.Skeleton)
        //protected SymbolWinFrame: sp.Skeleton = null;

        [SerializeField]
        protected string WinFrameAnimationName = "";

        private long _multiAmount = 0;
        public long MultiAmount {
            get { return _multiAmount; }
        }

        public override float PlayTumbleEffect() {
            SymbolAnimator.SetBool("tumble", true);
            //if (this.TumbleSpine != null && this.TumbleAnimationName != "") {
            //    this.TumbleSpine.setAnimation(0, this.TumbleAnimationName, false);
            //}
            return TumbleAnimTimer;
        }

        /// <summary>
        /// GOO 에서는 히트될때 같이 달려있는 winframe 도 히트되어야 한다.
        /// </summary>
        public override float PlayHitAnim() {
            float time = base.PlayHitAnim();

            //if (this.SymbolWinFrame != null && this.WinFrameAnimationName != "") {
            //    this.vfxSpine.setAnimation(0, this.WinFrameAnimationName, false);
            //}

            return time;
        }

        public bool SetMultiply(long amount) {
            if (_multiAmount == amount) { return false; }

            _multiAmount = amount;

            foreach (Graphic_NumericText label in MultiplyLabel) {
                label.SetText("x"+ amount);
            }

            return true;
        }

        public override float PlayAppear() {
            float timer = base.PlayAppear();

            if (timer <= 0) {
                return 0;
            }



            return timer;

        }
        public override void ReturnPool() {
            _multiAmount = 0;
            foreach (Graphic_NumericText label in MultiplyLabel) {
                label.SetText("");
            }
            base.ReturnPool();
        }
    }
}
