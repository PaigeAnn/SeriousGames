using System.Collections;
using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.UIElements;

// Cat Needs:
// grooming
// hunger
// thirst
// affection
public class CatBehaviorScript : MonoBehaviour
{

    int groomingNeed = 0;
    int hungerNeed = 0;
    int thirstNeed = 0;
    int affectionNeed = 0;

    int groomingLevel= 0;
    int hungerLevel = 0;
    int thirstLevel = 0;
    int affectionLevel = 0;

    public Image groomingBar;
    public Image hungerBar;
    public Image thirstBar;
    public Image affectionBar;

    public GameObject panel;

    public bool hungryCat;
    public bool thirstyCat;
    public bool groomCat;
    public bool loveCat;
    public bool isMeowing = false;

    public Transform hungryCatWay;
    public Transform thirstyCatWay;
    public Transform groomCatWay;
    public Transform loveCatWay;

    public AudioClip hungry;
    public AudioClip thirsty;
    public AudioClip groom;
    public AudioClip love;
    public AudioClip hiss;
    public AudioClip purr;

    public AudioSource audioManager;
  

    Transform currentDestination;

    public Animator anim;
    public SpriteRenderer spriteRenderer;

    public float speed = 3.0f;
    public float distance = 1.0f;
    public float startTime;
    public GameObject barPanel;
    ZoomScript zoomManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        groomingNeed = Random.Range(3, 10);
        hungerNeed = Random.Range(3, 10);
        thirstNeed = Random.Range(3, 10);
        affectionNeed = Random.Range(3, 10);

        groomingLevel = groomingNeed;
        hungerLevel = hungerNeed;
        thirstLevel = thirstNeed;
        affectionLevel = affectionNeed;

        zoomManager = GameObject.FindWithTag("ZoomManager").GetComponent<ZoomScript>();

        StartCoroutine(Decrement());
        //Debug.Log(groomingNeed + ": " + groomingLevel);
        //Debug.Log(hungerNeed + ": " + hungerLevel);
        //Debug.Log(thirstNeed + ": " + thirstLevel);
        //Debug.Log(affectionNeed + ": " + affectionLevel);

        hungryCat = false;
        thirstyCat = false;
        groomCat = false;
        loveCat = false;
        barPanel.SetActive(false);

        anim.SetBool("IsIdle", true);

        ChooseDestination();
    }

    // Update is called once per frame
    void Update()
    {
        if (currentDestination != null)
        {

            anim.SetBool("IsWalking", true);
            anim.SetBool("IsIdle", false);

            transform.position = Vector3.MoveTowards(
                transform.position,
                currentDestination.position,
                speed * Time.deltaTime
            );
            if (currentDestination.position.x < transform.position.x)
            {
                spriteRenderer.flipX = false;
            }
            else if (currentDestination.position.x > transform.position.x)
            {
                spriteRenderer.flipX = true;
            }
            anim.SetBool("IsWalking", true);
        }

        if (hungerLevel == 0 && thirstLevel == 0 && affectionLevel == 0 && groomingLevel == 0)
        {
            WaitForSeconds waitForSeconds = new WaitForSeconds(10);
            audioManager.PlayOneShot(hiss);

            this.gameObject.SetActive(false);
        }

        if (this.transform.position == hungryCatWay.transform.position)
        {
            anim.SetBool("IsWalking", false);
            anim.SetBool("Eat", true );
        }
        else if(this.transform.position ==  thirstyCatWay.transform.position)
        {
            anim.SetBool("IsWalking", false);
            anim.SetBool("Drink", true);
        }
        else if(this.transform.position == loveCatWay.transform.position)
        {
            anim.SetBool("IsWalking", false);
            anim.SetBool("Affect", true);
        }
        else if(this.transform.position == groomCatWay.transform.position)
        {
            anim.SetBool("IsWalking", false);
            anim.SetBool("Groom", true);
        }
    }


    void ChooseDestination()
    {

        int lowestNeed = Mathf.Min(hungerLevel, thirstLevel, groomingLevel, affectionLevel);
        

        if (hungerLevel == lowestNeed)
        {
            
             if (!isMeowing)
             {
                 isMeowing = true;
                 // play audio here
                 audioManager.PlayOneShot(hungry);   
             } 
            currentDestination = hungryCatWay;
            
        }
        else if (thirstLevel == lowestNeed)
        {
            
            if (!isMeowing)
             {
                  isMeowing = true;
                  // play audio here
                  audioManager.PlayOneShot(thirsty);
             }
            currentDestination = thirstyCatWay;
            
        }
        else if (groomingLevel == lowestNeed)
        {
            
            if (!isMeowing)
              {
                  isMeowing = true;
                  // play audio here
                  audioManager.PlayOneShot(groom); 
              } 
            currentDestination = groomCatWay;
            
        }
        else if (affectionLevel == lowestNeed)
        {
            
            if (!isMeowing)
             {
                 isMeowing = true;
                 // play audio here
                 audioManager.PlayOneShot(love);
             }
                currentDestination = loveCatWay;
          
        }

    } //perma locks animation

    public void Activate()
    {
        if(!zoomManager.isZoomed)
        {
            Debug.Log("Activate");
            panel.SetActive(true);
        }

    }
    public void Deactivate()
    {
            Debug.Log("Deactivate");
            panel.SetActive(false);
    }

    IEnumerator Decrement()
    {
        while (true)
        {
            

            if (groomingLevel != 0) groomingLevel -= 1;
            if (hungerLevel != 0) hungerLevel -= 1;
            if (thirstLevel != 0) thirstLevel -= 1;
            if (affectionLevel != 0) affectionLevel -= 1;

            groomingBar.fillAmount = (float)groomingLevel / groomingNeed;
            hungerBar.fillAmount = (float)hungerLevel / hungerNeed;
            thirstBar.fillAmount = (float)thirstLevel / thirstNeed;
            affectionBar.fillAmount = (float)affectionLevel / affectionNeed;


            ChooseDestination();

            //Debug.Log(groomingNeed + ": " + groomingLevel);
            //Debug.Log(hungerNeed + ": " + hungerLevel);
            //Debug.Log(thirstNeed + ": " + thirstLevel);
            //Debug.Log(affectionNeed + ": " + affectionLevel);

            yield return new WaitForSeconds(5.0f);
        }
    }

    
    public void Feed()
    {
        //anim.SetTrigger("Eat");

        if (hungerLevel != hungerNeed)
        {
            hungerLevel = hungerNeed;
            hungerBar.fillAmount = 1f;
            isMeowing = false;
            anim.SetBool("Eat", false);
            //Debug.Log(hungerNeed + ": " + hungerLevel);
            ChooseDestination();
        }
    }

    public void Water()
    {
        //anim.SetTrigger("Drink");
        
        if (thirstLevel != thirstNeed)
        {
            thirstLevel = thirstNeed;
            thirstBar.fillAmount = 1f;
            isMeowing = false;
            anim.SetBool("Drink", false);
            //Debug.Log(thirstNeed + ": " + thirstLevel);
            ChooseDestination();
        }
    }
    
    public void Groom()
    {
        
       //anim.SetTrigger("Groom");

        if (groomingLevel != groomingNeed)
        {
            groomingLevel = groomingNeed;
            groomingBar.fillAmount = 1f;
            isMeowing = false;
            anim.SetBool("Groom", false);
            //Debug.Log(groomingNeed + ": " + groomingLevel);
            ChooseDestination();
        }
    }

    public void Love()
    {
       // anim.SetTrigger("Affect");

        if (affectionLevel != affectionNeed)
        {
            affectionLevel = affectionNeed;
            affectionBar.fillAmount = 1f;
            isMeowing = false;
            anim.SetBool("Affect", false);
            //Debug.Log(affectionNeed + ": " + affectionLevel);
            ChooseDestination();
        }
    }

}
