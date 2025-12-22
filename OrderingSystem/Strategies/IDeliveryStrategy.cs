namespace OrderingSystem.Strategies;

public interface IDeliveryStrategy
{
    decimal CalculateDeliveryCost(int deliveryMinutes, decimal baseCost);
}