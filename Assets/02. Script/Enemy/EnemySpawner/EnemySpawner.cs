using _02._Script.CoreSystem.Events;
using _02._Script.Enemy;
using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private AbstractEnemy respawnsEnemy;
    [SerializeField] private float respawnTime;
    [SerializeField] private PoolItemSO _smookEffect;
    [SerializeField] private GameEventChannelSO _createChannel;

    private void Start()
    {
        respawnsEnemy.OnDead += Respawn;
    }

    private void OnDestroy()
    {
        respawnsEnemy.OnDead -= Respawn;
    }

    void Respawn()
    {
        StartCoroutine(RespawnCoroutine());
    }

    IEnumerator RespawnCoroutine()
    {
        yield return new WaitForSeconds(respawnTime);
        Vector2 pos = transform.position;
        pos.y += 0.3f;
        ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(
            _smookEffect, pos, transform.rotation);
        _createChannel.RaiseEvent(evt);
        respawnsEnemy.Respawn(transform);
    }
}
