using TMPro;
using UnityEngine;

public class FlashingText : MonoBehaviour
{
    public enum alphaVal
    {
        Shrinking,
        Growing,
        GoAway
    }

    public alphaVal currentVal;
    public float minA;
    public float maxA;
    public float currentA;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        minA = 0.2f;
        maxA = 1.0f;
        currentA = 1.0f;
        currentVal = alphaVal.Shrinking;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(currentVal == alphaVal.Shrinking)
        {
            currentA = currentA - 0.01f;
            GetComponent<TMP_Text>().color = new Color(Color.white.r, Color.white.g, Color.white.b, currentA);
            if(currentA <= minA)
            {
                currentVal = alphaVal.Growing;
            }
        }
        else if (currentVal == alphaVal.Growing)
        {
            currentA = currentA + 0.01f;
            GetComponent<TMP_Text>().color = new Color(Color.white.r, Color.white.g, Color.white.b, currentA);
            if (currentA >= maxA)
            {
                currentVal = alphaVal.Shrinking;
            }
        }
        else if (currentVal == alphaVal.GoAway)
        {
            currentA = currentA - 0.01f;
            GetComponent<TMP_Text>().color = new Color(Color.white.r, Color.white.g, Color.white.b, currentA);
        }
    }
}
