
using UnityEngine;
using System.Collections;

public class SlotMachine : MonoBehaviour
{
    public Reel[] reels;
    public GameObject winText;

    public void Spin()
    {
        winText.SetActive(false);
        foreach (Reel r in reels)
        {
            r.StartSpin();
        }

        StartCoroutine(CheckWin());
    }

    IEnumerator CheckWin()
    {
        yield return new WaitForSeconds(2f);

        Symbol first = reels[0].currentSymbol;

        foreach (Reel r in reels)
        {
            if (r.currentSymbol != first)
            {
                yield break;
            }
        }

        winText.SetActive(true);
    }
}
