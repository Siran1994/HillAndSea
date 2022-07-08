using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
public enum bl_Guidance
{
    Recover,
    Damage,   
}

public class bl_HUDText : MonoBehaviour {
   
    public Transform CanvasParent;   
    public GameObject TextPrefab;
    [Space(10)]
    public float FadeSpeed;
    public float FloatingSpeed;
    public float HideDistance;
    [Range(0,180)]
    public float MaxViewAngle;
    public bool DestroyTextOnDeath = true;   
    private static List<bl_Text> texts = new List<bl_Text>();
    private Camera MCamera = null;

    Camera m_Cam
    {
        get
        {
            if (MCamera == null)
            {
                MCamera = (Camera.main != null) ? Camera.main : Camera.current;
            }

            return MCamera;
        }
    }
    
    //void OnDisable()
    //{
    //    for (int i = 0; i < texts.Count; i++ )
    //    {
    //        Destroy(texts[i].Rect.gameObject);
    //        texts[i] = null;
    //        texts.Remove(texts[i]);
    //    }
    //}

    bool isOver = false;

    void OnGUI()
    {
        if (m_Cam == null)
        {
            return;
        }

        if (Event.current.type == EventType.Repaint)
        {
            for (int i = 0; i < texts.Count; i++)
            {               
                if (texts[i].m_Transform == null)
                {                    
                    if (DestroyTextOnDeath)
                    {
                        Destroy(texts[i].Rect.gameObject);
                        texts[i] = null;
                    }
                    texts.Remove(texts[i]);
                    return;
                }
                bl_Text temporal = texts[i];
               
                temporal.m_Color -= new Color(0f, 0f, 0f, (Time.deltaTime * FadeSpeed) / 100f);               
              
                if (texts[i].m_Color.a <= 0f)
                {
                    Destroy(texts[i].Rect.gameObject);
                    texts[i] = null;
                    texts.Remove(texts[i]);
                }
                else
                {
                    
                    int mov = ScreenPosition(texts[i].m_Transform);

                   
                    bl_Text m_Text = texts[i];
                    // m_Text.Yquickness += Time.deltaTime * texts[i].YquicknessScaleFactor;;

                    switch (texts[i].movement)
                    {
                        case bl_Guidance.Recover:                           
                            m_Text.transform.localScale = Vector3.one * 0.5f;
                            m_Text.transform.DOMoveY(m_Text.transform.position.y + 10f, 0.5f);
                          
                            break;
                        case bl_Guidance.Damage:
                            m_Text.transform.localScale = Vector3.one * 0.6f;
                            m_Text.transform.DOMove(new Vector3(m_Text.transform.position.x + 10f, m_Text.transform.position.y + 10f, 0), 0.5f);
                            break;
                    }



                    Vector3 position = texts[i].m_Transform.GetComponent<Collider>().bounds.center + (((Vector3.up * texts[i].m_Transform.GetComponent<Collider>().bounds.size.y) * 0.5f));
                    Vector3 front = position - MCamera.transform.position;

                    if ((front.magnitude <= HideDistance) && (Vector3.Angle(MCamera.transform.forward, position - MCamera.transform.position) <= MaxViewAngle))
                    {
                        //Convert position to view port
                        Vector2 v = MCamera.WorldToViewportPoint(position);
                        //configure each text
                        texts[i].m_Text.fontSize = ((int)(((mov / 2) * 1)) + texts[i].m_Size) / 2;
                        texts[i].m_Text.text = texts[i].m_text;
                        Vector2 size = GUI.skin.label.CalcSize(new GUIContent(texts[i].m_text));

                        //Calculate the movement 
                        Vector2 v2 = new Vector2((v.x - size.x * 0.5f) + texts[i].Xcountervail, -((v.y - size.y) - texts[i].Ycountervail));
                        //Apply to Text
                        texts[i].Rect.anchorMax = v;
                        texts[i].Rect.anchorMin = v;

                        texts[i].Rect.anchoredPosition = v2;
                        texts[i].m_Text.color = texts[i].m_Color;
                    }
                }
            }
        }
    }

   
   
  
    public void NewText(string text, Transform trans, Color color, int size, float speed, float yAcceleration, float yAccelerationScaleFactor, bl_Guidance movement)
    {
        GameObject t = Instantiate(TextPrefab) as GameObject;      
        bl_Text item = t.GetComponent<bl_Text>();

        item.m_Speed = speed;
        item.m_Color = color;
        item.m_Transform = trans;
        item.m_text = text;
        item.m_Size = size;
        item.movement = movement;
        item.Yquickness = yAcceleration;
        item.YquicknessScaleFactor = yAccelerationScaleFactor;

        t.transform.SetParent(CanvasParent);
        t.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        texts.Add(item);
    }
    
    private int ScreenPosition(Transform t)
    {
        int p = (int)(m_Cam.WorldToScreenPoint(t.GetComponent<Collider>().bounds.center + (((Vector3.up * t.GetComponent<Collider>().bounds.size.y) * 0.5f))).y - this.m_Cam.WorldToScreenPoint(t.GetComponent<Collider>().bounds.center - (((Vector3.up * t.GetComponent<Collider>().bounds.size.y) * 0.5f))).y);
        return p;
    }
}