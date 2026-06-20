using System.Collections;
using UnityEngine;

namespace ToolHints
{
    public class ChestToolHintController : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0, 1f, 0);
        public float showDistance = 2f;
        public float closeAnimationDuration = 0.5f;

        public Chest chestScript;
        public string levelKey;
        public Animator animator;

        private SpriteRenderer spriteRenderer;
        public Transform player;
        private bool isShowing = false;
        private bool lastKeyState = false;
        private bool forceHide = false;

        void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;

            if (animator == null)
                animator = GetComponent<Animator>();

            spriteRenderer = GetComponent<SpriteRenderer>();

            if (chestScript == null && target != null)
                chestScript = target.GetComponent<Chest>();

            if (string.IsNullOrEmpty(levelKey) && chestScript != null)
                levelKey = chestScript.settings.level;

            isShowing = false;
            lastKeyState = PlayerHasKey();

            if (spriteRenderer != null)
                spriteRenderer.enabled = false;

            Chest.OnChestInteraction += OnChestInteracted;

            StartCoroutine(RefreshAfterSceneLoad());
        }

        private IEnumerator RefreshAfterSceneLoad()
        {
            yield return new WaitForSeconds(0.2f);

            lastKeyState = !PlayerHasKey();

            isShowing = false;
            forceHide = false;
        }

        void OnDestroy()
        {
            Chest.OnChestInteraction -= OnChestInteracted;
        }

        private void OnChestInteracted(string chestLevel)
        {
            if (chestLevel == levelKey)
            {
                forceHide = true;
                if (isShowing)
                {
                    HideHint();
                }
            }
        }

        void Update()
        {
            if (player == null)
            {
                player = GameObject.FindGameObjectWithTag("Player")?.transform;
                if (player == null)
                    return;
            }

            if (target == null)
                return;

            if (IsChestOpened() || forceHide)
            {
                if (isShowing)
                {
                    HideHint();
                }
                return;
            }

            transform.position = target.position + offset;

            float dist = Vector2.Distance(player.position, target.position);
            bool shouldShow = dist <= showDistance;
            bool currentKeyState = PlayerHasKey();
            bool keyStateChanged = currentKeyState != lastKeyState;

            if (shouldShow != isShowing)
            {
                isShowing = shouldShow;

                if (isShowing)
                {
                    ShowHint(currentKeyState);
                }
                else
                {
                    HideHint();
                }
            }
            else if (isShowing && keyStateChanged)
            {
                UpdateHintType(currentKeyState);
            }

            lastKeyState = currentKeyState;
        }

        private bool IsChestOpened()
        {
            if (chestScript != null && !string.IsNullOrEmpty(levelKey))
            {
                int lvl = GetLevelIndex(levelKey);
                if (lvl >= 0 && GameController.Instance.SavedMaps[lvl] == 1)
                    return true;
            }
            return false;
        }

        private bool PlayerHasKey()
        {
            if (chestScript != null)
            {
                if (!string.IsNullOrEmpty(levelKey))
                {
                    int lvl = GetLevelIndex(levelKey);
                    if (lvl >= 0 && GameController.Instance.SavedMaps[lvl] == 1)
                        return false;
                }
            }

            if (!string.IsNullOrEmpty(levelKey) && GameController.Instance.Keys.ContainsKey(levelKey))
            {
                return GameController.Instance.Keys[levelKey];
            }

            return false;
        }

        private int GetLevelIndex(string level)
        {
            return level switch
            {
                "Level1" => 0,
                "Level2" => 1,
                "Level3" => 2,
                "Level4" => 3,
                _ => -1
            };
        }

        private void ShowHint(bool hasKey)
        {
            StopAllCoroutines();

            if (spriteRenderer != null)
                spriteRenderer.enabled = true;

            if (animator != null)
            {
                animator.ResetTrigger("close");
                animator.SetBool("isLocked", !hasKey);
                StartCoroutine(TriggerOpenAfterFrame());
            }
        }

        private System.Collections.IEnumerator TriggerOpenAfterFrame()
        {
            yield return null;
            if (animator != null)
            {
                animator.SetTrigger("open");
            }
        }

        private void UpdateHintType(bool hasKey)
        {
            if (animator != null)
            {
                animator.SetBool("isLocked", !hasKey);
                animator.Update(0f);
            }
        }

        private void HideHint()
        {
            if (animator != null)
            {
                animator.ResetTrigger("open");
                animator.SetTrigger("close");
            }

            StartCoroutine(HideAfterAnimation());
        }

        private IEnumerator HideAfterAnimation()
        {
            yield return new WaitForSeconds(closeAnimationDuration);

            if (spriteRenderer != null)
                spriteRenderer.enabled = false;
        }
    }
}