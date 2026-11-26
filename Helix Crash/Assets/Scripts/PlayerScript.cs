using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
    private Vector3 jumpForce = new Vector3(0, 5, 0);
    private bool hasCollide = false;

    public TextMeshProUGUI LevelText;
    public TextMeshProUGUI BestLevelText;

    private static int level = 1;
    private static int bestLevel = 0;

    void OnCollisionEnter(Collision collision)
    {
        if (!hasCollide)
        {
            // Tag name
            if (collision.gameObject.tag == "badPlatform")
            {
                level = 1;
                SceneManager.LoadScene("SampleScene");
            }
            // Object name
            if (collision.gameObject.name == "PlatformFinishPrefab")
            {
                level++;
                SceneManager.LoadScene("SampleScene");
            }

            hasCollide = true;
            GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            GetComponent<Rigidbody>().AddForce(jumpForce, ForceMode.Impulse);
            StartCoroutine(Reset());
        }
    }
    IEnumerator Reset()
    {
        yield return new WaitForSeconds(0.1f);
        hasCollide = false;
    }

    void Update()
    {
        if (bestLevel < level) bestLevel = level;
        LevelText.text = "Level: " + level;
        BestLevelText.text = "Best Level: " + bestLevel;
    }
}