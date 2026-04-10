using System;
using System.Collections;
using UnityEngine;

public class Graphic_HBFJackpot : Graphic_Jackpot {
    [SerializeField]
    protected Animator ani;

    public Action endAction = null;

    private void InitText() {
        t_grand.TargetText.color = new Color(1, 1, 1, 1);
        t_mega.TargetText.color = new Color(1, 1, 1, 1);
        t_major.TargetText.color = new Color(1, 1, 1, 1);
    }

    public void OnPlayGrand() {
        StartCoroutine(RoutinGrand());
    }
    public void OnPlayMega() {
        StartCoroutine(RoutinMega());
    }
    public void OnPlayMajor() {
        StartCoroutine(RoutinMajor());
    }

    private IEnumerator RoutinGrand() {
        t_mega.TargetText.color = new Color(1, 1, 1, 0.6f);
        t_major.TargetText.color = new Color(1, 1, 1, 0.6f);

        ani.SetBool("Grand", true);

        yield return new WaitForSeconds(3f);

        ani.SetBool("Grand", false);
        InitText();
    }
    private IEnumerator RoutinMega() {
        t_grand.TargetText.color = new Color(1, 1, 1, 0.6f);
        t_major.TargetText.color = new Color(1, 1, 1, 0.6f);

        ani.SetBool("Major", true);

        yield return new WaitForSeconds(3f);

        ani.SetBool("Major", false);
        InitText();
    }
    private IEnumerator RoutinMajor() {
        t_grand.TargetText.color = new Color(1, 1, 1, 0.6f);
        t_mega.TargetText.color = new Color(1, 1, 1, 0.6f);

        ani.SetBool("Minor", true);

        yield return new WaitForSeconds(3f);

        ani.SetBool("Minor", false);
        InitText();
    }

    public void OnJackpotUIEventEnd() { }
}
