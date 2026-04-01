using UnityEngine;

public class TileLogic : MonoBehaviour
{
    public enum TileType
    {
        Basic,
        SpinLeft,
        SpinRight,
        Disappearing,
        ConveyorForward,
        ConveyorBack,
        ConveyorLeft,
        ConveyorRight,
        Button,
        Pusher,
        Light,
        End
    }

    public Vector3 conveyorDir;

    public TileType tileType;

    public int touchesLeft;

    public Material texture5;
    public Material texture4;
    public Material texture3;
    public Material texture2;
    public Material texture1;
    public ParticleSystem breakParticle;
    public bool isActive;
    public bool isVisible;
    [SerializeField] public AudioClip disappearSound;
    [SerializeField] public AudioClip disappearLandSound;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (tileType == TileType.ConveyorForward)
        {
            conveyorDir = Vector3.right;
        }
        else if (tileType == TileType.ConveyorBack)
        {
            conveyorDir = Vector3.left;
        }
        else if (tileType == TileType.ConveyorLeft)
        {
            conveyorDir = Vector3.forward;
        }
        else if (tileType == TileType.ConveyorRight)
        {
            conveyorDir = Vector3.back;
        }

        if(tileType == TileType.Disappearing)
        {
            DisappearTexture();
        }

        if (tileType == TileType.End)
        {
            DisappearTexture();
        }

        if (!isVisible)
        {
            Debug.Log("WTF");
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void RemoveTile()
    {
        Instantiate(breakParticle, transform.position, Quaternion.identity);
        SoundManager.instance.PlaySFX(disappearSound, transform, 1);
        Destroy(gameObject);
    }

    public void SubtractTouch()
    {
        touchesLeft--;
        SoundManager.instance.PlaySFX(disappearLandSound, transform, 1);
        DisappearTexture();
    }

    public void DisappearTexture()
    {
        switch (touchesLeft)
        {
            case 1:
                GetComponent<Renderer>().material = texture1;
                break;
            case 2:
                GetComponent<Renderer>().material = texture2;
                break;
            case 3:
                GetComponent<Renderer>().material = texture3;
                break;
            case 4:
                GetComponent<Renderer>().material = texture4;
                break;
            case 5:
                GetComponent<Renderer>().material = texture5;
                break;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.tag == "PlayerTrigger")
        {
            if (tileType == TileType.Disappearing)
            {
                if (touchesLeft <= 0)
                {
                    RemoveTile();
                }
            }
        }
    }

    public void ActivateEndTile()
    {
        isActive = true;

    }

}
