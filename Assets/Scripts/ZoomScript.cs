using UnityEngine;
using UnityEngine.InputSystem;


//HOW TO USE THE ZOOM
//ONLY ONE ZOOMSCRIPT PER SCENE
//CLICK ON A CAT TO ZOOM IN, CLICK ON IT AGAIN TO ZOOM OUT!!!
//also i think clicking on another cat will un-zoom it..?
public class ZoomScript : MonoBehaviour
{
    [SerializeField]
    GameObject gameCamera;
    public bool isZoomed = false;
    //do not set zoom amount to be <= to 0!
    [SerializeField]
    int zoomAmt;

    Vector2 currentCatLocation;
    //this function goes on the cats


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if zoomed on
        if(isZoomed)
        {
            //move the camera to the currently selected cat's position so it follows the cat and then add the zoom amount
            gameCamera.transform.position = new Vector3(currentCatLocation.x, currentCatLocation.y, -10);
            gameCamera.GetComponent<Camera>().orthographicSize = zoomAmt;

        }
        //if not zoomed in, set it back to default
        else
        {
            gameCamera.transform.position = new Vector3(0, 0, -10);
            gameCamera.GetComponent<Camera>().orthographicSize = 5;
        }
    }
    public void Zoom()
    {
        Debug.Log("Meow");
        //if a cat is not already selected, select it
        if (!isZoomed)
        {
            currentCatLocation = gameCamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition);
            isZoomed = true;
        }
        else OutZoom();
    }
    public void OutZoom()
    {
        isZoomed = false;
    }
}
