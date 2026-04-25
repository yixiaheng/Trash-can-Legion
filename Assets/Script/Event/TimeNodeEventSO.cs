using UnityEngine;
using UnityEngine.Events;
[CreateAssetMenu(fileName = "TimeNodeEventSO", menuName = "Events/TimeNodeEventSO")]
public class TBSpawnEventSO : ScriptableObject
{
    public UnityAction<TBSpawn> OnEventRaised;

    public void RaisedEvent(TBSpawn tBSpawn)
    {
        OnEventRaised?.Invoke(tBSpawn);
    }
}
