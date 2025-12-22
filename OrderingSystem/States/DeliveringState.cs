namespace OrderingSystem.States;

using OrderingSystem.Models;

public class DeliveringState : IOrderState
{
    public string Name => "Delivering order";

    public void ChangeStateToNext(Order order)
    {
        order.State = new CookingState();
    }
}