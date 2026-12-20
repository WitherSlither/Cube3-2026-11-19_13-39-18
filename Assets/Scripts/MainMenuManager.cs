using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour //script from Unity Unlocked Youtube tutorial on main menus
{
 public void LoadScene(string name)
    {
        SceneManager.LoadScene(name);
    }
    public void Quit()
    {
        Application.Quit();
    }
}
