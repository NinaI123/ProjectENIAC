//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using TMPro;

//public class TutorialManager : MonoBehaviour
//{
//    [System.Serializable]
//    public class TutorialStep
//    {
//        public string message;
//        public float duration = 5f;
//        public GameObject highlightTarget; // Optional
//    }

//    public List<TutorialStep> steps;
//    public GameObject tutorialPanel;
//    public TextMeshProUGUI tutorialText;

//    private int currentStepIndex = -1;

//    void Start()
//    {
//        tutorialPanel.SetActive(false);
//        StartCoroutine(RunTutorial());
//    }

//    IEnumerator RunTutorial()
//    {
//        foreach (var step in steps)
//        {
//            currentStepIndex++;

//            // Show popup
//            tutorialText.text = step.message;
//            tutorialPanel.SetActive(true);

//            // Highlight object if needed
//            if (step.highlightTarget != null)
//            {
//                Highlight(step.highlightTarget, true);
//            }

//            yield return new WaitForSeconds(step.duration);

//            if (step.highlightTarget != null)
//            {
//                Highlight(step.highlightTarget, false);
//            }

//            tutorialPanel.SetActive(false);
//        }
//    }

//    void Highlight(GameObject obj, bool enable)
//    {
//        // Example: change color to yellow
//        var renderers = obj.GetComponentsInChildren<Renderer>();
//        foreach (var rend in renderers)
//        {
//            rend.material.color = enable ? Color.yellow : Color.white;
//        }
//    }
//}

//using TMPro;
//using UnityEngine;
//using UnityEngine.UI;

//public class TutorialManager : MonoBehaviour
//{
//    public GameObject tutorialPanel;
//    public TextMeshProUGUI tutorialText;

//    public float displayDuration = 3f;

//    void Start()
//    {
//        FindObjectOfType<TutorialManager>().ShowMessage("Hello from ENIAC tutorial!");
//        HidePopup();
//        FindObjectOfType<TutorialManager>().ShowMessage("Tutorial starts now!");
//    }

//    public void ShowMessage(string message)
//    {
//        tutorialPanel.SetActive(true);
//        tutorialText.text = message;
//        CancelInvoke(); // Cancel any previously scheduled hide
//        Invoke(nameof(HidePopup), displayDuration);
//    }

//    void HidePopup()
//    {
//        tutorialPanel.SetActive(false);
//    }
//}

