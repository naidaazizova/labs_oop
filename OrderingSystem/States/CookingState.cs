namespace OrderingSystem.States;

using OrderingSystem.Models;

public class CookingState : IOrderState
{
    public string Name => "Cooking order";

    public void ChangeStateToNext(Order order)
    {
        order.State = new DeliveringState();
    }
}