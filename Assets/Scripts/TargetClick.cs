using UnityEngine;
using Mirror;

public class TargetClick : NetworkBehaviour
{
    public PlayerManagerScript PlayerManager;

    public void OnTargetClick()
    {
        NetworkIdentity networkIdentity = NetworkClient.connection.identity;
        PlayerManager = networkIdentity.GetComponent<PlayerManagerScript>();

        if(isOwned)
        {
            PlayerManager.CmdTargetSelfCard();
        }
        else
        {
            PlayerManager.CmdTargetOtherCard(gameObject);
        }
    }
}
