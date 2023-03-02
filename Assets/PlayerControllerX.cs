using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public float speed = 5.8f;
    public float turnSpeed = 5.8F;
    public float horizontalImput;
    public float verticalImput;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //get the user's vertical input
        horizontalImput = Input.GetAxis("Horizontal");
        verticalImput = Input.GetAxis("Vertical");

        //move the plane forward at a constant rate
        transform.Translate(Vector3.forward * Time.deltaTime * speed * verticalImput);
        transform.transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * horizontalImput);
        
    }
}
