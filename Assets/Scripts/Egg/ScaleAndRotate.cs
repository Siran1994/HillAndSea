using UnityEngine; 


public class ScaleAndRotate : MonoBehaviour  
{  
	void Update () {  

		//没有触摸  
		if ( Input.touchCount <= 0 ){  
			return;  
		}  

		//单点触摸， 水平上下旋转  
		if( 1 == Input.touchCount ){  
			Touch touch = Input.GetTouch (0);  
			Vector2 deltaPos = touch.deltaPosition;           
			transform.Rotate(Vector3.down  * deltaPos.x , Space.World); 			
		}  	
	}  

}  