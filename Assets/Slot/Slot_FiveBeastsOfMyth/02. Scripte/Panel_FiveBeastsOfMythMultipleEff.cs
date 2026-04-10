using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Panel_FiveBeastsOfMythMultipleEff : MonoBehaviour {

        [SerializeField]
        private Image i_multiple;

        [SerializeField]
        private Animator ani;

        [SerializeField]
        private GameObject graphic;

        [SerializeField]
        private GameObject[] num;

        protected virtual void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent(eFiveBeastsOfMythSlotEventType.ShowMultipleEffect, StartShowEffect);
        }


        private void StartShowEffect() {
            StartCoroutine(ShowMultipleEffect());
        }

        private IEnumerator ShowMultipleEffect() {
            int index = GetNumIndex();

            if (index == -1) yield break;

            ActiveNum(index);
            graphic.SetActive(true);

            ani.Play("MultipleEff", 0, 0);

            yield return new WaitForSeconds(2f);

            graphic.SetActive(false);
        }


        private void ActiveNum(int index) {
            foreach (var sprite in num) {
                sprite.SetActive(false);
            }

            num[index].SetActive(true);
        }


        private int GetNumIndex() {
            int index = (Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).wildmul[Master_SlotGameBase.instance.Variable.CurrentTurn];
            switch (index) {
                case 1:
                    index = 0;
                    break;
                case 2:
                    index = 1;
                    break;
                case 3:
                    index = 2;
                    break;
                case 5:
                    index = 3;
                    break;
                case 8:
                    index = 4;
                    break;
                case 10:
                    index = 5;
                    break;
                case 15:
                    index = 6;
                    break;
                case 30:
                    index = 7;
                    break;
                case 40:
                    index = 8;
                    break;
                default:
                    index = -1;
                    break;
            }

            return index;
        }
    }
}