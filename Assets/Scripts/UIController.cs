
using UnityEngine;

public class UIController : MonoBehaviour
{
    public SlotMachine slotMachine;

    public void OnSpin()
    {
        slotMachine.Spin();
    }
}
