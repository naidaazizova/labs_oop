namespace OrderingSystem.States;

using OrderingSystem.Models;

public class CompletedState : IOrderState
{
    public string Name => "Completed order";

    public void ChangeStateToNext(Order order) {}
}