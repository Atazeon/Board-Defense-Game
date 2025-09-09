using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class defense : MonoBehaviour
{
    [SerializeField] private int damage = 0;
    [SerializeField] private int range = 0;
    [SerializeField] private int interval = 0;
    [SerializeField] private string direction = "f";
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private int bulletForce = 20;
    [SerializeField] private Transform firePoint;
    private int shootCounter = 0;
    private bool active = false;
    private Transform target;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            active = true;
            target = collision.transform;
        }
        
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            active = false;
            target = null;
        }
    }
    private void FixedUpdate()
    {
        if (active)
        {
            if (direction == "a") {
                RotateTowardsTarget();
            }
            Shoot();
        }
        
    }
    void Shoot()
    {
        if (shootCounter == 50*interval)
        {
            shootCounter = 0;
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Rigidbody2D rbb = bullet.GetComponent<Rigidbody2D>();
            rbb.AddForce(firePoint.up * bulletForce, ForceMode2D.Impulse);
            Bullet prefabScript = bullet.GetComponent<Bullet>();
            prefabScript.SetDamage(damage);
        }
        else
        {
            shootCounter++;
        }
    }
    void RotateTowardsTarget()
    {
        Vector3 direction = target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
}
