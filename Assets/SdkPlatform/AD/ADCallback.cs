using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ADCallback
{

    void onVideoComplete(int i)
   ;
    void onVideoFailed(int i)
  ;
    void onVideoClose(int i)
   ;
    void onVideoShow(int i)
   ;
}
