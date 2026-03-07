using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bulletshooter : MonoBehaviour
{
    public GameObject bulletobj;
    public Transform shootingPoint;
    private float Timer;
    public float resetTimer;
    private playerMovement playerSc;
    // Start is called before the first frame update
    private void Start()
    {
        playerSc = GetComponent<playerMovement>();   
    }

    // Update is called once per frame
    void Update()
    {
        if (playerSc.GameOver == false)
        {


            if (Input.GetKey(KeyCode.Space) && Timer <= 0)
            {
                Instantiate(bulletobj, shootingPoint.position, transform.rotation);
                Timer = resetTimer;
            }
            else
            {
                Timer -= Time.deltaTime;
            }
        }
    }
}
