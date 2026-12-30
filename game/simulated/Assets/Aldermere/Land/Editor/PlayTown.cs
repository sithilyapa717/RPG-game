using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Aldermere.Land.Editor
{
    public static class PlayTown
    {
        [MenuItem("Aldermere/Play living town")]
        static void Play()
        {
            const string path="Assets/Scenes/Land.unity";
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(SceneManager.GetActiveScene().path!=path)
            {
                if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            }
            EditorApplication.EnterPlaymode();
        }
    }
}
