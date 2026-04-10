using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using Spine.Unity;
using Spine;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Graphic_FiveBeastsOfMythSymbol : Graphic_MegaWaySymbol {

        [SerializeField]
        private Animator tumble_effect = null;

        [SerializeField]
        protected SkeletonAnimation spine;
        [SerializeField] protected Vector3[] rowSpinePos;

        //[SerializeField]
        //private Image bgSprite_S1 = null;

        public override void UnUse() {
            PlayIdle();
            base.UnUse();
            if (tumble_effect != null) {
                tumble_effect.SetBool("idle", true);
            }
        }

        protected override void Awake() {
            base.Awake();
        }

        protected void Start() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eSpinType>(eSlotEventType.OnChangeSpinType, ChangeBGSprite);
        }

        /// <summary>
        /// rowCount에 맞춰서 그래픽을 업데이트하도록 합니다.
        /// TODO : 묶음 기준에 따라 용어가 바뀔 수 있습니다.필요시 추후 리뉴얼합니다.
        /// </summary>
        /// <param name="idx"> idx 현재 ROW COUNT </param>
        /// <param name="spinType"></param>
        public override void UpdateGraphic(int idx, eSpinType spinType) {
            currentRow = idx;

            if (i_move != null) {
                if (symbolName.Contains("W")) {
                    if (spinType == eSpinType.FreeSpin)
                        i_move.sprite = Global_ResourceManager.GetSymbolMoveSprite_Megaway("W1_" + (Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).GetSelectW1Color(), idx - 2);
                    else
                        i_move.sprite = Global_ResourceManager.GetSymbolMoveSprite_Megaway("W1", idx - 2);

                } else {
                    i_move.sprite = Global_ResourceManager.GetSymbolMoveSprite_Megaway(symbolName, idx - 2);
                }
            }

            if (i_base != null) {
                if (symbolName.Contains("W")) {
                    if (spinType == eSpinType.FreeSpin)
                        i_base.sprite = Global_ResourceManager.GetSymbolBaseSprite_Megaway("W1_" + (Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).GetSelectW1Color(), idx - 2);
                    else
                        i_base.sprite = Global_ResourceManager.GetSymbolBaseSprite_Megaway("W1", idx - 2);

                } else
                    i_base.sprite = Global_ResourceManager.GetSymbolBaseSprite_Megaway(symbolName, idx - 2);
            }

            if (i_Bg != null) {
                i_Bg.gameObject.SetActive(true);
                i_Bg.sprite = Global_ResourceManager.GetSymbolBGSprite_Megaway(symbolName, idx - 2, spinType == eSpinType.FreeSpin);
            }

            if (spine != null) {
                spine.AnimationState.SetEmptyAnimation(0, 0);
                spine.AnimationState.Update(1);
                spine.skeleton.SetToSetupPose();
                spine.gameObject.transform.localPosition = rowSpinePos[currentRow - 2];
            }
            UpdateBaseSpritePosition(idx);
        }
        private void ChangeBGSprite(eSpinType spinType) {
            if (i_Bg != null) {
                i_Bg.sprite = Global_ResourceManager.GetSymbolBGSprite_Megaway(symbolName, currentRow - 2, spinType == eSpinType.FreeSpin);
            }

            if (symbolName.Contains("W")) {
                if (i_base != null) {
                    i_base.sprite = Global_ResourceManager.GetSymbolBaseSprite_Megaway("W1", currentRow - 2);
                }
            }
        }
        public override float PlayHitAnim() {
            if (spine == null) return base.PlayHitAnim();

            spine.AnimationState.SetEmptyAnimation(0, 0);
            spine.AnimationState.SetAnimation(0, "hit_" + (8 - currentRow), false);
            spine.gameObject.transform.localPosition = rowSpinePos[currentRow - 2];
            return base.PlayHitAnim();
        }
        public override float PlayAppear() {
            if (!GetActiveSelf()) return 0;

            if (false == UsingAppearAnim) {
                return 0;
            }

            if (spine == null) return base.PlayAppear();

            spine.AnimationState.SetEmptyAnimation(0, 0);
            spine.AnimationState.SetAnimation(0, "appear_" + (8 - currentRow), false);
            spine.gameObject.transform.localPosition = rowSpinePos[currentRow - 2];

            return base.PlayAppear();
        }
        public override float PlayTumbleEffect() {
            base.PlayTumbleEffect();
            SymbolAnimator.Play("Hit", 0, 0);
            spine.AnimationState.SetAnimation(0, "end_" + (8 - currentRow), false);
            if (i_Bg != null) {
                Invoke("DisableBG", 0.1f);
            }
            return 1f;
        }

        private void DisableBG() {
            i_Bg.gameObject.SetActive(false);
        }
    }
}