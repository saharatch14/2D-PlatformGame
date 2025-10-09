using System;
using TMPro;
using UnityEngine;

namespace WorldTime 
{
    //[RequireComponent(typeof(TMP_Text))]
    public class WorldTimeDisplay : MonoBehaviour
    {
        [SerializeField]
        private WorldTime _worldTime;

        [SerializeField]
        private TMP_Text _day;

        [SerializeField]
        private TMP_Text _dayNum;

        [SerializeField]
        private TMP_Text _time;
        // Start is called before the first frame update
        private void Awake()
        {
            //_text = GetComponent<TMP_Text>();
            _worldTime.WorldTimeChanged += OnWorldTimeChanged;
        }

        private void OnDestroy()
        {
            _worldTime.WorldTimeChanged -= OnWorldTimeChanged;
        }

        private void OnWorldTimeChanged(object sender, TimeSpan newTime)
        {
            _day.SetText(_worldTime.GetDay().ToString());
            //_dayNum.SetText(Math.Abs((int) newTime.TotalDays).ToString());
            _dayNum.SetText(_worldTime.GetDaygone().ToString());
            _time.SetText(sourceText: newTime.ToString(format: @"hh\:mm"));
        }
    }
}

