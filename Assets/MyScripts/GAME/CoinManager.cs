using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    private int coin = 0;
    public TextMeshProUGUI coinText;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(AutoAddCoin());
    }

    // Update is called once per frame
    IEnumerator AutoAddCoin()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            AddCoin(1);
        }
    }

    void AddCoin(int amount)
    {
        coin += amount;
        UpdateCoinUI();
        // Implement coin addition logic here
    }
    void UpdateCoinUI()
    {
        coinText.text = coin.ToString();
    }
}
