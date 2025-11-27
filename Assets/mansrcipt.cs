using UnityEngine;

public class mansrcipt : MonoBehaviour
{
    public GameObject bullet1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bullet1, transform.position, transform.rotation);
        }

    } // rest test
}
