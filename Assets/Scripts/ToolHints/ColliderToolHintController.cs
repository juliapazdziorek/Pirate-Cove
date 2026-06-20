using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ToolHints
{
    public class ColliderToolHintController : MonoBehaviour
    {
        [Header("Hint Settings")]
        public Vector3 offset = new Vector3(0, 1f, 0);
        public float showDistance = 2f;
        public float closeAnimationDuration = 0.5f;

        [Header("Components")]
        public Animator animator;
        public bool playerInside = false;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInside = true;
                ShowTooltip();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInside = false;
                hideTooltip();
            }
        }
        private void ShowTooltip()
        {
            if (SceneManager.GetActiveScene().name == "LevelTutorialScene")
            {
                if (GameController.Instance.Money < 3f)
                {
                    animator.SetBool("isLocked", true);
                }
                else
                {
                    animator.SetBool("isLocked", false);
                }
                animator.SetTrigger("open");
            }
            else
            {
                animator.SetBool("isLocked", false);
                animator.SetTrigger("open");
            }
        }
        private void hideTooltip()
        {
            animator.SetTrigger("close");
        }

    }
}