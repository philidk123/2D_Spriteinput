using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem; //Vi skal bruge ''inputsystem'' library

public class PlayerMovement : MonoBehaviour
{

    private Vector2 movement; //Vi vil gemme det ''vector2'' der kommer ind, når brugeren trykker på wsad, inde på movement'
    private Rigidbody2D myBody; //Vi skal bruge ''rigidbody2d'' componenten, så vi kan bevæge vores spiller
    private Animator myAnimator; //Vi skal bruge ''animator'' componenten, så vi kan animere vores spiller

    [SerializeField] private int speed = 5; //Vi laver en ''int'' der hedder speed, som vi kan ændre i inspector -> hastigheden

    private void Awake() //awake kører kun en gang når programmet starter
    {
        myBody = GetComponent<Rigidbody2D>(); //her henter vi ''rigidbody2d'' componenten og gemmer den inde i ''myBody''
        myAnimator = GetComponent<Animator>(); //her henter vi ''animator'' componenten og gemmer den inde i ''myAnimator''
    }

    private void OnMovement(InputValue value) //denne funktion kører når der kommer input fra brugeren -> inputsystem value
    {
        movement = value.Get<Vector2>(); //her henter vi ''vector2'' dataen fra inputtet og gemmer det inde i ''movement''

        if (movement.x != 0 || movement.y != 0)
        {



            myAnimator.SetFloat("x", movement.x); //her sætter vi ''x'' parameteren i animatoren til at være lig med ''movement.x''
            myAnimator.SetFloat("y", movement.y); //her sætter vi ''y'' parameteren i animatoren til at være lig med ''movement.y''
            myAnimator.SetBool("isWalking", true);

        }
        else
        {
            myAnimator.SetBool("isWalking", false);
        }

    }

    


  
 
    private void FixedUpdate() //jsaflakdfjalksdfj
{
        myBody.linearVelocity = movement * speed; //her sætter vi ''rigidbody2d'' componentens velocity til at være lig med ''movement'' * ''speed''
    }

}
