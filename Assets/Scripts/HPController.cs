using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HPController : MonoBehaviour
{
    public static HPController instance;

    [Header("HP Related")]
    public bool alive;
    public int curPlayerHP;
    public int maxPlayerHP;
    public int curEnemyHP;
    public int maxEnemyHP;
    public int dmgPerHit = 1;
    public int dmgToPlayer = 1;
    
    [Header("UI Elements")]
    public Slider playerHealthBar;
    public Slider enemyHealthBar;

    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        alive = true;
        InitializeHP(1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        if (alive)
            CheckPlayerHP();
    }

    public void InitializeHP(int playerHP, int enemyHP)
    {
        curPlayerHP = playerHP;
        maxPlayerHP = playerHP;
        curEnemyHP = enemyHP;
        maxEnemyHP = enemyHP;

        playerHealthBar.value = 1;
        enemyHealthBar.value = 1;
    }

    /// <summary>
    /// 0 for player, 1 for enemy
    /// second param is dmg amount
    /// </summary>
    public void TakeDamage(int target, int amount)
    {
        if (target == 0)
        {
            // player takes damage
            curPlayerHP -= amount;
            playerHealthBar.value = (float)curPlayerHP / maxPlayerHP;
        }
        else
        {
            curEnemyHP -= amount;
            enemyHealthBar.value = (float)curEnemyHP / maxEnemyHP;
        }
    }

    private void CheckPlayerHP()
    {
        if (curPlayerHP <= 0)
        {
            alive = false;
            GameManager.instance.Fail();
            alive = true;
        }
    }
}
