using DG.Tweening;
using System.Collections.Generic;
using TEMP.Slot.FiveBeastsOfMyth;
using TEMP.Slot;
using UnityEngine;
using System.Collections;

public class Panel_WildFlyPool : MonoBehaviour
{
    [SerializeField]
    protected GameObject g_fly;
    [SerializeField]
    protected GameObject targetTitle;
    [SerializeField]
    protected float speed = 1f;
    [SerializeField]
    protected float delay = 2f;


    protected List<GameObject> g_flyList = new List<GameObject>();

    private void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent<eFiveBeastsOfMythSlotEventType, GameObject>(eFiveBeastsOfMythSlotEventType.MoveFly, MoveFly);
    }

    public void MoveFly(GameObject g) {
        StartCoroutine(Move(g));
    }

    protected IEnumerator Move(GameObject g) {
        yield return new WaitForSeconds(0.25f);
        GameObject fly = default;

        if (g_flyList.Count == 0) {
            fly = Instantiate(g_fly, transform);
            g_flyList.Add(fly);
        } else {
            for (int i = 0; i < g_flyList.Count; i++) {
                if (g_flyList[i].activeSelf) {
                    if (i == g_flyList.Count - 1) {
                        fly = Instantiate(g_fly, transform);
                        g_flyList.Add(fly);
                        break;
                    } else
                        continue;
                } else {
                    fly = g_flyList[i];
                    break;
                }
            }
        }
        fly.SetActive(true);
        fly.transform.position = g.transform.position;

        if (UnityEngine.Random.Range(0f, 1f) > 0.5f) {
            fly.transform.DOMoveX(targetTitle.transform.position.x, speed).SetEase(Ease.OutQuad);
            fly.transform.DOMoveY(targetTitle.transform.position.y, speed).SetEase(Ease.InQuad);
        } else {
            fly.transform.DOMoveX(targetTitle.transform.position.x, speed).SetEase(Ease.InQuad);
            fly.transform.DOMoveY(targetTitle.transform.position.y, speed).SetEase(Ease.OutQuad);
        }

        yield return new WaitForSeconds(delay + speed);
        fly.SetActive(false);
    }
}
