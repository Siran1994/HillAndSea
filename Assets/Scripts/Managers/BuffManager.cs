using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public static BuffManager Instance;

    public BuffTable buffTable;
    private void Awake()
    {
        Instance = this;
    }
}
