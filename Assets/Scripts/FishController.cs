using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;

public class FishController : MonoBehaviour
{
    public Vector3 hook;
    private int speed = 3;
    public bool bitten = false;
    private Vector3 basePos;
    private float startTime;
    private bool away = false;
    void Start()
    {
        transform.right = transform.position - hook;
    }
    void Update()
    {
        if(transform.position != hook && !bitten)
        {
            float step = speed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, hook, step);
        } else if(!bitten)
        {
            if(!away)
            {
                bitten = true;
                startTime = Time.time;
                basePos = transform.position;
                InvokeRepeating("Wiggle", 0.1f, 0.1f);
            } else
            {
                Destroy(gameObject);
            }
        }
    }
    private async Task Wiggle()
    {
        transform.position = basePos + new Vector3(Random.Range(-0.02f, 0.02f), Random.Range(-0.02f, 0.02f), 0);
        if(Time.time - startTime > 5.0f)
        {
            await SwimAway();
        }
    }
    public async Task SwimAway()
    {
        CancelInvoke();
        bitten = false;
        speed = 10;
        hook = new Vector3(0, -150, 0);
        transform.right = transform.position - hook;
        away = true;
    }
}
