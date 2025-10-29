using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject hoop;
    public GameObject menu;
    public GameObject projectileInstructions;
    private GameObject instructions;
    public GameObject runInstructions;
    bool menuOn;
    bool instructionsOn;
    bool paused;

    // Start is called before the first frame update
    void Start()
    {
        menuOn = false;
        instructionsOn = false;
        paused = false;

        //Run Scene set up
        if (SceneManager.GetActiveScene().name == "Run") {
            for (int z = 40; z <= 2000; z += 20)
            {
                int x = Random.Range(-3, 3);
                int y = Random.Range(0, 7);
                Instantiate(hoop, new Vector3(x, y, z), new Quaternion());
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            menuOn = !menuOn;
        }

        menu.SetActive(menuOn);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; //editor runs
#else
        Application.Quit(); //build
#endif
    }

    public void ProjectileScene()
    {
        SceneManager.LoadScene("Projectile");
    }

    public void RunScene()
    {
        SceneManager.LoadScene("Run");
    }

    public void ShowInstructions() {
        instructionsOn = !instructionsOn;

        if (instructionsOn) {
            if (SceneManager.GetActiveScene().name == "Projectile") {
                instructions = Instantiate(projectileInstructions);
            }
            if (SceneManager.GetActiveScene().name == "Run") {
                instructions = Instantiate(runInstructions);
            }
        }
        else {
            Destroy(instructions);
        }
    }

    public void Pause() {
        if (paused == false) {
            Time.timeScale = 0;
            paused = true;
        }
        else if (paused == true) {
            Time.timeScale = 1;
            paused = false;
        }
    }
}
