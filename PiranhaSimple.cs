using UnityEngine;

public class PiranhaSimple : MonoBehaviour
{
    [Header("Movement")]
    public float hideDownY = -2f;
    public float smoothTime = 0.25f;

    [Header("Detection")]
    public float activateDistance = 3f;

    [Header("Jaw Bones")]
    public Transform jawRight;
    public Transform jawLeft;

    [Header("Right Jaw")]
    public Vector3 rightClosedPos = Vector3.zero;
    public Vector3 rightOpenPos = new Vector3(0.04f, 0.03f, 0f);
    public float rightClosedRotZ = 45f;
    public float rightOpenRotZ = 120f;

    [Header("Left Jaw")]
    public Vector3 leftClosedPos = Vector3.zero;
    public Vector3 leftOpenPos = new Vector3(-0.04f, 0.03f, 0f);
    public float leftClosedRotZ = -45f;
    public float leftOpenRotZ = -120f;

    private Transform player;

    private Vector3 topPos;
    private Vector3 bottomPos;

    private Vector3 velocity;

    private float timer;

    private enum State { Hidden, PopUp, Active }
    private State state;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;

        topPos = transform.localPosition;
        bottomPos = topPos + Vector3.up * hideDownY;

        // стартуем снизу
        transform.localPosition = bottomPos;

        state = State.Hidden;
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        switch (state)
        {
            
            case State.Hidden:

                
                transform.localPosition = Vector3.SmoothDamp(
                    transform.localPosition,
                    bottomPos,
                    ref velocity,
                    smoothTime
                );

                SetJawClosed();

                
                if (dist < activateDistance)
                {
                    state = State.PopUp;

                   
                    transform.localPosition = topPos;
                    velocity = Vector3.zero;

                    timer = 0.05f; 
                }
                break;

           
            case State.PopUp:

                timer -= Time.deltaTime;

                
                SetJawClosed();

                if (timer <= 0f)
                {
                    state = State.Active;
                }
                break;

            
            case State.Active:

                
                SetJawOpen();

                
                if (dist > activateDistance + 1f)
                {
                    state = State.Hidden;
                }
                break;
        }
    }

    
    void SetJawClosed()
    {
        UpdateJaw(jawRight, rightClosedPos, rightClosedPos, rightClosedRotZ, rightClosedRotZ);
        UpdateJaw(jawLeft, leftClosedPos, leftClosedPos, leftClosedRotZ, leftClosedRotZ);
    }

    void SetJawOpen()
    {
        UpdateJaw(jawRight, rightClosedPos, rightOpenPos, rightClosedRotZ, rightOpenRotZ);
        UpdateJaw(jawLeft, leftClosedPos, leftOpenPos, leftClosedRotZ, leftOpenRotZ);
    }

    void UpdateJaw(
        Transform jaw,
        Vector3 closedPos,
        Vector3 openPos,
        float closedRotZ,
        float openRotZ
    )
    {
        if (jaw == null) return;

        jaw.localPosition = Vector3.Lerp(closedPos, openPos, 1f);

        float rotZ = Mathf.Lerp(closedRotZ, openRotZ, 1f);
        jaw.localRotation = Quaternion.Euler(0f, 0f, rotZ);
    }
}