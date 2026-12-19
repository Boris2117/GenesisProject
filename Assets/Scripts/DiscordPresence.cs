using DiscordRPC;
using UnityEngine;

public class DiscordPresence : MonoBehaviour
{
    [SerializeField] string applicationId = "TU_APPLICATION_ID";
    [SerializeField] string largeImageKey = "tu_key_de_imagen";

    DiscordRpcClient client;

    void Start()
    {
        DontDestroyOnLoad(gameObject);

        client = new DiscordRpcClient(applicationId);
        client.Initialize();

        client.SetPresence(new RichPresence
        {
            Details = "Terminando el final de Efectos.V",
            State = "Terminal de trenes",
            Assets = new Assets
            {
                LargeImageKey = largeImageKey,
                LargeImageText = "Mi juego"
            },
            Timestamps = Timestamps.Now
        });
    }

    public void SetStatus(string details, string state)
    {
        client?.UpdateDetails(details);
        client?.UpdateState(state);
    }

    void OnDestroy()
    {
        client?.Dispose();
    }
}
