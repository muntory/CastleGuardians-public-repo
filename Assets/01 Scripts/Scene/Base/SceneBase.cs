using System.Threading.Tasks;

public abstract class SceneBase
{
    public abstract Task<bool> SceneLoading();
    public abstract Task<bool> OnSceneEnter();
    public abstract void OnSceneExit();
}
