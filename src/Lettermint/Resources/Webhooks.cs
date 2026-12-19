using Lettermint.Internal;
using Lettermint.Models;

namespace Lettermint;

/// <summary>Delivery attempts of a webhook. Needs the team token.</summary>
public sealed class WebhookDeliveries : ApiResource
{
    internal WebhookDeliveries(Transport transport)
        : base(transport)
    {
    }

    /// <summary>Lists the deliveries of a webhook, one page at a time.</summary>
    public Task<ListWebhookDeliveriesResponse> ListAsync(string webhookId, ListWebhookDeliveriesQuery? query = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.ListWebhookDeliveries, "Webhooks.Deliveries.ListAsync", [webhookId], query, default, options, cancellationToken);

    /// <summary>Iterates over every delivery of a webhook, following <c>next_cursor</c>.</summary>
    public IAsyncEnumerable<WebhookDeliveryListData> IterateAsync(string webhookId, ListWebhookDeliveriesQuery? query = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.PaginateAsync<ListWebhookDeliveriesQuery, ListWebhookDeliveriesResponse, WebhookDeliveryListData>(Operations.ListWebhookDeliveries, "Webhooks.Deliveries.IterateAsync", [webhookId], query, options, cancellationToken);

    /// <summary>Retrieves one delivery attempt.</summary>
    public Task<WebhookDeliveryData> RetrieveAsync(string webhookId, string deliveryId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.GetWebhookDelivery, "Webhooks.Deliveries.RetrieveAsync", [webhookId, deliveryId], default, default, options, cancellationToken);

    /// <summary>
    /// Sends the delivery's original payload to the webhook again now. The retry counts as a delivery attempt;
    /// if it fails with a retryable error, automatic retries continue. A delivery whose payload was not retained
    /// (<c>PayloadRetained</c> is false) cannot be retried: the API answers 409 with
    /// <c>WEBHOOK_DELIVERY_PAYLOAD_NOT_RETAINED</c>.
    /// </summary>
    public Task<RetryWebhookDeliveryResponse> RetryAsync(string webhookId, string deliveryId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.RetryWebhookDelivery, "Webhooks.Deliveries.RetryAsync", [webhookId, deliveryId], default, default, options, cancellationToken);
}

/// <summary>Webhook endpoints. Needs the team token. To verify incoming deliveries, use <see cref="Webhook"/>.</summary>
public sealed class Webhooks : ApiResource
{
    internal Webhooks(Transport transport)
        : base(transport)
    {
        Deliveries = new WebhookDeliveries(transport);
    }

    /// <summary>Delivery attempts of a webhook.</summary>
    public WebhookDeliveries Deliveries { get; }

    /// <summary>Lists webhooks, one page at a time.</summary>
    public Task<ListWebhooksResponse> ListAsync(ListWebhooksQuery? query = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.ListWebhooks, "Webhooks.ListAsync", [], query, default, options, cancellationToken);

    /// <summary>Iterates over every webhook, following <c>next_cursor</c>.</summary>
    public IAsyncEnumerable<WebhookListData> IterateAsync(ListWebhooksQuery? query = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.PaginateAsync<ListWebhooksQuery, ListWebhooksResponse, WebhookListData>(Operations.ListWebhooks, "Webhooks.IterateAsync", [], query, options, cancellationToken);

    /// <summary>Creates a webhook. The response holds its signing secret once.</summary>
    public Task<WebhookSecretResponse> CreateAsync(StoreWebhookData body, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.CreateWebhook, "Webhooks.CreateAsync", [], default, body, options, cancellationToken);

    /// <summary>Retrieves a webhook.</summary>
    public Task<WebhookData> RetrieveAsync(string webhookId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.GetWebhook, "Webhooks.RetrieveAsync", [webhookId], default, default, options, cancellationToken);

    /// <summary>Updates a webhook.</summary>
    public Task<WebhookMutationResponse> UpdateAsync(string webhookId, UpdateWebhookData body, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.UpdateWebhook, "Webhooks.UpdateAsync", [webhookId], default, body, options, cancellationToken);

    /// <summary>Deletes a webhook.</summary>
    public Task<MessageResponse> DeleteAsync(string webhookId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.DeleteWebhook, "Webhooks.DeleteAsync", [webhookId], default, default, options, cancellationToken);

    /// <summary>Sends a <c>webhook.test</c> delivery. It sends no request body.</summary>
    public Task<TestWebhookResponse> TestAsync(string webhookId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.TestWebhook, "Webhooks.TestAsync", [webhookId], default, default, options, cancellationToken);

    /// <summary>
    /// Sends a test delivery. <c>Event</c> chooses the event to send a sample of: <c>webhook.test</c> (the default) or
    /// one of the webhook's events; <c>Email</c> chooses the address in the sample. A sample has the shape of the real
    /// event, sample values, IDs that do not exist, and <c>"test": true</c>. <c>null</c> sends no
    /// body, like <see cref="TestAsync(string, RequestOptions?, CancellationToken)"/>.
    /// </summary>
    /// <remarks>This overload keeps <c>TestAsync(webhookId, null)</c> unambiguous.</remarks>
    public Task<TestWebhookResponse> TestAsync(string webhookId, TestWebhookData? body)
        => TestAsync(webhookId, body, null, default);

    /// <summary>
    /// Sends a test delivery. <c>Event</c> chooses the event to send a sample of: <c>webhook.test</c> (the default) or
    /// one of the webhook's events; <c>Email</c> chooses the address in the sample: the recipient of an outbound
    /// message event, the sender of an inbound event, or the suppressed address of a suppression event. A sample has
    /// the shape of the real event, sample values, IDs that do not exist, and <c>"test": true</c>.
    /// <c>null</c> sends no body. An invalid body throws <see cref="ValidationException"/> (422) with field errors.
    /// </summary>
    /// <param name="webhookId">The webhook to send the test delivery to.</param>
    /// <param name="body">The event and address of the sample; <c>null</c> sends no body.</param>
    /// <param name="options">The timeout of this call.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    public Task<TestWebhookResponse> TestAsync(string webhookId, TestWebhookData? body, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.TestWebhook, "Webhooks.TestAsync", [webhookId], default, body, options, cancellationToken);

    /// <summary>Replaces the signing secret. The response holds the new secret once.</summary>
    public Task<WebhookSecretResponse> RegenerateSecretAsync(string webhookId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.RegenerateWebhookSecret, "Webhooks.RegenerateSecretAsync", [webhookId], default, default, options, cancellationToken);
}
