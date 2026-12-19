using UnityEngine;
using System.Collections;
using System;

public class FadeManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static FadeManager Instance { get; private set; }

    [SerializeField] private Material fadeMaterial;
    [SerializeField] private float duration = 1f;

    private static readonly int FadeId = Shader.PropertyToID("_Fade");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // ya hay uno, este sobra
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // opcional: sobrevive al cambio de escena
    }

    private void OnDisable()
    {
        if (Instance == this) fadeMaterial.SetFloat(FadeId, 0f);
    }

   

    public void FadeInOut( float holdTime = 0.1f)
    {
        StartCoroutine(FadeInOutRoutine(holdTime));
    }

    private IEnumerator FadeInOutRoutine(float holdTime)
    {
        yield return Fade(0f, 1f);                    
                                
        yield return new WaitForSecondsRealtime(holdTime); 
        yield return Fade(1f, 0f);                   
    }
    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            fadeMaterial.SetFloat(FadeId, Mathf.SmoothStep(from, to, t / duration));
            yield return null;
        }
        fadeMaterial.SetFloat(FadeId, to);
    }
}
