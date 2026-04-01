using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameUi : MonoBehaviour
{
    public float timer = 120;
    public Text timerText;

    public GameObject gameOverPanel;

    //void
    public float voidTimeLimit = 5f;
    private float voidTimer = 0f;

    public float checkDistance = 2f;
    public LayerMask groundLayer;

    public Transform player;

    private void Start()
    {
        gameOverPanel.SetActive(false);
    }

    private void Update()
    {

        timer -= Time.deltaTime;
        timerText.text = timer.ToString("F0");
        CheckVoid();


        if (timer <= 0f)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }

    }
    void CheckVoid()
    {
        Vector3 gravityDir = player.GetComponent<GravityController>().currentGravity.normalized;

        RaycastHit hit;

        bool isGroundBelow = Physics.Raycast(player.position, gravityDir, out hit, checkDistance, groundLayer);

        if (!isGroundBelow)
        {
            voidTimer += Time.deltaTime;

            if (voidTimer >= voidTimeLimit)
            {
                gameOverPanel.SetActive(true);
                Time.timeScale = 0f;
            }
        }
        else
        {
            voidTimer = 0f;
        }
    }

    void OnDrawGizmos()
    {
        if (player == null) return;
        GravityController gc = player.GetComponent<GravityController>();
        if (gc == null) return;
        Vector3 gravityDir = gc.currentGravity.normalized;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(player.position, player.position + gravityDir * checkDistance);
    }
}
