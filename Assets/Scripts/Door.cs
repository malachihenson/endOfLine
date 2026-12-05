using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] public GameObject player;
    [SerializeField] public GameObject globalFade;
    public Door linkedDoor;
    public int exitDir;
    public bool askMode;
    private Vector3 exitVector;
    public bool locked;
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    public void OpenDoor()
    {
        switch(exitDir)
        {
            case 1:
                exitVector = new Vector3(0, 1.5f, 0);
                break;
            case 2:
                exitVector = new Vector3(1.5f, 0, 0);
                break;
            case 3:
                exitVector = new Vector3(0, -1f, 0);
                break;
            case 4:
                exitVector = new Vector3(-1.5f, 0, 0);
                break;
        }
        StartCoroutine(TransitionPlayer());
        //player.transform.position = linkedDoor.gameObject.transform.position + exitVector;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player") && !askMode && collision is BoxCollider2D)
        {
            OpenDoor();
        }
    }
    IEnumerator TransitionPlayer()
    {
        globalFade.SetActive(true);
        globalFade.GetComponent<Animator>().ResetTrigger("Transition");
        globalFade.GetComponent<Animator>().SetTrigger("Transition");
        player.GetComponent<PlayerMove>().movementEnabled = false;
        yield return new WaitForSeconds(1);
        player.transform.position = linkedDoor.gameObject.transform.position + exitVector;
        yield return new WaitForSeconds(1);
        globalFade.SetActive(false);
        player.GetComponent<PlayerMove>().movementEnabled = true;
    }
}
