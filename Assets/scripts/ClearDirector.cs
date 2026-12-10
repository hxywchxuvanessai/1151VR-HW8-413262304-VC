using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearDirector : MonoBehaviour
{
    private bool restarting;

    public void PlayAgain()
    {
        if (restarting) return;
        restarting = true;
        SceneManager.LoadScene("SampleScene");
    }
}
