using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public static class MyTool
{
    public static string NumberToMinute(int num)
    {
        string timeStr = "";
        if (num <= 0) return "0分0秒";
        if (num / 60 > 0) timeStr += Mathf.Floor(num / 60).ToString() + "分";
        else timeStr += "0分";
        if (num % 60 < 10) timeStr += "0" + (num % 60) + "秒";
        else timeStr += (num % 60).ToString() + "秒";
        return timeStr;
    }
    public static string ToTimeFormat(this int time)
    {
        int seconds = time;
        int minute = seconds % 3600 / 60;
        seconds = seconds % 3600 % 60;
        return string.Format("{0:D2}:{1:D2}", minute, seconds);
    }

    public static T ToEnum<T>(this string str)
    {
        return (T)Enum.Parse(typeof(T), str);
    }

    /// <summary>
    /// 数组的2个元素位置调换
    /// </summary>
    public static void Swap<T>(this T[] array, int index1, int index2)
    {
        T temp = array[index2];
        array[index2] = array[index1];
        array[index1] = temp;
    }
    /// <summary>
    /// 列表的2个元素位置调换
    /// </summary>
    public static void Swap<T>(this List<T> list, int index1, int index2)
    {
        T temp = list[index2];
        list[index2] = list[index1];
        list[index1] = temp;
    }

    /// <summary>
    /// 乱序排序数组
    /// </summary>
    public static void SortRandom<T>(this T[] array)
    {
        int randomIndex;
        for (int i = array.Length - 1; i > 0; i--)
        {
            randomIndex = Random.Range(0, i);
            array.Swap(randomIndex, i);
        }
    }
    /// <summary>
    /// 乱序排序列表
    /// </summary>
    public static void SortRandom<T>(this List<T> list)
    {
        int randomIndex;
        for (int i = list.Count - 1; i > 0; i--)
        {
            randomIndex = Random.Range(0, i);
            list.Swap(randomIndex, i);
        }
    }

}

