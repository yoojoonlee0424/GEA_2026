using System.Threading;
using UnityEngine;

public class Battle : MonoBehaviour
{
    public int heroHp = 100;
    public int heroAttack = 30;
    public int heroDefense = 10;
    public int monsterHp = 80;
    public int monsterAttack = 25;
    public int monsterDefense = 5;


    private int Turn = 0;


    void Attack(int turn, Fighter attacker, Fighter target)
    {        
        target.TakeDamage(attacker.GetDamageTo(target));
        Debug.Log(turn + " 턴 : " + attacker.GetName() + "의 공격 " + attacker.GetDamageTo(target) + ", " + target.GetName() + " 체력 : " + target.GetHP());
    }



    [ContextMenu("전투")]
    void StartBattle()
    {
        Turn = 0;

        Fighter Hero = new Fighter("용사", heroHp, heroAttack, heroDefense);
        Fighter Monster = new Fighter("슬라임", monsterHp, monsterAttack, monsterDefense);

        while (Monster.IsDead() == true && Hero.IsDead() == true)
        {
            Turn++;
            Attack(Turn, Hero, Monster);

            if(Monster.IsDead() == false)
            {
                break;
            }

            Attack(Turn, Monster, Hero);

            if(Hero.IsDead() == false)
            {
                break;
            }
        }
        if (Monster.IsDead() == false)
        {
            Debug.Log(Hero.GetName() + " 승리 " + "(" + Turn + " 턴)");
        }
        if (Hero.IsDead() == false)
        {
            Debug.Log(Monster.GetName() + "슬라임 승리 " + "(" + Turn + " 턴)");
        }
    }
}
