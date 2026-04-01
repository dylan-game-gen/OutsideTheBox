using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using UnityEngine.Windows;

public class BoxMovement : MonoBehaviour
{
    public Vector2 input;
    public float moveSpeed;
    public float rotateSpeed;
    public float jiggleSpeed;
    public LayerMask groundMask;
    public LayerMask wallMask;
    public GameObject bottom;
    public int moves;
    public GameObject prize;
    public GameObject claw;
    public Texture2D[] prizeTexture;
    public int startingMoves;
    public TMP_Text movesText;
    public int pusherMoves = 0;
    private bool isMoving = false;
    private bool isFalling = false;
    public bool isPushing = false;
    private bool justPushed = false;
    private bool isTeleporting = false;
    private bool hasWon = false;
    private bool wallDetected = false;
    private bool pushersInLevel = false;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private Transform axis;
    private Vector3 startingPosition;
    private Quaternion startingRotation;
    private PlayerControls controls;

    public bool isPaused = false;

    public float loseForce;
    public Mesh smashedBox;

    public enum BoxSide
    {
        Top,
        Bottom,
        Red,
        Green,
        Blue,
        Yellow
    }

    public BoxSide sideUp = BoxSide.Top;
    public BoxSide sideDown = BoxSide.Bottom;

    //Audio Clips
    [SerializeField] private AudioClip moveFSound;
    [SerializeField] private AudioClip moveBSound;
    [SerializeField] private AudioClip moveLSound;
    [SerializeField] private AudioClip moveRSound;
    [SerializeField] private AudioClip conveyorSound;
    [SerializeField] private AudioClip teleportSound;
    [SerializeField] private AudioClip pusherSound;
    [SerializeField] private AudioClip spinLeftSound;
    [SerializeField] private AudioClip spinRightSound;
    [SerializeField] private AudioClip wallSound;
    [SerializeField] private AudioClip[] hitSounds;

    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;
    [SerializeField] private AudioClip fallSound;

    private void Awake()
    {
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Enable();
        controls.Box.Menu.performed += Menu;
      
    }

    private void OnDisable()
    {
        controls.Box.Menu.performed -= Menu;
        controls.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] pushers = GameObject.FindGameObjectsWithTag("Ground_Pusher");
        if(pushers.Length > 0)
        {
            pushersInLevel = true;
        }

        movesText = GameObject.FindGameObjectWithTag("Text_MoveRemaining").GetComponent<TMP_Text>();
        startingPosition = transform.position;
        startingRotation = transform.rotation;
        movesText.text = "Moves Remaining: " + moves;
        startingMoves = moves;

        GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>().OnSceneLoaded();

    }

    // Update is called once per frame
    void Update()
    {

    }

    //Mobile Control Methods
    public void MoveDownBoxMobile()
    {
        MoveBox(Vector2.down);
    }
    public void MoveUpBoxMobile()
    {
        MoveBox(Vector2.up);
    }
    public void MoveLeftBoxMobile()
    {
        MoveBox(Vector2.left);
    }
    public void MoveRightBoxMobile()
    {
        MoveBox(Vector2.right);
    }

    public void MoveBox(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();

        if (context.performed && !isMoving && !isFalling && !isPushing && !isTeleporting && !hasWon && !isPaused)
        {
            if (input == Vector2.up && !DetectTileInFront(Vector3.right, Quaternion.AngleAxis(90, Vector3.back) * transform.rotation))
            {
                targetPosition = transform.position + Vector3.right;
                targetRotation = Quaternion.AngleAxis(90, Vector3.back) * transform.rotation;
                SoundManager.instance.PlaySFX(moveFSound, transform, 1);
            }
            else if (input == Vector2.down && !DetectTileInFront(Vector3.left, Quaternion.AngleAxis(90, Vector3.forward) * transform.rotation))
            {
                targetPosition = transform.position + Vector3.left;
                targetRotation = Quaternion.AngleAxis(90, Vector3.forward) * transform.rotation;
                SoundManager.instance.PlaySFX(moveBSound, transform, 1);
            }
            else if (input == Vector2.left && !DetectTileInFront(Vector3.forward, Quaternion.AngleAxis(90, Vector3.right) * transform.rotation))
            {
                targetPosition = transform.position + Vector3.forward;
                targetRotation = Quaternion.AngleAxis(90, Vector3.right) * transform.rotation;
                SoundManager.instance.PlaySFX(moveLSound, transform, 1);
            }
            else if (input == Vector2.right && !DetectTileInFront(Vector3.back, Quaternion.AngleAxis(90, Vector3.left) * transform.rotation))
            {
                targetPosition = transform.position + Vector3.back;
                targetRotation = Quaternion.AngleAxis(90, Vector3.left) * transform.rotation;
                SoundManager.instance.PlaySFX(moveRSound, transform, 1);
            }

            if (!wallDetected)
            {
                //Check what is under the box
                StartCoroutine(MoveAndRotate());
            }
            wallDetected = false;
  
        }

    }

    public void MoveBox(Vector2 input)
    {
        if (!isMoving && !isFalling && !isPushing && !isTeleporting && !hasWon && !isPaused)
        {
            if (input == Vector2.up && !DetectTileInFront(Vector3.right, Quaternion.AngleAxis(90, Vector3.back) * transform.rotation))
            {
                targetPosition = transform.position + Vector3.right;
                targetRotation = Quaternion.AngleAxis(90, Vector3.back) * transform.rotation;
                SoundManager.instance.PlaySFX(moveFSound, transform, 1);
            }
            else if (input == Vector2.down && !DetectTileInFront(Vector3.left, Quaternion.AngleAxis(90, Vector3.forward) * transform.rotation))
            {
                targetPosition = transform.position + Vector3.left;
                targetRotation = Quaternion.AngleAxis(90, Vector3.forward) * transform.rotation;
                SoundManager.instance.PlaySFX(moveBSound, transform, 1);
            }
            else if (input == Vector2.left && !DetectTileInFront(Vector3.forward, Quaternion.AngleAxis(90, Vector3.right) * transform.rotation))
            {
                targetPosition = transform.position + Vector3.forward;
                targetRotation = Quaternion.AngleAxis(90, Vector3.right) * transform.rotation;
                SoundManager.instance.PlaySFX(moveLSound, transform, 1);
            }
            else if (input == Vector2.right && !DetectTileInFront(Vector3.back, Quaternion.AngleAxis(90, Vector3.left) * transform.rotation))
            {
                targetPosition = transform.position + Vector3.back;
                targetRotation = Quaternion.AngleAxis(90, Vector3.left) * transform.rotation;
                SoundManager.instance.PlaySFX(moveRSound, transform, 1);
            }

            if (!wallDetected)
            {
                //Check what is under the box
                StartCoroutine(MoveAndRotate());
            }
            wallDetected = false;

        }

    }

    IEnumerator MoveAndRotate()
    {
        isMoving = true;

        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

            yield return null;

        }

        transform.position = targetPosition;
        transform.rotation = targetRotation;
        isMoving = false;

        DetectTileUnder();
    }

    IEnumerator MoveOnly(Vector3 target)
    {
        isMoving = true;
        Debug.Log("Conveyor Move");

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, target, moveSpeed * Time.deltaTime);

            yield return null;

        }

        transform.position = target;
        isMoving = false;

        DetectTileUnder();
    }

    IEnumerator RotateOnly()
    {
        isMoving = true;
        Debug.Log("Spinning");

        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

            yield return null;

        }

        transform.rotation = targetRotation;
        isMoving = false;

    }

    private void DetectTileUnder()
    {
        moves--;
        movesText.text = "Moves Remaining: " + moves;
        FacingUp();

        Debug.DrawRay(transform.position - new Vector3(0, 10, 0), 20 * Vector3.down, Color.red, 1f);
        RaycastHit hit;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, 1f, groundMask))
        {
            //What object is under the player?
            switch (hit.collider.gameObject.tag)
            {
                case "Ground_Basic":
                    break;
                case "Ground_SpinRight":
                    targetRotation = Quaternion.AngleAxis(90, Vector3.up) * transform.rotation;
                    SoundManager.instance.PlaySFX(spinRightSound, transform, 1);
                    StartCoroutine(RotateOnly());
                    break;
                case "Ground_SpinLeft":
                    targetRotation = Quaternion.AngleAxis(-90, Vector3.up) * transform.rotation;
                    SoundManager.instance.PlaySFX(spinLeftSound, transform, 1);
                    StartCoroutine(RotateOnly());
                    break;
                case "Ground_Disappearing":
                    hit.collider.gameObject.GetComponent<TileLogic>().SubtractTouch();
                    break;
                case "Ground_Conveyor":
                    StartCoroutine(MoveOnly(transform.position + hit.collider.gameObject.GetComponent<TileLogic>().conveyorDir));
                    SoundManager.instance.PlaySFX(conveyorSound, transform, 1);
                    break;
                case "Ground_Button":
                    hit.collider.gameObject.GetComponent<ButtonTile>().ButtonPress(sideDown.ToString()); 
                    break;
                case "Ground_Teleporter":
                    StartCoroutine(Teleport(hit.collider.gameObject.GetComponent<Teleporter>().linkedTeleporter.transform.position));
                    break;
                case "Ground_End":
                    Debug.Log("End");
                    EndCheck();
                    break;
                case null:
                    break;
            }

            if (moves <= 0 && !hasWon)
            {
                Debug.Log("Out of Moves");
                SoundManager.instance.PlaySFX(loseSound, transform, 1);
                isFalling = true;
                GetComponent<Rigidbody>().isKinematic = false;
                GetComponent<Rigidbody>().AddForce(Vector3.up * loseForce);
                StartCoroutine(Reset());
            }

            if (!justPushed)
            {
                pusherMoves++;
            }
            else
            {
                justPushed = false;
            }
            if (pushersInLevel && pusherMoves != 0 && pusherMoves % 3 == 0 && hit.collider.gameObject.tag != "Ground_Conveyor")
            {
                StartCoroutine(PusherMovement());
            }
            
        }
        else
        {
            Fall();
        }
    }

    private bool DetectTileInFront(Vector3 frontRay, Quaternion jiggleAngle)
    {
        Debug.DrawRay(transform.position, frontRay, Color.red, 1f);
        RaycastHit hit;

        if (Physics.Raycast(transform.position, frontRay, out hit, 1f, wallMask))
        {
            wallDetected = true;
            StartCoroutine(TryMove(jiggleAngle));
            return true;
        }
        else
        {
            return false;
        }
    }

    private void FacingUp()
    {
        Vector3 worldUp = Vector3.up;

        float upDot = Vector3.Dot(transform.up, worldUp);
        sideUp = BoxSide.Green;
        sideDown = BoxSide.Red;
        float max = upDot;

        if(Vector3.Dot(-transform.up, worldUp) > max)
        {
            max = Vector3.Dot(-transform.up, worldUp);
            sideUp = BoxSide.Red;
            sideDown = BoxSide.Green;
        }
        if (Vector3.Dot(transform.right, worldUp) > max)
        {
            max = Vector3.Dot(transform.right, worldUp);
            sideUp = BoxSide.Blue;
            sideDown = BoxSide.Yellow;
        }
        if (Vector3.Dot(-transform.right, worldUp) > max)
        {
            max = Vector3.Dot(-transform.right, worldUp);
            sideUp = BoxSide.Yellow;
            sideDown = BoxSide.Blue;
        }
        if (Vector3.Dot(transform.forward, worldUp) > max)
        {
            max = Vector3.Dot(transform.forward, worldUp);
            sideUp = BoxSide.Top;
            sideDown = BoxSide.Bottom;
        }
        if (Vector3.Dot(-transform.forward, worldUp) > max)
        {
            max = Vector3.Dot(-transform.forward, worldUp);
            sideUp = BoxSide.Bottom;
            sideDown = BoxSide.Top;
        }
        
    }

    private void EndCheck()
    {
        EndTile end = GameObject.FindGameObjectWithTag("Ground_End").GetComponent<EndTile>();
        if (sideUp == BoxSide.Top && moves >= 0 && end.endActive)
        {
            Debug.Log("Winner");
            StartCoroutine(Victory());
        }
        else
        {
            SoundManager.instance.PlaySFX(loseSound, transform, 1);
            isFalling = true;
            GetComponent<Rigidbody>().isKinematic = false;
            GetComponent<Rigidbody>().AddForceAtPosition(Vector3.up * loseForce, Vector3.forward * loseForce);
            StartCoroutine(Reset());
        }
    }

    private void Fall()
    {
        isFalling = true;
        GetComponent<Rigidbody>().isKinematic = false;
        SoundManager.instance.PlaySFX(fallSound, transform, 1);
        StartCoroutine(Reset());
    }

    public void ActionMapSwitch(string mapName)
    {
        GetComponent<PlayerInput>().SwitchCurrentActionMap(mapName);
    }

  

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.transform.tag == "Ground_PusherEnd" && collision.gameObject.GetComponentInParent<Pusher>().isPushing)
        {
            Vector3 dir = collision.transform.position - transform.position;
            dir = transform.position - dir.normalized;
            StartCoroutine(MoveOnly(dir));
            justPushed = true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Ground" && isFalling)
        {
            GetComponent<MeshFilter>().mesh = smashedBox;
            SoundManager.instance.PlayRandomSFX(hitSounds, transform, .5f);
        }
        
    }

    public void ResetPlayer()
    {
        isMoving = true;
        isFalling = false;
        isMoving = false;
        moves = startingMoves;
    }

    private void Menu(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            GameManager.instance.Menu();
        }
    }

    IEnumerator PusherMovement()
    {
        isPushing = true;
        yield return new WaitUntil(() => !isTeleporting && !isMoving);

        GameObject[] pushers = GameObject.FindGameObjectsWithTag("Ground_Pusher");
        SoundManager.instance.PlaySFX(pusherSound, transform, 1);
        foreach (GameObject p in pushers)
        {
            p.GetComponent<Pusher>().AnimatePusher(this.gameObject);
        }
        
    }

    IEnumerator Teleport(Vector3 pos)
    {
        isTeleporting = true;
        pos.y += 1;
        yield return new WaitForSeconds(.75f);
        SoundManager.instance.PlaySFX(teleportSound, transform, 1);
        yield return new WaitForSeconds(.25f);
        transform.position = pos;
        isTeleporting = false;
    }

    IEnumerator TryMove(Quaternion jiggleRot)
    {
        isMoving = true;
        Quaternion originalRot = transform.rotation;

        SoundManager.instance.PlaySFX(wallSound, transform, 1);

        while (Mathf.Abs(Quaternion.Dot(transform.rotation, jiggleRot)) < 0.8f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, jiggleRot, jiggleSpeed * Time.deltaTime);

            yield return null;

        }

        while (Mathf.Abs(Quaternion.Dot(transform.rotation, originalRot)) < 0.8f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, originalRot, jiggleSpeed * Time.deltaTime);

            yield return null;

        }

        transform.rotation = originalRot;
        isMoving = false;
    }

     IEnumerator Reset()
    {
        GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CameraScript>().isFollowing = false;
        GameManager.instance.hasReloaded = true;
        isMoving = true;
        yield return new WaitForSeconds(2f);
        isFalling = false;
        isMoving = false;
        moves = startingMoves;
        GameManager.instance.LevelReseter();
    }

    IEnumerator Victory()
    {
        hasWon = true;
        SoundManager.instance.PlaySFX(winSound, transform, 1);

        transform.GetChild(3).gameObject.SetActive(true);
        GetComponent<MeshFilter>().mesh = null;
        transform.GetChild(3).GetComponent<Animator>().SetBool("isOpening", true);

        Instantiate(prize, transform.position, transform.rotation);
        GameObject sceneClaw = Instantiate(claw, new Vector3(transform.position.x, transform.position.y + 14, transform.position.z), Quaternion.identity);
        sceneClaw.transform.Rotate(new Vector3(0, -22.5f, 0));

        prize.GetComponent<Renderer>().sharedMaterial.mainTexture = prizeTexture[(int)Random.Range(0, prizeTexture.Length - 1)];

        yield return new WaitForSeconds(3f);
        isFalling = false;
        GetComponent<Rigidbody>().isKinematic = true;
        GameManager.instance.LevelEnder();
    }
}