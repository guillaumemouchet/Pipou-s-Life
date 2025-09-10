using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GlowController : MonoBehaviour
{

    [SerializeField]
    private float speed;

    [SerializeField]
    private float intensityRangeHigh;

    [SerializeField]
    private float intensityRangeLow;

    private float minIntensity;

    private float maxIntensity;

    private float targetIntensity;

    private Volume glowVolume = null;
    private Bloom bloom = null;


    //Used to add a Bloom on the stars
    void Start()
    {
        minIntensity = Random.Range(10f, intensityRangeLow);
        maxIntensity = Random.Range(intensityRangeHigh, 30f);

        glowVolume = GetComponent<Volume>();
        VolumeProfile volumeProfile = glowVolume.profile;
        volumeProfile.TryGet(out bloom);
        targetIntensity = maxIntensity; 
    }

    void Update()
    {
        targetIntensity = Mathf.PingPong(Time.time * speed, maxIntensity - minIntensity) + minIntensity;
        bloom.intensity.Override(targetIntensity);
    }
}
