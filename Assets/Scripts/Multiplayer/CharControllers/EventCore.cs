using System;
using UnityEngine.Events;

public static class EventCore
{
    public static Action OnClientLoaded;
    public static Action OnActiveShapeChanged;
    public static Action OnJoeDeath;
    public static UnityEvent<bool> OnTetrisSelectionMade;
    public static UnityEvent<bool> OnRaccoonSelectionMade;
}
