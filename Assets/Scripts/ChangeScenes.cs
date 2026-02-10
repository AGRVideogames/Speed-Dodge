using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScenes : MonoBehaviour
{
    public TextMeshProUGUI textoPuntos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void PointsScreen()
    {
        SceneManager.LoadScene("PointsScreen");
        cargarPuntaje();
    }

    public void cargarPuntaje()
    {
        textoPuntos.text = PlayerJump.points.ToString();
    }
}
