using TEMP.Slot;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static TEMP.Slot.Global_SlotCommonData;

public class Graphic_NumericText : MonoBehaviour {
    public eNumericType NumericType = eNumericType.Comma;

    public TMP_Text TargetText_TMP = null;
    public Text TargetText;
    public TextMesh TargetTextMesh;

    public string GetText() {
        if (TargetText_TMP != null)
            return TargetText_TMP.text;
        else if (TargetText != null)
            return TargetText.text;
        else
            return TargetTextMesh.text;
    }
    // 이 값대로 numeric text 상승 시간이 조절된다. 다만 상승 시간을 조절해 보여주는 함수로는 이 값을 무시한다.
    //@property public NumericTime: number = 1;
    [SerializeField]
    private bool OnlyKRData = false;
    [SerializeField]
    private bool UseReplyData = false;

    /// <summary>
    /// true가 기본, 돈 심볼 ($ 등) 을 표시하지 않고 싶을 경우 false 합니다.
    /// </summary>
    //private bool ShowCurrencySymbol = true;
    private long _currentNumber = 0;
    public long CurrentNumber() {
        return _currentNumber;
    }
    private long _targetNumber = 0;
    public long TargetNumber { get { return _targetNumber; } }

    private long _startNumber = 0;
    private AddTextCB _endFunc = null;
    private float _animationTime = 0;
    private float _delta = 0;
    private float _curTime = 0;
    private Coroutine _animationRoutine = null;
    private bool _isFinish = false;

    private float bigwinTextSpeed = 3f;

    /// <summary>
    /// 할당된 텍스트 타입에 따라서 알맞게 텍스트 설정을 변경합니다.
    /// </summary>
    /// <param name="text"></param>
    public void SetText(string text) {
        // 텍스트 할당이 안된 경우 예외처리
        if (TargetText_TMP == null && TargetText == null && TargetTextMesh == null)
            return;

        if (TargetText_TMP != null) {
            TargetText_TMP.text = text;
        } else if (TargetText != null) {
            TargetText.text = text;
        } else if (TargetTextMesh != null) {
            TargetTextMesh.text = text;
        }
    }

    private IEnumerator Animation() {
        _isFinish = false;

        while (true) {
            float deltaTime = Time.deltaTime;
            if (_curTime <= -0.001) {
                _curTime += deltaTime;
                break;
            }

            if (_isFinish) break;

            float progress = _curTime / _animationTime;
            long addMoney = (long)(progress * _delta) / (UseReplyData ? Master_SlotGameBase.instance.Variable.BetResult.payvalue : Master_SlotGameBase.instance.Variable.GetCoinValue());
            _currentNumber = _startNumber + addMoney;

            if (_curTime < _animationTime) {
                //switch (NumericType) {
                //	case eNumericType.Comma:
                //		TargetText.text = CommaString((long)Math.Round((decimal)_currentNumber));
                //		break;

                //	case eNumericType.KR:
                //		TargetText.text = !ShowCurrencySymbol ? Global_Common.Slot.GetStringBySettingWithoutCurrencySymbol((long)Math.Round((decimal)_currentNumber * 100) / 100, UseReplyData, OnlyKRData) : Global_Common.Slot.GetStringBySetting((long)Math.Round((decimal)_currentNumber * 100) / 100, UseReplyData, OnlyKRData);
                //		break;
                //}

                SetText(CommaString((long)Math.Round((decimal)_currentNumber), OnlyKRData));
                _curTime += deltaTime;
            } else {
                //끝!
                SetFinalizeValue();
                break;
            }

            yield return null;
        }
    }

    /// <summary>
    /// 텍스트를 애니메이션 없이 세팅한다.
    /// </summary>
    /// <param name="targetNumber"></param>
    public void SetTextWithoutAnim(long targetNumber) {
        _startNumber = targetNumber;
        _targetNumber = targetNumber;
        _currentNumber = targetNumber;

        SetFinalizeValue();
    }

    public void StopAnimation() {
        SetFinalizeValue();
    }

    public delegate void AddTextCB(SlotWinInfo winInfo);
    private SlotWinInfo _winInfo;

    /// <summary>
    /// 기존에 있던 텍스트에 인자만큼 더해서 텍스트를 세팅한다.
    /// </summary>
    public void AddText(long targetNumber, SlotWinInfo wininfo = null, AddTextCB onEndFunc = null) {
        SetFinalizeValue();

        _startNumber = _currentNumber;
        _targetNumber += targetNumber;
        _endFunc = onEndFunc;
        _winInfo = wininfo;

        _delta = (_targetNumber - _startNumber) * Master_SlotGameBase.instance.Variable.BetResult.payvalue; //delta는 실제 UI에 표시되는 숫자입니다.
        CalculateAnimationTime((long)_delta / (OnlyKRData ? Master_SlotGameBase.instance.Variable.BetResult.payvalue : 1), wininfo);

        if (wininfo != null && wininfo.HitFeature && wininfo.BigWinIndex == 0) {
            _animationTime = 1.5f;
            // 피쳐 당첨 시 (빅윈이 아닌 경우) 당첨금 상승 속도를 1.5초로 고정
        }

        if (wininfo.TargetTime > 0) {
            _animationTime = wininfo.TargetTime;
        }

        if (wininfo.BigWinIndex != 0) {
            _animationTime /= bigwinTextSpeed;
        }

        if (_animationTime > 6f && wininfo.BigWinIndex == 0) {
            // 빅윈이 아닌 당첨 시 당첨금의 상승속도가 6초이상 지연될 경우 6초로 고정
            _animationTime = 6f;
        }

        if (_targetNumber == 0) SetFinalizeValue();
        else _animationRoutine = Master_SlotGameBase.instance.StartCoroutine(Animation());
    }

    protected void CalculateAnimationTime(long value, SlotWinInfo winInfo) {
        _animationTime = value / Master_SlotGameBase.instance.Variable.BetResult.payvalue;
        var bigwinSpeed = winInfo == null ? 1 : SlotWinInfo.GetBigwinSpeed(winInfo);
        float speedUp = (float)(Master_SlotGameBase.instance.Variable.GetTotalBet() / bigwinSpeed);
        _animationTime /= speedUp;
    }


    /// <summary>
    ///  텍스트를 특정 시간에 맞춰서 증가시킨다.
    /// </summary>
    /// <param name="targetNumber"></param>
    /// <param name="targetTime"></param>
    /// <param name="onEndFunc"></param>
    public void SetLinearText(long targetNumber, float targetTime, SlotWinInfo winInfo = null, AddTextCB onEndFunc = null) {
        SetFinalizeValue();
        _startNumber = _currentNumber;
        _targetNumber += targetNumber;
        _endFunc = onEndFunc;
        _winInfo = winInfo;

        _delta = (_targetNumber - _startNumber) * Master_SlotGameBase.instance.Variable.BetResult.payvalue; //delta는 실제 UI에 표시되는 숫자입니다.

        _animationTime = targetTime;

        if (_targetNumber == 0) SetFinalizeValue();
        else _animationRoutine = Master_SlotGameBase.instance.StartCoroutine(Animation());
    }


    /// <summary>
    /// 마지막 금액은 항상 통일해주도록 합시다.
    /// </summary>
    protected void SetFinalizeValue() {
        if (_animationRoutine != null)
            Master_SlotGameBase.instance.StopCoroutine(_animationRoutine);
        _animationRoutine = null;

        _curTime = 0;
        _isFinish = true;

        _currentNumber = _targetNumber;

        //switch (NumericType) {
        //	case eNumericType.Comma:
        //		if (TargetText != null) TargetText.text = CommaString((long)Math.Round((decimal)_currentNumber));
        //		break;

        //	case eNumericType.KR:
        //		if (TargetText != null) TargetText.text = !ShowCurrencySymbol ? Global_Common.Slot.GetStringBySettingWithoutCurrencySymbol((long)Math.Round((decimal)_currentNumber), UseReplyData, OnlyKRData) : Global_Common.Slot.GetStringBySetting((long)Math.Round((decimal)_currentNumber), UseReplyData, OnlyKRData);
        //		break;
        //}

        SetText(CommaString((long)Math.Round((decimal)_currentNumber), OnlyKRData));

        if (_endFunc != null) {
            _endFunc(_winInfo);
            _endFunc = null;
        }
    }

    public bool IsAnimation() {
        return _currentNumber != _targetNumber;
    }
}
