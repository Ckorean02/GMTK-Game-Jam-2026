using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public void LoadLevel()
    {
        AudioManager.Instance.PlayWinSFX();

        SceneManager.LoadScene("Level 1");
    }
}
