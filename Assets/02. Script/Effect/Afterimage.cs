using System;
using System.Collections;
using _02._Script.ObjectPooling;
using UnityEngine;

namespace _02._Script.Effect
{
    public class Afterimage : AbstractMonoPoolable, IPoolableEffect, ISpriteCopyEffect
    {
        [SerializeField] private float _afterimageHideCooltime;
        private SpriteRenderer _renderer;
        

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        public override void ResetItem()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        public void Show(Vector3 position, Quaternion rotation)
        {
            _renderer.transform.position = position;
            _renderer.transform.rotation = rotation;
            StartCoroutine(StartDeadTime());
        }

        private IEnumerator StartDeadTime()
        {
            yield return new WaitForSeconds(_afterimageHideCooltime);
            Dead();
        }

        private void Dead()
        {
            OnEffectEndEvent();
            gameObject.SetActive(false);
        }

        public void CopySpriteFrom(SpriteRenderer source)
        {
            _renderer.sprite = source.sprite;
        }
    }
}