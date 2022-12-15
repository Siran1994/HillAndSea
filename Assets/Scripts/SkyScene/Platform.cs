using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    List<PlayerCtrl> players = new List<PlayerCtrl>();
    public int num;
    private Vector3 offset = Vector3.zero;
    private int index;
    private Vector3 originPos;

    void FixedUpdate()
    {
        for (int i = players.Count - 1; i >= 0; i--)
        {
            // Player player = players[i];
            Vector3 pos = transform.position;

            /*------------------------------核心代码--------------------------------------*/
            //计算平台的位移差
            offset = pos - originPos;
            //设置玩家位置
            PlayerCtrl.Instance.transform.parent.position += offset;
            //重置originPos
            originPos = pos;
            /*--------------------------------------------------------------------------*/
        }
        num = players.Count;
    }

    private void OnTriggerStay(Collider other)
    {
        AddPlayer(other);
        originPos = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        AddPlayer(other);
        //当玩家接触平台时，记录平台的位置
        originPos = transform.position;
    }

    private void OnTriggerExit(Collider other)
    {
        RemovePlayer(other);
    }

    private void RemovePlayer(Collider other)
    {
        PlayerCtrl player = other.GetComponent<PlayerCtrl>();
        if (null != player)
        {
            if (players.Contains(player))
            {
                players.Remove(player);
            }
        }
    }

    private void AddPlayer(Collider other)
    {
        PlayerCtrl player = other.GetComponent<PlayerCtrl>();
        if (null != player)
        {
            if (!players.Contains(player))
            {
                players.Add(player);
            }
        }
    }
}