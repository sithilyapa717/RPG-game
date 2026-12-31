using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Aldermere.Land.Editor
{
    public static class PlayTown
    {
        // Without a Game tab the game runs but nobody can see it: open one beside the Scene tab, and bring it to the front.
        [InitializeOnLoadMethod]
        static void Watch() { EditorApplication.playModeStateChanged-=Show; EditorApplication.playModeStateChanged+=Show; }
        static void Show(PlayModeStateChange change)
        {
            if(change!=PlayModeStateChange.ExitingEditMode || UnityEngine.Application.isBatchMode) return;
            var game=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
            if(game!=null && UnityEngine.Resources.FindObjectsOfTypeAll(game).Length==0) OpenGame();
        }
        [MenuItem("Aldermere/Show the Game tab")]
        static void OpenGame()
        {
            var game=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"); if(game==null) return;
            var open=UnityEngine.Resources.FindObjectsOfTypeAll(game);
            if(open.Length>0) { ((EditorWindow)open[0]).Focus(); return; }
            var dock=typeof(EditorWindow).GetMethods().FirstOrDefault(m=>m.Name=="GetWindow" && m.IsGenericMethodDefinition && m.GetParameters().Length==1 && m.GetParameters()[0].ParameterType==typeof(System.Type[]));
            if(dock!=null) dock.MakeGenericMethod(game).Invoke(null,new object[]{new[]{typeof(SceneView)}}); else EditorWindow.GetWindow(game);
        }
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
