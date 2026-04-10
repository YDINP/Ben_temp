using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace TEMP.Slot {
    public enum LayerType {
        Normal = 0,
        Result,
        Vfx,
    }
    /// <summary>
    /// 심볼 스크립트입니다.
    /// 심볼 내 필요한 정보들을 전부 들고 있습니다 (ex. 애니메이션, 금액 등..)
    /// </summary>
    public class Graphic_Symbol : PoolObject {
        //이 심볼 이름은 반드시 프리팹 이름과 같아야 한다.
        [SerializeField] public string symbolName = "";
        //딤 애니메이션 클립 이름
        [SerializeField] protected bool UsingDimAnim = false;
        //히트 애니메이션 클립 이름
        [SerializeField] protected bool UsingHitAnim = false;
        //히트 애니메이션 클립 이름
        [SerializeField] protected bool UsingMoveAnim = false;
        //히트 애니메이션 길이
        [SerializeField] protected float hitAnimTimer = 1.5f;
        //등장 애니메이션 클립 이름
        [SerializeField] protected bool UsingAppearAnim = false;
        //등장 애니메이션 길이
        [SerializeField] protected float appearAnimTimer = 1.5f;
        //특수 애니메이션 클립 이름 리스트
        [SerializeField] protected bool UsingSpecialAnim = false;
        // 심볼간의 렌더링 순서를 재정의하기위한 소팅그룹 - BG 와 같이 가장 밑바닥에 깔리는 그룹
        [SerializeField] protected SortingGroup[] sortingGroups_Bottom;
        // 동적 심볼 앞에 깔리는 최상단 연출 그룹
        [SerializeField] protected SortingGroup[] sortingGroups_Frame;
        // 오버해서 동적으로 연출되는 연출 그룹
        [SerializeField] protected SortingGroup[] sortingGroups_Dynamic;
        [Range(-1, 1)]
        [Tooltip("해당 가중치를 양수로 두면, 좌측 릴보다 위로가고, 음수로두면 좌측 릴보다 아래로갑니다.")]
        [SerializeField] protected int layerWeight = 1;
        //특수 애니메이션 클립 길이
        [SerializeField]
        protected float[] SpecialAnimTimer;
        public float GetSpecialAnimTimer(int index) {
            return SpecialAnimTimer[index];
        }

        // 심볼 애니메이터
        [SerializeField]
        protected Animator SymbolAnimator = null;

        public override void UnUse() {
            gameObject.SetActive(false);
        }

        public override void ReUse() {
            gameObject.SetActive(true);
        }

        public virtual void ReturnPool() {
            Global_ResourceManager.ReturnResourcePrefab(this, symbolName);
        }

        protected virtual void Awake() {
        }

        /// <summary>
        /// 심볼의 레이어값을 변경합니다.
        /// </summary>
        public virtual void SetSymbolLayer(int index, int reelIndex) {
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, index);


            int soringOrder = (layerWeight * (reelIndex * 2)) + (-index) + 125;

            foreach (var group in sortingGroups_Bottom) {
                group.sortingOrder = soringOrder - 2;
            }
            foreach (var group in sortingGroups_Dynamic) {
                group.sortingOrder = soringOrder - 1;
            }
            foreach (var group in sortingGroups_Frame) {
                group.sortingOrder = soringOrder;
            }
        }

        /// <summary>
        /// 심볼의 레이어값을 디폴트로 되돌립니다.
        /// </summary>
        public void InitSymbolLayer() {
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, 0);

        }

        /// <summary>
        /// 심볼의 활성화 유무를 판단하는 함수 
        /// </summary>
        protected virtual bool GetActiveSelf() => gameObject.activeSelf;

        public virtual void PlayIdle() {
            if (!GetActiveSelf()) return;

            SymbolAnimator.Play("Idle", 0, 0);
        }

        /// <summary>
        /// 히트 flag를 false로 바꿉니다. 그 이유는 Dim애니메이션을 재생하기 위해선, hit를 끌 필요가 있기 때문입니다.
        /// 따라서, DimAnim을 사용하지 않는 경우에는 무시하도록 합니다.
        /// </summary>
        public virtual void PlayNoHit() {
            if (!GetActiveSelf()) return;

            SymbolAnimator.Play("Idle", 0, 0);
        }

        /// <summary>
        /// 스핀하는 도중에 움직이는 연출을 넣는 경우 사용합니다.        
        /// </summary>
        public virtual void PlayMove() {
            if (!GetActiveSelf()) return;

            if (!UsingMoveAnim) return;

            SymbolAnimator.Play("Move", 0, 0);
        }

        public virtual float PlayHitAnim() {
            if (!GetActiveSelf()) return 0;

            if (false == UsingHitAnim) {
                return 0;
            }

            SymbolAnimator.Play("Hit", 0, 0);
            return hitAnimTimer;
        }

        public virtual float PlayAppear() {
            if (!GetActiveSelf()) return 0;

            if (false == UsingAppearAnim) {
                return 0;
            }

            SymbolAnimator.Play("Appear", 0, 0);
            return appearAnimTimer;
        }

        public virtual void PlayDim() {
            if (!GetActiveSelf()) return;

            SymbolAnimator.Play("Hit", 0, 0);
            if (false == UsingDimAnim) {
                return;
            }
            SymbolAnimator.Play("Disable", 0, 0);
        }

        public virtual float PlaySpecialAnim(int index) {
            if (!GetActiveSelf()) return 0;

            if (false == UsingSpecialAnim) {
                return 0;
            }

            SymbolAnimator.Play("Special" + index, 0, 0);
            return SpecialAnimTimer[index];
        }

        public virtual void StopSpecialAnim(int index) {
            if (!GetActiveSelf()) return;

            if (false == UsingSpecialAnim) {
                return;
            }
            SymbolAnimator.Play("Special" + index, 0, 0);
        }

        /// <summary>
        /// 캐스케이딩(텀블)이 채택된 슬롯일 때 심볼 히트 후 이펙트를 출력합니다.
        /// </summary>
        /// <returns></returns>
        public virtual float PlayTumbleEffect() {
            return 0;
        }

        /// <summary>
        /// 다른 그래픽 심볼로부터 무언가 데이터 카피가 필요할 경우.
        /// </summary>
        public virtual void CloneData(Graphic_Symbol other) { }
    }
}