using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Slot.HoneyBeeFestival {
    public class Graphic_HBFWildSymbol : Graphic_HBFSymbol {
        private bool isFlying = false;
        public bool IsFlying { get { return isFlying; } }
        /// <summary>
        /// 벌이 기존에 있는 위치를 랜덤 좌표에 반환하기위해서 기존에 있던 위치를 저장합니다. 
        /// </summary>
        public (int, int) fixPosition;

        public override void PlayFlyAnim() {
            isFlying = true;
            SymbolAnimator.SetBool("fly", true);
        }

        public override void PlayNotFly() {
            isFlying = false;
            PlayIdle();
        }

        public override void PlayIdle() {
            base.PlayIdle();
            if (!isFlying) return;

            SymbolAnimator.SetBool("fly", false);

        }

        public override void PlayNoHit() {
            base.PlayNoHit();
            if (!isFlying) return;

            SymbolAnimator.SetBool("fly", false);
        }
    }
}