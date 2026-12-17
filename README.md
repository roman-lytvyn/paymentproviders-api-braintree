# Braintree API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fbraintree?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/braintree/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fbraintree?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/braintree/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fbraintree%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/braintree/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Braintree)](https://www.nuget.org/packages/PaymentProviders.Api.Braintree)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Braintree)](https://www.nuget.org/packages/PaymentProviders.Api.Braintree)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/braintree/-/blob/main/LICENSE)

A typed client for the [Braintree GraphQL API](https://developer.paypal.com/braintree/graphql/guides/making_api_calls/):
transactions, refunds, PayPal, Venmo, US bank accounts, vaulted payment methods, customers, client tokens, disputes,
recurring billing, in-store readers and reports.

- **Typed GraphQL.** Every operation has a method, input classes and a ready selection of fields, which you can replace.
- **No exceptions for API errors.** Every call returns a response that holds the result or Braintree's errors.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Braintree
```

## Quick start

1. Sign in to the [Braintree sandbox control panel](https://sandbox.braintreegateway.com/login) (the live control panel
   is at https://www.braintreegateway.com/login).
2. Open Settings > API and generate a key. The page shows the merchant ID, the public key and the private key. See
   [gateway credentials](https://developer.paypal.com/braintree/articles/control-panel/important-gateway-credentials).
3. `paymentMethodId` is the token of a stored payment method. Your checkout page creates it with
   [Drop-in or Hosted Fields](https://developer.paypal.com/braintree/docs/start/overview), or you vault a sandbox card in
   the control panel under Customers.
4. Charge the payment method:

```csharp
using PaymentProviders.Api.Braintree;
using PaymentProviders.Api.Braintree.Models;

var braintree = BraintreeApiClient.Create(publicKey, privateKey, BraintreeEnvironment.Sandbox);

var charge = await braintree.Transactions.ChargePaymentMethodAsync(new ChargePaymentMethodInput
{
    PaymentMethodId = paymentMethodId,
    Transaction = new TransactionInput { Amount = "10.00", OrderId = "order-1001" }
});

if (charge.IsSuccess)
    Console.WriteLine($"{charge.Value!.Transaction!.Id} {charge.Value.Transaction.Status}");
```

`paymentMethodId` is the ID of a payment method your checkout page tokenized.

## Common tasks

### Create a client token for your checkout page

```csharp
var token = await braintree.ClientTokens.CreateClientTokenAsync();

Console.WriteLine(token.Value!.ClientToken);
```

### Keep a payment method

```csharp
var customer = await braintree.Customers.CreateCustomerAsync(new CreateCustomerInput
{
    Customer = new CustomerInput { FirstName = "Jane", LastName = "Doe", Email = "jane.doe@example.com" }
});

var vaulted = await braintree.PaymentMethods.VaultPaymentMethodAsync(new VaultPaymentMethodInput
{
    PaymentMethodId = paymentMethodId,
    CustomerId = customer.Value!.Customer!.Id
});

Console.WriteLine(vaulted.Value!.PaymentMethod!.Id);
```

### Refund a transaction

```csharp
var refund = await braintree.Transactions.RefundTransactionAsync(new RefundTransactionInput { TransactionId = transactionId });

Console.WriteLine(refund.Value!.Refund!.Status);
```

### Find transactions

Searches return one page of results; pass the end cursor back to get the next one.

```csharp
var search = new TransactionSearchInput { OrderId = new SearchTextInput { Is = "order-1001" } };
string? after = null;

do
{
    var page = await braintree.Transactions.SearchAsync(search, first: 50, after: after);
    if (!page.IsSuccess)
        break;

    foreach (var edge in page.Value!.Edges!)
        Console.WriteLine($"{edge.Node!.Id} {edge.Node.Status}");

    after = page.Value.PageInfo!.HasNextPage == true ? page.Value.PageInfo.EndCursor : null;
}
while (after != null);
```

### Choose the fields to get back

By default a call asks for the values of the result and of the objects around it, two levels deep. A record reached
from inside another one, such as the customer of a transaction, comes with its own values only. Replace the selection to
get more or less:

```csharp
var charge = await braintree.Transactions.ChargePaymentMethodAsync(
    new ChargePaymentMethodInput { PaymentMethodId = paymentMethodId, Transaction = new TransactionInput { Amount = "10.00" } },
    new BraintreeRequestOptions { Selection = "transaction { id status }" });
```

Fields that are not selected stay `null`. For a union such as `paymentMethodSnapshot`, `TypeName` says which type
came back.

### Send your own query

```csharp
using Newtonsoft.Json.Linq;

var node = await braintree.GraphQL.SendAsync<JObject>(
    "query($id: ID!) { node(id: $id) { ... on Transaction { status } } }",
    new { id = transactionId });

Console.WriteLine(node.Value!["node"]!["status"]);
```

### Add evidence to a dispute

```csharp
using var content = File.OpenRead("receipt.pdf");

var evidence = await braintree.Disputes.CreateDisputeFileEvidenceAsync(
    new CreateDisputeFileEvidenceInput { DisputeId = disputeId },
    new BraintreeFile(content, "receipt.pdf"));
```

Braintree accepts PNG, JPG, JPEG and PDF files of up to 4 MB, one per call.

## Handling responses

Calls return `BraintreeResponse<T>`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when the answer has no errors |
| `StatusCode` | HTTP status code of the answer; Braintree answers 200 also for calls that fail |
| `Value` | the result; after an error it holds the part Braintree could still produce, often `null` |
| `Error` | the errors Braintree reported, `null` when the call succeeded |
| `RequestId` | the request ID to quote to Braintree support |

```csharp
var response = await braintree.Account.PingAsync();

if (!response.IsSuccess)
{
    Console.WriteLine($"{response.Error} ({response.RequestId})");

    if (response.Error!.Is(BraintreeErrorClasses.Authentication))
        Console.WriteLine("Check the API keys and the environment.");
}
```

Some results carry an `errors` list of their own, next to the data.

## Repeating a call safely

Inputs of calls that move money, such as `ChargePaymentMethodInput`, have an `ApiRequestKey`. Choose it yourself, store
it with your order and send the same key when you repeat the call:

```csharp
var key = Guid.NewGuid().ToString();   // store it with your order before the call

var charge = await braintree.Transactions.ChargePaymentMethodAsync(new ChargePaymentMethodInput
{
    ApiRequestKey = key,
    PaymentMethodId = paymentMethodId,
    Transaction = new TransactionInput { Amount = "10.00" }
});
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var ping = await braintree.Account.PingAsync(cancellationToken: timeout.Token);
```

The environment, the API version sent as `Braintree-Version` and the request timeout are settings. The third argument
of the constructor takes your own `HttpMessageHandler`, for example for a proxy:

```csharp
var braintree = new BraintreeApiClient(new BraintreeApiSettings
{
    PublicKey = publicKey,
    PrivateKey = privateKey,
    Environment = BraintreeEnvironment.Production,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

Add the endpoint in the Braintree control panel. Braintree posts the form fields `bt_signature` and `bt_payload`; the
payload is XML. The client verifies and reads it the way the
[official SDK](https://github.com/braintree/braintree_dotnet) does:

```csharp
var webhook = new BraintreeWebhook(publicKey, privateKey);

app.MapPost("/braintree/webhooks", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();
    var notification = webhook.Parse(form["bt_signature"], form["bt_payload"]);

    if (notification == null)
        return Results.Unauthorized();

    if (notification.Kind == BraintreeWebhookKinds.TransactionSettled)
    {
        var transaction = notification.Transaction!;
        Console.WriteLine($"{transaction.Id}: {transaction.Amount} {transaction.CurrencyIsoCode}");
    }
    else if (notification.Dispute is { } dispute)
    {
        Console.WriteLine($"{dispute.Id} is {dispute.Status}, reply by {dispute.ReplyByDate}");
    }

    return Results.Ok();
});

app.MapGet("/braintree/webhooks", (HttpRequest request) =>
    webhook.AnswerChallenge(request.Query["bt_challenge"]) is { } answer ? Results.Text(answer) : Results.BadRequest());
```

Every notification is typed. The property that matches `Kind` is filled in: `Transaction`, `TransactionReview`,
`Disbursement`, `Dispute`, `Subscription` (with its `Transactions`), `MerchantAccount`, `PartnerMerchant`,
`ConnectedMerchant`, `OAuthAccessRevocation`, `AccountUpdaterDailyReport`, `GrantedPaymentMethodUpdate`, `PaymentMethod`,
`PaymentMethodCustomerDataUpdate`, `LocalPayment` and `Check`. A notification about a failed operation, such as
`subscription_charged_unsuccessfully`, also carries `Message` and `Errors`. Amounts are `decimal`, timestamps are
`DateTimeOffset`, dates such as `ReplyByDate` are `yyyy-MM-dd` strings like everywhere else in this client, and values
Braintree leaves out are `null`. Each typed object keeps its `Xml` and the notification keeps `Subject` and `Xml` for
fields the properties do not cover.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var braintree = new BraintreeApiClient(
    new BraintreeApiSettings { PublicKey = publicKey, PrivateKey = privateKey }, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your API keys and personal or card data. Do not write them to logs as they are.

## Running the tests

The unit tests need no Braintree account:

```
dotnet test PaymentProviders.Api.Braintree.UnitTests
```

The integration tests call the Braintree sandbox with the API keys of a sandbox account. Provide them through the
`BRAINTREE_PUBLIC_KEY`, `BRAINTREE_PRIVATE_KEY` and `BRAINTREE_MERCHANT_ID` environment variables (or a JSON file with
`publicKey`, `privateKey` and `merchantId` members, named by `BRAINTREE_KEY_FILE`) and run:

```
dotnet test PaymentProviders.Api.Braintree.IntegrationTests
```

Without keys these tests are skipped. Every query and mutation of the client is called, or listed with the reason in
`SandboxLimits.cs`; the run writes `endpoints.txt` with one line per operation, and the endpoints badge above is built
from it. The signature tests build and sign their own webhooks and need only the keys. The delivery tests additionally need `WEBHOOK_INBOX_URL`, `WEBHOOK_INBOX_TOKEN` and `BRAINTREE_WEBHOOK_CHANNEL`:
a webhook destination of the sandbox account must point to that inbox channel. They raise, accept and finalize disputes and run a subscription,
wait for the real deliveries and verify their signatures. Webhook kinds that a test cannot trigger are listed with their
reason in `WebhookLimits.cs`; Braintree sends no `transaction_*` webhook for sandbox transactions, even ones moved with
sandbox settlement.

## License

[MIT](https://git.lytvyn.org/payments/api/braintree/-/blob/main/LICENSE)
