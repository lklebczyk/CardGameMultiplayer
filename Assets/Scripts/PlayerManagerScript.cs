using UnityEngine;
using System.Collections.Generic;
using Mirror;
using NUnit.Framework;

public class PlayerManagerScript : NetworkBehaviour
{
    public GameObject Card1;
    public GameObject Card2;
    public GameObject EnemyArea;
    public GameObject PlayerArea;
    public GameObject DropZone;

    List<GameObject> cards = new List<GameObject>();

    public override void OnStartClient()
    {
        base.OnStartClient();
        PlayerArea = GameObject.Find("PlayerArea");
        EnemyArea = GameObject.Find("EnemyArea");
        DropZone = GameObject.Find("DropZone");

        if (DropZone is null)
            Debug.Log("DropZone is null");
        if (EnemyArea is null)
            Debug.Log("EnemyArea is null");
        if (PlayerArea is null)
            Debug.Log("PlayerArea is null");
    }

    [Server]
    public override void OnStartServer()
    {
        base.OnStartServer();
        cards.Add(Card1);
        cards.Add(Card2);
        Debug.Log(cards);
    }

    [Command]
    public void CmdDealCards()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject card = Instantiate(cards[Random.Range(0, cards.Count)], new Vector2(0, 0), Quaternion.identity);
            NetworkServer.Spawn(card, connectionToClient);
            RpcShowCard(card, "Dealt");//card.transform.SetParent(PlayerArea.transform, false);
        }
    }

    public void PlayCard(GameObject card)
    {
        CmdPlayCard(card);
    }

    [Command]
    void CmdPlayCard(GameObject card)
    {
        RpcShowCard(card, "Played");

        if (isServer)
        {
            UpdateTurnsPlayed();
        }
    }

    [Server]
    void UpdateTurnsPlayed()
    {
        GameManager gm = GameObject.Find("GameManager").GetComponent<GameManager>();
        gm.UpdateTurnsPlayed();
        RpcLogToClients("Turns Played: " + gm.TurnsPlayed);
    }

    [ClientRpc]
    void RpcLogToClients(string message)
    {
        Debug.Log(message);
    }

    [ClientRpc]
    void RpcShowCard(GameObject card, string type)
    {
        if (card == null)
        {
            Debug.LogError("RpcShowCard: card is NULL!");
            return;
        }

        if (type == "Dealt")
        {
            if (isOwned && PlayerArea != null)
            {
                card.transform.SetParent(PlayerArea.transform, false);
            }
            else if (EnemyArea != null)
            {
                card.transform.SetParent(EnemyArea.transform, false);
                card.GetComponent<CardFlipper>().Flip(); 
            }
        }
        else if (type == "Played")
        {
            if (DropZone != null)
            {
                card.transform.SetParent(DropZone.transform, false);
                if (!isOwned)
                {
                    card.GetComponent<CardFlipper>().Flip();
                }
            }
                
            else
                Debug.LogError("RpcShowCard: DropZone is NULL!");
        }
    }

    [Command]
    public void CmdTargetSelfCard()
    {
        TargetSelfCard();
    }

    [Command]
    public void CmdTargetOtherCard(GameObject target)
    {
        NetworkIdentity opponentIdentity = target.GetComponent<NetworkIdentity>();
        TargetOtherCard(opponentIdentity.connectionToClient);
    }

    [TargetRpc]
    void TargetSelfCard()
    {
        Debug.Log("Targeted by self!");
    }

    [TargetRpc]
    void TargetOtherCard(NetworkConnection target)
    {
        Debug.Log("Targeted by other!");
    }

    [Command]
    public void CmdIncrementClick(GameObject card) 
    {
        RpcIncrementClick(card);
    }

    [ClientRpc]
    void RpcIncrementClick(GameObject card)
    {
        card.GetComponent<IncrementClick>().NumberOfClicks++;
        Debug.Log("This card has been clicked " + card.GetComponent<IncrementClick>().NumberOfClicks + " times!");
    }
}
