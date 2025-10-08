using System;
using UnityEngine;

public class WorldTime : MonoBehaviour
{
    [SerializeField]
    private float _dayLength;

    private TimeSpan _currentTime;
}
