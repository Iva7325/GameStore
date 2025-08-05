namespace GameStore.Data.PredefinedValues;
public enum OrderStatus
{
    Open,       // Games are in the cart
    Checkout,   // Payment is started
    Paid,       // Payment completed successfully
    Cancelled, // Payment failed
    Shipped, // Order is shipped
}