using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ElevatorState
{
    Idle,
    MovingUp,
    MovingDown
}

public class Elevator : MonoBehaviour
{
    public int elevatorID;
    public float speed = 2f;

    public int currentFloor = 0;
    public ElevatorState state = ElevatorState.Idle;

    [Header("Inside Buttons")]
    public ElevatorButton[] buttons;

    private Queue<int> requestQueue = new Queue<int>();
    private bool isMoving = false;

    public void AddRequest(int floor)
    {
        if (!requestQueue.Contains(floor))
        {
            requestQueue.Enqueue(floor);
        }

        if (!isMoving)
        {
            StartCoroutine(ProcessQueue());
        }
    }

    IEnumerator ProcessQueue()
    {
        isMoving = true;

        while (requestQueue.Count > 0)
        {
            int targetFloor = requestQueue.Dequeue();

            yield return MoveToFloor(targetFloor);
        }

        state = ElevatorState.Idle;
        isMoving = false;
    }

    IEnumerator MoveToFloor(int targetFloor)
    {
        Vector3 targetPos = ElevatorManager.Instance.GetFloorPosition(targetFloor);
        targetPos.x = transform.position.x;
        targetPos.z = transform.position.z;

        if (targetFloor > currentFloor)
            state = ElevatorState.MovingUp;
        else if (targetFloor < currentFloor)
            state = ElevatorState.MovingDown;

        while (Vector3.Distance(transform.position, targetPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                speed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPos;
        currentFloor = targetFloor;

        foreach (var btn in buttons)
        {
            if (btn.floorNumber == currentFloor)
            {
                btn.ResetButton();
            }
        }

        yield return new WaitForSeconds(0.5f);
    }

    public bool IsIdle()
    {
        return state == ElevatorState.Idle;
    }

    public int GetDistance(int floor)
    {
        return Mathf.Abs(currentFloor - floor);
    }
}