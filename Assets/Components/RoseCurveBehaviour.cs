using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RoseCurveBehaviour : MonoBehaviour
{
    public Camera Camera;
    public Image Canvas;
    public Shader Shader;
    public float LightPower;

    private int timeOriginId;
    private int lowColorId;
    private int midColorId;
    private int hiColorId;
    private int roseNumeratorId;
    private int roseDenominatorId;

    private void Start()
    {
        Canvas.material.shader = Shader;
        Canvas.material.SetFloat(Shader.PropertyToID("_lightPower"), LightPower);
        timeOriginId = Shader.PropertyToID("_timeOrigin");
        lowColorId = Shader.PropertyToID("_lowColor");
        midColorId = Shader.PropertyToID("_midColor");
        hiColorId = Shader.PropertyToID("_hiColor");
        roseNumeratorId = Shader.PropertyToID("_roseNumerator");
        roseDenominatorId = Shader.PropertyToID("_roseDenominator");
        StartCoroutine(ResfreshRoseCurveParameters());
    }

    private IEnumerator ResfreshRoseCurveParameters()
    {
        long ticksInMinutes;
        for (; ; )
        {
            var material = Canvas.material;
            // set colors by battery info
            Color cautionColor, safeColor;
            switch (SystemInfo.batteryStatus)
            {
                case BatteryStatus.Charging:
                    material.SetColor(lowColorId, Color.green);
                    cautionColor = Color.red;
                    safeColor = Color.blue;
                    break;
                case BatteryStatus.Discharging:
                    material.SetColor(lowColorId, Color.red);
                    cautionColor = Color.green;
                    safeColor = Color.blue;
                    break;
                default:
                    material.SetColor(lowColorId, Color.blue);
                    cautionColor = Color.red;
                    safeColor = Color.green;
                    break;
            }
            if (SystemInfo.batteryLevel == 1f)
            {
                material.SetColor(midColorId, safeColor);
                material.SetColor(hiColorId, cautionColor);
            }
            else
            {
                material.SetColor(midColorId, cautionColor);
                material.SetColor(hiColorId, safeColor);
            }
            // Set the rose curve's parameters
            ticksInMinutes = DateTime.UtcNow.Ticks / TimeSpan.TicksPerMinute;
            DateTime now = DateTime.Now;
            int numerator = now.Hour + now.Minute + 1;
            int denominator = now.Hour + 1;
            float secondsAsFloat = now.Ticks % TimeSpan.TicksPerMinute / (float)TimeSpan.TicksPerSecond;
            material.SetInteger(roseNumeratorId, numerator);
            material.SetInteger(roseDenominatorId, denominator);
            material.SetFloat(timeOriginId, Time.time - Time.timeScale * secondsAsFloat);
            yield return null;
            for (var momentAgo = now; ticksInMinutes == now.Ticks / TimeSpan.TicksPerMinute; momentAgo = now, now = DateTime.UtcNow) {
                if (now.Ticks - momentAgo.Ticks >= TimeSpan.TicksPerSecond / 18) {
                    secondsAsFloat = now.Ticks % TimeSpan.TicksPerMinute / (float)TimeSpan.TicksPerSecond;
                    material.SetFloat(timeOriginId, Time.time - Time.timeScale * secondsAsFloat);
                }
                yield return null;
            }
        }
    }
}
