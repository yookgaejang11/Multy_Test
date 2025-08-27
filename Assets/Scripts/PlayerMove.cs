using UnityEngine;
using Unity.Netcode;
public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        this.gameObject.GetComponent<Renderer>().material.color = Color.red;
    }

    // Update is called once per frame
    void Update()
    {
        float x_pos = Input.GetAxisRaw("Horizontal");
        float y_pos = Input.GetAxisRaw("Vertical");

        Vector3 dir = new Vector3(x_pos,0,y_pos) * speed * Time.deltaTime;

        transform.Translate(dir);
    }
}
