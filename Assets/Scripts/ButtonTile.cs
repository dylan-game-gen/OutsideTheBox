using UnityEngine;

public class ButtonTile : TileLogic
{
    public enum ButtonColor
    {
        Basic,
        Red,
        Yellow,
        Green,
        Blue
    }

    public enum ButtonType
    {
        Eraser,
        Generator
    }

    public ButtonType buttonType;
    public ButtonColor buttonColor;
    public GameObject objectToAffect;
    public BoxMovement boxMovement;

    [SerializeField] private GameObject particles;
    [SerializeField] private AudioClip buttonSoundGood;
    [SerializeField] private AudioClip breakSound;
    [SerializeField] private AudioClip appearSound;
    [SerializeField] private AudioClip buttonSoundBad;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boxMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<BoxMovement>();

        if (!isVisible)
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ButtonPress(string faceColor)
    {
        if (buttonColor == ButtonColor.Red)
        {
            if(faceColor == "Red")
            {
                ButtonEffect();
            }
            else
            {
                SoundManager.instance.PlaySFX(buttonSoundBad, transform, 1);
            }
        }
        else if (buttonColor == ButtonColor.Green)
        {
            if (faceColor == "Green")
            {
                ButtonEffect();
            }
            else
            {
                SoundManager.instance.PlaySFX(buttonSoundBad, transform, 1);
            }
        }
        else if (buttonColor == ButtonColor.Blue)
        {
            if (faceColor == "Blue")
            {
                ButtonEffect();
            }
            else
            {
                SoundManager.instance.PlaySFX(buttonSoundBad, transform, 1);
            }
        }
        else if (buttonColor == ButtonColor.Yellow)
        {
            if (faceColor == "Yellow")
            {
                ButtonEffect();
            }
            else
            {
                SoundManager.instance.PlaySFX(buttonSoundBad, transform, 1);
            }
        }
        else if (buttonColor == ButtonColor.Basic)
        {
            ButtonEffect();
        }

        
    }

    public void ButtonEffect()
    {
        if(objectToAffect != null)
        {
            SoundManager.instance.PlaySFX(buttonSoundGood, transform, 1);
            if (buttonType == ButtonType.Eraser)
            {
                SoundManager.instance.PlaySFX(breakSound, transform, 1);
                Instantiate(particles, objectToAffect.transform.position, Quaternion.identity);
                Destroy(objectToAffect);
            }
            else if (buttonType == ButtonType.Generator)
            {
                SoundManager.instance.PlaySFX(appearSound, transform, 1);
                objectToAffect.SetActive(true);
            }
        } 
    }
}
