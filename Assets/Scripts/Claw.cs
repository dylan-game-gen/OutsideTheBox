using UnityEngine;
using System.Collections;
using TMPro;

public class Claw : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private AudioClip clawSound;
    Animator animator;
    Vector3 targetPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        targetPosition = new Vector3(transform.position.x, transform.position.y - 5, transform.position.z);
        StartCoroutine(MoveClaw());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator MoveClaw()
    {
        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < 1f)
            {
                animator.SetBool("isGrabbing", true);
            }

                yield return null;

        }

        GameObject.FindGameObjectWithTag("Prize").transform.parent = transform;

        targetPosition = new Vector3(transform.position.x, transform.position.y + 5, transform.position.z);
        

        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            yield return null;

        }
    }
}
