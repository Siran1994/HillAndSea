using UnityEditor;
public static class SceneList
{
    [MenuItem("Scene List/Init", priority = 10)]
    public static void Init0() { ScenesMenu.OpenScene("Assets/Scenes/Init.unity"); }
    [MenuItem("Scene List/Main", priority = 10)]
    public static void Main1() { ScenesMenu.OpenScene("Assets/Scenes/Main.unity"); }
    [MenuItem("Scene List/Game", priority = 10)]
    public static void Game2() { ScenesMenu.OpenScene("Assets/Scenes/Game.unity"); }
}
