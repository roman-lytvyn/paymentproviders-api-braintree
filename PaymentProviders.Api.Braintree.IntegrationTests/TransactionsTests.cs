using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class TransactionsTests : TestsBase
{
	[Test]
	public async Task Charge_IsSettledAndRefunded()
	{
		var id = await ChargeAsync();

		Ok(await Client.Transactions.SearchAsync(new TransactionSearchInput { Id = new SearchValueInput { Is = id } }, first: 5));
		Ok(await Client.Transactions.SandboxSettleTransactionAsync(new SandboxSettleTransactionInput { TransactionId = id, SettlementState = SandboxSettlementState.Settled }));
		Ok(await Client.Transactions.RefundTransactionAsync(new RefundTransactionInput { TransactionId = id, Refund = new RefundInput { Amount = "5.00" } }));
		Ok(await Client.Transactions.SearchRefundsAsync(new RefundSearchInput(), first: 5));
		Ok(await Client.Transactions.SearchPaymentsAsync(new PaymentSearchInput(), first: 5));
	}

	[Test]
	public async Task Authorization_IsCapturedPartiallyAndVoided()
	{
		var authorized = Ok(await Client.Transactions.AuthorizePaymentMethodAsync(new AuthorizePaymentMethodInput
		{
			PaymentMethodId = await TokenizeCardAsync(),
			Transaction = new TransactionInput { Amount = "20.00" }
		}));
		var id = authorized.Value!.Transaction!.Id!;

		Ok(await Client.Transactions.CaptureTransactionAsync(new CaptureTransactionInput { TransactionId = id }));
		Answered(await Client.Transactions.VoidTransactionAsync(new VoidTransactionInput { TransactionId = id }));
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
	public async Task Charge_IsReversed()
	{
		var id = await ChargeAsync("12.00");
		Answered(await Client.Transactions.ReverseTransactionAsync(new ReverseTransactionInput { TransactionId = id }));
	}

	[Test]
	public async Task DeclinedAmount_IsRefused()
	{
		var response = await Client.Transactions.ChargePaymentMethodAsync(new ChargePaymentMethodInput
		{
			PaymentMethodId = await TokenizeCardAsync(),
			Transaction = new TransactionInput { Amount = "2000.00" }
		});
		Refused(response);
	}
}
