namespace TEMP.Slot.FiveBeastsOfMyth {
    public class SlotStatusFiveBeastsOfMyth : Global_SlotStatus {
        public SlotStatusFiveBeastsOfMyth(Global_SlotCommonData.BetInit data, eSlotRule gameRule, bool isTumble) : base(data, gameRule, isTumble) { }

        public class FiveLionsMWBetInit : Global_SlotCommonData.BetInit {
            public string[][] reelfreeselect0;
            public string[][] reelfreeselect1;
            public string[][] reelfreeselect2;
            public string[][] reelfreeselect3;
            public string[][] reelfreeselect4;
            public string[][] reelfreeselect5;

            public string[][] reelbuyfreeselect0;
            public string[][] reelbuyfreeselect1;
            public string[][] reelbuyfreeselect2;
            public string[][] reelbuyfreeselect3;
            public string[][] reelbuyfreeselect4;
            public string[][] reelbuyfreeselect5;
        }


        public string[][] GetReelList(string name) {
            switch (name) {
                case "reelfreeselect0":
                    return (_initData as FiveLionsMWBetInit).reelfreeselect0;
                case "reelfreeselect1":
                    return (_initData as FiveLionsMWBetInit).reelfreeselect1;
                case "reelfreeselect2":
                    return (_initData as FiveLionsMWBetInit).reelfreeselect2;
                case "reelfreeselect3":
                    return (_initData as FiveLionsMWBetInit).reelfreeselect3;
                case "reelfreeselect4":
                    return (_initData as FiveLionsMWBetInit).reelfreeselect4;
                case "reelfreeselect5":
                    return (_initData as FiveLionsMWBetInit).reelfreeselect5;

                case "reelbuyfreeselect0":
                    return (_initData as FiveLionsMWBetInit).reelbuyfreeselect0;
                case "reelbuyfreeselect1":
                    return (_initData as FiveLionsMWBetInit).reelbuyfreeselect1;
                case "reelbuyfreeselect2":
                    return (_initData as FiveLionsMWBetInit).reelbuyfreeselect2;
                case "reelbuyfreeselect3":
                    return (_initData as FiveLionsMWBetInit).reelbuyfreeselect3;
                case "reelbuyfreeselect4":
                    return (_initData as FiveLionsMWBetInit).reelbuyfreeselect4;
                case "reelbuyfreeselect5":
                    return (_initData as FiveLionsMWBetInit).reelbuyfreeselect5;
                default:
                    return null;
            }
        }
    }
}