using UnityEngine;

public class Station : MonoBehaviour
{
    public int stationType;
    public int eventTrigger;
    [SerializeField] private Animator stationAnim;
    public void Activate()
    {
        stationAnim.SetTrigger("Open");
    }
}
