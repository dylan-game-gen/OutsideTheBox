using UnityEngine;

public class EndTile : TileLogic
{
    private GameObject[] lights;
    public bool endActive;
    public Material endActiveMat;
    public Material endInactiveMat;
    [SerializeField] private AudioClip endOnSound;

    private void Awake()
    {
        lights = GameObject.FindGameObjectsWithTag("Ground_Light");

        if (lights.Length > 0)
        {
            endActive = false;
            GetComponent<Renderer>().material = endInactiveMat;
        }
        else
        {
            endActive = true;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!isVisible)
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AnyLightsOn()
    {
        foreach (GameObject l in lights)
        {
            if (l.GetComponent<LightTile>().lightActive)
            {
                return;
            }
        }
        endActive = true;
        GetComponent<Renderer>().material = endActiveMat;
        SoundManager.instance.PlaySFX(endOnSound, transform, 1);

    }
}
