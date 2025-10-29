using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetSpawn : MonoBehaviour
{
    public GameObject chest;
    public GameObject tnt;
    private ArrayList spawnPointList = new ArrayList();
    private ArrayList spawnScheduled = new ArrayList();
    private Vector3 position;

    // Start is called before the first frame update
    void Start()
    {
        spawnPointList.Add(new Vector3(21.0f, 1.05f, -3.0f));
        spawnPointList.Add(new Vector3(21.0f, 1.05f, 3.0f));
        spawnPointList.Add(new Vector3(29.0f, 1.05f, 3.0f));
        spawnPointList.Add(new Vector3(29.0f, 1.05f, -3.0f));
        spawnPointList.Add(new Vector3(25f, 1.3f, 0f));

        spawnScheduled.Add(false);
        spawnScheduled.Add(false);
        spawnScheduled.Add(false);
        spawnScheduled.Add(false);
        spawnScheduled.Add(false);

        for (int i = 0; i < spawnPointList.Count; i++)
        {
            position = (Vector3)spawnPointList[i];
            Spawn();
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < spawnPointList.Count; i++) {
            if (!Physics.CheckSphere((Vector3)spawnPointList[i], 1.0f, LayerMask.GetMask("Default")) && !(bool)spawnScheduled[i]) {
                position = (Vector3)spawnPointList[i];
                spawnScheduled[i] = true;
                Invoke("Spawn", 2.0f);
            }
        }
    }
    
    private void Spawn() {
        float target = Random.Range(0, 2);

        if (target == 0)
        {
            Quaternion additionalRotation = Quaternion.Euler(0, 90, 0);
            Quaternion chestRotation = Quaternion.identity * additionalRotation;
            Instantiate(chest, position, chestRotation);
        }

        else if (target == 1)
        {
            Instantiate(tnt, position, Quaternion.identity);
        }

        int index = spawnPointList.IndexOf(position);
        spawnScheduled[index] = false;
    }
}
