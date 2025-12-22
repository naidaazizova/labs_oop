using OrderingSystem.Models;

namespace OrderingSystem.States;

public interface IOrderState
{
    string Name { get; }
    void ChangeStateToNext(Order order);
}