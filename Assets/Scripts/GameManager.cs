using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject UI;
    public GameObject pauseMenu;
    public GameObject mobileMenu;
    public GameObject menuButton;
    public GameObject fadeImage;
    public TMP_Text movesText;
    public GameObject player;
    public static GameManager instance;
    public int level;
    public bool isMobile = false;
    public bool hasReloaded = false;

    private GameObject geometry;
    private Vector3 targetPosition;

    [SerializeField] private AudioClip pauseTheme;
    private void Awake()
    {
        // Check if an instance already exists
        if (instance != null && instance != this)
        {
            // If another instance exists, destroy this one
            Destroy(this.gameObject);
        }
        else
        {
            // If no instance exists, set this as the instance
            instance = this;
            // Optional: keep the object alive when loading new scenes
            DontDestroyOnLoad(this.gameObject);
        }

        if (Application.isMobilePlatform)
        {
            isMobile = true;
        }
        else
        {
            isMobile = false;
        }


        level = SceneManager.GetActiveScene().buildIndex;

    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        //SoundManager.instance.PlayMusic(mainTheme, transform, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnSceneLoaded()
    {
        
        level = SceneManager.GetActiveScene().buildIndex;
        if (level > PlayerPrefs.GetInt("Level"))
        {
            PlayerPrefs.SetInt("Level", level);
        }
        UI = GameObject.FindGameObjectWithTag("Canvas_Game");
        movesText = UI.transform.GetChild(0).gameObject.GetComponent<TMP_Text>();
        pauseMenu = UI.transform.GetChild(1).gameObject;
        mobileMenu = UI.transform.GetChild(2).gameObject;
        menuButton = UI.transform.GetChild(3).gameObject;
        fadeImage = UI.transform.GetChild(4).gameObject;
        player = GameObject.FindGameObjectWithTag("Player");

        //Menu Button
        menuButton.GetComponent<Button>().onClick.AddListener(MenuButton);

        //Pause buttons

        Button continueB = pauseMenu.transform.GetChild(1).gameObject.GetComponent<Button>();
        continueB.onClick.AddListener(ContinueButton);

        Button resetB = pauseMenu.transform.GetChild(2).gameObject.GetComponent<Button>();
        resetB.onClick.AddListener(RestartButton);

        Button quitB = pauseMenu.transform.GetChild(3).gameObject.GetComponent<Button>();
        quitB.onClick.AddListener(QuitButton);

        //Mobile Controls
        if (isMobile)
        {
            mobileMenu.SetActive(true);
            mobileMenu.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(player.GetComponent<BoxMovement>().MoveDownBoxMobile);
            mobileMenu.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(player.GetComponent<BoxMovement>().MoveRightBoxMobile);
            mobileMenu.transform.GetChild(2).GetComponent<Button>().onClick.AddListener(player.GetComponent<BoxMovement>().MoveLeftBoxMobile);
            mobileMenu.transform.GetChild(3).GetComponent<Button>().onClick.AddListener(player.GetComponent<BoxMovement>().MoveUpBoxMobile);
            GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>().orthographicSize = 5f;
        }
        else
        {
            mobileMenu.SetActive(false);
            GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>().orthographicSize = 5f;
        }

        LevelBeginner();

    }

    public void MenuButton()
    {
        Menu();
    }

    public void RestartButton()
    {
        player.GetComponent<BoxMovement>().ResetPlayer();
        Time.timeScale = 1.0f;
        player.GetComponent<BoxMovement>().isPaused = false;
        pauseMenu.SetActive(false);
        SoundManager.instance.StopAllMusic();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ContinueButton()
    {
        Time.timeScale = 1.0f;
        player.GetComponent<BoxMovement>().isPaused = false;
        pauseMenu.SetActive(false);
        if (isMobile)
        {
            mobileMenu.SetActive(true);
        }
        SoundManager.instance.StopAllMusic();
    }

    public void QuitButton()
    {
        Destroy(GameManager.instance.gameObject);
        Time.timeScale = 1.0f;
        SoundManager.instance.StopAllMusic();
        SceneManager.LoadScene(0);
    }

    public void Menu(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (pauseMenu != null && pauseMenu.activeSelf)
            {
                pauseMenu.SetActive(false);
                if (isMobile)
                {
                    mobileMenu.SetActive(true);
                }
                player.GetComponent<BoxMovement>().isPaused = false;
                SoundManager.instance.StopAllMusic();
                Time.timeScale = 1.0f;
            }
            else
            {
                mobileMenu.SetActive(false);
                pauseMenu.SetActive(true);
                player.GetComponent<BoxMovement>().isPaused = true;
                SoundManager.instance.PlayMusic(pauseTheme, transform, 1f);
                Time.timeScale = 0f;
            }
            
        }
    }

    public void Menu()
    {
            if (pauseMenu.activeSelf)
            {
                pauseMenu.SetActive(false);
                if (isMobile)
                {
                    mobileMenu.SetActive(true);
                }
                player.GetComponent<BoxMovement>().isPaused = false;
                SoundManager.instance.StopAllMusic();
                Time.timeScale = 1.0f;
            }
            else
            {
                mobileMenu.SetActive(false);
                pauseMenu.SetActive(true);
                player.GetComponent<BoxMovement>().isPaused = true;
                SoundManager.instance.PlayMusic(pauseTheme, transform, 0.5f);
                Time.timeScale = 0f;
            }
    }

    public void LevelEnder()
    {
        StartCoroutine(LevelEnd());
    }

    public void LevelBeginner()
    {
        StartCoroutine(LevelBegin());
    }

    public void LevelReseter()
    {
        StartCoroutine(LevelReset());
    }

    private IEnumerator LevelBegin()
    {
        RawImage img = fadeImage.GetComponent<RawImage>();
        img.color = new Color(img.color.r, img.color.g, img.color.b, 1);
        while (img.color.a > 0)
        {
            img.color = new Color(img.color.r, img.color.g, img.color.b, img.color.a - 0.02f);

            yield return null;
        }
        fadeImage.SetActive(false);
    }
    private IEnumerator LevelEnd()
    {
        fadeImage.SetActive(true);
        RawImage img = fadeImage.GetComponent<RawImage>();
        while (img.color.a < 1f)
        {
            img.color = new Color(img.color.r, img.color.g, img.color.b, img.color.a + 0.02f);

            yield return null;
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private IEnumerator LevelReset()
    {
        fadeImage.SetActive(true);
        RawImage img = fadeImage.GetComponent<RawImage>();
        while (img.color.a < 1f)
        {
            img.color = new Color(img.color.r, img.color.g, img.color.b, img.color.a + 0.04f);

            yield return null;
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
