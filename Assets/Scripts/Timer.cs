using UnityEngine;
using System;

public class Timer : MonoBehaviour
{
    public event Action Finished;
    public event Action<int> SecondPassed;
    private int _lastSecondPassed = 0;
    
    public float TimeLeft { private set; get; }
    
    private bool _isRunning = false;

    void Update()
    {
        if (!_isRunning)
        {
            return;
        }
        
        TimeLeft -= Time.deltaTime;
        
        // if exactly one second passed send it
        if (_lastSecondPassed != Mathf.CeilToInt(TimeLeft))
        {
            _lastSecondPassed = Mathf.CeilToInt(TimeLeft);
            SecondPassed?.Invoke(_lastSecondPassed);
        }
        
        // if no time left then stop
        if (TimeLeft <= 0f)
        {
            _isRunning = false;
            Finished?.Invoke();
        }
    }

    public void StartTimer(float time)
    {
        _isRunning = true;
        TimeLeft = time;
    }

    public void StopTimer()
    {
        _isRunning = false;
    }

    public bool IsRunning()
    {
        return _isRunning;
    }

    public int GetCurrentSecond()
    {
        return Mathf.CeilToInt(TimeLeft);
    }
}
