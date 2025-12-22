namespace OrderingSystem.States;

using OrderingSystem.Models;

public class NewState : IOrderState
{
    public string Name => "New Order";

    public void ChangeStateToNext(Order order)
    {
        order.State = new DeliveringState();
    }
}