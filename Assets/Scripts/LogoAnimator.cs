using UnityEngine;

public class LogoAnimator : MonoBehaviour
{
    public bool isAnimating;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isAnimating)
        {
            transform.Translate(Vector3.up * 20);
        }
    }
}
