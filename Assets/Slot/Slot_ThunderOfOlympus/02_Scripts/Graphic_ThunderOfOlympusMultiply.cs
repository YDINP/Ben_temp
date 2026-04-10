using UnityEngine;
using System.Collections;
using static TEMP.Slot.ThunderOfOlympus.SoundLibrary_ThunderOfOlympus;

namespace TEMP.Slot.ThunderOfOlympus {
    public class Graphic_ThunderOfOlympusMultiply : Graphic_ThunderOfOlympusSymbol {
        [SerializeField]
        private SpriteRenderer SR_base;
        [SerializeField]
        private string ThunderAnimName = "";

        protected override void Awake() {
            base.Awake();

            //this.MultiplyThunder.setCompleteListener((trackEntry) => {
            //    this.MultiplyThunder.node.active = false;
            //});
        }
        public override void PlayIdle() {
            if (!GetActiveSelf()) return;
            SR_base.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;

            base.PlayIdle();
        }
        public override float PlayHitAnim() {
            SR_base.maskInteraction = SpriteMaskInteraction.None;
            return base.PlayHitAnim();
        }
        public void PlayMultiplyAppear() {
            StartCoroutine(PlayMultiplyRoutine());
        }

        protected IEnumerator PlayMultiplyRoutine() {
            yield return new WaitForSeconds(0.5f);

            //this.MultiplyThunder.node.active = true;
            //this.MultiplyThunder.setAnimation(0, this.ThunderAnimName, false);

            if (symbolName.Contains("M"))
                Master_SlotGameBase.instance.Sound.PlaySFX(GOO_Sound.MULTIPLIER_APPEAR);
        }
        public Vector3 GetMulPos() {
            return MultiplyLabel[0].transform.position;
        }
    }
}