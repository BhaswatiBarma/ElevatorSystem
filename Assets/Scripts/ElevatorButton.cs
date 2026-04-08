using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ElevatorButton : MonoBehaviour
{
    public int floorNumber;

    [Header("Optional (for inside buttons)")]
    public Elevator assignedElevator;

    private Button button;
    private bool isActive = false;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnPressed);
    }

    void OnPressed()
    {
        if (isActive)
            return;

        // for inside elevator
        if (assignedElevator != null)
        {
            assignedElevator.AddRequest(floorNumber);
        }
        else
        {
            // for outside elevator
            ElevatorManager.Instance.RequestElevator(floorNumber);
        }

        ActivateButton();
    }

    void ActivateButton()
    {
        isActive = true;

        //// Change visual to pressed or active
        //ColorBlock colors = button.colors;
        //colors.normalColor = colors.pressedColor;
        //button.colors = colors;
    }

    public void ResetButton()
    {
        isActive = false;

        //button.colors = ColorBlock.defaultColorBlock;
    }
}