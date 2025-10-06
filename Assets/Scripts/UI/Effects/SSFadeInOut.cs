using UnityEngine;

public class SSFadeInOutEffect : IEffect
{
    private float _fadeInTime = 0;
    private float _fadeOutTime = 0;
    private float _visibleTime = 0;
    private enum FadeState {
        Hidden,
        FadeIn,
        Visible,
        FadeOut
    }
    private FadeState _fadeState;
    private float lastStateTime;
    private IScreenSpacePropeties screenSpacePropeties;
    public SSFadeInOutEffect(float fadeInTime, float fadeOutTime, float visibleTime, IScreenSpacePropeties screenSpacePropeties)
    {
        _fadeInTime = fadeInTime;
        _fadeOutTime = fadeOutTime;
        _visibleTime = visibleTime;
        this.screenSpacePropeties = screenSpacePropeties;
    }
    public void actionInUpdate()
    {
        if (_fadeState == FadeState.Visible)
        {
            screenSpacePropeties.SetAlpha(1);
            //alpha = 1;
            if (Time.time - lastStateTime > _visibleTime)
            {
                _fadeState = FadeState.FadeOut;
            }
            return;
        }

        if (_fadeState == FadeState.FadeOut)
        {
            var a = Mathf.Clamp01(1-(Time.time - lastStateTime) / _fadeOutTime);
            screenSpacePropeties.SetAlpha(a);
            if (a <= 0f)
            {
                _fadeState = FadeState.Hidden;
            }
        }

        if (_fadeState == FadeState.FadeIn)
        {
            var a = Mathf.Clamp01((Time.time - lastStateTime) / _fadeInTime);
            screenSpacePropeties.SetAlpha(a);
            if (a >= 1f)
            {
                _fadeState = FadeState.Visible;
            }
        }
    }

    public bool IsInEffect()
    {
        //Hacky set alpha to 0
        if (_fadeState == FadeState.Hidden)
        {
            screenSpacePropeties.SetAlpha(0);
        }
        return _fadeState != FadeState.Hidden;
    }

    public void Start(Vector3[] values)
    {
        if (_fadeState == FadeState.Visible)
        {
            lastStateTime = Time.time;
            return;
        }
        if (_fadeState == FadeState.Hidden)
        {
            lastStateTime = Time.time;
            _fadeState = FadeState.FadeIn;
            return;
        }
    }

    public void Stop()
    {
        throw new System.NotImplementedException();
    }
}