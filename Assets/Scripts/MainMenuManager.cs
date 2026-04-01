using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;
using static UnityEngine.AudioSettings;

public class MainMenuManager : MonoBehaviour
{
    public GameObject titleScreen;
    public GameObject selectScreen;
    public GameObject levelSelectScreen;
    public GameObject levelSelectScreen_Mobile;
    public GameObject tutorialScreen;
    public GameObject tutorialScreen_Mobile;
    public MenuBox menuBox;

    public GameObject PlayText;
    public GameObject ContinueText;
    public GameObject LevelText;
    public GameObject QuitText;

    public bool isMobile;
    private bool onTitle = true;
    private bool onLevelSelect = false;

    [SerializeField] private AudioClip moveRSound;
    [SerializeField] private AudioClip moveLSound;
    [SerializeField] private AudioClip menuTheme;
    [SerializeField] private AudioClip pressStart;

    [SerializeField] int targetFPS;

    public enum MenuState
    {
        Play,
        Tutorial,
        LevelSelect,
        Quit
    }

    public enum MainState
    {
        Title,
        Waiting,
        Select,
        Levels,
        HowTo
    }

    public MenuState state;
    public MainState mainState;

    private void Awake()
    {
        if (Application.isMobilePlatform)
        {
            isMobile = true;
            titleScreen.transform.GetChild(1).GetComponent<TMP_Text>().text = "Tap to Continue";
        }
        else
        {
            isMobile = false;
            titleScreen.transform.GetChild(1).GetComponent<TMP_Text>().text = "Press Any Button";
        }

        QualitySettings.vSyncCount = 0; // Disable VSync
        Application.targetFrameRate = targetFPS;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SoundManager.instance.PlayMusic(menuTheme, transform, .9f);
        menuBox = GameObject.FindGameObjectWithTag("MenuBox").GetComponent<MenuBox>();

        int lv = PlayerPrefs.GetInt("Level");

        state = MenuState.Play;


        mainState = MainState.Title;
        
        HideUI();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnSceneLoaded()
    {
        mainState = MainState.Title;
    }

    public void TitleSkip()
    {
        if(mainState == MainState.Title)
        {
            SoundManager.instance.PlaySFX(pressStart, transform, 1);
            mainState = MainState.Waiting;
            titleScreen.transform.GetChild(1).GetComponent<FlashingText>().currentA = 1;
            titleScreen.transform.GetChild(1).GetComponent<FlashingText>().currentVal = FlashingText.alphaVal.GoAway;
            titleScreen.transform.GetChild(0).GetComponent<LogoAnimator>().isAnimating = true;
            StartCoroutine(TitleAnimation());
        }
        
    }

    IEnumerator TitleAnimation()
    {
        yield return new WaitForSeconds(1);
        mainState = MainState.Select;
        titleScreen.SetActive(false);
        selectScreen.SetActive(true);
        if (!isMobile)
        {
            //selectScreen.transform.GetChild(1).gameObject.SetActive(false);
        }
        
    }

    public void MoveBox(InputAction.CallbackContext context)
    {
        if (!menuBox.isSpinning && mainState == MainState.Select)
        {
            if (context.ReadValue<float>() == 1 && context.performed)
            {
                SpinRight();
            }
            else if (context.performed)
            {
                SpinLeft();
            }
        }
    }

    public void SpinRight()
    {
        if (!menuBox.isSpinning)
        {
            SoundManager.instance.PlaySFX(moveRSound, transform, 1);
            state = (MenuState)(((int)state + 1) % 4);
            menuBox.SpinRight();
            HideUI();
        }
    }

    public void SpinLeft()
    {
        if (!menuBox.isSpinning)
        {
            SoundManager.instance.PlaySFX(moveLSound, transform, 1);
            state = (MenuState)(((int)state - 1) % 4);
            if (state < 0) state = (MenuState)3;
            Debug.Log(state.ToString());
            menuBox.SpinLeft();
            HideUI();
        }
    }

    public void HideUI()
    {
        PlayText.SetActive(false);
        ContinueText.SetActive(false);
        LevelText.SetActive(false);
        QuitText.SetActive(false);

        switch (state)
        {
            case MenuState.Play:
                PlayText.SetActive(true);
                break;
            case MenuState.Tutorial:
                ContinueText.SetActive(true);
                break;
            case MenuState.LevelSelect:
                LevelText.SetActive(true);
                break;
            case MenuState.Quit:
                QuitText.SetActive(true);
                break;
        }
    }

    public void PressButton()
    {
        if(mainState == MainState.Select)
        {
            if (state == MenuState.Play)
            {
                ContinueGame();
            }
            else if (state == MenuState.Tutorial)
            {
                MainTutorial();
            }
            else if (state == MenuState.Quit)
            {
                QuitGame();
            }
            else if (state == MenuState.LevelSelect)
            {
                LevelSelect();
            }
            SoundManager.instance.PlaySFX(pressStart, transform, 1);
        }
    }

    public void PressButton(InputAction.CallbackContext context)
    {
        if (context.performed && mainState == MainState.Select)
            {
            if (state == MenuState.Play)
            {
                ContinueGame();
            }
            else if (state == MenuState.Tutorial)
            {
                MainTutorial();
            }
            else if (state == MenuState.Quit)
            {
                QuitGame();
            }
            else if (state == MenuState.LevelSelect)
            {
                LevelSelect();
            }
        }
    }



    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void ContinueGame()
    {
        int lv = PlayerPrefs.GetInt("Level");
        if(lv == 0)
        {
            SceneManager.LoadScene(1);
        }
        else
        {
            SceneManager.LoadScene(PlayerPrefs.GetInt("Level"));
        }
        
    }

    private void MainTutorial()
    {
        if (isMobile)
        {
            tutorialScreen_Mobile.SetActive(true);
        }
        else
        {
            tutorialScreen.SetActive(true);
        }
        selectScreen.SetActive(false);
        mainState = MainState.HowTo;
    }

    public void LevelSelect()
    {
        mainState = MainState.Levels;
        if (isMobile)
        {
            levelSelectScreen_Mobile.SetActive(true);
        }
        else
        {
            levelSelectScreen.SetActive(true);
        }
        selectScreen.SetActive(false);
    }

    public void BackToSelect()
    {
        SoundManager.instance.PlaySFX(pressStart, transform, 1);
        mainState = MainState.Select;
        onLevelSelect = false;
        if (isMobile)
        {
            levelSelectScreen_Mobile.SetActive(false);
            tutorialScreen_Mobile.SetActive(false);
        }
        else
        {
            levelSelectScreen.SetActive(false);
            tutorialScreen.SetActive(false); ;
        }
        selectScreen.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
