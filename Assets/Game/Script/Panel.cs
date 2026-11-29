using UnityEngine;
using UnityEngine.SceneManagement;

public class Panel : MonoBehaviour
{
    public void OnTriggerEnter()
    {
        SceneManager.LoadScene(2);
    }
}
