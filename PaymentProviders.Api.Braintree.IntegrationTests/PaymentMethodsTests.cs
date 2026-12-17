using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class PaymentMethodsTests : TestsBase
{
	[Test]
	public async Task Card_IsTokenizedVaultedVerifiedAndDeleted()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var id = await customer.VaultCardAsync();

		var verification = Ok(await Client.PaymentMethods.VerifyPaymentMethodAsync(new VerifyPaymentMethodInput { PaymentMethodId = id }));
		Assert.That(verification.Value, Is.Not.Null);
		Ok(await Client.PaymentMethods.VerifyCreditCardAsync(new VerifyCreditCardInput { PaymentMethodId = id }));
		Ok(await Client.PaymentMethods.SearchVerificationsAsync(new VerificationSearchInput(), first: 5));
	}

	[Test]
	public async Task VaultCreditCard_StoresTheCardForTheCustomer()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var vaulted = Ok(await Client.PaymentMethods.VaultCreditCardAsync(new VaultCreditCardInput { PaymentMethodId = await TokenizeCardAsync(), CustomerId = customer.Id }));
		var id = vaulted.Value!.PaymentMethod!.Id!;
		Ok(await Client.PaymentMethods.DeletePaymentMethodFromVaultAsync(new DeletePaymentMethodFromVaultInput { PaymentMethodId = id }));
	}

	[Test]
	public async Task VaultedCard_IsChanged()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var id = await customer.VaultCardAsync();
		var skip = new CreditCardVerificationOptionsInput { Skip = true };

		Ok(await Client.PaymentMethods.UpdateCreditCardCardholderNameAsync(new UpdateCreditCardCardholderNameInput { PaymentMethodId = id, CardholderName = "Jane Roe", Verification = skip }));
		Ok(await Client.PaymentMethods.UpdateCreditCardExpirationDateAsync(new UpdateCreditCardExpirationDateInput { PaymentMethodId = id, ExpirationMonth = "11", ExpirationYear = "2031", Verification = skip }));
		Ok(await Client.PaymentMethods.UpdateCreditCardBillingAddressAsync(new UpdateCreditCardBillingAddressInput
		{
			PaymentMethodId = id,
			BillingAddress = new AddressInput { StreetAddress = "1 Main St", Locality = "Chicago", Region = "IL", PostalCode = "60601", CountryCode = "US" },
			Verification = skip
		}));
	}

	[Test]
	public async Task Credentials_AreTokenizedWithoutACustomer()
	{
		Assert.That(Ok(await Client.PaymentMethods.TokenizeCvvAsync(new TokenizeCvvInput { Cvv = "123" })).Value, Is.Not.Null);
		Ok(await Client.PaymentMethods.TokenizeNetworkTokenAsync(new TokenizeNetworkTokenInput
		{
			NetworkToken = new NetworkTokenInput
			{
				Number = "4111111111111111", ExpirationMonth = "12", ExpirationYear = "2030", Cryptogram = "AAAAAAAAAA", ECommerceIndicator = "05",
				OriginDetails = new NetworkTokenOriginDetailsInput { Origin = NetworkTokenOrigin.NetworkToken }
			}
		}));
		Ok(await Client.PaymentMethods.TokenizeCustomActionsPaymentMethodAsync(new TokenizeCustomActionsPaymentMethodInput
		{
			CustomActionsPaymentMethod = new CustomActionsPaymentMethodInput
			{
				ActionName = "example",
				Fields = new() { new CustomActionsPaymentMethodFieldInput { Name = "reference", Value = "abc", DisplayValue = "abc" } }
			}
		}));
	}

	[Test]
	public async Task UsBankAccount_IsTokenizedButNotVaulted()
	{
		var tokenized = Ok(await Client.UsBankAccounts.TokenizeUsBankAccountAsync(new TokenizeUsBankAccountInput
		{
			UsBankAccount = new UsBankAccountInput
			{
				AccountNumber = "1000000000", RoutingNumber = "011000015", AccountType = UsBankAccountType.Checking, AchMandate = "I authorize",
				IndividualOwner = new UsBankAccountIndividualOwnerInput { FirstName = "Jane", LastName = "Doe" },
				BillingAddress = new UsBankAccountBillingAddressInput { StreetAddress = "1 Main St", City = "Chicago", State = "IL", ZipCode = "60601" }
			}
		}));
		var token = tokenized.Value!.PaymentMethod!.Id!;
		await using var customer = await CustomerScope.CreateAsync();

		Refused(await Client.UsBankAccounts.VerifyUsBankAccountAsync(new VerifyUsBankAccountInput { PaymentMethodId = token, VerificationMethod = UsBankAccountVerificationMethod.NetworkCheck }));
		Refused(await Client.UsBankAccounts.VaultUsBankAccountAsync(new VaultUsBankAccountInput
		{
			PaymentMethodId = token, CustomerId = customer.Id, VerificationMethod = UsBankAccountVerificationMethod.NetworkCheck,
			AchMandate = "I authorize", AchMandateAcceptedAt = DateTime.UtcNow.ToString("o")
		}));
		Refused(await Client.UsBankAccounts.ConfirmMicroTransferAmountsAsync(new ConfirmMicroTransferAmountsInput { VerificationId = "unknown", AmountsInCents = new() { 1, 2 } }));
		Refused(await Client.UsBankAccounts.ChargeUsBankAccountAsync(new ChargeUsBankAccountInput { PaymentMethodId = token, Transaction = new TransactionInput { Amount = "1.00" } }));
		Refused(await Client.UsBankAccounts.RefundUsBankAccountAsync(new RefundUsBankAccountInput { PaymentMethodId = token, Refund = new DetachedRefundInput { Amount = "1.00" } }));
	}

	[Test]
	public async Task SingleUseToken_CannotBeVerified()
	{
		Refused(await Client.PaymentMethods.VerifyPaymentMethodAsync(new VerifyPaymentMethodInput { PaymentMethodId = await TokenizeCardAsync() }));
	}

	[Test]
	public async Task InvalidCard_IsRefused()
	{
		var response = await Client.PaymentMethods.TokenizeCreditCardAsync(new TokenizeCreditCardInput
		{
			CreditCard = new CreditCardInput { Number = "1234", ExpirationMonth = "12", ExpirationYear = "2030" }
		});
		Refused(response);
	}
}
