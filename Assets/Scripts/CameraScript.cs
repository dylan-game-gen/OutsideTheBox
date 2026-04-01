using System.Collections;
using TMPro;
using UnityEngine;
using static Unity.VectorGraphics.VectorUtils;
using static UnityEngine.AudioSettings;

public class CameraScript : MonoBehaviour
{
    public GameObject player;
    public float smoothSpeed;
    public Vector3 offset;
    public Vector3 offset_Mobile;
    public bool isFollowing = true;
    private bool isMobile = false;
    private Vector3 targetPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        
        //transform.position = new Vector3(transform.position.x - 10, transform.position.y, transform.position.z);

        //StartCoroutine(LevelStart());
        if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.WindowsEditor)
        {
            transform.position = player.transform.position - offset_Mobile;
            isMobile = true;
        }
        else
        {
            transform.position = player.transform.position - offset;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isFollowing)
        {
            if (isMobile)
            {
                transform.position = Vector3.Lerp(transform.position, player.transform.position - offset_Mobile, smoothSpeed * Time.deltaTime);
            }
            else
            {
                transform.position = Vector3.Lerp(transform.position, player.transform.position - offset, smoothSpeed * Time.deltaTime);
            }
            
        }
    }
    private IEnumerator LevelStart()
    {
        targetPosition = new Vector3(transform.position.x + 10, transform.position.y, transform.position.z);
        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, 1 * Time.deltaTime);
            yield return null;
        }
        isFollowing = true;
        transform.position = targetPosition;
    }

    public void LevelEnder()
    {
        StartCoroutine(LevelEnd());
    }
    private IEnumerator LevelEnd()
    {
        isFollowing = false;
        targetPosition = new Vector3(transform.position.x + 20, transform.position.y, transform.position.z);
        while (Vector3.Distance(transform.position, targetPosition) > 1f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, 1 * Time.deltaTime);
            yield return null;
        }
      
    }

}
