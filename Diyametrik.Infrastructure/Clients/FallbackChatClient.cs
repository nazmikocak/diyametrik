using System.Runtime.CompilerServices;
using Diyametrik.Entity.Logs;
using Google.GenAI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace Diyametrik.Infrastructure.Clients
{
    /// <summary>
    /// Sends each call to the first model that answers and stays with that model for the next calls.
    /// </summary>
    /// <remarks>
    /// A model that is busy, silent or returns neither text nor a call is replaced only before it sends something; after
    /// that the error is thrown, because the call cannot be repeated without repeating its text. The given clients are not
    /// disposed.
    /// </remarks>
    internal sealed class FallbackChatClient : IChatClient
    {
        private static readonly TimeSpan IdleTimeout = TimeSpan.FromSeconds(20);

        private readonly List<IChatClient> _chatClients;
        private readonly ILogger _logger;
        private int _index;


        internal FallbackChatClient(List<IChatClient> chatClients, ILogger logger)
        {
            _logger = logger;
            _chatClients = chatClients;
        }


        /// <inheritdoc />
        public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            return await GetStreamingResponseAsync(messages, options, cancellationToken).ToChatResponseAsync(cancellationToken);
        }


        /// <inheritdoc />
        public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            List<ChatMessage> chatMessages = [.. messages];

            for (var attempt = 1; attempt <= _chatClients.Count; attempt++)
            {
                using var idleSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                await using var chatResponseUpdates = _chatClients[_index].GetStreamingResponseAsync(chatMessages, options, idleSource.Token).GetAsyncEnumerator(idleSource.Token);

                // Updates without text or a call are held back, so that an empty answer can still be given up.
                var heldChatResponseUpdates = new List<ChatResponseUpdate>();
                var hasOutput = false;

                while (true)
                {
                    idleSource.CancelAfter(IdleTimeout);

                    try
                    {
                        if (!await chatResponseUpdates.MoveNextAsync())
                        {
                            if (hasOutput)
                            {
                                yield break;
                            }

                            var emptyModelIndex = _index;
                            UseNextModel();

                            if (attempt < _chatClients.Count)
                            {
                                _logger.ChatModelAnswerMissed(emptyModelIndex);
                                break;
                            }

                            throw new InvalidOperationException("No model returned an answer.");
                        }
                    }
                    catch (Exception ex) when (!cancellationToken.IsCancellationRequested && IsUnavailable(ex))
                    {
                        var failedModelIndex = _index;
                        UseNextModel();

                        if (!hasOutput && attempt < _chatClients.Count)
                        {
                            _logger.ChatModelFailed(ex, failedModelIndex);
                            break;
                        }

                        if (ex is OperationCanceledException)
                        {
                            throw new TimeoutException("The model sent nothing in time.", ex);
                        }

                        throw;
                    }

                    idleSource.CancelAfter(Timeout.InfiniteTimeSpan);

                    var chatResponseUpdate = chatResponseUpdates.Current;
                    heldChatResponseUpdates.Add(chatResponseUpdate);
                    hasOutput = hasOutput || !string.IsNullOrWhiteSpace(chatResponseUpdate.Text) || chatResponseUpdate.Contents.OfType<FunctionCallContent>().Any();

                    if (!hasOutput)
                    {
                        continue;
                    }

                    foreach (var heldChatResponseUpdate in heldChatResponseUpdates)
                    {
                        yield return heldChatResponseUpdate;
                    }

                    heldChatResponseUpdates.Clear();
                }
            }
        }


        /// <inheritdoc />
        public object? GetService(Type serviceType, object? serviceKey = null)
        {
            return _chatClients[_index].GetService(serviceType, serviceKey);
        }


        /// <inheritdoc />
        public void Dispose()
        {
        }


        private static bool IsUnavailable(Exception exception)
        {
            return exception switch
            {
                // The model is not offered any more, its quota is used up, or the service has a problem.
                ApiException apiException => (int)apiException.StatusCode is 404 or 429 or >= 500,
                _                         => exception is OperationCanceledException or TimeoutException or HttpRequestException
            };
        }


        private void UseNextModel()
        {
            _index = (_index + 1) % _chatClients.Count;
        }
    }
}
