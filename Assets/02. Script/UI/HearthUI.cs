using _02._Script.Player;
using System.Collections.Generic;
using UnityEngine;

public class HearthUI : MonoBehaviour
{
    [SerializeField] private int maxHealth;
    private int currentHealth;
    private List<GameObject> healthIcons = new List<GameObject>();
    private PlayerHitModule hitModule;

    private void Start()
    {
        currentHealth = maxHealth;
        for (int i = 0; i < maxHealth; i++)
        {
            healthIcons.Add(transform.GetChild(i).gameObject);
        }
        hitModule = GameManager.Instance.PlayerTrm.GetComponent<PlayerController>().GetModule<PlayerHitModule>();
        hitModule._onHit += HitPlayer;
        hitModule._onDead += HitPlayer;
    }

    private void OnDisable()
    {
        hitModule._onHit -= HitPlayer;
        hitModule._onDead -= HitPlayer;
    }

    void HitPlayer()
    {
        currentHealth--;
        if (currentHealth < 0) return;
        Destroy(healthIcons[currentHealth]);
    }
}
