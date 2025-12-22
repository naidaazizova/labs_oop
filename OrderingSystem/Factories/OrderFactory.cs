namespace OrderingSystem.Factories;

using OrderingSystem.Builders;
using OrderingSystem.Strategies;
using OrderingSystem.Decorators;

public static class OrderFactory
{
    public static OrderBuilder CreateStandardOrder()
    {
        return new OrderBuilder().UseDeliveryStrategy(new StandardDeliveryStrategy());
    }
    
    public static OrderBuilder CreateFastDeliveryOrder()
    {
        var standardDeliveryStrategy = new StandardDeliveryStrategy();
        var fastDeliveryStrategy = new FastDeliveryCostDecorator(standardDeliveryStrategy);
        
        return new OrderBuilder().UseDeliveryStrategy(standardDeliveryStrategy);
    }
}