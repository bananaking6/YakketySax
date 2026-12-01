using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonHandler : MonoBehaviour
{
    public void RestartVoid()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
