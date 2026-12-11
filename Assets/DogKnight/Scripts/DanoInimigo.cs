using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DanoInimigo : MonoBehaviour
{
    public int damage;
    public GameObject Player;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag== "Player")
        {
            Player.GetComponent<Morte>().VidaPlayer -= damage;
        }

        if (other.tag == "Inimigo")
        {
            Debug.Log("Cuidado, inimigo");
        }
    }

}
