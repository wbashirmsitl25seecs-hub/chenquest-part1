using UnityEngine;
using UnityEngine.SceneManagement;
public class DestroyButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void DestroyB()
    {
        Destroy(gameObject);
    }

    public void StartScene()
    {
        SceneManager.LoadScene("buttonscn");
    }
    public void NextScene()
    {
        SceneManager.LoadScene("SecondScene");
    }
}
