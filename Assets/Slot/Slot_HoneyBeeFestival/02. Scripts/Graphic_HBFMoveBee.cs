using DG.Tweening;
using System.Collections;
using TEMP.Slot.HoneyBeeFestival;
using TEMP.Slot;
using UnityEngine;

public class Graphic_HBFMoveBee : MonoBehaviour
{
    [SerializeField]
    protected Transform pos;
    [SerializeField]
    protected Transform[] reelPos;
    [SerializeField]
    protected GameObject bee; // 벌
    [SerializeField]
    protected float speed = 2f;

    private void Awake() {
        // 릴 인덱스 받아서 처리
        Master_SlotGameBase.instance.Event.RegisterEvent<eHBFSlotEventType, int>(eHBFSlotEventType.OnMultiCharacterReelAction, OnShowMove);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnAllSpinEnd, Disable);
    }
    private void Disable() {
        for (int i = 0; i < this.pos.childCount; i++) {
            pos.GetChild(i).gameObject.SetActive(false);
        }
    }
    private void OnShowMove(int reelidx) {
        StartCoroutine(RoutineMove(reelidx));
    }

    IEnumerator RoutineMove(int reelidx) {
        yield return UnityEngine.Random.Range(0f, 1f);
        GameObject _bee = GetBee();
        _bee.transform.position = pos.position;

        _bee.transform.DOScale(new Vector3(100, 100, 100), 0.5f).SetEase(Ease.OutBack).OnComplete(() => {
            _bee.transform.DOScale(new Vector3(0, 0, 0), speed + 0.5f).SetEase(Ease.OutExpo).OnComplete(() => {
                _bee.SetActive(false);
            });
        });


        _bee.transform.DOMoveX(reelPos[reelidx].position.x, speed).SetEase(Ease.OutQuad);
        _bee.transform.DOMoveY(reelPos[reelidx].position.y, speed).SetEase(Ease.InOutQuad);


        //if (UnityEngine.Random.Range(0f, 1f) > 0.5f) {
        //    _bee.transform.DOMoveX(reelPos[reelidx].position.x, speed).SetEase(Ease.InQuad);
        //    _bee.transform.DOMoveY(reelPos[reelidx].position.y, speed).SetEase(Ease.OutQuad);
        //} else {
        //    _bee.transform.DOMoveX(reelPos[reelidx].position.x, speed).SetEase(Ease.OutQuad);
        //    _bee.transform.DOMoveY(reelPos[reelidx].position.y, speed).SetEase(Ease.InQuad);
        //}


        yield return new WaitForSeconds(speed);
        _bee.SetActive(false);

        reelPos[reelidx].gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);
        reelPos[reelidx].gameObject.SetActive(false);
    }
    private GameObject GetBee() {
        GameObject _bee = null;

        for (int i = 0; i < this.pos.childCount; i++) {
            if (!pos.GetChild(i).gameObject.activeSelf) {
                _bee = pos.GetChild(i).gameObject;
                _bee.SetActive(true);
                return _bee;
            }
        }

        if(_bee == null) {
            _bee = Instantiate(bee, pos);
        }
        return _bee;
    }
}
