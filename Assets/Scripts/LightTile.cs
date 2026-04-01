using Unity.VisualScripting;
using UnityEngine;

public class LightTile : TileLogic
{
    public bool lightActive = true;
    public Material unlitMat;
    private GameObject[] lights;
    public GameObject end;
    
    [SerializeField] private AudioClip lightSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lights = GameObject.FindGameObjectsWithTag("Ground_Light");
        end = GameObject.FindGameObjectWithTag("Ground_End");

        if (!isVisible)
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "PlayerTrigger" && lightActive)
        {
            SoundManager.instance.PlaySFX(lightSound, transform, 1);
            GetComponent<Renderer>().material = unlitMat;
            transform.GetChild(0).gameObject.SetActive(false);
            lightActive = false;
            end.GetComponent<EndTile>().AnyLightsOn();
        }
    }

    
}
