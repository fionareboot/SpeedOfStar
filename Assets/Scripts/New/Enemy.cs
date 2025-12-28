using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Shooting
{
    public class Enemy : Character
    {

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public override void Die()
        {
            // 적기 폭발 이펙트
            // 점수 추가
        }

        public override void OnDamage(int damage)
        {
            base.OnDamage(damage);

            // 피격 이펙트 실행
        }
    }
}
