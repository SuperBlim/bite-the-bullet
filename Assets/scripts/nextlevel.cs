using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class nextlevel : MonoBehaviour
{
    public string sceneName;
    public GameObject transition;
    private bool ready;
    public float targetpos = 21.2f;
    public float curentpos = -33.3f;
    public string currentscene;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (ready == true)
        {
            SceneManager.LoadScene(sceneName);
            curentpos = Mathf.Lerp(curentpos, targetpos, Time.deltaTime * 5);
            transition.transform.position = new Vector3(curentpos, transition.transform.position.y, transition.transform.position.z);
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("player"))
        {
            other.gameObject.GetComponent<Rigidbody2D>().simulated = false;
            other.gameObject.GetComponent<playermovement>().enabled = false;
            transition.SetActive(true);
            ready = true;
        }
        StartCoroutine(next());
    }
    IEnumerator next()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(currentscene);
    }
}
