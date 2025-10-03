using UnityEngine;
using Mirror;
public class IncrementClick : NetworkBehaviour // do many, pasku zdrowia, przyklad uzycia synchronizacji
{
    public PlayerManagerScript PlayerManager;

    [SyncVar]
    public int NumberOfClicks = 0;

    public void IncrementClicks()
    {
        NetworkIdentity networkIdentity = NetworkClient.connection.identity;
        PlayerManager = networkIdentity.GetComponent<PlayerManagerScript>();
        PlayerManager.CmdIncrementClick(gameObject);

    }
}
