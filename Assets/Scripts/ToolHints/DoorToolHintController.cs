using System.Collections;
using UnityEngine;

namespace ToolHints
{
    public class DoorToolHintController : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0, 1f, 0);
        public float showDistance = 2f;
        public float closeAnimationDuration = 0.5f;

        public DoorInteraction doorScript;
        public string levelKey;
        public float doorPrice;
        public Animator animator;

        private SpriteRenderer spriteRenderer;
        private Transform player;
        private bool isShowing = false;
        private bool lastCanAffordState = false;

        void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;

            if (animator == null)
                animator = GetComponent<Animator>();

            spriteRenderer = GetComponent<SpriteRenderer>();

            if (doorScript == null && target != null)
                doorScript = target.GetComponent<DoorInteraction>();

            if (string.IsNullOrEmpty(levelKey) && doorScript != null)
                levelKey = doorScript.settings.level;

            if (doorPrice == 0 && doorScript != null)
                doorPrice = doorScript.settings.price;

            isShowing = false;
            lastCanAffordState = CanAffordDoorSafe();

            if (spriteRenderer != null)
                spriteRenderer.enabled = false;

            StartCoroutine(RefreshAfterSceneLoad());
        }

        private IEnumerator RefreshAfterSceneLoad()
        {
            yield return new WaitForSeconds(0.2f);

            lastCanAffordState = !CanAffordDoorSafe();

            isShowing = false;
        }

        private bool CanAffordDoorSafe()
        {
            if (GameController.Instance == null)
                return false;
            return CanAffordDoor();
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

            if (GameController.Instance == null)
                return;

            transform.position = target.position + offset;

            float dist = Vector2.Distance(player.position, target.position);
            bool shouldShow = dist <= showDistance;
            bool currentCanAffordState = CanAffordDoor();
            bool affordStateChanged = currentCanAffordState != lastCanAffordState;

            if (shouldShow != isShowing)
            {
                isShowing = shouldShow;

                if (isShowing)
                {
                    ShowHint(currentCanAffordState);
                }
                else
                {
                    HideHint();
                }
            }
            else if (isShowing && affordStateChanged)
            {
                UpdateHintType(currentCanAffordState);
            }

            lastCanAffordState = currentCanAffordState;
        }

        private bool IsDoorOpened()
        {
            if (GameController.Instance == null)
                return false;

            if (doorScript != null && !string.IsNullOrEmpty(levelKey))
            {
                int lvl = GetLevelIndex(levelKey);
                if (lvl >= 0 && GameController.Instance.SavedDoors[lvl] == 1)
                    return true;
            }
            return false;
        }

        private bool CanAffordDoor()
        {
            if (GameController.Instance == null)
                return false;

            if (IsDoorOpened())
                return false;

            int lvl = GetLevelIndex(levelKey);

            if (lvl == 3)
            {
                return GameController.Instance.Maps >= 4;
            }

            if (GameController.Instance.Money < doorPrice)
                return false;

            return CheckDoorPrerequisites(lvl);
        }

        private bool CheckDoorPrerequisites(int lvl)
        {
            if (GameController.Instance == null)
                return false;

            switch (lvl)
            {
                case 0:
                    return true;
                case 1:
                    return GameController.Instance.SavedDoors[0] == 1;
                case 2:
                    return GameController.Instance.SavedDoors[1] == 1;
                case 3:
                    return GameController.Instance.Maps == 4;
                default:
                    return false;
            }
        }

        private int GetLevelIndex(string level)
        {
            return level switch
            {
                "Level1Scene" => 0,
                "Level2Scene" => 1,
                "Level3Scene" => 2,
                "LevelSecretScene" => 3,
                _ => -1
            };
        }

        private void ShowHint(bool canAfford)
        {
            StopAllCoroutines();

            if (spriteRenderer != null)
                spriteRenderer.enabled = true;

            if (animator != null)
            {
                animator.ResetTrigger("close");

                bool isUnlocked = IsDoorOpened() || canAfford;
                animator.SetBool("isLocked", !isUnlocked);

                StartCoroutine(TriggerOpenAfterFrame());
            }
        }

        private IEnumerator TriggerOpenAfterFrame()
        {
            yield return null;
            if (animator != null)
            {
                animator.SetTrigger("open");
            }
        }

        private void UpdateHintType(bool canAfford)
        {
            if (animator != null)
            {
                bool isUnlocked = IsDoorOpened() || canAfford;
                animator.SetBool("isLocked", !isUnlocked);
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