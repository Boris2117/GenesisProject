using UnityEngine;

public class Barrier : MonoBehaviour
{
    public Transform Player;
    public Collider Barrera;   // cambiá el tipo: ahora es el Collider, no el Transform
    public Material Limit;
    public Material Hue;
    public float nearDist = 0.5f;  
    public float farDist = 6f;     
    public float Distance;
    float Opacity;
    public Collider[] paredes; // las 4
    public float maxOpacity = 0.6f;
    public float fadeSpeed = 2f;
    float currentOpacity;
    void Update()
    {
        Distance = float.MaxValue;
        foreach (var c in paredes)
        {
            Vector3 closest = c.ClosestPoint(Player.position);
            Distance = Mathf.Min(Distance, Vector3.Distance(Player.position, closest));
        }

        float target = 1f - Mathf.InverseLerp(nearDist, farDist, Distance);
        target = Mathf.SmoothStep(0f, 1f, target);

        currentOpacity = Mathf.MoveTowards(currentOpacity, target, fadeSpeed * Time.deltaTime);

        Limit.SetFloat("_Opacity", currentOpacity * maxOpacity);
        Hue.SetFloat("_Saturation", target); // Hue sigue directo, como lo tenías
    }

}
