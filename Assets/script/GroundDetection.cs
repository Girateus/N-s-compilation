using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundDetection : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            PlayerMoveRunner playerMoveRunner = collision.collider.gameObject.GetComponent<PlayerMoveRunner>();
            playerMoveRunner.TouchGround();
        }
    }
}
