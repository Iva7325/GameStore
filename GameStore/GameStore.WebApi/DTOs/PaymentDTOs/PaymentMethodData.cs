namespace GameStore.WebApi.DTOs.PaymentDTOs;

public static class PaymentMethodData
{
    public static IEnumerable<PaymentMethodDto> GetPaymentMethods()
    {
        return
            [
                new PaymentMethodDto
                {
                    Title = "Bank",
                    ImageUrl = $"https://www.svgrepo.com/show/533463/bank.svg",
                    Description = "is a financial institution that accepts deposits from the public and creates a demand deposit while simultaneously making loans",
                },
                new PaymentMethodDto
                {
                    Title = "IBox terminal",
                    ImageUrl = $"https://www.svgrepo.com/show/315644/terminal.svg",
                    Description = "also known as a point of sale (POS) terminal, credit card machine, card reader, PIN pad, EFTPOS terminal",
                },
                new PaymentMethodDto
                {
                    Title = "Visa",
                    ImageUrl = $"https://www.svgrepo.com/show/473823/visa.svg",
                    Description = "is an American multinational payment card services corporation.",
                },
            ];
    }
}