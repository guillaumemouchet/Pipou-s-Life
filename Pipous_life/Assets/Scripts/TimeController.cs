using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Rendering;

public class TimeController : MonoBehaviour
{

    [SerializeField]
    private float timeMultiplier;

    [SerializeField]
    private float startHour;

    [SerializeField]
    private GameObject timeText;
    
    [SerializeField]
    private Light sunLight;

    [SerializeField]
    private float sunriseHour;

    [SerializeField]
    private float sunsetHour;

    [SerializeField]
    private Color dayAmbientLight;

    [SerializeField]
    private Color nightAmbientLight;

    [SerializeField]
    private Color dayFogColor;

    [SerializeField]
    private Color nightFogColor;

    [SerializeField]
    private AnimationCurve lightChangeCurve;
    [SerializeField] private AnimationCurve fogDensityChangeCurve;

    [SerializeField]
    private float maxSunLightIntensity;

    [SerializeField]
    private Light moonLight;

    [SerializeField]
    private float maxMoonLightIntensity;



    private DateTime currentTime;

    private TimeSpan sunriseTime;

    private TimeSpan sunsetTime;

    // Start is called before the first frame update
    void Start()
    {
        currentTime = DateTime.Now.Date + TimeSpan.FromHours(startHour);
        sunriseTime = TimeSpan.FromHours(sunriseHour);
        sunsetTime = TimeSpan.FromHours(sunsetHour);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTimeOfDay();
        RotateSunAndMoon();
        UpdateLightSettings();
    }

    private void UpdateTimeOfDay()
    {
        currentTime = currentTime.AddSeconds(Time.deltaTime * timeMultiplier);
        timeText.GetComponent<TextMeshPro>().text = currentTime.ToString("HH:mm");
    }

    private void UpdateLightSettings()
    {
        float dotProduct = Vector3.Dot(sunLight.transform.forward, Vector3.down);
        // if the sun is pointing down  =  1
        // if the sun is pointing horiz =  0
        // if the sun is pointing up    = -1
        // Flag for day/night time
        float lerpFactor = lightChangeCurve.Evaluate(dotProduct);
        sunLight.intensity = Mathf.Lerp(0, maxSunLightIntensity, lerpFactor);
        moonLight.intensity = Mathf.Lerp(maxMoonLightIntensity, 0, lerpFactor);
        TimeSpan timeSinceMidnight = currentTime - currentTime.Date;
        int minutesSinceMidnight = (int)timeSinceMidnight.TotalMinutes;
        float totalMinutesInDay = 24 * 60;
        float evaluation = fogDensityChangeCurve.Evaluate(minutesSinceMidnight / totalMinutesInDay);
        RenderSettings.fogDensity = evaluation >= 0 ? evaluation : 0;
        RenderSettings.ambientLight = Color.Lerp(nightAmbientLight, dayAmbientLight, lerpFactor);
        RenderSettings.fogColor = Color.Lerp(nightFogColor, dayFogColor, lerpFactor);
    }


    private TimeSpan CalculateTimeDifference(TimeSpan fromTime, TimeSpan toTime)
    {
        TimeSpan difference = toTime - fromTime;
        if (difference.TotalSeconds < 0)
        {
            difference += TimeSpan.FromHours(24);
        }
        return difference;
    }

    private void RotateSunAndMoon()
    {
        float sunLightRotation;
        float moonLightRotation;

        if (currentTime.TimeOfDay > sunriseTime && currentTime.TimeOfDay < sunsetTime)
        {
            // Day
            TimeSpan sunriseToSunsetDuration = CalculateTimeDifference(sunriseTime, sunsetTime);
            TimeSpan timeSinceSunrise = CalculateTimeDifference(sunriseTime, currentTime.TimeOfDay);

            double percentage = timeSinceSunrise.TotalMinutes / sunriseToSunsetDuration.TotalMinutes;
            // Linear interpolation to find a degree from a percentage
            sunLightRotation = Mathf.Lerp(0, 180, (float)percentage);
            moonLightRotation = Mathf.Lerp(180, 360, (float)percentage);
        }
        else
        {
            // Night
            TimeSpan sunsetToSunriseDuration = CalculateTimeDifference(sunsetTime, sunriseTime);
            TimeSpan timeSinceSunset = CalculateTimeDifference(sunsetTime, currentTime.TimeOfDay);

            double percentage = timeSinceSunset.TotalMinutes / sunsetToSunriseDuration.TotalMinutes;
            // Linear interpolation to find a degree from a percentage
            sunLightRotation = Mathf.Lerp(180, 360, (float)percentage);
            moonLightRotation = Mathf.Lerp(0, 180, (float)percentage);
        }

        // Passing Vector3.right to have the sun rotate around the x axis (from West to East)
        sunLight.transform.rotation = Quaternion.AngleAxis(sunLightRotation, Vector3.right);
        moonLight.transform.rotation = Quaternion.AngleAxis(moonLightRotation, Vector3.right);
    }
}