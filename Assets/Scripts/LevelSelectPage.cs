using UnityEngine;

public class LevelSelectPage : MonoBehaviour
{
    [SerializeField] private Transform gridParent;
    public Transform GridParent => gridParent;

    private void Awake()
    {
        gridParent = GameObject.FindGameObjectWithTag("LevelSelectPages").transform;
    }
}
