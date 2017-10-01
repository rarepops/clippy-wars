using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using XInputDotNetPure; // Required in C#

public enum PlayerTypes
{
    Player1,
    Player2,
    COUNT
}

public class PlayerControl : MonoBehaviour
{
    [HideInInspector]
    public bool facingRight = true;         // For determining which way the player is currently facing.
    [HideInInspector]
    public bool jump = false;               // Condition for whether the player should jump.

    public const float MAX_DELAY = 0.8f;
    public const float MIN_DELAY = 0.2f;

    GamePadState state;
    GamePadState prevState;

    public PlayerTypes playerType;
    public bool isRealPlayer;
    public bool hasBox;
    public float attackRadius = 1.0f;
    public GameObject dummyBox;
    public GameObject realBox;
    public LayerMask playerMask;


    public float moveForce = 365f;          // Amount of force added to move the player left and right.
    public float maxSpeed = 5f;             // The fastest the player can travel in the x axis.
    public AudioClip[] jumpClips;           // Array of clips for when the player jumps.
    public float jumpForce = 1000f;         // Amount of force added when the player jumps.
    public AudioClip[] taunts;              // Array of clips for when the player taunts.
    public float tauntProbability = 50f;    // Chance of a taunt happening.
    public float tauntDelay = 1f;           // Delay for when the taunt should happen.
    public LayerMask groundLayers;

    private int tauntIndex;                 // The index of the taunts array indicating the most recent taunt.
    private Transform groundCheck;          // A position marking where to check if the player is grounded.
    private bool grounded = false;          // Whether or not the player is grounded.
    private Animator anim;                  // Reference to the player's animator component.
    private float delay = 0.0f;
    private float delayTimer;


    private string horizontalAxis = "Horizontal";
    private string jumpInput = "Jump";
    private string attackButton = "Attack";

    private Queue<float> input = new Queue<float>();

    void Awake()
    {
        PlayerManager.instance.AddPlayer(this);

        // Setting up references.
        groundCheck = transform.Find("groundCheck");
        anim = GetComponent<Animator>();

        switch (playerType)
        {
            case PlayerTypes.Player1:
                horizontalAxis += "1";
                jumpInput += "1";
                attackButton += "1";
                break;
            case PlayerTypes.Player2:
                horizontalAxis += "2";
                jumpInput += "2";
                attackButton += "2";
                break;
        }
    }


    public void MakeSlave()
    {
        delay = Random.Range(MIN_DELAY, MAX_DELAY);
        isRealPlayer = false;

        delayTimer = delay;
    }


    public void MakeRealPlayer()
    {
        isRealPlayer = true;

        delay = 0f;

        delayTimer = delay;
    }

    void Update()
    {
        prevState = state;
        state = GamePad.GetState((PlayerIndex)playerType);

        // The player is grounded if a linecast to the groundcheck position hits anything on the ground layer.
        grounded = Physics2D.Linecast(transform.position, groundCheck.position, groundLayers);

        // If the jump button is pressed and the player is grounded then the player should jump.
        if (prevState.IsConnected)
        {
            if (prevState.Buttons.A == ButtonState.Released && state.Buttons.A == ButtonState.Pressed && grounded)
                Invoke("Jump", delay);
        }
        else
        { 
            if (Input.GetButtonDown(jumpInput) && grounded)
                Invoke("Jump", delay);
        }

        if (prevState.IsConnected)
        {
            if (prevState.Buttons.B == ButtonState.Pressed && state.Buttons.B == ButtonState.Released && grounded && isRealPlayer)
                Attack();
        }
        else
        { 
            if (Input.GetButtonUp(attackButton) && grounded && isRealPlayer)
                Attack();
        }
    }

    void Jump()
    {
        if (grounded)
            jump = true;
    }


    void Attack()
    {
        //		Debug.Log(gameObject.name + " is attacking");
        Collider2D[] othersInRange = Physics2D.OverlapCircleAll(transform.position, attackRadius, playerMask);//.OverlapSphere(transform.position, attackRadius, playerMask);
                                                                                                              //		Debug.Log(othersInRange.Length);
        foreach (Collider2D collider in othersInRange)
        {
            //			Debug.Log(collider.gameObject.name);
            PlayerControl player = collider.gameObject.GetComponent<PlayerControl>();
            if (player.playerType != playerType)
            {
                Debug.Log(gameObject.name + " is attacking " + player.gameObject.name);
                player.GetAttacked();
                //				Debug.Log("Found target");
            }

        }

    }

    void FixedUpdate()
    {
        float h;
        // Cache the horizontal input.
        if (prevState.IsConnected)
            h = prevState.ThumbSticks.Left.X;
        else
            h = Input.GetAxis(horizontalAxis);


        if (!isRealPlayer)
        {
            input.Enqueue(h);

            delayTimer -= Time.deltaTime;
            if (delayTimer > 0)
                return;

            h = input.Dequeue();
        }

        // The Speed animator parameter is set to the absolute value of the horizontal input.
        anim.SetFloat("Speed", Mathf.Abs(h));

        // If the player is changing direction (h has a different sign to velocity.x) or hasn't reached maxSpeed yet...
        if (h * GetComponent<Rigidbody2D>().velocity.x < maxSpeed)
            // ... add a force to the player.
            GetComponent<Rigidbody2D>().AddForce(Vector2.right * h * moveForce);

        // If the player's horizontal velocity is greater than the maxSpeed...
        if (Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x) > maxSpeed)
            // ... set the player's velocity to the maxSpeed in the x axis.
            GetComponent<Rigidbody2D>().velocity = new Vector2(Mathf.Sign(GetComponent<Rigidbody2D>().velocity.x) * maxSpeed, GetComponent<Rigidbody2D>().velocity.y);

        // If the input is moving the player right and the player is facing left...
        if (h > 0 && !facingRight)
            // ... flip the player.
            Flip();
        // Otherwise if the input is moving the player left and the player is facing right...
        else if (h < 0 && facingRight)
            // ... flip the player.
            Flip();

        // If the player should jump...
        if (jump)
        {
            // Set the Jump animator trigger parameter.
            anim.SetTrigger("Jump");

            // Play a random jump audio clip.
            int i = Random.Range(0, jumpClips.Length);
            AudioSource.PlayClipAtPoint(jumpClips[i], transform.position);

            // Add a vertical force to the player.
            GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, jumpForce));

            // Make sure the player can't jump again until the jump conditions from Update are satisfied.
            jump = false;
        }
    }

    void Move()
    {

    }


    void Flip()
    {
        // Switch the way the player is labelled as facing.
        facingRight = !facingRight;

        // Multiply the player's x local scale by -1.
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }


    public IEnumerator Taunt()
    {
        // Check the random chance of taunting.
        float tauntChance = Random.Range(0f, 100f);
        if (tauntChance > tauntProbability)
        {
            // Wait for tauntDelay number of seconds.
            yield return new WaitForSeconds(tauntDelay);

            // If there is no clip currently playing.
            if (!GetComponent<AudioSource>().isPlaying)
            {
                // Choose a random, but different taunt.
                tauntIndex = TauntRandom();

                // Play the new taunt.
                GetComponent<AudioSource>().clip = taunts[tauntIndex];
                GetComponent<AudioSource>().Play();
            }
        }
    }


    int TauntRandom()
    {
        // Choose a random index of the taunts array.
        int i = Random.Range(0, taunts.Length);

        // If it's the same as the previous taunt...
        if (i == tauntIndex)
            // ... try another random taunt.
            return TauntRandom();
        else
            // Otherwise return this index.
            return i;
    }


    public void ShowBox()
    {
        SomeName(true);
    }

    public void HideBox()
    {
        SomeName(false);
    }

    void SomeName(bool enable)
    {
        //		if (isRealPlayer)
        //			return;

        if (isRealPlayer)
            hasBox = enable;

        dummyBox.SetActive(enable);
    }


    public void GetAttacked()
    {
        //		Debug.Log(gameObject.name);
        if (!isRealPlayer)
        {
            Debug.Log("Got attacked  but  I am fake anyways");
            return;
        }


        if (!hasBox)
        {
            Debug.Log("I got attacked but do not have the box");
            return;
        }

        Debug.Log("Dropping box");
        PlayerManager.instance.HideBoxForTeam(playerType);

        // Drop box
        GameObject go = Instantiate(realBox, transform.position + Vector3.up, Quaternion.identity) as GameObject;
        go.GetComponent<Rigidbody2D>().velocity = (Vector2.up * 13 + 10 * ((Random.value > 0.5f) ? Vector2.left : Vector2.right));
        Debug.Log("Boom");
    }
}
