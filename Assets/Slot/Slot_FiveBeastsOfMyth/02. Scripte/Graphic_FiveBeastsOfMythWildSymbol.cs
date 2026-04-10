using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using Spine.Unity;
using Spine;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Graphic_FiveBeastsOfMythWildSymbol : Graphic_FiveBeastsOfMythSymbol {

        public override void UpdateGraphic(int idx, eSpinType spinType) {
            if(spinType == eSpinType.FreeSpin)
                SetWildColor(int.Parse((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).GetSelectW1Color()));
            else
                SetWildColor(6);

            base.UpdateGraphic(idx,spinType);
        }
        public void SetWildColor(int n) {
            string spineSkinName = "";
            switch (n) {
                case 0:
                    spineSkinName = "Gray";
                    break;
                case 1:
                    spineSkinName = "Green";
                    break;
                case 2:
                    spineSkinName = "DarkYellow";
                    break;
                case 3:
                    spineSkinName = "Blue";
                    break;
                case 4:
                    spineSkinName = "Mint";
                    break;
                case 5:
                    spineSkinName = "Purple";
                    break;
                case 6:
                    spineSkinName = "Red";
                    break;
            }
            spine.Skeleton.SetSkin(spineSkinName);
        }
    }
}