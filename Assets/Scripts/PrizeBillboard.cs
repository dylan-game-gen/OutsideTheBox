using System.Collections;
using UnityEngine;
using UnityEngine.Animations;

public class PrizeBillboard : MonoBehaviour
{
    public float moveSpeed;
    private Transform target;
    private Vector3 moveTarget;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveTarget = transform.position;
        moveTarget.y += 1;
        target = (GameObject.FindGameObjectWithTag("MainCamera").transform);
        ConstraintSource source = new ConstraintSource()
        {
            sourceTransform = target,
            weight = 1f
        };
        GetComponent<LookAtConstraint>().SetSource(0, source);
        StartCoroutine(PrizeMovement());
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator PrizeMovement()
    {
        yield return new WaitForSeconds(1f);
        while (Vector3.Distance(transform.position, moveTarget) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, moveTarget, moveSpeed * Time.deltaTime);

            yield return null;
        }
        GetComponent<LookAtConstraint>().enabled = false;
    }
}
