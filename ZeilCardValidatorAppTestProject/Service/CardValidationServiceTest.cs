using ZeilCardValidatorApp.Helpers;
using ZeilCardValidatorApp.Model.Exceptions;

namespace ZeilCardValidatorAppTestProject.Service;

public class CardValidationServiceTest
{
    [SetUp]
    public void Setup()
    {
    }

    // Valid cases
    [TestCase("4111111111111111", true)]
    [TestCase("4012 8888 8888 1881", true)]
    [TestCase("378282246310005", true)]
    [TestCase("3714-496353-98431", true)]
    [TestCase("5555555555554444", true)]
    [TestCase("6011111111111117", true)]
    [TestCase("30569309025904", true)]
    [TestCase("3530111333300000", true)]
    [TestCase("4242424242424242", true)]
    [TestCase("5610591081018250", true)]
    [TestCase("4222 2222 2222 2", true)]
    [TestCase("  4111 1111 1111 1111  ", true)]
    [TestCase("4111-1111-1111-1111", true)]
    [TestCase("4263982640269299", true)]
    // Invalid cases
    [TestCase("4111111111111112", false)]
    [TestCase("378282246310006", false)]
    [TestCase("6011 1111 1111 1118", false)]
    [TestCase("1234567890123456", false)]
    [TestCase("4242-4242-4242-4241", false)]
    [TestCase("37828224631000", false)]
    [TestCase("4242 4242 4242 42422", false)]
    [TestCase("5610 5910 8101 8251", false)]
    public void Test_WhenCreditCardNumberIsValidOrInvalid_ShouldReturnCorrectResponse(string input, bool expected)
    {
        bool result = LuhnValidator.IsValidCardNumber(input);
        Assert.AreEqual(expected, result, $"Failed for input: {input}");
        Assert.Pass();
    }

    [TestCase("", false)]
    [TestCase("   ", false)]
    public void Test_WhenCreditCardNumberIsEmpty_ShouldReturnException(string input, bool expected)
    {
        var ex = Assert.Throws<InvalidCardFormatException>(() =>
            LuhnValidator.IsValidCardNumber(input));

        Assert.That(ex.ErrorCode, Does.Contain("INVALID_CARD_FORMAT"));
    }
    
    [TestCase("4111!1111@1111#111")]
    [TestCase("+4111111111111111")]
    public void Test_WhenCreditCardNumberContainsNonNumeric_ShouldReturnException(string input)
    {
        var ex = Assert.Throws<InvalidCardFormatException>(() =>
            LuhnValidator.IsValidCardNumber(input));

        Assert.That(ex.ErrorCode, Does.Contain("INVALID_CARD_FORMAT"));
    }
    
    [TestCase("4")]
    [TestCase("44444411111199999999")]
    [TestCase("42424242424")]
    public void Test_WhenCreditCardNumberLengthIsOutOfBounds_ShouldReturnException(string input)
    {
        var ex = Assert.Throws<InvalidCardLengthException>(() =>
            LuhnValidator.IsValidCardNumber(input));

        Assert.That(ex.ErrorCode, Does.Contain("INVALID_CARD_LENGTH"));
    }
}