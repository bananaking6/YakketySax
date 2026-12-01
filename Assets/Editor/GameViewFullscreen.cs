using System;
using UnityEditor;
using UnityEngine;

public class FullscreenGameView : EditorWindow
{
    private static EditorWindow fullScreenWindow;

    // Changes the hotkey to F12. The underscore '_' denotes a single functional key.
    [MenuItem("Window/General/True Fullscreen _F12")] 
    public static void ToggleFullscreen()
    {
        if (fullScreenWindow != null)
        {
            fullScreenWindow.Close();
            fullScreenWindow = null;
            return;
        }

        System.Type gameViewType = System.Type.GetType("UnityEditor.GameView,UnityEditor");
        if (gameViewType == null)
        {
            Debug.LogError("Could not find UnityEditor.GameView type.");
            return;
        }

        // Instantiates the GameView instance
        fullScreenWindow = EditorWindow.CreateInstance(gameViewType) as EditorWindow;

        if (fullScreenWindow != null)
        {
            // Forces the dimensions to match the absolute pixel resolution of the monitor
            // This forces it OVER the Windows taskbar and eliminates the top window bar
            Rect mainScreenRect = new Rect(0, 0, Screen.currentResolution.width, Screen.currentResolution.height);
            
            // ShowAsDropDown removes all system borders, titles, OS frames, and taskbar overlap boundaries
            fullScreenWindow.ShowAsDropDown(new Rect(0, 0, 0, 0), new Vector2(mainScreenRect.width, mainScreenRect.height));
            fullScreenWindow.position = mainScreenRect;
            fullScreenWindow.Focus();
        }
    }

    private void OnDisable()
    {
        fullScreenWindow = null;
    }
}
