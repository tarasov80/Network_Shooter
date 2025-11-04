using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private HealthUI _ui;

    private int _max;
    private int _current;

    public void SetMax(int max) 
    { 
        _max = max;
        UpdateHP();
    }
    public void SetCurrent(int current) 
    { 
        _current = current;
        UpdateHP();

    }
    public void ApplyDamage(int value) 
    { 
        _current -= value;
        UpdateHP();
    }

    public void UpdateHP()
    {
        _ui.UpdateHealth(_max, _current);
    }
}
