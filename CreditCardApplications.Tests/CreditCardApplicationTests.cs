using CreditCardApplications;
using Xunit;

namespace CreditCardApplications.Tests;

public class CreditCardApplicationTests
{
    [Fact]
    public void CanCreateCreditCardApplication_WithValidData()
    {
        // Arrange & Act
        var application = new CreditCardApplication
        {
            Age = 30,
            GrossAnnualIncome = 50000,
            LastName = "Karlsson"
        };

        // Assert
        Assert.Equal(30, application.Age);
        Assert.Equal(50000, application.GrossAnnualIncome);
        Assert.Equal("Karlsson", application.LastName);
    }
}
