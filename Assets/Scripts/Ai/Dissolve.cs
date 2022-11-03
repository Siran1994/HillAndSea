using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Dissolve : MonoBehaviour
{
    private List<Material> materials = new List<Material>();
    private MaterialModify.RenderingMode oriMode;
    private EnemyAi enemyAi;

    private void Start()
    {
        enemyAi = gameObject.GetComponent<EnemyAi>();
    }
    public void GetMeterials()
    {
        Material[] materals;
        SkinnedMeshRenderer[] meshRendererer = transform.GetComponentsInChildren<SkinnedMeshRenderer>();
        if (transform.name == "ÇàÁú(Clone)" || transform.name == "÷è÷ë(Clone)" || transform.name == "¹Æµñ(Clone)" || transform.name == "µ±¿µ(Clone)" || transform.name == "ÅÌð­(Clone)" || transform.name == "¾«ÎÀ(Clone)" || transform.name == "ÏàÁø(Clone)")
            oriMode = MaterialModify.RenderingMode.Cutout;
        else
            oriMode = MaterialModify.RenderingMode.Opaque;
        foreach (var item in meshRendererer)
        {
            materals = item.materials;
            foreach (Material m in materals)
            {
                if (!materials.Contains(m))
                {
                    materials.Add(m);
                }
            }
        }
    }
    public void FadeOut()
    {
        for (int i = 0; i < materials.Count; i++)
        {
            Material m = materials[i];
            Color color = m.color;
            m.color = new Color(color.r,color.g,color.b,0);
            MaterialModify.SetMaterialRenderingMode(materials[i], MaterialModify.RenderingMode.Fade);          
        }
    }

    public void DoFade(Action StartcallBack,Action CompletecallBack)
    {
        for (int i = 0; i < materials.Count; i++)
        {
            Material m = materials[i];
            Color color = m.color;                      
            MaterialModify.SetMaterialRenderingMode(materials[i], MaterialModify.RenderingMode.Fade);           
            materials[i].DOColor(new Color(color.r, color.g, color.b, 0), 1f)
                .OnStart(delegate 
                {
                    StartcallBack();
                })                
                .OnComplete(delegate
                {
                    CompletecallBack();
                });
        }
    }

    public void FadeIn()
    {
        FadeOut();
        for (int i = 0; i < materials.Count; i++)
        {
            Material m = materials[i];
            Color color = m.color;
            m.DOColor(new Color(color.r, color.g, color.b, 1), 3f).OnComplete(() => { ResurmMaterials(); });
        }
    }
    private void ResurmMaterials()
    {
        for (int i = 0; i < materials.Count; i++)
        {
            MaterialModify.SetMaterialRenderingMode(materials[i], oriMode);
        }
    }
    public void HurtFade()
    {       
        for (int i = 0; i < materials.Count; i++)
        {
            Material m = materials[i];
            MaterialModify.SetMaterialRenderingMode(materials[i], MaterialModify.RenderingMode.Fade);
            m.color = new Color(0,1,0,0.5f);
            m.DOColor(new Color(1, 1, 1, 1), 0.5f).OnComplete(() => { ResurmMaterials(); });
        }
    }  
        
}

