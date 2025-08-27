using UnityEngine;
using Unity.Netcode;
public class NetworkStart : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnGUI()
    {
        float w = 200f, h = 40;
        float x = 10f, y = 10f;

        if (GUI.Button(new Rect(x, y, w, h), "Host")) NetworkManager.Singleton.StartHost();
        if (GUI.Button(new Rect(x, y + h + 10, w, h), "Client")) NetworkManager.Singleton.StartClient();
        if (GUI.Button(new Rect(x, y +2 *( h + 10), w, h), "Server")) NetworkManager.Singleton.StartServer();
    }
}
