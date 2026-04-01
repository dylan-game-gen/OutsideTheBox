using System.Collections;
using UnityEngine;

public class MenuBox : MonoBehaviour
{
    public float rotateSpeed;
    public bool isSpinning;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpinRight()
    {
        if (!isSpinning)
        {
            StartCoroutine(SpinRightCo());
        }
        
    }

    public void SpinContinue()
    {
        Quaternion targetRotation = Quaternion.AngleAxis(90, Vector3.up) * transform.rotation;
        transform.rotation = targetRotation;
    }

    public void SpinLeft()
    {
        if (!isSpinning)
        {
            StartCoroutine(SpinLeftCo());
        }
    }

    IEnumerator SpinRightCo()
    {
        Debug.Log("Spinning Right");
        isSpinning = true;
        Quaternion targetRotation = Quaternion.AngleAxis(90, Vector3.up) * transform.rotation;

        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

            yield return null;

        }
        transform.rotation = targetRotation;
        isSpinning = false;
    }

    IEnumerator SpinLeftCo()
    {
        isSpinning = true;
        Quaternion targetRotation = Quaternion.AngleAxis(-90, Vector3.up) * transform.rotation;

        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

            yield return null;

        }
        transform.rotation = targetRotation;
        isSpinning = false;
    }
}
