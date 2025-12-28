using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Shooting
{
    public class Player : Character
    {
        

        private void Update()
        {
            float pos_X = Input.GetAxis("Horizontal");
            float pos_Y = Input.GetAxis("Vertical");

            this.transform.position += new Vector3(pos_X, pos_Y,0).normalized * Speed * Time.deltaTime;
        }

        public override void Die()
        {
            // 플레이어 죽었을 때 로직
            // 플레이어가 죽었을때 플레이어 목숨 한개 차감
            // 목숨이 다 깍였을때 카운트다운
            // 부활할때 이팩트 
        }

        // 오버라이드

        public override void OnDamage(int damage)
        {
            base.OnDamage(damage);

            // UI 이펙트 실행
        }
    }
}
