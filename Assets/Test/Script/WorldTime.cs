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

        private int index;
        private int daygone = 1;

        private void Start()
        {
            _currentTime = TimeSpan.Zero;
            //_currentDay = "";
            _currentDay = Days.Mon;
            index = 0;
            StartCoroutine(routine:AddMinute());
        }

        private IEnumerator AddMinute()
        {
            _currentTime += TimeSpan.FromMinutes(1);
            //Debug.Log(_currentTime);

            //Debug.Log(_currentTime.TotalMinutes);
            //Debug.Log(_currentTime.Ticks);
            Debug.Log(daygone);
            Debug.Log(_currentDay);
            if (_currentTime.TotalMinutes >= WorldTimeConstants.MinutesInday)
            {
                _currentTime = TimeSpan.Zero;
                index = (index + 1) % 7;
                _currentDay = (Days)index;
                daygone++;
                DayChanged?.Invoke(this, _currentDay.ToString());
            }

            WorldTimeChanged?.Invoke(sender:this, _currentTime);
            yield return new WaitForSeconds(_minuteLength);
            StartCoroutine(routine: AddMinute());
        }

        public Days GetDay()
        {
            return _currentDay;
        }

        public int GetDaygone()
        {
            return daygone;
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
}
