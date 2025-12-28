using UnityEngine;
using System.Collections.Generic;
using System.Collections;

namespace Shooting
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        
        public int damage;
        public float speed;

        private string _target_Name;
        private Rigidbody2D _rigidbody2D;


        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _rigidbody2D.gravityScale = 0f;

            Debug.Assert(_rigidbody2D);
        }
        
        public void Create(string target)
        {
            _target_Name = target;
            _rigidbody2D.AddForce(transform.up * speed, ForceMode2D.Impulse);

            StartCoroutine("delay");
        }

        //void Update()
        //{
        //    this.transform.position += this.transform.up * speed * Time.deltaTime;
        //}

        public void Destroy()
        {
            Destroy(gameObject);
        }
        // Trigger   => 물리적인 계산과 충돌은 하지만 물체를 통과함
        // Collision => 물리적 충돌을 계산 Rigidbody 이용한 충돌처리
        private void OnTriggerEnter2D(Collider2D collider)
        {
            if (collider.CompareTag(_target_Name))
            {
                // TODO 데미지 주는 함수
                ICharacter character = collider.GetComponent<ICharacter>();
                character.OnDamage(damage);
                character.Hp -= damage;
                Destroy();
            }
        }

        IEnumerator delay()
        {
            yield return new WaitForSeconds(5f);
            Destroy();
        }

    }
}
