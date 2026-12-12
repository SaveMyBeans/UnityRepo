using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class characterscript : MonoBehaviour
{
    public GameObject bulletclonetemplate;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {if (Input.GetKeyDown(KeyCode.Space))
        Instantiate(bulletclonetemplate, transform.position, transform.rotation);
    if (Input.GetKey(KeyCode.W))
        transform.position += 10 * transform.forward * Time.deltaTime;
    if (Input.GetKey(KeyCode.S))
        transform.position -= 10 * transform.forward * Time.deltaTime;
    if (Input.GetKey(KeyCode.A))
        transform.position -= 10 * transform.right * Time.deltaTime;
    if (Input.GetKey(KeyCode.D))
        transform.position += 10 * transform.right * Time.deltaTime;
    
    }
}
