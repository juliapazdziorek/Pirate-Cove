using UnityEngine;
using UnityEngine.SceneManagement;

public class NewChestTooltip : MonoBehaviour
{
    public Animator animator;
    public void ShowTooltip()
    {
        if (GameController.Instance.SavedKeys[LevelManager.Instance.GetSceneId(SceneManager.GetActiveScene().name)] == 1)
        {
            animator.SetBool("isLocked", false);
        }
        else
        {
            animator.SetBool("isLocked", true);
        }
        animator.SetTrigger("open");
    }
    public void HideTooltip()
    {
        animator.SetTrigger("close");
    }
}
