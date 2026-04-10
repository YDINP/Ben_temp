using TEMP.Sound;
using UnityEngine;

namespace TEMP.Slot {
    public class Graphic_PayTable : Graphic_PopUp {
        [Header("PayTable")]
        [SerializeField] Transform contentParent;
        [SerializeField] Transform iconParent;


        private GameObject[] contents;
        private GameObject[] icons;

        private int recentShowingIndex = 0;
        private int currentShowingIndex = 0;

        protected override void Awake() {
            base.Awake();


            contents = new GameObject[contentParent.childCount];
            icons = new GameObject[iconParent.childCount];
            if (contents.Length != icons.Length) {
                Debug.LogError("페이지 수가 UI와 맞지 않음");
                return;
            }
            for (int i = 0; i < contents.Length; i++) {
                contents[i] = contentParent.GetChild(i).gameObject;
                icons[i] = iconParent.GetChild(i).GetChild(0).gameObject;
            }

            currentShowingIndex = 0;
            RefreshUI();
        }



        private void RefreshUI() {
            for (int i = 0; i < contents.Length; i++) {
                contents[i].SetActive(false);
                icons[i].SetActive(false);
            }

            contents[currentShowingIndex].SetActive(true);
            icons[currentShowingIndex].SetActive(true);
        }

        private void OnDragEnd(bool isLeft) {
            if (isLeft) {
                PreviousPage();
            } else {
                NextPage();
            }
        }

        public void PreviousPage() {
            recentShowingIndex = currentShowingIndex;
            currentShowingIndex--;
            currentShowingIndex = (currentShowingIndex + contents.Length) % contents.Length;

            if (recentShowingIndex != currentShowingIndex) {
                RefreshUI();
                Master_MegaWaySlot.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
            }
        }
        public void NextPage() {
            recentShowingIndex = currentShowingIndex;
            currentShowingIndex++;
            currentShowingIndex = currentShowingIndex % contents.Length;

            if (recentShowingIndex != currentShowingIndex) {
                RefreshUI();
                Master_MegaWaySlot.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
            }
        }

    }
}