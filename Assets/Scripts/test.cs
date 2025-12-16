using UnityEngine;

public class test : MonoBehaviour
{
    [SerializeField]private int degrees = 1;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
}

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0,degrees,0);
    }
}
