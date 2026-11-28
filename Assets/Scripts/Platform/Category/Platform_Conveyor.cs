using UnityEngine;

enum ConveyorDir { Left, Right }
public class Platform_Conveyor : Platform
{
    [SerializeField] ConveyorDir direction;

    protected override void Features()
    {
        base.Features();

        switch (direction)
        {
            case ConveyorDir.Left:
                
                print("collided left Conveyor");
                break;
            
            case ConveyorDir.Right:
                print("collided right Conveyor");
                break;
        }
    }
}
