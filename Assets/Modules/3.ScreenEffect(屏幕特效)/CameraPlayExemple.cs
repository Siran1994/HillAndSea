////////////////////////////////////////////
///// CameraPlay - by VETASOFT 2017    /////
////////////////////////////////////////////

using UnityEngine;
using System.Collections;

public class CameraPlayExemple : MonoBehaviour
{
  
    public int CurrentFX = 0;
    public int NightVisionFX = 0;
    public int DrunkFX = 0;

    private int TotalFX = 32 + 1;

    void Start()
    {
        CurrentFX = 0;      
    }

   
    void Off_Filter()
    {
        CameraPlay.NightVision_OFF(0.5f);
        CameraPlay.Drunk_OFF(0.5f);
        CameraPlay.SniperScope_OFF();
        CameraPlay.BlackWhite_OFF();
        CameraPlay.FlyVision_OFF();
        CameraPlay.Fade_OFF();
        CameraPlay.Pixel_OFF();
        CameraPlay.Colored_OFF();
        CameraPlay.Thermavision_OFF();
        CameraPlay.Infrared_OFF();
        CameraPlay.WidescreenH_OFF();
        CameraPlay.RainDrop_OFF();
        CameraPlay.Inverse_OFF();
    }

    void Update()
    {
        

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            CurrentFX += 1;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            CurrentFX -= 1;
        }

        //////////////////////////////////////////// 0 = 踩水
        if (CurrentFX == 0)
        {
            
            if (Input.GetMouseButtonDown(0))
            {
                float mx = Input.mousePosition.x / Screen.width;
                float my = Input.mousePosition.y / Screen.height;
                CameraPlay.DropWater(mx, my, 1.5f, 2f);              
            }
        }

        //////////////////////////////////////////// 1 = 夜视
        if (CurrentFX == 1)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0)) NightVisionFX = 0;
            if (Input.GetKeyDown(KeyCode.Alpha1)) NightVisionFX = 1;
            if (Input.GetKeyDown(KeyCode.Alpha2)) NightVisionFX = 2;
            if (Input.GetKeyDown(KeyCode.Alpha3)) NightVisionFX = 3;
            if (Input.GetKeyDown(KeyCode.Alpha4)) NightVisionFX = 4;
            if (Input.GetKeyDown(KeyCode.Alpha5)) NightVisionFX = 5;
            if (Input.GetKeyDown(KeyCode.Alpha6)) NightVisionFX = 6;
            if (Input.GetKeyDown(KeyCode.Alpha7)) NightVisionFX = 7;
            if (Input.GetKeyDown(KeyCode.Alpha8)) NightVisionFX = 8;
            if (Input.GetKeyDown(KeyCode.Alpha9)) NightVisionFX = 9;

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {

                if (NightVisionFX == 1) CameraPlay.NightVision_ON(CameraPlay.NightVision_Preset.Night_Vision_Classic, 1);
                if (NightVisionFX == 2) CameraPlay.NightVision_ON(CameraPlay.NightVision_Preset.Night_Vision_Full, 1);
                if (NightVisionFX == 3) CameraPlay.NightVision_ON(CameraPlay.NightVision_Preset.Night_Vision_Dark, 1);
                if (NightVisionFX == 4) CameraPlay.NightVision_ON(CameraPlay.NightVision_Preset.Night_Vision_Sharp, 1);
                if (NightVisionFX == 5) CameraPlay.NightVision_ON(CameraPlay.NightVision_Preset.Night_Vision_BlueSky, 1);
                if (NightVisionFX == 6) CameraPlay.NightVision_ON(CameraPlay.NightVision_Preset.Night_Vision_Low_Light, 1);
                if (NightVisionFX == 7) CameraPlay.NightVision_ON(CameraPlay.NightVision_Preset.Night_Vision_Pinky, 1);
                if (NightVisionFX == 8) CameraPlay.NightVision_ON(CameraPlay.NightVision_Preset.Night_Vision_RedBurn, 1);
                if (NightVisionFX == 9) CameraPlay.NightVision_ON(CameraPlay.NightVision_Preset.Night_Vision_PurpleShadow, 1);
              
            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.NightVision_OFF(0.5f);               
            }
        }
        //////////////////////////////////////////// 2 = 地震
        if (CurrentFX == 2)
        {
         
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.EarthQuakeShake(2,30, 2);                
            }
        }

        //////////////////////////////////////////// 3 = 喝醉效果
        if (CurrentFX == 3)
        { 
            if (Input.GetKeyDown(KeyCode.Alpha0)) DrunkFX = 0;
            if (Input.GetKeyDown(KeyCode.Alpha1)) DrunkFX = 1;
            if (Input.GetKeyDown(KeyCode.Alpha2)) DrunkFX = 2;
            if (Input.GetKeyDown(KeyCode.Alpha3)) DrunkFX = 3;
            if (Input.GetKeyDown(KeyCode.Alpha4)) DrunkFX = 4;
            if (Input.GetKeyDown(KeyCode.Alpha5)) DrunkFX = 5;
            if (Input.GetKeyDown(KeyCode.Alpha6)) DrunkFX = 6;
            if (Input.GetKeyDown(KeyCode.Alpha7)) DrunkFX = 7;
            if (Input.GetKeyDown(KeyCode.Alpha8)) DrunkFX = 8;
            if (Input.GetKeyDown(KeyCode.Alpha9)) DrunkFX = 9;

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if (DrunkFX == 0) CameraPlay.Drunk_ON(CameraPlay.Drunk_Preset.Default, 1);
                if (DrunkFX == 1) CameraPlay.Drunk_ON(CameraPlay.Drunk_Preset.Drunk_A_Lot, 1);
                if (DrunkFX == 2) CameraPlay.Drunk_ON(CameraPlay.Drunk_Preset.Drunk_Vodka, 1);
                if (DrunkFX == 3) CameraPlay.Drunk_ON(CameraPlay.Drunk_Preset.Drunk_Poison, 1);
                if (DrunkFX == 4) CameraPlay.Drunk_ON(CameraPlay.Drunk_Preset.Drunk_Yellow, 1);
                if (DrunkFX == 5) CameraPlay.Drunk_ON(CameraPlay.Drunk_Preset.Drunk_Dark, 1);
                if (DrunkFX == 6) CameraPlay.Drunk_ON(CameraPlay.Drunk_Preset.Drunk_Cold, 1);
                if (DrunkFX == 7) CameraPlay.Drunk_ON(CameraPlay.Drunk_Preset.Drunk_Burn, 1);
                if (DrunkFX == 8) CameraPlay.Drunk_ON(CameraPlay.Drunk_Preset.Drunk_Blood, 1);
                if (DrunkFX == 9) CameraPlay.Drunk_ON(CameraPlay.Drunk_Preset.Drunk_To_Much, 1);              

            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.Drunk_OFF(0.5f);               
            }
        }

        //////////////////////////////////////////// 4 = 高斯模糊
        if (CurrentFX == 4)
        {          
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.Blur(5f);                
            }
        }
        //////////////////////////////////////////// 5 = 电视噪波
        if (CurrentFX == 5)
        {            
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.Noise(3f);               
            }
        }
        //////////////////////////////////////////// 6 = 虚化效果
        if (CurrentFX == 6)
        {          
            if (Input.GetMouseButtonDown(0))
            {              
                float mx = Input.mousePosition.x / Screen.width;
                float my = Input.mousePosition.y / Screen.height;
                CameraPlay.Radial(mx, my, 2f, 0.25f);                
            }
        }
        //////////////////////////////////////////// 7 = 聚焦
        if (CurrentFX == 7)
        {         
            if (Input.GetMouseButtonDown(0))
            {               
                float mx = Input.mousePosition.x / Screen.width;
                float my = Input.mousePosition.y / Screen.height;
                CameraPlay.MangaFlash(mx, my, 2f, 5, new Color(1, 1, 1, 1));
               
            }
        }

        //////////////////////////////////////////// 8 = 红外线瞄准镜
        if (CurrentFX == 8)
        {           
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.SniperScope_ON();               
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.SniperScope_OFF();              
            }
        }
        //////////////////////////////////////////// 9 = 黑白配
        if (CurrentFX == 9)
        {           

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.BlackWhite_ON();               
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.BlackWhite_OFF();               
            }
        }
        //////////////////////////////////////////// 10 = 按压内旋
        if (CurrentFX == 10)
        {           
            if (Input.GetMouseButtonDown(0))
            {
                float mx = Input.mousePosition.x / Screen.width;
                float my = Input.mousePosition.y / Screen.height;
                CameraPlay.Pitch(mx, my, 4f, 1.5f); 
            }
        }
        //////////////////////////////////////////// 11 = 腹眼蜂巢
        if (CurrentFX == 11)
        {            

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.FlyVision_ON();               
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.FlyVision_OFF();              
            }
        }
        //////////////////////////////////////////// 12 = 鱼眼
        if (CurrentFX == 12)
        {           
            if (Input.GetMouseButtonDown(0))
            {
                float mx = Input.mousePosition.x / Screen.width;
                float my = Input.mousePosition.y / Screen.height;
                CameraPlay.FishEye(mx, my, 4f, 0.5f);
            }
        }
        //////////////////////////////////////////// 13 = 脉冲波干扰1
        if (CurrentFX == 13)
        {            
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.Glitch(1f);                
            }
        }
        //////////////////////////////////////////// 14 = 脉冲波干扰2
        if (CurrentFX == 14)
        {           
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.Glitch2(2f);               
            }
        }
        //////////////////////////////////////////// 15 = Fade
        if (CurrentFX == 15)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.Fade_ON(Color.black, 1);              
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.Fade_OFF();                
            }
        }
        //////////////////////////////////////////// 16 = 像素化
        if (CurrentFX == 16)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.Pixel_ON(12, 1);                
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.Pixel_OFF();                
            }
        }
        //////////////////////////////////////////// 17 = 彩色
        if (CurrentFX == 17)
        {

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.Colored_ON(Color.magenta, 1);
            }             
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.Colored_OFF();
               
            }
        }
        //////////////////////////////////////////// 18 = 热视
        if (CurrentFX == 18)
        {

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.Thermavision_ON();
              
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.Thermavision_OFF();
            }
        }
        //////////////////////////////////////////// 19 = 黑白效果
        if (CurrentFX == 19)
        {


            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.Infrared_ON();
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.Infrared_OFF();                
            }
        }
        //////////////////////////////////////////// 20 = 宽屏幕
        if (CurrentFX == 20)
        {
          

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.WidescreenH_ON(Color.black, 1,Camera.main);
               
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.WidescreenH_OFF();
              
            }
        }
        //////////////////////////////////////////// 21 = 受击
        if (CurrentFX == 21)
        {
           
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.Hit(Color.red, 0.5f);
                
            }
        }
        //////////////////////////////////////////// 22 = 套色(抖音)
        if (CurrentFX == 22)
        {
           
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.Chromatical(1f);
                
            }
        }
        //////////////////////////////////////////// 23 = 白色闪光
        if (CurrentFX == 23)
        {
            
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.FlashLight(Color.white, 0.5f);
               
            }
        }
        //////////////////////////////////////////// 24 = 凸出
        if (CurrentFX == 24)
        {
           
            if (Input.GetMouseButtonDown(0))
            {
                float mx = Input.mousePosition.x / Screen.width;
                float my = Input.mousePosition.y / Screen.height;
                CameraPlay.Zoom(mx, my, 2f, 0.5f);
               

            }
        }
        //////////////////////////////////////////// 25 = 脉冲波干扰3
        if (CurrentFX == 25)
        {
           
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.Glitch3(2f);
               
            }
        }
        //////////////////////////////////////////// 26 = 子弹孔
        if (CurrentFX == 26)
        {           
            if (Input.GetMouseButtonDown(0))
            {
                float mx = Input.mousePosition.x / Screen.width;
                float my = Input.mousePosition.y / Screen.height;
                CameraPlay.BulletHole(mx, my, 2f, 0.5f);
               

            }
        }
        //////////////////////////////////////////// 27 = 飙血
        if (CurrentFX == 27)
        {            
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.BloodHit(2f, 0.5f);               

            }
        }
        //////////////////////////////////////////// 28 = 雨滴
        if (CurrentFX == 28)
        {         
           

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.RainDrop_ON(2);
              
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.RainDrop_OFF();
               
            }
        }
        //////////////////////////////////////////// 29 = 震荡波
        if (CurrentFX == 29)
        {
           
            if (Input.GetMouseButtonDown(0))
            {
                float mx = Input.mousePosition.x / Screen.width;
                float my = Input.mousePosition.y / Screen.height;
                CameraPlay.Shockwave(mx, my, 1.5f, 2f);
               
            }
        }
        //////////////////////////////////////////// 30 = 渐入渐出
        if (CurrentFX == 30)
        {
           
            if (Input.GetMouseButtonDown(0))
            {
                CameraPlay.FadeInOut(Color.blue, 3f);
                
            }
        }
        //////////////////////////////////////////// 31 = 色彩反转
        if (CurrentFX == 31)
        {
           

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                CameraPlay.Inverse_ON(2);
              
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CameraPlay.Inverse_OFF();
                
            }
        }
        //////////////////////////////////////////// 6 = 内凹
        if (CurrentFX == 32)
        {
           
            if (Input.GetMouseButtonDown(0))
            {
                float mx = Input.mousePosition.x / Screen.width;
                float my = Input.mousePosition.y / Screen.height;
                CameraPlay.Pinch(mx, my, 1f, 1.5f);
                
            }
        }
    }
}
