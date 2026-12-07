namespace ShoppingCart;

public record BlackFridayDiscount : IDiscount
{
    private const decimal BlackFridayDiscountRate = 0.10m;
    public int Apply(int totalInPence)
    {
        decimal discountedPrice = totalInPence * (1 - BlackFridayDiscountRate);
        return (int)Math.Round(discountedPrice, MidpointRounding.AwayFromZero);
    }
}