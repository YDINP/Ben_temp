using UnityEngine;

namespace TEMP.Slot {
    public class Object_Symbol : PoolObject {
        /// <summary>
        /// 겉보기용 심볼의 부모
        /// </summary>
        [SerializeField]
        protected Transform GraphicParent = null;

        /// <summary>
        /// 릴 리스트에서 심볼의 순서를 나타냅니다. 
        /// </summary>
        public int SymbolIndex = -1;

        /// <summary>
        /// 실제 보이는 심볼의 부모 (Mask가 존재하면 Grapphic은 항상 꺼져야합니다)
        /// </summary>
        [SerializeField]
        protected Transform MaskgraphicParent = null;

        protected Graphic_Symbol _graphicSymbol = null;
        public Graphic_Symbol GraphicSymbol() {
            return _graphicSymbol;
        }

        /// <summary>
        /// 기존 심볼 정보 위에 덮어쓰기 된 결과 심볼 정보 (기존 심볼 위에 결과 심볼을 넣기 위함)
        /// </summary>
        protected Graphic_Symbol _maskGraphicSymbol = null;
        public Graphic_Symbol MaskGraphicSymbol() => _maskGraphicSymbol;

        public override void UnUse() {
            if (null != _graphicSymbol) {
                _graphicSymbol.ReturnPool();
                _graphicSymbol = null;
            }

            if (null != _maskGraphicSymbol) {
                _maskGraphicSymbol.ReturnPool();
                _maskGraphicSymbol = null;
            }
        }

        public override void ReUse() { }

        /// <summary>
        /// Mask 심볼 정보를 제거하여, 기존 심볼 정보를 보이도록 유지합니다.
        /// </summary>
        public void ClearMaskSymbol() {
            if (null != _maskGraphicSymbol) {
                _maskGraphicSymbol.ReturnPool();
                _maskGraphicSymbol = null;
            }

            if (null != _graphicSymbol) {
                _graphicSymbol.gameObject.SetActive(true);
            }
        }

        /// <summary>
        /// 현재 보이고 있는 심볼 정보를 반환합니다.
        /// Mask가 1순위, 그 다음 Graphic
        /// </summary>
        public Graphic_Symbol GetCurrentSymbol() {
            if (null != _maskGraphicSymbol) {
                return _maskGraphicSymbol;
            }

            if (null != _graphicSymbol) {
                return _graphicSymbol;
            }

            return null;
        }


        /// <summary>
        /// 이 오브젝트 심볼에 있는 mask 심볼을 가져갑니다. (다른 릴 등에서 이 심볼을 쓰기 위함)
        /// 단 Mask가 없는 경우에는 억지로 만들어서라도 반환하는 점은 주의해야합니다.
        /// </summary>    
        public Graphic_Symbol PopMaskSymbol() {
            if (_maskGraphicSymbol == null) {
                OnPutOnMaskGraphic(GetSymbolName());
            }

            Graphic_Symbol rv = _maskGraphicSymbol;
            _maskGraphicSymbol = null;

            if (null != _graphicSymbol) {
                _graphicSymbol.gameObject.SetActive(true);
            }

            return rv;
        }

        /// <summary>
        /// 현재 보이고 있는 심볼의 이름을 반환합니다.
        /// </summary>    
        public string GetSymbolName() {
            if (null != _maskGraphicSymbol) {
                return _maskGraphicSymbol.symbolName;
            }

            if (null != _graphicSymbol) {
                return _graphicSymbol.symbolName;
            }

            return "";
        }

        /// <summary>
        /// 내가 원하는 심볼을 보여줘야할 때 사용됩니다.
        /// 기존에 이미 Mask가 존재하는 경우에는 해당 심볼이 반환되고, 신규 심볼로 덮어쓰기 됩니다.
        /// 없는 심볼을 넣었을 경우 NULL이 셋팅됩니다.
        /// </summary>
        public void OnPutOnMaskGraphic(string symbolName) {
            if (null != _maskGraphicSymbol) {
                _maskGraphicSymbol.ReturnPool();
                _maskGraphicSymbol = null;
            }

            if (null != _graphicSymbol) {
                _graphicSymbol.gameObject.SetActive(false);
            }

            GameObject symbol = Global_ResourceManager.GetSymbolGraphic(symbolName);
            if (null == symbol) {
                if (_graphicSymbol != null) _graphicSymbol.gameObject.SetActive(true);
                return;
            }

            _maskGraphicSymbol = symbol.GetComponent<Graphic_Symbol>();
            _maskGraphicSymbol.transform.SetParent(MaskgraphicParent);
            _maskGraphicSymbol.transform.localPosition = Vector3.zero;
            _maskGraphicSymbol.transform.localScale = Vector3.one;
            _maskGraphicSymbol.gameObject.SetActive(true);
        }

        /// <summary>
        /// 신규로 만드는게 아니라, 다른 곳에서 가져온 심볼을 Mask로 셋팅합니다.
        /// 보통 심볼을 통째로 들고와야할 때 다른 릴에서 들고온 심볼을 넣어주는데 사용됩니다.
        /// </summary>
        public void ChangeMaskGraphic(Graphic_Symbol newMask) {
            if (null != _maskGraphicSymbol) {
                _maskGraphicSymbol.ReturnPool();
                _maskGraphicSymbol = null;
            }

            if (null != _graphicSymbol) {
                _graphicSymbol.gameObject.SetActive(false);
            }

            _maskGraphicSymbol = newMask;
            _maskGraphicSymbol.transform.SetParent(MaskgraphicParent);
            _maskGraphicSymbol.transform.localPosition = Vector3.zero;
            _maskGraphicSymbol.transform.localScale = Vector3.one;
            _maskGraphicSymbol.gameObject.SetActive(true);
        }

        public void OnChangeGraphic(string symbolName, int index) {
            SymbolIndex = index;
            OnChangeGraphic(symbolName);
        }


        /// <summary>
        /// 보통은 비어있는 Object_Symbol에 최초 Graphic을 넣어줄 때 사용합니다.    
        /// </summary>    
        public void OnChangeGraphic(string symbolName) {
            if (null != _graphicSymbol) {
                _graphicSymbol.ReturnPool();
                _graphicSymbol = null;
            }

            GameObject symbol = Global_ResourceManager.GetSymbolGraphic(symbolName);
            if (null == symbol) {
                return;
            }

            _graphicSymbol = symbol.GetComponent<Graphic_Symbol>();
            _graphicSymbol.transform.SetParent(GraphicParent);
            _graphicSymbol.transform.localPosition = Vector3.zero;
            _graphicSymbol.transform.localScale = Vector3.one;
            _graphicSymbol.gameObject.SetActive(true);
        }

        /// <summary>
        /// 심볼이 릴에서 아래쪽으로 사라져서 위쪽으로 옮겨질 때.
        /// </summary>
        public void OnSymbolToTop() {
            // 마스크 없애고 제일 위쪽으로
            ClearMaskSymbol();
            transform.SetSiblingIndex(0);
        }

        public void PlayIdleAnim() {
            if (null != _maskGraphicSymbol) {
                _maskGraphicSymbol.PlayIdle();
            }

            if (null != _graphicSymbol) {
                _graphicSymbol.PlayIdle();
            }
        }

        public void PlayNoHit() {
            if (null != _maskGraphicSymbol) {
                _maskGraphicSymbol.PlayNoHit();
            }

            if (null != _graphicSymbol) {
                _graphicSymbol.PlayNoHit();
            }
        }

        public void PlayMoveAnim() {
            if (null != _maskGraphicSymbol) {
                _maskGraphicSymbol.PlayMove();
            }

            if (null != _graphicSymbol) {
                _graphicSymbol.PlayMove();
            }
        }

        public float PlayHitAnim() {
            if (null != _maskGraphicSymbol) {
                return _maskGraphicSymbol.PlayHitAnim();
            }

            return 0;
        }

        public void PlayDimAnim() {
            if (null != _maskGraphicSymbol) {
                _maskGraphicSymbol.PlayDim();
                return;
            }

            if (null != _graphicSymbol) {
                _graphicSymbol.PlayDim();
                return;
            }
        }

        public float PlayAppearAnim() {
            if (null != _maskGraphicSymbol) {
                return _maskGraphicSymbol.PlayAppear();
            }

            if (null != _graphicSymbol) {
                return _graphicSymbol.PlayAppear();
            }

            return 0;
        }

        public float PlaySpecialAnim(int index) {
            if (null != _maskGraphicSymbol) {
                return _maskGraphicSymbol.PlaySpecialAnim(index);
            }

            if (null != _graphicSymbol) {
                return _graphicSymbol.PlaySpecialAnim(index);
            }

            return 0;
        }

        public float PlayTumbleEffect() {
            if (null != _maskGraphicSymbol) {
                return _maskGraphicSymbol.PlayTumbleEffect();
            }

            if (null != _graphicSymbol) {
                return _graphicSymbol.PlayTumbleEffect();
            }

            return 0;
        }
    }
}