using TEMP.Sound;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace TEMP.Slot.FiveBeastsOfMyth {
    /// <summary>
    /// 참고 :: 여러모로 개선을 하느냐고 기존 코코스에서 만들어진 로직과 구성의 흐름이 다릅니다. 
    /// </summary>
    public class Panel_FiveBeastsOfMythSelectFreeSpin : MonoBehaviour {

        private struct ButtonData {
            public GameObject obj;
            public Button bt;
            public Animator ani;

            public ButtonData(Button m_bt) {
                bt = m_bt;
                obj = bt.gameObject;
                ani = obj.GetComponent<Animator>();
            }
        }
        [SerializeField] private Animator popupAni;

        [SerializeField] private GameObject[] unActiveGraphic;

        [SerializeField] private Button[] selectGroup;

        [SerializeField] private Image[] I_TopMy;
        [SerializeField] private Image[] I_BottomMy;

        [SerializeField] private Sprite[] countImage;
        [SerializeField] private Sprite[] multiImage;

        [SerializeField] private Animator vfx;

        [SerializeField] private Sprite MysteryTopDefalutSprite;
        [SerializeField] private Sprite MysteryBottomDefalutSprite;

        private ButtonData[] select_N;
        private ButtonData select_M;
        private static bool GetResponseSelect() => responseSelect || Master_SlotGameBase.instance.Variable.IsCheatData;

        /// <summary>
        /// 서버 응답을 받았는지 확인하는 상태값입니다. 
        /// </summary>
        private static bool responseSelect;

        private Action _onCloseAction;

        protected void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eFiveBeastsOfMythSlotEventType, Action>(eFiveBeastsOfMythSlotEventType.Select_FreeGame_in, Open);

            select_N = new ButtonData[selectGroup.Length - 1];
            for (int i = 0; i < selectGroup.Length; i++) {
                if (i == selectGroup.Length - 1)
                    select_M = new ButtonData(selectGroup[i]);
                else
                    select_N[i] = new ButtonData(selectGroup[i]);
            }
#if UNITY_WEBGL && !UNITY_EDITOR
            if (WebGLBridge.Instance.IsMobileDevice()) { 
                for(int i=0;i<selectGroup.Length;i++) {
                    selectGroup[i].animationTriggers.highlightedTrigger = "";
                }
            }
#endif
        }

        private void Open(Action action) {
            BonusInit();
            _onCloseAction = action;
            ActiveGraphic(true);
            if (Master_SlotGameBase.instance.isReplayMode)
                StartCoroutine(PlayReplayMode());
            else if (Master_SlotGameBase.instance.AutoTest)
                OnClickSelectBt(UnityEngine.Random.Range(0, 6));


            Master_SlotGameBase.instance.Sound.PlayBGM(eFiveBeastsOfMythSound.FreeGames_Select_BGM);
        }
        private IEnumerator PlayReplayMode() {
            Master_SlotGameBase.instance.Variable.IsCheatData = true;
            int selectColor = int.Parse((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).GetSelectW1Color());

            for (int i = 0; i < selectGroup.Length; i++) {
                selectGroup[i].enabled = false;
            }

            yield return new WaitForSeconds(2f);
            OnClickSelectBt(selectColor);
        }
        /// <summary>
        /// 보너스 게임을 가장 기본적인 상태로 되돌립니다. 
        /// </summary>
        public void BonusInit() {
            SetInteractableSelect(true);

            UpdateMysteryButton(true);

            responseSelect = false;

            for (int i = 0; i < I_TopMy.Length; i++) {
                I_TopMy[i].sprite = MysteryTopDefalutSprite;
            }
            for (int i = 0; i < I_BottomMy.Length; i++) {
                I_BottomMy[i].sprite = MysteryBottomDefalutSprite;
            }
            for (int i = 0; i < selectGroup.Length; i++) {
                if (selectGroup[i].isActiveAndEnabled)
                    selectGroup[i].GetComponent<Animator>().Play("Normal");
            }
            EventSystem.current.SetSelectedGameObject(Master_SlotGameBase.instance.gameObject);
        }

        /// <summary>
        /// 보너스 오브젝트를 활성화 시킵니다. 기존 오브젝트들은 노출되지않도록 비활성화시킵니다. 
        /// </summary>
        public void ActiveGraphic(bool active) {
            popupAni.SetBool("open", active);

            foreach (var obj in unActiveGraphic) {
                obj.SetActive(!active);
            }
        }

        /// <summary>
        /// 보너스 게임에서 선택가능한 버튼들의 활성화 유무를 지정합니다. 
        /// </summary>
        public void SetInteractableSelect(bool active) {
            foreach (var bt in selectGroup) {
                bt.enabled = active;
            }
        }
        private void SetDisableNonSelectButtons(int _color) {
            for (int i = 0; i < select_N.Length; i++) {
                if (_color != i)
                    select_N[i].ani.SetTrigger("Disabled");
            }
        }
        /// <summary>
        /// 셀렉트가 선택된 시점부터 서버 응답을 받고 전환되서 종료되는 연출들을 진행합니다. 
        /// </summary>
        /// <param name="_color"></param>
        /// <returns></returns>
        private IEnumerator StartSelectRoutine(int _color) {
            Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.FreeGames_Select_Mystery_Correct_1);
            // 버튼 연출 대기 
            yield return new WaitForSeconds(1f);

            if (_color != selectGroup.Length - 1) {
                //select_N[_color].ani.SetBool("Select", false);
                //select_N[_color].ani.SetTrigger("Disabled");
                SetDisableNonSelectButtons(_color);
                select_M.ani.SetTrigger("Disabled");
            } else {
                yield return new WaitForSeconds(1f);
                select_M.ani.Play("MysteryOpen", 0, 0);
            }

            Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.FreeGames_Select_Mystery_Correct_2);

            // 선택한 결과를 서버에 보내 응답을 요청합니다. 
            (Master_SlotGameBase.instance as Master_FiveBeastsOfMyth).TrySelect_FiveBeastsOfMyth(_color, () => {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnSelectReply);
                responseSelect = true;
            });

            // 역할 :: 응답을 받을때까지 대기 
            while (!GetResponseSelect()) {
                yield return null;
            }

            if (_color == 6) {
                SetDisableNonSelectButtons(_color);
                Data_SoundID soundID;
                eFiveBeastsOfMythSound soundType = new eFiveBeastsOfMythSound();
                soundType = eFiveBeastsOfMythSound.FreeGames_Select_Mystery_Spin;

                vfx.gameObject.SetActive(true);

                yield return new WaitForSeconds(1f);

                vfx.SetTrigger("open");

                yield return new WaitForSeconds(2f);
                soundID = Master_SlotGameBase.instance.Sound.PlayLoopHPE(soundType);
                yield return new WaitForSeconds(3f);

                UpdateMysteryButton(_color != 6);

                yield return new WaitForSeconds(1f);
                Master_SlotGameBase.instance.Sound.StopHPE(soundID);
                Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.FreeGames_Select_Mystery_Stop_1);
                yield return new WaitForSeconds(0.75f);
                Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.FreeGames_Select_Mystery_Stop_2);
                yield return new WaitForSeconds(1f);

                Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.FreeGames_Select_Mystery_Correct_2);
                if (Master_SlotGameBase.instance.isReplayMode)
                    select_M.ani.Play("Selected");
                else
                    select_M.ani.SetTrigger("Selected");

            } else
                UpdateMysteryButton(_color != 6);


            yield return new WaitForSeconds(1f);
            ActiveGraphic(false);

            yield return new WaitForSeconds(2f);
            EndBonusGame();
        }


        /// <summary>
        /// 미스터리 버튼의 정보를 갱신시킵니다. 
        /// </summary>
        public void UpdateMysteryButton(bool init) {
            if (init) {

                for (int i = 0; i < I_TopMy.Length; i++) {
                    I_TopMy[i].gameObject.SetActive(false);
                }
                for (int i = 0; i < I_BottomMy.Length; i++) {
                    I_BottomMy[i].gameObject.SetActive(false);
                }
                vfx.gameObject.SetActive(false);
            } else {
                for (int i = 0; i < I_TopMy.Length; i++) {
                    I_TopMy[i].gameObject.SetActive(true);
                }
                for (int i = 0; i < I_BottomMy.Length; i++) {
                    I_BottomMy[i].gameObject.SetActive(true);
                }
                vfx.gameObject.SetActive(true);

                int countIndex = 0;
                switch ((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).randomFreeSpinNum[0]) {
                    case 6:
                        countIndex = 0;
                        break;
                    case 10:
                        countIndex = 1;
                        break;
                    case 13:
                        countIndex = 2;
                        break;
                    case 15:
                        countIndex = 3;
                        break;
                    case 20:
                        countIndex = 4;
                        break;
                    case 25:
                        countIndex = 5;
                        break;
                }


                int multiIndex = 0;
                switch ((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).randomWildMul[0][0]) {
                    case 2:
                        multiIndex = 0;
                        break;
                    case 3:
                        multiIndex = 1;
                        break;
                    case 5:
                        multiIndex = 2;
                        break;
                    case 8:
                        multiIndex = 3;
                        break;
                    case 10:
                        multiIndex = 4;
                        break;
                    case 15:
                        multiIndex = 5;
                        break;
                }

                for (int i = 0; i < I_TopMy.Length; i++) {
                    I_TopMy[i].sprite = countImage[countIndex];
                }
                for (int i = 0; i < I_BottomMy.Length; i++) {
                    I_BottomMy[i].sprite = multiImage[multiIndex];
                }
            }
        }

        /// <summary>
        /// 보너스 게임을 종료시킵니다. 
        /// </summary>
        public void EndBonusGame() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowTransition, _onCloseAction);
        }

        #region 버튼 콜백

        public void OnClickSelectBt(int _color) {
            SetInteractableSelect(false);
            responseSelect = false;

            if (_color != selectGroup.Length - 1) {
                select_N[_color].ani.SetBool("Select", true);
                if (Master_SlotGameBase.instance.isReplayMode)
                    select_N[_color].ani.Play("Selected");
                else
                    select_N[_color].ani.SetTrigger("Selected");
            } else {
                select_M.ani.SetBool("Select", true);
                select_M.ani.SetTrigger("Selected");
            }

            StartCoroutine(StartSelectRoutine(_color));
        }

        #endregion
    }
}