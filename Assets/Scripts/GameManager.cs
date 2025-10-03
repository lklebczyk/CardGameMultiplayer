using UnityEngine;
using Mirror;
public class GameManager : NetworkBehaviour
{
    public int TurnsPlayed = 0;
    public void UpdateTurnsPlayed()
    {
        TurnsPlayed++;
    }
}
