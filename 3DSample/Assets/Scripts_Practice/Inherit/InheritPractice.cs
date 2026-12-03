using UnityEngine;

public class InheritPractice : MonoBehaviour
{

    [ContextMenu("상속 실습")]
    void UseItems()
    {
        Item Stone = new Item();
        Potion Red = new Potion();

        Stone.name = "돌";
        Red.name = "빨간 물약";
        Red.heal = 30;

        Stone.Use();
        Red.Use();
    }
}
