using UnityEngine;
using UnityEngine.EventSystems;

namespace Lovatto.MiniMap
{
    public class bl_MiniMapTexture : MonoBehaviour, IPointerClickHandler
    {
        private RectTransform Area;
        private bl_MiniMap MiniMap;

        /// <summary>
        /// 
        /// </summary>
        void Awake()
        {
            Area = GetComponent<RectTransform>();
            MiniMap = transform.root.GetComponentInChildren<bl_MiniMap>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!MiniMap.AllowMapMarks) return;
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(Area, eventData.pressPosition, eventData.pressEventCamera, out localPoint))
            {
                localPoint.x = (localPoint.x / Area.rect.width);
                localPoint.y = (localPoint.y / Area.rect.height);

                Vector2 absolutePosition = new Vector3(localPoint.x * 2, localPoint.y * 2);

                Vector2 ms = MiniMap.miniMapCamera.pixelRect.size * 0.5f;
                Vector3 RelativeScreen = new Vector2(absolutePosition.x * ms.x + ms.x, absolutePosition.y * ms.y + ms.y);
                SpawnPointer(RelativeScreen);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="position"></param>
        void SpawnPointer(Vector2 position)
        {
            Ray ray = MiniMap.miniMapCamera.ScreenPointToRay(position);
           // RaycastHit raycast;
            var hitInfo = Physics.RaycastAll(ray.origin, ray.direction, 1000);
            for (int i = 0; i < hitInfo.Length; i++)
            {               
                if (hitInfo[i].collider.gameObject.layer == 6)
                {                   
                    MiniMap.SetPointMark(hitInfo[i].point);                
                    return;
                }
            }
            //if (Physics.Raycast(ray, out raycast))
            //{
            //    Debug.Log(raycast.collider.name);
            //    MiniMap.SetPointMark(raycast.point);
            //    bl_MiniMapEvents.onSelectPosition?.Invoke(raycast.point);
            //}
        }
    }
}