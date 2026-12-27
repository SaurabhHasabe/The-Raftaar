using UnityEditor.ShaderKeywordFilter;
using UnityEngine;

public class ObjectHit : MonoBehaviour {
    void OnCollisionEnter(Collision collision) {
        // Debug.Log("Player Hit Me !");
        if(collision.gameObject.tag == "Player") {
           GetComponent<MeshRenderer>().material.color = Color.softRed;  
           gameObject.tag = "Hit";
        }
        
    }
}
