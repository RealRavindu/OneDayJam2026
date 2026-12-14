using System;
using UnityEngine.Events;

public static class EventCore
{
    public static Action OnClientLoaded;
    public static Action OnActiveShapeChanged;
    public static Action<string> OnGameOver;
    public static Action OnTetrominoLanded;
    public static Action OnJoeReachedNewHeight;
    public static Action JoinConnectionFailed;
    public static Action OnJoeDeath;
}
