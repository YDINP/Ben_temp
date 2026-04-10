using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Global_FiveBeastsOfMythResource : MonoBehaviour {

        public static Global_FiveBeastsOfMythResource Ins;

        [Header("멀티 연출 이미지")]
        public Sprite[] Multipier;

        public Sprite GetMultiplier(int mul) {
            switch (mul) {
                case 2:
                    mul = 0;
                    break;
                case 3:
                    mul = 1;
                    break;
                case 5:
                    mul = 2;
                    break;
                case 8:
                    mul = 3;
                    break;
                case 10:
                    mul = 4;
                    break;
                case 15:
                    mul = 5;
                    break;
                case 30:
                    mul = 6;
                    break;
                case 40:
                    mul = 7;
                    break;
            }

            return Multipier[mul];
        }


        private void Awake() {
            Ins = this;
        }
    }
}