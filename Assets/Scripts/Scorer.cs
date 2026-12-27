using System;
using UnityEngine;
using TMPro;

public class Scorer : MonoBehaviour {
    int hits = 0;
    [SerializeField] private TMP_Text hitCounterText;
    void OnCollisionEnter(Collision collision) {
        if(collision.gameObject.tag != "Hit") {
            hits++;
            hitCounterText.text = "Hits: " + hits;
            // Debug.Log("You Bumped into Things this many times : " + hits);
        }
        
    }
}
