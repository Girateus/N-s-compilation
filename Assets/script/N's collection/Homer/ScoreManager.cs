using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private SO_IntValue _Value;
    private TMP_Text _text;
   void Start()
    {
        _text = GetComponent<TMP_Text>();
    }

    void Update()
    {
        _text.text =_Value.Value.ToString("0000000");
    }
   
}
