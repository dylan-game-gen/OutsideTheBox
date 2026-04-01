using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class TutorialManager : MonoBehaviour
{
    [System.Serializable]
    public class TutorialStep
    {
        [TextArea(2, 5)]
        public string message;
        public AudioClip clip;
        public float minDisplayTime = 0.2f;
    }

    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject tutorialPanel_Mobile;
    [SerializeField] private TMP_Text tutorialText;
    [SerializeField] private TMP_Text tutorialText_Mobile;
    [SerializeField] private TutorialStep[] steps;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool pauseGameWhileShowing = false;
    [SerializeField] private InputActionReference continueAction;

    private int currentStep = -1;
    private bool tutorialActive = false;
    private bool canAdvance = false;
    private bool isMobile = false;
    private string levelPlayedFlag;

  

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isMobile = GameManager.instance.isMobile;
        tutorialPanel.SetActive(false);
        tutorialPanel_Mobile.SetActive(false);

        levelPlayedFlag = SceneManager.GetActiveScene().name;

        if (playOnStart && steps != null && steps.Length > 0)
        {
            Debug.Log("TOOT");
            StartTutorial();
        }
    }

    private void Update()
    {

    }

    public void StartTutorial()
    {
        if (steps == null || steps.Length == 0)
            return;

        PlayerPrefs.SetString(levelPlayedFlag, "true");
        GameObject.FindGameObjectWithTag("Player").GetComponent<BoxMovement>().ActionMapSwitch("Tutorial");
        tutorialActive = true;
        currentStep = -1;
        if (isMobile)
        {
            GameManager.instance.mobileMenu.SetActive(false);
        }

        if (pauseGameWhileShowing)
            Time.timeScale = 0f;

        ShowNextStep();
    }

    public void OnContinuePressed(InputAction.CallbackContext context)
    {
        if (!tutorialActive || !canAdvance)
            return;

        ShowNextStep();
    }

    private void ShowNextStep()
    {
        SoundManager.instance.StopAllSFX();
        currentStep++;

        if (currentStep >= steps.Length)
        {
            EndTutorial();
            return;
        }

        StopAllCoroutines();
        StartCoroutine(ShowStepRoutine(steps[currentStep]));
    }

    private IEnumerator ShowStepRoutine(TutorialStep step)
    {
        canAdvance = false;
        if (isMobile)
        {
            tutorialPanel_Mobile.SetActive(true);
            tutorialText_Mobile.text = step.message;
        }
        else
        {
            tutorialPanel.SetActive(true);
            tutorialText.text = step.message;
        }
        


            if (step.clip != null)
            {
                SoundManager.instance.PlaySFX(step.clip, transform, 1);
            }

        float timer = 0f;
        while (timer < step.minDisplayTime)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        canAdvance = true;
    }

    private void EndTutorial()
    {
        tutorialActive = false;
        canAdvance = false;
        tutorialPanel.SetActive(false);
        tutorialPanel_Mobile.SetActive(false);

        if (pauseGameWhileShowing)
            Time.timeScale = 1f;

        if (isMobile)
        {
            GameManager.instance.mobileMenu.SetActive(true);
        }

        StartCoroutine(SwitchInput());
    }

    private IEnumerator SwitchInput()
    {
        yield return new WaitForSeconds(0.2f);
        GameObject.FindGameObjectWithTag("Player").GetComponent<BoxMovement>().ActionMapSwitch("Box");
    }
}
