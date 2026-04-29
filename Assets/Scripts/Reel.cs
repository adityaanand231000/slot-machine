
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Reel : MonoBehaviour
{
    public Image displayImage;
    public Sprite[] symbols;
    public Symbol currentSymbol;

    public void StartSpin()
    {
        StartCoroutine(Spin());
    }

    IEnumerator Spin()
    {
        float duration = 1.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            int rand = Random.Range(0, symbols.Length);
            displayImage.sprite = symbols[rand];
            elapsed += 0.1f;
            yield return new WaitForSeconds(0.1f);
        }

        int finalIndex = Random.Range(0, symbols.Length);
        displayImage.sprite = symbols[finalIndex];
        currentSymbol = (Symbol)finalIndex;
    }
}
