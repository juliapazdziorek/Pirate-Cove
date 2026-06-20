using System.Collections;
using UnityEngine;
using EventSystems;

namespace ToolHints
{
    public class FrabToolHintController : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0, 1f, 0);
        public float closeAnimationDuration = 0.5f;

        public Animator animator;

        private SpriteRenderer spriteRenderer;
        public bool isShowing = false;
        public bool messageActive = false;

        void Start()
        {
            if (animator == null)
                animator = GetComponent<Animator>();
            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            isShowing = false;
            messageActive = false;

            if (spriteRenderer != null)
                spriteRenderer.enabled = false;

            StartCoroutine(RefreshAfterSceneLoad());
        }

        private IEnumerator RefreshAfterSceneLoad()
        {
            yield return new WaitForSeconds(0.2f);
            messageActive = false;
            isShowing = false;
        }

        void OnEnable()
        {
            GameEventSystem.OnShowMessage += OnMessageShown;
            GameEventSystem.OnHideMessage += OnMessageHidden;
        }

        void OnDisable()
        {
            GameEventSystem.OnShowMessage -= OnMessageShown;
            GameEventSystem.OnHideMessage -= OnMessageHidden;
        }

        void Update()
        {
            if (target == null)
                return;

            transform.position = target.position + offset;

            if (messageActive && !isShowing)
            {
                ShowHint();
            }
            else if (!messageActive && isShowing)
            {
                HideHint();
            }
        }

        private void OnMessageShown(int messageNumber)
        {
            messageActive = true;
        }

        private void OnMessageHidden()
        {
            messageActive = false;
        }

        private void ShowHint()
        {
            if (target.GetComponent<FrabInteraction>().isTutorial)
            {
                StopAllCoroutines();
                    
                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = true;
                }

                if (animator != null)
                {
                    animator.ResetTrigger("close");
                    animator.SetBool("isLocked", false);
                    animator.SetTrigger("open");
                }

                isShowing = true;
            }
        }

        private void HideHint()
        {
            if (!isShowing)
                return;

            if (animator != null)
            {
                animator.ResetTrigger("open");
                animator.SetTrigger("close");
            }

            if (spriteRenderer != null)
                spriteRenderer.enabled = false;

            isShowing = false;
        }

    }
}