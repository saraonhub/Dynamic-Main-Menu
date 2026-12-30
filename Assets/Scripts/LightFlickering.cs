using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LightFlickering : MonoBehaviour
{
    [SerializeField] SpriteRenderer glow;

    [SerializeField] float minIntensity = 0f;
    [SerializeField] float maxIntensity = 0.3f;

    [SerializeField] float minWait = 0.05f;
    [SerializeField] float maxWait = 0.6f;

    private void OnEnable()
    {
        StartCoroutine(Flicker());
    }
    private IEnumerator Flicker()
    {
        while (true)
        {
            float intensity = Random.Range(0, 2) == 0
                ? minIntensity
                : maxIntensity;

            Color color = glow.color;
            color.a = intensity;
            glow.color = color;

            yield return new WaitForSeconds(
                Random.Range(minWait, maxWait)
            );
        }
    }
}

