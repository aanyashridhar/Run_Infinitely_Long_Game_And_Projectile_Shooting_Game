using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CollisionActions : MonoBehaviour
{
    public GameObject coconut;
    public AudioSource chestSound;
    public AudioSource tntSound;
    public AudioSource treeSound;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag.Equals("chest"))
        {
            Destroy(collision.gameObject);

            AudioSource chestSoundPlay = (AudioSource)Instantiate(chestSound);
            chestSoundPlay.Play();
            Destroy(chestSoundPlay, 1.0f);
        }
        else if (collision.collider.tag.Equals("tnt"))
        {
            Destroy(collision.gameObject);
            
            AudioSource tntSoundPlay = (AudioSource)Instantiate(tntSound);
            tntSoundPlay.Play();
            Destroy(tntSoundPlay, 2.0f);
        }
        else if (collision.collider.tag.Equals("palm tree")) {
            GameObject current = Instantiate(coconut, new Vector3(23.0f, 7.5f, 11.0f), Quaternion.identity);
            current.GetComponent<Rigidbody>().AddForce(Vector3.down * 20, ForceMode.Acceleration);
            
            AudioSource treeSoundPlay = (AudioSource)Instantiate(treeSound);
            treeSoundPlay.Play();
            Destroy(treeSoundPlay, 1.0f);
        }
    }
}
