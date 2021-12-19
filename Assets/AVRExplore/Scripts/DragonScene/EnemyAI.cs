using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
      Patrol,
      Follow,
      Attack
}

public class EnemyAI : MonoBehaviour
{
      public GameObject effect;
      public GameObject smallDragoneff;
      [Space(10)]
      public GameObject smallDragon;
      [Space(10)]
      public GameObject evilEgg;
      [Space(10)]

      public EnemyState state;
      public Transform[] wayPoints;
      public GameObject player;

      private NavMeshAgent agent;
      private int currentIndex = 0;
      private Animator anim;

      void Start()
      {
            state = EnemyState.Patrol;
            anim = GetComponent<Animator>();
            agent = GetComponent<NavMeshAgent>();
            agent.destination = wayPoints[0].position;
      }

      void Update()
      {
            Check();

            switch (state)
            {
                  case EnemyState.Patrol:
                        Patrol();
                        break;
                  case EnemyState.Follow:
                        Follow();
                        break;
                  case EnemyState.Attack:
                        Attack();
                        break;
            }
      }

      void Patrol()
      {
            agent.isStopped = false;
            ClearAnim();
            anim.SetBool("Walk", true);
            agent.speed = 2;
            if (agent.remainingDistance < 0.1f)
            {
                  currentIndex++;
                  currentIndex %= wayPoints.Length;
                  agent.destination = wayPoints[currentIndex].position;
            }
      }

      void Follow()
      {
            ClearAnim();
            anim.SetBool("Run", true);
            agent.speed = 3.5f;
            agent.isStopped = false;
            agent.destination = player.transform.position;
      }

      void Attack()
      {
            ClearAnim();
            anim.SetBool("Attack", true);
            agent.isStopped = true;
      }

      void Check()
      {
            var dis = Vector3.Distance(transform.position, player.transform.position);

            if (dis > 10)
            {
                  state = EnemyState.Patrol;
            }
            else if (dis > 3)
            {
                  state = EnemyState.Follow;
            }
            else
            {
                  state = EnemyState.Attack;
            }
      }

      void ClearAnim()
      {
            anim.SetBool("Walk", false);
            anim.SetBool("Run", false);
            anim.SetBool("Attack", false);
      }

      public void Dead()
      {
            ClearAnim();
            GameObject effect = Instantiate(this.effect, transform);
            anim.SetTrigger("Dead");
            //Destroy(gameObject, 20f);
            this.enabled = false;
            GetComponent<Collider>().enabled = false;
            StartCoroutine(BeatMonster());
      }

      IEnumerator BeatMonster()
      {
            int count = 0;
            for (float i = 1; i > 0; i-=0.02f)
            {
                  count++;
                  yield return new WaitForEndOfFrame();
                  yield return new WaitForEndOfFrame();
                  yield return new WaitForEndOfFrame();
                  if(count == 40)
                  {
                        Instantiate(smallDragoneff);
                  }
                  evilEgg.transform.localScale = new Vector3(i, i*1.38f, i);
            }
            Destroy(evilEgg);
            Instantiate(smallDragon);
      }
}