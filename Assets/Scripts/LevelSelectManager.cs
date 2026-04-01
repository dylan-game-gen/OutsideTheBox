using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using NUnit.Framework;
using System.Collections.Generic;

using static System.Net.Mime.MediaTypeNames;
using Unity.VisualScripting;


public class LevelSelectManager : MonoBehaviour
{
    [SerializeField] private GameObject levelButton;
    [SerializeField] private Transform pagesParent;
    [SerializeField] private LevelSelectPage pagePrefab;

    [SerializeField] private int firstLevelIndex = 1;

    [SerializeField] private int buttonsPerPage = 25;
    [SerializeField] private int buttonsPerPage_Mobile = 15;
    [SerializeField] private AudioClip moveRSound;
    [SerializeField] private AudioClip moveLSound;


    private bool isMobile;


    private List<LevelSelectPage> pages = new List<LevelSelectPage>();
    private int currentPage = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(GameObject.FindGameObjectWithTag("MainMenuManager").GetComponent<MainMenuManager>().isMobile)
        {
            GeneratePagesMobile();
        }
        else
        {
            GeneratePages();
        }
        
        ShowPage(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void GeneratePages()
    {
        int totalLevels = SceneManager.sceneCountInBuildSettings - 2;
        int furthestLevel = PlayerPrefs.GetInt("Level", 0);

        LevelSelectPage activePage = null;

        for (int i = 0; i < totalLevels; i++)
        {
            if(i % buttonsPerPage == 0)
            {
                activePage = Instantiate(pagePrefab, pagesParent);
                pages.Add(activePage);
            }
            int levelNumber = i + 1;

            GameObject buttonObj = Instantiate(levelButton, activePage.transform);

            Button button = buttonObj.GetComponent<Button>();
            TMP_Text label = buttonObj.GetComponentInChildren<TMP_Text>();

            bool isUnlocked = levelNumber <= furthestLevel;
            button.interactable = isUnlocked;

            if (label != null )
            {
                label.text = levelNumber.ToString();
            }

            if (isUnlocked)
            {
                button.onClick.AddListener(() => loadLevel(levelNumber));
            }

        }
    }

    private void GeneratePagesMobile()
    {
        int totalLevels = SceneManager.sceneCountInBuildSettings - 1;
        int furthestLevel = PlayerPrefs.GetInt("Level", 0);

        LevelSelectPage activePage = null;

        for (int i = 0; i < totalLevels; i++)
        {
            if (i % buttonsPerPage_Mobile == 0)
            {
                activePage = Instantiate(pagePrefab, pagesParent);
                pages.Add(activePage);
            }
            int levelNumber = i + 1;

            GameObject buttonObj = Instantiate(levelButton, activePage.transform);

            Button button = buttonObj.GetComponent<Button>();
            TMP_Text label = buttonObj.GetComponentInChildren<TMP_Text>();

            bool isUnlocked = levelNumber <= furthestLevel;
            button.interactable = isUnlocked;

            if (label != null)
            {
                label.text = levelNumber.ToString();
            }

            if (isUnlocked)
            {
                button.onClick.AddListener(() => loadLevel(levelNumber));
            }

        }
    }

    private void loadLevel(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);
    }

    public void ShowPage(int pageIndex)
    {
        if (pageIndex < 0 || pageIndex >= pages.Count) return;

        currentPage = pageIndex;

        for(int i = 0;i < pages.Count;i++)
        {
            pages[i].gameObject.SetActive(i == pageIndex);
        }
    }

    public void NextPage()
    {
        SoundManager.instance.PlaySFX(moveRSound, transform, 1);
        ShowPage(currentPage + 1);
    }

    public void PreviousPage()
    {
        SoundManager.instance.PlaySFX(moveLSound, transform, 1);
        ShowPage(currentPage - 1);
    }
}
