public class PlayerData
{
    public int MaxHealth;
    public ReactiveProperty<int> CurrentHealth;

    public PlayerData(int health)
    {
        MaxHealth = health;
        CurrentHealth = new(health);
    }
}
