using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bulletscript : MonoBehaviour
{
    float bulletspeed = 20f;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += bulletspeed * transform.forward * Time.deltaTime;
    }
    private void OnCollisionEnter(Collision collision)
    {
        print("Ouch");
        health possiblevictim = collision.transform.GetComponent<health>();
        if (possiblevictim)
            possiblevictim.takeDamage(25);

    }
}
