using UnityEngine;
using UnityEngine.Events;
[CreateAssetMenu(fileName = "IntEventSO", menuName = "Event/IntEventSO")]
public class IntEventSO : ScriptableObject
{
    public UnityAction<int> OnEventRaised;

    public void RaiseEvent(int value)
    {
       OnEventRaised?.Invoke(value);
    }
}
