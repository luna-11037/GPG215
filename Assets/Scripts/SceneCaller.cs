using UnityEngine;

public class SceneCaller : MonoBehaviour
{
    public void Return()
    {
        SceneManagerScript.Instance.ReturnToStart();
    }

    public void Exit()
    {
        SceneManagerScript.Instance.ExitGame();
    }
}