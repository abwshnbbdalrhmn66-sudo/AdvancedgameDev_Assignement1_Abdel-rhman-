using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemysc : MonoBehaviour
{
    public GameObject target;
    public float speed;
    private playerMovement playerSc;

    public GameObject Explosion;
    // Start is called before the first frame update
   private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        playerSc = target.GetComponent<playerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerSc.GameOver == false)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            GameObject exp = Instantiate(Explosion, transform.position, Quaternion.identity);
            Destroy(gameObject);
            Destroy(collision.gameObject);
            Destroy(exp, 1f);
        }
    }
}
