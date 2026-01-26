using UnityEngine;

[CreateAssetMenu(fileName = "IntValue", menuName = "Homer lost it/Value/Int")]
public class SO_IntValue : ScriptableObject
{
    [SerializeField] int _value;

    public int Value
    {
        get => _value;
        set => _value = value;
    }
    
}
