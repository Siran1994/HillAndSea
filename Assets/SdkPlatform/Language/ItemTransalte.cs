using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemTransalte : MonoBehaviour
{
    // Start is called before the first frame update
    public string transstr;
    public Sprite trancsprite;
    void Start()
    {
        if (LanguageManager.getLanguageType() != 1 && !LanguageManager._instance.isChinese)
        {
            return;
        }
        if (LanguageManager.getLanguageType() == 1 && LanguageManager._instance.isChinese)
        {
            return;
        }
        if (this.gameObject.GetComponent<Text>())
        {
            Text component = gameObject.GetComponent<Text>();
            if (component.font != LanguageManager._instance.font && LanguageManager._instance.font)
            {
                component.font = LanguageManager._instance.font;
            }
            this.gameObject.GetComponent<Text>().text = transstr;
        }
        if (this.gameObject.GetComponent<Image>())
        {
            if (trancsprite)
            {
                this.gameObject.GetComponent<Image>().sprite = trancsprite;
            }
        }
        if (this.gameObject.GetComponent<RawImage>())
        {
            if (trancsprite)
            {
                this.gameObject.GetComponent<RawImage>().texture = trancsprite.texture;
            }
        }
    }


}
