using UnityEngine;

[CreateAssetMenu(fileName = "Present", menuName = "Homer lost it/Item/Present")]
public class SO_Present : ScriptableObject
{
    [SerializeField] private int _present;
    public int Present => _present;
}
