using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class FloorButton : MonoBehaviour
{
    public int floorNumber;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnPress);
    }

    public void OnPress()
    {
        ElevatorManager.Instance.RequestElevator(floorNumber);
    }
}