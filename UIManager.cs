using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
public class UIManager : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI speedText;
    [SerializeField] CarController carController;
    [SerializeField] TextMeshProUGUI distanceText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TextMeshProUGUI maxSpeedText;
    [SerializeField] TextMeshProUGUI totalDistanceText;
    [SerializeField] TextMeshProUGUI totalScoreText;
    [SerializeField] GameObject speedIcon;
    [SerializeField] GameObject distanceIcon;
    [SerializeField] GameObject scoreIcon;

    private float speed = 0f;
    private float distance = 0f;
    private float score = 0f;
    private float maxSpeed = 0f;
    
    void Start()
    {
        gameOverPanel.SetActive(false);
        speedIcon.SetActive(true);
        distanceIcon.SetActive(true);
        scoreIcon.SetActive(true);
        Time.timeScale = 1f;
    }

    public void SetCarController(CarController controller)
    {
        carController = controller;
    }

    void Update()
    {
        if (carController == null)
        {
            return;
        }

        DistanceUI();
        SpeedUI();
        ScoreUI();
        MaxSpeedUI();

    }

    void DistanceUI()
    {
        distance = carController.transform.position.z / 1000;
        distanceText.text = distance.ToString("0.00" + "Km");
    }

    void SpeedUI()
    {
        speed = carController.CarSpeed();
        speedText.text = speed.ToString("0" + "Km/h");
    }

    void ScoreUI()
    {
        score = carController.transform.position.z * 6;
        scoreText.text = score.ToString("0");
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        speedIcon.SetActive(false);
        distanceIcon.SetActive(false);
        scoreIcon.SetActive(false);
        totalScoreText.text = scoreText.text = score.ToString("0");
        totalDistanceText.text = distance.ToString("0.00" + "Km");
    }

    void MaxSpeedUI()
    {
        float currentSpeed = carController.CarSpeed();
        if (currentSpeed > maxSpeed)
        {
            maxSpeed = currentSpeed;
        }
        maxSpeedText.text = maxSpeed.ToString("0" + "Km/h");
    }


    public void TryAgain()
    {
        var currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void GarageButton()
    {
        SceneManager.LoadScene("Garage");
    }

}
