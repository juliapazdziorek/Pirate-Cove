using UnityEngine;

public class PlayerDataManagement : MonoBehaviour
{
    void Update()
    {
        if (Input.GetButtonDown("Pause"))
        {
            if (UIController.Instance.PausePanel.activeSelf)
                UIController.Instance.HidePause();
            else
                UIController.Instance.ShowPause();
        }
    }

}
