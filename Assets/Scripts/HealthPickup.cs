using UnityEngine;
using System.Collections;

public class HealthPickup : MonoBehaviour
{
    public AudioClip collect;               // The sound of the crate being collected.


    //	private Animator anim;					// Reference to the animator component.
    private bool landed;                    // Whether or not the crate has landed.

    private CircleCollider2D collider;


    void Awake()
    {
        collider = GetComponent<CircleCollider2D>();
        collider.enabled = false;
        Invoke("EnableCollider", .5f);
        // Setting up the references.
        //		anim = transform.root.GetComponent<Animator>();
    }

    void EnableCollider()
    {
        collider.enabled = true;
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        // If the player enters the trigger zone...
        if (other.tag == "Player")
        {
            // Only real players can pick up the box
            if (!other.GetComponent<PlayerControl>().isRealPlayer)
                return;

            //transform.parent = other.transform;
            PlayerManager.instance.ShowBoxForTeam(other.GetComponent<PlayerControl>().playerType);


            // Play the collection sound.
            AudioSource.PlayClipAtPoint(collect, transform.position);

            Destroy(gameObject);

        }
        // Otherwise if the crate hits the ground...
        else if (other.tag == "ground" && !landed)
        {
            // ... set the Land animator trigger parameter.
            //			anim.SetTrigger("Land");

            //			transform.parent = null;
            //			gameObject.AddComponent<Rigidbody2D>();
            landed = true;
        }
    }
}
