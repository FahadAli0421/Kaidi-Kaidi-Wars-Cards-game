using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using System.Collections;

public class LoaderUI : MonoBehaviour
{
    public Slider slider;

    void Start()
    {
        StartCoroutine(LoadProgress());
    }

    IEnumerator LoadProgress()
    {
        float progress = 0f;
        float speed = 0.25f;

        float firstBreak = Random.Range(0.2f, 0.35f);
        float secondBreak = Random.Range(firstBreak + 0.2f, 0.75f);

        while (progress < 1f)
        {
            progress += Time.deltaTime * speed;
            progress = Mathf.Min(progress, 1f);
            slider.value = progress;

            if (progress >= firstBreak && progress < firstBreak + 0.01f)
            {
                yield return new WaitForSeconds(Random.Range(0.4f, 0.8f));
                speed = 0.18f;
            }

            if (progress >= secondBreak && progress < secondBreak + 0.01f)
            {
                yield return new WaitForSeconds(Random.Range(0.4f, 0.8f));
                speed = 0.4f;
            }

            yield return null;
        }

        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("GameScene");
    }
}
