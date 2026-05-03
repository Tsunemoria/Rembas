using UnityEngine;

public class QuitManager : MonoBehaviour
{
    public void QuitGame()
    {
        // Unity Editöründe test ederken Play modunu durdurur
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        
        // Build alınmış uygulamada (.exe / .app) oyunu tamamen kapatır
        #else
        Application.Quit();
        #endif
    }
}
