using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenLeadboard : MonoBehaviour
{
    public void OpenLeaderboard()
    {
        SceneManager.LoadScene("Leaderboard");
    }
}
