using UnityEngine;
namespace UI
{
    public class NewBehaviourScript : MonoBehaviour
    {
        // Start is called before the first frame update
        void Awake()
        {

        }
        public void NewGameClicked()
        {
            PlayerPrefs.DeleteAll();
        }
        public void LoadGameClicked() { }
        public void ExitClicked()
        {
            Application.Quit();
        }
    }
}

