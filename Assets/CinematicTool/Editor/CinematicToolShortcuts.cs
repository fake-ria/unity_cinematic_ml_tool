using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEngine;

public static class CinematicToolShortcuts
{
    // Ctrl+Alt+C (Cmd+Alt+C on Mac). Ctrl+Shift+C is already Unity's Console.
    [Shortcut("Cinematic Tool/Open Window", KeyCode.C,
        ShortcutModifiers.Action | ShortcutModifiers.Alt)]
    private static void OpenWindow() => CinematicToolWindow.ShowWindow();
    // Ctrl+Enter, only while the Scene View has focus.
    [Shortcut("Cinematic Tool/Confirm And Log", typeof(SceneView),
        KeyCode.Return, ShortcutModifiers.Action)]
    private static void ConfirmPlacement()
    {
        // GetWindow would OPEN the window if it were closed: check first.
        if (!EditorWindow.HasOpenInstances<CinematicToolWindow>()) return;
        var win = EditorWindow.GetWindow<CinematicToolWindow>(false, null, false);
        if (win.toolActive) win.ConfirmAndLog();
    }
}

