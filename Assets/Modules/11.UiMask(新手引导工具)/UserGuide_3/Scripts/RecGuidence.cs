using UnityEngine;
using UnityEngine.UI;

/*****************************************
	 文件:   RecGuidence.cs
	 作者:   Siran
	 日期:   2021/7/19 10:58:47
	 功能:   矩形引导
 *****************************************/
[HelpURL("https://github.com/Siran1994")]
public class RecGuidence : MonoBehaviour
{
    public Image Target;

    private Vector3[] _corners = new Vector3[4];

    private Vector4 _center;

    private float _targetOffsetX = 0f;

    private float _targetOffsetY = 0f;

    private Material _material;

    private float _currentOffsetX = 0f;

    private float _currentOffsetY = 0f;

    private float _shrinkTime = 0.3f;

    public Canvas canvas;
    public GuidanceEventPenetrate _eventPenetrate;
    private Vector2 WorldToCanvasPos(Canvas canvas, Vector3 world)
    {
        Vector2 position;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, world, canvas.GetComponent<Camera>(), out position);

        return position;
    }

    private void OnEnable()
    {       
        if (_eventPenetrate!=null)
        {
            _eventPenetrate.SetTargetImage(Target);           
        }        

        Target.rectTransform.GetWorldCorners(_corners);

        _targetOffsetX = Vector2.Distance(WorldToCanvasPos(canvas, _corners[0]), WorldToCanvasPos(canvas, _corners[3])) / 2f;
        _targetOffsetY = Vector2.Distance(WorldToCanvasPos(canvas, _corners[0]), WorldToCanvasPos(canvas, _corners[1])) / 2f;

        float x = _corners[0].x + ((_corners[3].x - _corners[0].x) / 2f);
        float y = _corners[0].y + ((_corners[1].y - _corners[0].y) / 2f);
        Vector3 centerWorld = new Vector3(x, y, 0);

        Vector2 center = WorldToCanvasPos(canvas, centerWorld);

        Vector4 centerMat = new Vector4(center.x, center.y, 0, 0);
        _material = GetComponent<Image>().material;
        _material.SetVector("_Center", centerMat);

        RectTransform canvasRectransform = (canvas.transform as RectTransform);
        if (canvasRectransform != null)
        {
            canvasRectransform.GetWorldCorners(_corners);
            for (int i = 0; i < _corners.Length; i++)
            {
                if (i % 2 == 0)
                    _currentOffsetX = Mathf.Max(Vector3.Distance(WorldToCanvasPos(canvas, _corners[i]), center), _currentOffsetX);

                else
                    _currentOffsetY = Mathf.Max(Vector3.Distance(WorldToCanvasPos(canvas, _corners[i]), center), _currentOffsetY);
            }
        }
        _material.SetFloat("_SliderX", _currentOffsetX);
        _material.SetFloat("_SliderY", _currentOffsetY);
    }


    private float _shrinkVeclocityX = 0f;

    private float _shrinkVeclocityY = 0f;

    private void Update()
    {
        float valueX = Mathf.SmoothDamp(_currentOffsetX, _targetOffsetX, ref _shrinkVeclocityX, _shrinkTime);

        float valueY = Mathf.SmoothDamp(_currentOffsetY, _targetOffsetY, ref _shrinkVeclocityY, _shrinkTime);

        if (!Mathf.Approximately(valueX,_currentOffsetX))
        {
            _currentOffsetX = valueX;

            _material.SetFloat("_SliderX", _currentOffsetX);
        }
        if (!Mathf.Approximately(valueY, _currentOffsetY))
        {
            _currentOffsetY = valueY;

            _material.SetFloat("_SliderY", _currentOffsetY);
        }
    }
}
