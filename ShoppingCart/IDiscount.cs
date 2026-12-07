namespace ShoppingCart;

public interface IDiscount
{
    int Apply(int totalInPence);
}