using System;

public class Monster
{
    public string Name;
    public int HP;

    public event Action<string>? Died;

    public Monster(string name, int hp)
    {
        Name = name;
        HP = hp;
    }

    public void TakeDamage(int damage)
    {
        if (HP > 0)
        {
            HP = Math.Max(0, HP - damage);

            if (HP == 0)
            {
                Died?.Invoke(Name);
            }
        }
    }
}