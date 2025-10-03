using UnityEngine;
using Mirror;


public class DrawCards : NetworkBehaviour
{
    //public GameObject Card1;
    //public GameObject Card2;
    //public GameObject PlayerArea;

    public PlayerManagerScript PlayerManager;

    public void OnClick()
    {
        NetworkIdentity networkIdentity = NetworkClient.connection.identity;
        PlayerManager = networkIdentity.GetComponent<PlayerManagerScript>();
        PlayerManager.CmdDealCards();
    }


}
