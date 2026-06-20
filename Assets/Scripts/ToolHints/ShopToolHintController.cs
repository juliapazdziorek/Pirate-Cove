using System.Collections;
using UnityEngine;

namespace ToolHints
{
    public class ShopToolHintController : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0, 1f, 0);
        public float showDistance = 2f;
        public float closeAnimationDuration = 0.5f;
        
        public ShopInteraction shopScript;
        public string potionType;
        public float potionPrice;
        public Animator animator;
        
        private SpriteRenderer spriteRenderer;
        private Transform player;
        private bool isShowing = false;
        private bool lastCanAffordState = false;

        void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            
            if (animator == null)
                animator = GetComponent<Animator>();
                
            spriteRenderer = GetComponent<SpriteRenderer>();
            
            if (shopScript == null && target != null)
                shopScript = target.GetComponent<ShopInteraction>();
                
            if (string.IsNullOrEmpty(potionType) && shopScript != null)
                potionType = shopScript.settings.type;
                
            if (potionPrice == 0 && shopScript != null)
                potionPrice = (float)System.Math.Round(shopScript.settings.price, 1);
            
            isShowing = false;
            lastCanAffordState = CanAffordPotion();
            
            if (spriteRenderer != null)
                spriteRenderer.enabled = false;
                
            StartCoroutine(RefreshAfterSceneLoad());
        }
        
        private IEnumerator RefreshAfterSceneLoad()
        {
            yield return new WaitForSeconds(0.2f);
            
            lastCanAffordState = !CanAffordPotion();
            
            isShowing = false;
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
            bool currentCanAffordState = CanAffordPotion();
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
        
        private bool CanAffordPotion()
        {
            if (GameController.Instance == null)
                return false;
            
            if (GameController.Instance.Money < potionPrice)
                return false;
            
            if (GameController.Instance.SavedDoors[0] == 0)
                return false;
            else if (GameController.Instance.SavedDoors[1] == 0 && GameController.Instance.FinishedLevels[1] == 1)
                return false;
            else if (GameController.Instance.SavedDoors[2] == 0 && GameController.Instance.FinishedLevels[2] == 1)
                return false;
            
            return true;
        }
        
        private void ShowHint(bool canAfford)
        {
            StopAllCoroutines();
            
            if (spriteRenderer != null)
                spriteRenderer.enabled = true;
            
            if (animator != null)
            {
                animator.ResetTrigger("close");
                
                animator.SetBool("isLocked", !canAfford);
                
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
        
        private void UpdateHintType(bool canAfford)
        {
            if (animator != null)
            {
                animator.ResetTrigger("open");
                animator.SetTrigger("close");
                
                animator.SetBool("isLocked", !canAfford);
                
                StartCoroutine(ReopenWithNewState());
            }
        }
        
        private IEnumerator ReopenWithNewState()
        {
            yield return new WaitForSeconds(closeAnimationDuration);
            
            if (animator != null && isShowing)
            {
                animator.SetTrigger("open");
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