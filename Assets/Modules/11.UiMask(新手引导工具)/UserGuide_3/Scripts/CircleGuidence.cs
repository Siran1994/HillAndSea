using UnityEngine;
using UnityEngine.UI;

/*****************************************
	 文件:   CircleGuidence.cs
	 作者:   Siran
	 日期:   2021/7/19 10:9:32
	 功能:   新手引导圆形shader
 *****************************************/
[HelpURL("https://github.com/Siran1994")]
public class CircleGuidence : MonoBehaviour
{
    public Image Target;//需要高亮显示的目标

    private Vector3[] _corners = new Vector3[4];//区域范围缓存

    private Vector4 _center;//圆心

    private float _radius;//半径

    private Material _material;//遮罩材质

    private float _currentRadius;//当前高亮区域半径

    private float _shrinkTime = .5f;

    private GuidanceEventPenetrate _eventPenetrate;

    private Vector2 WorldToCanvasPos(Canvas canvas, Vector3 world)//世界坐标转画布坐标
    {
        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, world, canvas.GetComponent<Camera>(), out position);
        return position;
    }

    private void Awake()
    {
        _eventPenetrate = GetComponent<GuidanceEventPenetrate>();
        if (_eventPenetrate != null)
        {
            _eventPenetrate.SetTargetImage(Target);
        }

        Canvas canvas = GameObject.Find("Canvas").GetComponent<Canvas>();

        Target.rectTransform.GetWorldCorners(_corners);//获取高亮区域的四个顶点世界坐标

        //计算最终区域的半径值
        _radius = Vector2.Distance(WorldToCanvasPos(canvas, _corners[0]), WorldToCanvasPos(canvas, _corners[2])) / 2f;


        float x = (_corners[0].x + (_corners[3].x - _corners[0].x) / 2f);
        float y = (_corners[0].y + (_corners[1].y - _corners[0].y) / 2f);

        Vector3 centerWorld = new Vector3(x, y, 0);
        Vector2 center = WorldToCanvasPos(canvas, centerWorld);

        //设置遮罩材质中的圆心变量
        Vector4 centerMat = new Vector4(center.x, center.y, 0, 0);
        _material = GetComponent<Image>().material;
        _material.SetVector("_Center", centerMat);

        //计算当前高亮区域半径
        RectTransform canRecTransform = canvas.transform as RectTransform;

        if (canRecTransform!=null)
        {
            canRecTransform.GetWorldCorners(_corners);
            foreach (Vector3 corner in _corners)
            {
                _currentRadius = Mathf.Max(Vector3.Distance(WorldToCanvasPos(canvas,corner),_center),_currentRadius);
            }
        }
        _material.SetFloat("_Slider", _currentRadius);
    }

    private float _shrinkVelocity = 0f;
    private void Update()
    {
        float value = Mathf.SmoothDamp(_currentRadius, _radius, ref _shrinkVelocity, _shrinkTime);
        if (!Mathf.Approximately(value,_currentRadius))
        {
            _currentRadius = value;
            _material.SetFloat("_Slider", _currentRadius);
        }
    }
}
