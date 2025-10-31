using UnityEngine;

public class Player : MonoBehaviour, IDamageble
{
    private int _damage = 10;
    public int TakeDamage()
    {
        return _damage;
    }

    public void DoSomething()
    {

    }
}
