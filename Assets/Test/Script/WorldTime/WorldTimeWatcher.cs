using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using static UnityEditor.Progress;


namespace WorldTime
{
    public class WorldTimeWatcher : MonoBehaviour
    {
        [Serializable]
        private class Schedule
        {
            public int Hour;
            public int Minute;
            public UnityEvent _action;
        }

        [SerializeField]
        private WorldTime _worldTime;

        [SerializeField]
        private List<Schedule> _schedule = new List<Schedule>();

        private void Start()
        {
            _worldTime.WorldTimeChanged += CheckSchedule;
        }

        private void OnDestroy()
        {
            _worldTime.WorldTimeChanged -= CheckSchedule;
        }

        private void CheckSchedule(object sender, TimeSpan newTime)
        {
            /*if (_schedule == null || _schedule.Count == 0)
                return;*/

           var schedule = 
                _schedule.FirstOrDefault(s =>
                s.Hour == newTime.Hours &&
                s.Minute == newTime.Minutes);

            schedule?._action?.Invoke();
        }

        public void TimeSkip()
        {
            if (_schedule == null || _schedule.Count == 0)
                return;

            // Find the next schedule entry after current time
            TimeSpan current = _worldTime.GetCurrentWorldTime();
            var next = _schedule
                .Select(s => new { s, time = new TimeSpan(s.Hour, s.Minute, 0) })
                .Where(x => x.time > current)
                .OrderBy(x => x.time)
                .FirstOrDefault();

            // If none ahead today, wrap to first schedule of next day
            if (next == null)
                next = _schedule
                    .Select(s => new { s, time = new TimeSpan(s.Hour, s.Minute, 0) })
                    .OrderBy(x => x.time)
                    .FirstOrDefault();

            if (next != null)
            {
                Debug.Log($"Time skipped to {next.time}");
                //_worldTime.ForceSetTime(next.time);
                _worldTime.SmoothTimeSkip(next.time, 2f);
                next.s._action?.Invoke();
            }
        }
    }
}


