using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class PaymentMethodsTests : TestsBase
{
	[Test]
	public async Task Card_IsTokenizedVerifiedVaultedAndDeleted()
	{
		var customer = await CreateCustomerAsync();
		try
		{
			var token = await TokenizeCardAsync();
			Ok(await Client.PaymentMethods.VerifyPaymentMethodAsync(new VerifyPaymentMethodInput { PaymentMethodId = token }));

			var vaulted = Ok(await Client.PaymentMethods.VaultPaymentMethodAsync(new VaultPaymentMethodInput { PaymentMethodId = await TokenizeCardAsync(), CustomerId = customer }));
			var id = vaulted.Value!.PaymentMethod!.Id!;
			Ok(await Client.PaymentMethods.SearchVerificationsAsync(new VerificationSearchInput(), first: 5));
			Ok(await Client.PaymentMethods.DeletePaymentMethodFromVaultAsync(new DeletePaymentMethodFromVaultInput { PaymentMethodId = id }));
		}
		finally
		{
			await DeleteCustomerAsync(customer);
		}
	}

	[Test]
	public async Task DeclinedCard_IsRefused()
	{
		var response = await Client.PaymentMethods.TokenizeCreditCardAsync(new TokenizeCreditCardInput
		{
			CreditCard = new CreditCardInput { Number = "1234", ExpirationMonth = "12", ExpirationYear = "2030" }
		});
		Refused(response);
	}
}
