using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>Venmo, PayPal and local payment methods; the sandbox merchant has none of them enabled.</summary>
public class WalletsTests : TestsBase
{
	[Test]
	public async Task VenmoContext_IsCreated()
	{
		Ok(await Client.Venmo.CreateVenmoPaymentContextAsync(new CreateVenmoPaymentContextInput
		{
			Intent = VenmoIntent.Continue, PaymentMethodUsage = PaymentMethodUsage.MultiUse, CustomerClient = CustomerClient.Desktop
		}));
	}

	[Test]
	public async Task VenmoAccount_IsRefusedWithoutABuyerToken()
	{
		Refused(await Client.Venmo.AuthorizeVenmoAccountAsync(new AuthorizeVenmoAccountInput { PaymentMethodId = "unknown", Transaction = new TransactionInput { Amount = "1.00" } }));
		Refused(await Client.Venmo.ChargeVenmoAccountAsync(new ChargeVenmoAccountInput { PaymentMethodId = "unknown", Transaction = new TransactionInput { Amount = "1.00" } }));
	}

	[Test]
	public async Task PayPal_IsRefusedWithoutALinkedAccount()
	{
		var merchantAccount = BraintreeTestConfig.MerchantId;
		var amount = new MonetaryAmountInput { Value = "5.00", CurrencyCode = "USD" };
		Refused(await Client.PayPal.CreatePayPalOneTimePaymentAsync(new CreatePayPalOneTimePaymentInput { MerchantAccountId = merchantAccount, Amount = amount, ReturnUrl = "https://example.com/return", CancelUrl = "https://example.com/cancel", Intent = PayPalIntent.Sale }));
		Refused(await Client.PayPal.CreatePayPalBillingAgreementAsync(new CreatePayPalBillingAgreementInput { MerchantAccountId = merchantAccount, ReturnUrl = "https://example.com/return", CancelUrl = "https://example.com/cancel", Description = "Example" }));
		Refused(await Client.PayPal.GetOrderDetailsAsync(new PayPalOrderDetailsInput { OrderId = "unknown" }));
		Refused(await Client.PayPal.GetBillingAgreementDetailsAsync(new PayPalBillingAgreementDetailsInput { BillingAgreementToken = "unknown" }));
		Refused(await Client.PayPal.TokenizePayPalOneTimePaymentAsync(new TokenizePayPalOneTimePaymentInput { PaypalOneTimePayment = new PayPalOneTimePaymentInput { PayerId = "unknown", PaymentId = "unknown" } }));
		Refused(await Client.PayPal.TokenizePayPalBillingAgreementAsync(new TokenizePayPalBillingAgreementInput { BillingAgreement = new PayPalBillingAgreementInput { BillingAgreementToken = "unknown" } }));
		Refused(await Client.PayPal.UpdatePayPalOneTimePaymentAsync(new UpdatePayPalOneTimePaymentInput { PaymentMethodId = "unknown" }));
		Refused(await Client.PayPal.GenerateEditFundingInstrumentUrlAsync(new GenerateEditFundingInstrumentUrlInput { VaultedBillingAgreementId = "unknown", ReturnUrl = "https://example.com/return", CancelUrl = "https://example.com/cancel" }));
		Refused(await Client.PayPal.AuthorizePayPalAccountAsync(new AuthorizePayPalAccountInput { PaymentMethodId = "unknown", Transaction = new TransactionInput { Amount = "1.00" } }));
		Refused(await Client.PayPal.ChargePayPalAccountAsync(new ChargePayPalAccountInput { PaymentMethodId = "unknown", Transaction = new TransactionInput { Amount = "1.00" } }));
		Refused(await Client.PayPal.VaultPayPalBillingAgreementAsync(new VaultPayPalBillingAgreementInput { BillingAgreementId = "unknown", CustomerId = "unknown" }));
	}

	[Test]
	public async Task LocalPaymentContext_IsRefusedWithoutALocalPaymentMerchantAccount()
	{
		Refused(await Client.LocalPayments.CreateLocalPaymentContextAsync(new CreateLocalPaymentContextInput
		{
			PaymentContext = new LocalPaymentContextInput
			{
				Amount = new MonetaryAmountInput { Value = "5.00", CurrencyCode = "EUR" }, Type = LocalPaymentMethodType.Ideal, CountryCode = "NL",
				ReturnUrl = "https://example.com/return", CancelUrl = "https://example.com/cancel",
				PayerInfo = new LocalPaymentPayerInfoInput { GivenName = "Jane", Surname = "Doe", Email = Email() }
			}
		}));
		Refused(await Client.LocalPayments.CreateNonInstantLocalPaymentContextAsync(new CreateNonInstantLocalPaymentContextInput { PaymentContext = new NonInstantLocalPaymentContextInput { Type = NonInstantLocalPaymentMethodType.Oxxo, CountryCode = "MX", ReturnUrl = "https://example.com/return", CancelUrl = "https://example.com/cancel", PayerInfo = new LocalPaymentPayerInfoInput { GivenName = "Jane", Surname = "Doe", Email = Email() }, Amount = new MonetaryAmountInput { Value = "5.00", CurrencyCode = "EUR" } } }));
	}

	[Test]
	public async Task ApplePayCard_IsTokenized()
	{
		Ok(await Client.ApplePay.TokenizeApplePayCardAsync(new TokenizeApplePayCardInput { ApplePaymentToken = new ApplePaymentTokenInput { PaymentData = "unknown", PaymentNetwork = "Visa", PaymentInstrumentName = "Visa 1111", TransactionIdentifier = "unknown" } }));
	}
}
