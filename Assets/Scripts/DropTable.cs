using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class DropTable : MonoBehaviour
{
    [Header("Chest Drop Chances")]
    [SerializeField] private List<string> chestNames = new List<string> { "Wood", "Bronze", "Silver", "Gold", "Platinum" };
    [SerializeField] private List<int> chestWeights = new List<int> { 50, 20, 10, 5, 1 };

    [Header("Wood Chest Loot")]
    [SerializeField] private List<string> woodLoot = new List<string> { "Common", "Uncommon", "Rare", "Epic", "Legendary" };
    [SerializeField] private List<int> woodWeights = new List<int> { 8, 4, 1, 0, 0 };

    [Header("Bronze Chest Loot")]
    [SerializeField] private List<string> bronzeLoot = new List<string> { "Common", "Uncommon", "Rare", "Epic", "Legendary" };
    [SerializeField] private List<int> bronzeWeights = new List<int> { 100, 50, 25, 10, 0 };

    [Header("Silver Chest Loot")]
    [SerializeField] private List<string> silverLoot = new List<string> { "Common", "Uncommon", "Rare", "Epic", "Legendary" };
    [SerializeField] private List<int> silverWeights = new List<int> { 25, 100, 50, 25, 0 };

    [Header("Gold Chest Loot")]
    [SerializeField] private List<string> goldLoot = new List<string> { "Common", "Uncommon", "Rare", "Epic", "Legendary" };
    [SerializeField] private List<int> goldWeights = new List<int> { 0, 25, 50, 100, 10 };

    [Header("Platinum Chest Loot")]
    [SerializeField] private List<string> platinumLoot = new List<string> { "Common", "Uncommon", "Rare", "Epic", "Legendary" }; // it's probably not necessary to be saying this every time
    [SerializeField] private List<int> platinumWeights = new List<int> { 0, 0, 25, 50, 75 };

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))                                                // If you press space 
        {
            int chestIndex = GetChestOdds(chestWeights);                                    // read the GetChestOdds and you'll have the answer to what our chestIndex is
            string chosenChest = chestNames[chestIndex];                                    // chestIndex is the name of the chest type we got now.
            string chosenLoot = GetPrizeFromChest(chestIndex);

            Debug.Log($"You opened a {chosenChest} Chest and got a {chosenLoot} item!");
        }
    }

    int GetChestOdds(List<int> weights)
    {
        int total = 0;                              // start at 0
        foreach (int w in weights) total += w;      // for each "w" in weights (which is referring to chestWeights in our "press space" if statement. basically add them all up
        int random = Random.Range(0, total);        // grab a random number from our range from 0 to our total, covering all chest options

        for (int i = 0; i < weights.Count; i++)     // check the number we pulled.
        {
            if (random < weights[i])                // if your number is less than 50, the first weight, then it ends with that and i is 0.
                return i;                           // we try the next weight, repeat until we reach the end or random pulls a number small enough to count
            random -= weights[i];                   // then we subtract our random answer and that first chest option from the rotation for this calculation.
        }
        return 0;                                   // this is if something goes wrong somehow but I believe it either has a 1/1000 chance of happening or my code just works
    }

    string GetPrizeFromChest(int chestIndex)
    {
        switch (chestIndex)
        {
            case 0: return woodLoot[GetChestOdds(woodWeights)];         // literally just checks what our number was, where case 0 represents the wood chest odds from the above method
            case 1: return bronzeLoot[GetChestOdds(bronzeWeights)];
            case 2: return silverLoot[GetChestOdds(silverWeights)];
            case 3: return goldLoot[GetChestOdds(goldWeights)];
            case 4: return platinumLoot[GetChestOdds(platinumWeights)];
            default: return "Unknown";
        }
    }
}
