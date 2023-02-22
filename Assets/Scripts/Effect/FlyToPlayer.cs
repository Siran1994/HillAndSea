using Tangzx.ABSystem;
using UnityEngine;
public class FlyToPlayer : MonoBehaviour
{
    bool isComplete = false;
    private void Start()
    {
        isComplete = false;
    }
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position,
            PlayerCtrl.Instance.PlayerModel.transform.position + Vector3.up * 2f, 20 * Time.deltaTime);

        if (Vector3.Distance(transform.position, PlayerCtrl.Instance.PlayerModel.transform.position) <= 2f && isComplete == false)
        {
            isComplete = true;
            Messenger.Broadcast("PlayDisAppear");

            AssetBundleManager.Instance.CreatePrefab("Effects.½ð±ÒÏûÊ§", (GameObject go) =>
            {
                go.transform.position = PlayerCtrl.Instance.PlayerModel.transform.position + Vector3.up * 2f;
            });
            Destroy(gameObject);
        }
    }
}
