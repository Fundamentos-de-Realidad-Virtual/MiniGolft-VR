using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private int currentHoleNumber = 0;
    public List <Transform> startingPositions;
    public Rigidbody ballRigidbody;
    public TMPro.TextMeshPro textMesh;
    public int currentHitNumber = 0;

    private List<int> previousHitNumbers = new List<int>();
    // Start is called before the first frame update
    void Start()
    {
        ballRigidbody.transform.position = startingPositions [currentHoleNumber].position;
        ballRigidbody.velocity = Vector3.zero;
        ballRigidbody.angularVelocity = Vector3.zero;

        textMesh.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GoToNextHole()
    {
        currentHoleNumber += 1;
        if (currentHoleNumber >= startingPositions.Count)
        {
            //llegamos al final
        }

        else

        {
            ballRigidbody.transform.position = startingPositions[currentHoleNumber].position;
            ballRigidbody.velocity = Vector3.zero;
            ballRigidbody.angularVelocity = Vector3.zero;
        }
        previousHitNumbers.Add(currentHitNumber);
        currentHitNumber = 0;
        DisplayScore();
    }

    public void DisplayScore()
    {
        string scoreText = "";
        for (int i = 0; i < previousHitNumbers.Count; i++)
        {
            scoreText += $"Hole {(i + 1)} - {previousHitNumbers[i] } <br>";
            // Mostrar el hit number, previus hit position 
        }
        textMesh.text = scoreText;
    }
}
