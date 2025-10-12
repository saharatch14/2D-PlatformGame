using System;
using System.Collections;
using UnityEngine;

namespace WorldTime
{
    public class WorldTime : MonoBehaviour
    {
        public event EventHandler<TimeSpan> WorldTimeChanged;
        public event EventHandler<string> DayChanged;

        [SerializeField]
        private float _dayLength;

        private TimeSpan _currentTime;
        private Days _currentDay;
        //private string _currentDay;
        private float _minuteLength => _dayLength / 1440;
        private float speedhoprate = 1f;

        private int index;
        private int daygone = 1;

        private void Start()
        {
            _currentTime = TimeSpan.Zero;
            //_currentDay = "";
            _currentDay = Days.Mon;
            index = 0;
            StartCoroutine(AddMinute());
        }

        private IEnumerator AddMinute()
        {
            _currentTime += TimeSpan.FromMinutes(1) * speedhoprate; //0.01f reucde speed time
            //Debug.Log(_currentTime);

            //Debug.Log(_currentTime.TotalMinutes);
            //Debug.Log(_currentTime.Ticks);
            //Debug.Log(daygone);
            //Debug.Log(_currentDay);
            if (_currentTime.TotalMinutes >= WorldTimeConstants.MinutesInday)
            {
                _currentTime = TimeSpan.Zero;
                index = (index + 1) % 7;
                _currentDay = (Days)index;
                daygone++;
                DayChanged?.Invoke(this, _currentDay.ToString());
            }

            WorldTimeChanged?.Invoke(this, _currentTime);
            yield return new WaitForSeconds(_minuteLength);
            StartCoroutine(AddMinute());
        }
        public void ForceSetTime(TimeSpan newTime)
        {
            bool isNewDay = newTime < _currentTime || newTime == TimeSpan.Zero;

            _currentTime = newTime;
            WorldTimeChanged?.Invoke(this, _currentTime);

            if (isNewDay)
            {
                _currentDay = (Days)(((int)_currentDay + 1) % 7);
                daygone++;
                DayChanged?.Invoke(this, _currentDay.ToString());
            }
        }

        public void SmoothTimeSkip(TimeSpan targetTime, float duration = 2f)
        {
            StopAllCoroutines(); // stop the AddMinute loop temporarily
            StartCoroutine(SmoothSkipCoroutine(targetTime, duration));
        }

        private IEnumerator SmoothSkipCoroutine(TimeSpan targetTime, float duration)
        {
            TimeSpan startTime = _currentTime;
            float elapsed = 0f;

            // Handle day rollover (e.g., 23:00 → 06:00 next day)
            bool nextDay = targetTime < startTime;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                double startMinutes = startTime.TotalMinutes;
                double targetMinutes = targetTime.TotalMinutes + (nextDay ? WorldTimeConstants.MinutesInday : 0);
                double currentMinutes = Mathf.Lerp((float)startMinutes, (float)targetMinutes, t) % WorldTimeConstants.MinutesInday;

                _currentTime = TimeSpan.FromMinutes(currentMinutes);
                WorldTimeChanged?.Invoke(this, _currentTime);

                yield return null;
            }

            // Finalize
            ForceSetTime(targetTime);
            StartCoroutine(AddMinute()); // resume normal ticking
        }

        public Days GetDay()
        {
            return _currentDay;
        }

        public int GetDaygone()
        {
            return daygone;
        }

        public TimeSpan GetCurrentWorldTime()
        {
            return _currentTime;
        }
    }

    [Serializable]
    public enum Days 
    { 
        Mon = 0,
        Tue = 1,
        Wed = 2,
        Thu = 3,
        Fri = 4,
        Sat = 5,
        Sun = 6
    }
    public enum TimeHop
    {
        Morning = 0,
        Afternoon = 1,
        Evening = 2
    }
}
