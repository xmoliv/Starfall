using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayLevel : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("DefaultLevel");
    }
}
