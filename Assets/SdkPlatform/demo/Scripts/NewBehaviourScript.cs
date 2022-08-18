using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour {

	// Use this for initialization
	void Start () {
        Vector3[] corners = new Vector3[4];

        this.gameObject.GetComponent<RectTransform>().GetWorldCorners(corners);
        foreach (var item in corners)
        {
             Debug.Log(item);
        }
    }
	
	// Update is called once per frame
	void Update () {
		
	}
}
