using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class BossDoor : MonoBehaviour
{

    public Animator animator;
    public GameObject Effect;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("玩家进入");
            string bs_name = "";
            string sc_name = "";
            string hint = "";
            int sceneId = 0;
            switch (transform.name)
            {
                case "DesertScene": bs_name = "巨蝎"; sc_name = "黄金沙漠"; sceneId = 0; break;
                case "ForestScene": bs_name = "猿王"; sc_name = "旷野森林"; sceneId = 1; break;
                case "VolcanoScene": bs_name = "火龙"; sc_name = "炎热地狱"; sceneId = 2; break;
            }
            if (transform.name == "BigScene") hint = "是否进入返回蛮荒大陆？";
            else hint = "是否进入 " + sc_name + " 挑战Boss " + bs_name;

            GameManager.Instance.ShowBossTipPanel(true, hint, delegate
            {
                animator.CrossFade("Chuansng", 0, 0, 0);
                Effect.SetActive(true);
                PlayerCtrl.Instance.canMove = false;
                // SoundManager.instance.PlaySound("transfer");
                Observable.Timer(TimeSpan.FromSeconds(3f))
                .Subscribe(delegate
                {
                    Effect.SetActive(false);
                    GameManager.Instance.ShowLoadingPanel();
                    SceneCtrl.Instance.BigScene.SetActive(false);
                    SceneCtrl.Instance.DesertScene.SetActive(false);
                    SceneCtrl.Instance.ForestScene.SetActive(false);
                    SceneCtrl.Instance.VolcanoScene.SetActive(false);
                    Transform startPos = null;
                    PlayerCtrl.Instance.canMove = true;
                    switch (sceneId)
                    {
                        case 0:
                            SceneCtrl.Instance.DesertScene.SetActive(true);
                            startPos = SceneCtrl.Instance.DesertScene.transform.Find("startPos").transform;
                            SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                            PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                            PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                            break;
                        case 1:
                            SceneCtrl.Instance.ForestScene.SetActive(true);
                            startPos = SceneCtrl.Instance.ForestScene.transform.Find("startPos").transform;
                            SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                            PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                            PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                            break;
                        case 2:
                            SceneCtrl.Instance.VolcanoScene.SetActive(true);
                            startPos = SceneCtrl.Instance.VolcanoScene.transform.Find("startPos").transform;
                            SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                            PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                            PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                            break;
                    }
                });
            });
        }
    }
}
