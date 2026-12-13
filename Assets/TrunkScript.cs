using UnityEngine;

public class TrunkScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float MoveSpeed = 5;
    public float Deadzone = -25;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        transform.position = transform.position + (Vector3.left * MoveSpeed) * Time.deltaTime;

        if(transform.position.x < Deadzone)
        {
            Debug.Log("Trunk Deleted");
            Destroy(gameObject);
        }
    }
}
