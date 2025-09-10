
using UnityEngine;

public class StarController : MonoBehaviour
{
    [SerializeField]
    private Light starPunctLight;

    [SerializeField]
    private float maxHeight;

    [SerializeField]
    private AnimationCurve speedCurve ;

    [SerializeField] 
    private float speedMultiplier;

    [SerializeField]
    private float positionVariance;

    private bool atHeight;

    public bool finishedQuest = false;
    private Vector3 targetPosition;
    private Vector3 velocity = Vector3.zero;

    // Start is called before the first frame update
    void Start()
    {
        atHeight = false;

        // Calculate random target position
        float xPos = Random.Range(-positionVariance, positionVariance);
        float yPos = Random.Range(-positionVariance, positionVariance);
        targetPosition = new Vector3(xPos, yPos+maxHeight, this.transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        if (finishedQuest)
        { 
            if (!atHeight)
            {
                if (starPunctLight.transform.position.y >= maxHeight)
                {
                    atHeight = true;
                }
                else
                {
                    //float maxSpeed = speedCurve.Evaluate(starPunctLight.transform.position.y) * speedMultiplier;
                    starPunctLight.transform.position = Vector3.SmoothDamp(starPunctLight.transform.position, targetPosition, ref velocity, speedMultiplier);
                }
            } 
        }
    }
}



