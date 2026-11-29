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
            // Finish editor startup callbacks (including Search indexing) before
            // subscribing the Play Mode runtime error monitor.
            SessionState.SetBool("BlastPuzzle.Validate",false);
            double readyAfter=EditorApplication.timeSinceStartup+2;
            void EnterWhenReady()
            {
                if(EditorApplication.timeSinceStartup<readyAfter||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
                EditorApplication.update-=EnterWhenReady;
                SessionState.SetBool("BlastPuzzle.Validate",true);EditorApplication.EnterPlaymode();
            }
            EditorApplication.update+=EnterWhenReady;
        }
        static void Changed(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("BlastPuzzle.Validate",false))
            {
                var runner=new GameObject("Native gameplay validation");
                if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-blastCampaign")>=0)runner.AddComponent<CampaignReplay>();
                else runner.AddComponent<CheckpointReplay>();
            }
        }
    }
}
