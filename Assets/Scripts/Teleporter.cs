using UnityEngine;

public class Teleporter : TileLogic
{
    public GameObject linkedTeleporter;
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
}
