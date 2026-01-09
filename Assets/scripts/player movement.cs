using UnityEngine;

public class playermovement : MonoBehaviour
{
    float xValue;

    float yValue;

    public float speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Debug.Log("Player movement script has started."); 
    }

    // Update is called once per frame
    void Update()
    {
        xValue = Input.GetAxis("Horizontal");
        yValue = Input.GetAxis("Vertical");

        transform.position += new Vector3(xValue, yValue, 0) * speed * Time.deltaTime;
    }
}
