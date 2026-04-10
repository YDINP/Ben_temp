using UnityEngine;


namespace TEMP.Slot {
    public class SafeArea_TEMP : MonoBehaviour {
#if UNITY_IOS
        RectTransform rectTransform;
        Rect safeArea;
        Vector2 minAnchor;
        Vector2 maxAnchor;

        private void Awake() {
            // safeArea를 받아서 min앵커와 max앵커에 position을 부여
            // 단, 필셀로 반환되니 앵커에 집어 넣을땐 비율로 변환 필요
            safeArea = Screen.safeArea;
            minAnchor = safeArea.position;
            maxAnchor = minAnchor + safeArea.size;

            //인스펙터 프로퍼티에 집어 넣을수 있게 비율로 변환 및 할당
            minAnchor.x /= Screen.width;
            minAnchor.y /= Screen.height;
            maxAnchor.x /= Screen.width;
            maxAnchor.y /= Screen.height;

            if (TryGetComponent<RectTransform>(out rectTransform)) { //UI 객체인 경우에 RectTransForm을 수정하여 크기를 변동함. 
                rectTransform.anchorMin = minAnchor;
                rectTransform.anchorMax = maxAnchor;
            } else { // 오브젝트인 경우(Panel_Reel, 및 심볼) 스케일값을 조정하여 전반적인 크기를 맞춤
                transform.localScale = new Vector2(safeArea.size.x / Screen.width, safeArea.size.y / Screen.height);
                transform.localPosition = new Vector2(transform.localPosition.x, transform.localPosition.y + ((Screen.height - safeArea.size.y) * 0.002f));
            }
        }
#endif
    }
}