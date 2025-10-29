using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Cannon : MonoBehaviour
{

    public GameObject axe;
    public GameObject sword;
    public GameObject arrow;
    public GameObject cannonBase;
    public GameObject cannonBarrel;
    public GameObject spawnPoint;
    public GameObject pivotPoint;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Fire();
        Rotate();
        Tilt();
    }

    public void Rotate()
    {
        if (Input.GetKey(KeyCode.A))
        {
            transform.RotateAround(pivotPoint.transform.position, Vector3.up, 20 * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.RotateAround(pivotPoint.transform.position, Vector3.down, 20 * Time.deltaTime);
        }
    }

    public void Tilt()
    {
        if (Input.GetKey(KeyCode.S) && (cannonBarrel.transform.position.y - 0.5 > cannonBase.transform.position.y || cannonBarrel.transform.position.x <= 0))
        {
            cannonBarrel.transform.RotateAround(pivotPoint.transform.position, Vector3.back, 20 * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.W) && (cannonBarrel.transform.position.y - 0.5 > cannonBase.transform.position.y || cannonBarrel.transform.position.x >= 0))
        {
            cannonBarrel.transform.RotateAround(pivotPoint.transform.position, Vector3.forward, 20 * Time.deltaTime);
        }
    }
    
    public void Fire()
    {
        if (Input.GetKeyDown("1") || Input.GetKeyDown(KeyCode.Keypad1))
        {
            GameObject current = Instantiate(axe, spawnPoint.transform.position, cannonBarrel.transform.rotation);
            current.GetComponent<Rigidbody>().AddForce(spawnPoint.transform.position * 9, ForceMode.Impulse);
        }
        if (Input.GetKeyDown("2") || Input.GetKeyDown(KeyCode.Keypad2))
        {
            Quaternion additionalRotation = Quaternion.Euler(180, 0, 0);
            Quaternion swordRotation = cannonBarrel.transform.rotation * additionalRotation;
            GameObject current = Instantiate(sword, spawnPoint.transform.position, swordRotation);
            current.GetComponent<Rigidbody>().AddForce(spawnPoint.transform.position * 6, ForceMode.Impulse);
        }
        if (Input.GetKeyDown("3") || Input.GetKeyDown(KeyCode.Keypad3))
        {
            Quaternion additionalRotation = Quaternion.Euler(270, 0, 0);
            Quaternion arrowRotation = cannonBarrel.transform.rotation * additionalRotation;

            Vector3 arrow1Position = new Vector3(spawnPoint.transform.position.x, spawnPoint.transform.position.y - (float)0.2, spawnPoint.transform.position.z);
            GameObject arrow1 = Instantiate(arrow, arrow1Position, arrowRotation);
            arrow1.GetComponent<Rigidbody>().AddForce(spawnPoint.transform.position * 6, ForceMode.Impulse);

            Vector3 arrow2Position = new Vector3(spawnPoint.transform.position.x, spawnPoint.transform.position.y + (float)0.2, spawnPoint.transform.position.z);
            GameObject arrow2 = Instantiate(arrow, arrow2Position, arrowRotation);
            arrow2.GetComponent<Rigidbody>().AddForce(spawnPoint.transform.position * 6, ForceMode.Impulse);

            Vector3 arrow3Position = new Vector3(spawnPoint.transform.position.x - (float)0.2, spawnPoint.transform.position.y, spawnPoint.transform.position.z);
            GameObject arrow3 = Instantiate(arrow, arrow3Position, arrowRotation);
            arrow3.GetComponent<Rigidbody>().AddForce(spawnPoint.transform.position * 6, ForceMode.Impulse);

            Vector3 arrow4Position = new Vector3(spawnPoint.transform.position.x  + (float)0.2, spawnPoint.transform.position.y, spawnPoint.transform.position.z);
            GameObject arrow4 = Instantiate(arrow, arrow4Position, arrowRotation);
            arrow4.GetComponent<Rigidbody>().AddForce(spawnPoint.transform.position * 6, ForceMode.Impulse);
        }
    }
}
