using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

namespace WorldTime
{
    public class WorldHop : MonoBehaviour
    {
        [SerializeField]
        private WorldTimeWatcher _worldTimeWatcher;
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        void OnTriggerEnter2D(Collider2D col)
        {
            //Debug.Log($"{col.gameObject.name} triggered {gameObject.name} at {Time.time}");

            // Make sure _worldTimeWatcher is assigned in the inspector
            _worldTimeWatcher.TimeSkip();
        }
    }

}
