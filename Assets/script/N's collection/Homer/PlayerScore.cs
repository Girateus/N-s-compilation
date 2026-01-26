using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    [SerializeField] private SO_IntValue _score ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MakeMoney(int value) => _score.Value += value;
}
