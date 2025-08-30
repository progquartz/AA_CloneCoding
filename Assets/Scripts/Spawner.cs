using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Spawner : MonoBehaviour
{
    public GameObject pinPrefab;
    public int numberOfPins;
    public TextMeshProUGUI pinCountText;
    
    private GameManager gameManager;
    private GameObject nextPin;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        UpdatePinCountText();
        SpawnNextPin();
    }
    
    void Update()
    {
        if (nextPin != null && Input.GetButtonDown("Fire1") && !gameManager.isGameOver)
        {
            FirePin();
        }
    }

    void FirePin()
    {
        numberOfPins--;
        UpdatePinCountText();
        
        nextPin.GetComponent<Pin>().Fire();
        nextPin = null;

        if (numberOfPins > 0)
        {
            Invoke("SpawnNextPin", 0.1f);
        } else {
            StartCoroutine(CheckWinCondition());
        }
    }

    void SpawnNextPin()
    {
        nextPin = Instantiate(pinPrefab, transform.position, transform.rotation);
    }

    void UpdatePinCountText()
    {
        pinCountText.text = numberOfPins.ToString();
    }

    IEnumerator CheckWinCondition()
    {
        // Wait a short moment to see if the last pin causes a game over
        yield return new WaitForSeconds(0.5f);

        if (!gameManager.isGameOver)
        {
            gameManager.WinLevel();
        }
    }
}
