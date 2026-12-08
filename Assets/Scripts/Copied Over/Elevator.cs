using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Elevator : MonoBehaviour
{

    public float elevateSpeed;
    public float topFloor;
    private int elevating;
    private float startY;

    // Update is called once per frame

    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            elevating = 1;
        }

    }
    void Start()
    {
        elevating = 0;
        startY = transform.position.y;
    }
    void FixedUpdate()
    {
        if (elevating != 0)
        {
            transform.Translate(new Vector3(0, 0.5f, 0) * Time.deltaTime * elevateSpeed * elevating);
            if (transform.position.y >= topFloor)
            {
                elevating = -1;
            }
            if (transform.position.y < startY)
            {
                elevating = 1;
            }
        }
    }
}
