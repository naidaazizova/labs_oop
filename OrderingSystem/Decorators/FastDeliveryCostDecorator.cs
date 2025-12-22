namespace OrderingSystem.Decorators;

using OrderingSystem.Strategies;

public class FastDeliveryCostDecorator(IDeliveryStrategy innerStrategy) : IDeliveryStrategy
{
    readonly IDeliveryStrategy _innerStrategy =  innerStrategy;
    public decimal CalculateDeliveryCost(int deliveryMinutes, decimal baseCost)
    {
        var original = _innerStrategy.CalculateDeliveryCost(deliveryMinutes, baseCost);
        return original * 1.2m;
    }
}