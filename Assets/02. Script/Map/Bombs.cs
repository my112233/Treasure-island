using _02._Script.Player;
using System.Collections;
using UnityEngine;

public class Bombs : MonoBehaviour
{
    [SerializeField] private GameObject _visual;
    [SerializeField] private float respawnTime;
    [SerializeField] private float _jumpPower;
    private bool _isActive = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isActive == false) return;
        if (collision.gameObject.TryGetComponent<FireTransformation>(out FireTransformation fire))
        {
            fire.BombJump(_jumpPower);
            Explosion();
        }
    }

    void Explosion()
    {
        _isActive = false;
        _visual.SetActive(false);
        StartCoroutine(RespawnCoroutine());
    }

    IEnumerator RespawnCoroutine()
    {
        yield return new WaitForSeconds(respawnTime);
        _isActive = true;
        _visual.SetActive(true);
    }
}
