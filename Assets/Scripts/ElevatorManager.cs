using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
    public static ElevatorManager Instance;

    [Header("Elevators")]
    public Elevator[] elevators;

    [Header("Floor Positions")]
    public Vector3[] floorPositions;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void RequestElevator(int floor)
    {
        Elevator bestElevator = null;
        int bestScore = int.MaxValue;

        foreach (var elevator in elevators)
        {
            int score = CalculateScore(elevator, floor);

            if (score < bestScore)
            {
                bestScore = score;
                bestElevator = elevator;
            }
        }

        if (bestElevator != null)
        {
            bestElevator.AddRequest(floor);
        }
    }

    int CalculateScore(Elevator elevator, int requestedFloor)
    {
        int distance = elevator.GetDistance(requestedFloor);

        if (elevator.IsIdle())
            return distance;

        return distance + 5;
    }

    public Vector3 GetFloorPosition(int floor)
    {
        return floorPositions[floor];
    }
}