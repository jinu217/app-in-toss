using UnityEngine;

public class SceneChangeTester : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("SceneChangeTester: Changing scene.");
            // 다른 인덱스 씬으로 변경
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 0)
            {
                Debug.Log("SceneChangeTester: Changing to scene 1.");
                UnityEngine.SceneManagement.SceneManager.LoadScene(1);
            }
            else 
            {
                Debug.Log("SceneChangeTester: Changing to scene 0.");
                UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            }
        }
    }
}
