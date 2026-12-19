using UnityEngine;

public class Barrier : MonoBehaviour
{
    public Transform Player;
    public Collider Barrera;   // cambiá el tipo: ahora es el Collider, no el Transform
    public Material Limit;
    public float nearDist = 0.5f;  // a esta distancia o menos, opacidad 1
    public float farDist = 6f;     // a esta distancia o más, opacidad 0
    public float Distance;
    float Opacity;
    public Collider[] paredes; // las 4

    void Update()
    {
        Distance = float.MaxValue;
        foreach (var c in paredes)
        {
            Vector3 closest = c.ClosestPoint(Player.position);
            Distance = Mathf.Min(Distance, Vector3.Distance(Player.position, closest));
        }
        float opacity = 1f - Mathf.InverseLerp(nearDist, farDist, Distance);
        Limit.SetFloat("_Opacity", opacity);
    }

}
