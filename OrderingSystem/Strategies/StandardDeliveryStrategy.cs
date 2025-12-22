namespace OrderingSystem.Strategies;

public class StandardDeliveryStrategy : IDeliveryStrategy
{
    private const decimal PricePerMinute = 1m;

    public decimal CalculateDeliveryCost(int deliveryMinutes, decimal baseCost)
    {
        return deliveryMinutes * PricePerMinute;
    }
}