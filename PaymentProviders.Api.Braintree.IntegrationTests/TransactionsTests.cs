using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class TransactionsTests : TestsBase
{
	[Test]
	public async Task Charge_IsSearchedSettledRefundedAndReversed()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var method = await customer.VaultCardAsync();
		var id = Ok(await Client.Transactions.ChargePaymentMethodAsync(new ChargePaymentMethodInput { PaymentMethodId = method, Transaction = new TransactionInput { Amount = "10.00" } })).Value!.Transaction!.Id!;

		var found = Ok(await Client.Transactions.SearchAsync(new TransactionSearchInput { Id = new SearchValueInput { Is = id } }, first: 5));
		Assert.That(found.Value?.Edges, Is.Not.Empty);
		Assert.That(await TrySettleAsync(id), Is.True);

		var refund = Ok(await Client.Transactions.RefundTransactionAsync(new RefundTransactionInput { TransactionId = id, Refund = new RefundInput { Amount = "2.00" } }));
		Ok(await Client.Transactions.ReverseRefundAsync(new ReverseRefundInput { RefundId = refund.Value!.Refund!.Id }));
		Ok(await Client.Transactions.SearchRefundsAsync(new RefundSearchInput(), first: 5));
		Ok(await Client.Transactions.SearchPaymentsAsync(new PaymentSearchInput(), first: 5));
	}

	[Test]
	public async Task SettledCharge_IsReversed()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var method = await customer.VaultCardAsync();
		var id = Ok(await Client.Transactions.ChargeCreditCardAsync(new ChargeCreditCardInput { PaymentMethodId = method, Transaction = new TransactionInput { Amount = "12.00" } })).Value!.Transaction!.Id!;
		Assert.That(await TrySettleAsync(id), Is.True);
		Ok(await Client.Transactions.ReverseTransactionAsync(new ReverseTransactionInput { TransactionId = id }));
	}

	[Test]
	public async Task Authorization_IsCaptured()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var method = await customer.VaultCardAsync();
		var id = Ok(await Client.Transactions.AuthorizeCreditCardAsync(new AuthorizeCreditCardInput { PaymentMethodId = method, Transaction = new TransactionInput { Amount = "20.00" } })).Value!.Transaction!.Id!;
		Ok(await Client.Transactions.CaptureTransactionAsync(new CaptureTransactionInput { TransactionId = id }));
	}

	[Test]
	public async Task Authorization_IsVoided()
	{
		var authorized = Ok(await Client.Transactions.AuthorizePaymentMethodAsync(new AuthorizePaymentMethodInput
		{
			PaymentMethodId = await TokenizeCardAsync(),
			Transaction = new TransactionInput { Amount = "15.00" }
		}));
		Ok(await Client.Transactions.VoidTransactionAsync(new VoidTransactionInput { TransactionId = authorized.Value!.Transaction!.Id! }));
	}

	[Test]
	public async Task DeclinedAmount_IsAnsweredWithADeclinedTransaction()
	{
		var response = Ok(await Client.Transactions.ChargePaymentMethodAsync(new ChargePaymentMethodInput
		{
			PaymentMethodId = await TokenizeCardAsync(),
			Transaction = new TransactionInput { Amount = "2000.00" }
		}));
		Assert.That(response.Value!.Transaction!.Status, Is.EqualTo(PaymentStatus.ProcessorDeclined));
	}

	[Test]
	public async Task UnknownTransaction_IsRefused()
	{
		Refused(await Client.Transactions.CaptureTransactionAsync(new CaptureTransactionInput { TransactionId = "unknown" }));
		Refused(await Client.Transactions.VoidTransactionAsync(new VoidTransactionInput { TransactionId = "unknown" }));
		Refused(await Client.Transactions.RefundTransactionAsync(new RefundTransactionInput { TransactionId = "unknown", Refund = new RefundInput { Amount = "1.00" } }));
	}

	[Test]
	public async Task RestrictedTransactionOperations_AreRefused()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var method = await customer.VaultCardAsync();
		var authorized = Ok(await Client.Transactions.AuthorizePaymentMethodAsync(new AuthorizePaymentMethodInput { PaymentMethodId = method, Transaction = new TransactionInput { Amount = "30.00", OrderId = Unique("restricted"), CustomFields = new() { new CustomFieldInput { Name = "test_field", Value = "start" } } } })).Value!.Transaction!.Id!;

		Refused(await Client.Transactions.PartialCaptureTransactionAsync(new PartialCaptureTransactionInput { TransactionId = authorized, Transaction = new PartialCaptureTransactionOptionsInput { Amount = "10.00", FinalCapture = true } }));
		Refused(await Client.Transactions.UpdateTransactionAmountAsync(new UpdateTransactionAmountInput { TransactionId = authorized, Amount = "25.00" }));
		Ok(await Client.Transactions.UpdateCustomFieldsAsync(new UpdateCustomFieldsInput { Id = authorized, CustomFields = new() { new CustomFieldInput { Name = "test_field", Value = "abc" } } }));
		Refused(await Client.Transactions.CreateTransactionPackageTrackingAsync(new CreateTransactionPackageTrackingInput { TransactionId = authorized, TrackingNumber = "1Z999", Carrier = "UPS" }));
		Refused(await Client.Transactions.RefundCreditCardAsync(new RefundCreditCardInput { PaymentMethodId = method, Refund = new DetachedRefundInput { Amount = "1.00" } }));
		Refused(await Client.Transactions.CreateOfflineDeclinedTransactionAsync(new CreateOfflineDeclinedTransactionInput { PaymentMethodId = method, Transaction = new TransactionInput { Amount = "3.00" } }));
		Refused(await Client.Transactions.EvaluateTransactionRiskAsync(new EvaluateTransactionRiskInput { PaymentMethodId = method, Transaction = new TransactionRiskEvaluateInput { Amount = new MonetaryAmountInput { Value = "5.00", CurrencyCode = "USD" } } }));
		Refused(await Client.Transactions.SubmitTransactionFeedbackAsync(new SubmitTransactionFeedbackInput { RiskDataId = "unknown", ExternalTransactionId = "unknown", ExternalPaymentResponse = new ExternalPaymentResponseInput { Status = ExternalPaymentStatus.Success } }));
		Refused(await Client.Transactions.PerformThreeDSecureLookupAsync(new PerformThreeDSecureLookupInput { PaymentMethodId = method, Amount = "5.00" }));
		Refused(await Client.Transactions.CreateTransactionRiskContextAsync(new CreateTransactionRiskContextInput
		{
			PaypalRiskCorrelationId = Key(),
			RiskContext = new PayPalTransactionRiskContextInput { Fields = new() { new PayPalTransactionRiskContextDataFieldInput { Name = "a", Value = "b" } } }
		}));

		Ok(await Client.Transactions.VoidTransactionAsync(new VoidTransactionInput { TransactionId = authorized }));
	}

	[Test]
	public async Task PaymentLevelFeeReport_IsAnsweredForADayWithTransactions()
	{
		await ChargeAsync("4.00");
		Answered(await Client.Reports.GetPaymentLevelFeesAsync(DateTime.UtcNow.ToString("yyyy-MM-dd")));
	}
}
