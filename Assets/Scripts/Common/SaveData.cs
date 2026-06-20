using UnityEngine;
using System;
using System.Collections.Generic;
[Serializable]
public class SaveData
{
    public bool saved;
    public float money;
    public string currentLevel;
    public int health;
    public bool lobbyFrab;

    public List<string> coins;
    public int[] skulls;
    public int[] maps;
    public int[] keys;
    public int[] potions;
    public int[] doors;
    public int[] finishedLevels;
    public bool hasSword;
}
