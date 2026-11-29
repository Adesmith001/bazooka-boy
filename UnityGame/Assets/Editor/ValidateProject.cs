using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BlastPuzzle.Editor
{
    [InitializeOnLoad]
    public static class ValidateProject
    {
        static ValidateProject() {EditorApplication.playModeStateChanged+=Changed;}
        public static void Run()
        {
            PrepareProject.Create();
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            SessionState.SetBool("BlastPuzzle.Validate",true);EditorApplication.EnterPlaymode();
        }
        static void Changed(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("BlastPuzzle.Validate",false))
                new GameObject("Checkpoint validation").AddComponent<CheckpointReplay>();
        }
    }
}
