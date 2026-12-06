using UnityEngine;

public class EndWall : MonoBehaviour
{
    [SerializeField] private PlayerMove pm;
    [SerializeField] private GameObject endScreen;
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && collision is BoxCollider2D)
        {
            pm.movementEnabled = false;
            endScreen.SetActive(true);
        }
    }
}
