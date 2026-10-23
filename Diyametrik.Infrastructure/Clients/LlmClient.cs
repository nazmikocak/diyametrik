using System.Runtime.CompilerServices;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Infrastructure.Agents;
using Diyametrik.Infrastructure.Settings;
using Google.GenAI;
using Google.GenAI.Types;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using AiChatMessage = Microsoft.Extensions.AI.ChatMessage;
using ChatMessage = Diyametrik.Entity.Models.ChatMessage;

namespace Diyametrik.Infrastructure.Clients
{
    public sealed class LlmClient : ILlmClient, IDisposable
    {
        private const int MaxToolRounds = 5;

        private readonly LlmSettings _llmSettings;
        private readonly IAnalysisAgents _analysisAgents;
        private readonly Lazy<List<IChatClient>> _chatClients;


        public LlmClient(IOptions<LlmSettings> llmSettings, IAnalysisAgents analysisAgents)
        {
            _llmSettings = llmSettings.Value;
            _analysisAgents = analysisAgents;
            _chatClients = new Lazy<List<IChatClient>>(CreateChatClients, LazyThreadSafetyMode.PublicationOnly);
        }


        /// <inheritdoc />
        public async IAsyncEnumerable<LlmChunkResponseDto> StreamAnswerAsync(List<ChatMessage> history, string question, [EnumeratorCancellation] CancellationToken ct = default)
        {
            using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutSource.CancelAfter(TimeSpan.FromSeconds(_llmSettings.TimeoutSeconds));

            List<AiChatMessage> chatMessages =
            [
                .. history.SelectMany(chatMessage => new[]
                {
                    new AiChatMessage(ChatRole.User, chatMessage.Question),
                    new AiChatMessage(ChatRole.Assistant, chatMessage.Answer)
                }),
                new AiChatMessage(ChatRole.User, question)
            ];

            ChatChartResponseDto? chart = null;
            var agent = _analysisAgents.CreateChat(CreateFallbackChatClient(), chatChart => chart = chatChart);

            await foreach (var update in agent.RunStreamingAsync(chatMessages, cancellationToken: timeoutSource.Token))
            {
                foreach (var functionCall in update.Contents.OfType<FunctionCallContent>())
                {
                    yield return new LlmChunkResponseDto { ToolName = functionCall.Name };
                }

                var finishReason = (update.RawRepresentation as ChatResponseUpdate)?.FinishReason;
                yield return new LlmChunkResponseDto
                {
                    Text       = update.Text,
                    IsNewRound = update.Contents.OfType<FunctionResultContent>().Any(),
                    IsFinal    = finishReason.Equals(ChatFinishReason.Stop) || finishReason.Equals(ChatFinishReason.Length)
                };
            }

            if (chart is not null)
            {
                yield return new LlmChunkResponseDto { Chart = chart };
            }
        }


        /// <inheritdoc />
        public async Task<string> CommentAsync(string chartName, string data, CancellationToken ct = default)
        {
            using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutSource.CancelAfter(TimeSpan.FromSeconds(_llmSettings.TimeoutSeconds));

            var agent = _analysisAgents.CreateComment(CreateFallbackChatClient());
            var response = await agent.RunAsync($"Chart: {chartName}\nData: {data}", cancellationToken: timeoutSource.Token);

            return response.Text.Trim();
        }


        /// <inheritdoc />
        public void Dispose()
        {
            if (!_chatClients.IsValueCreated)
            {
                return;
            }

            foreach (var chatClient in _chatClients.Value)
            {
                chatClient.Dispose();
            }
        }


        private List<IChatClient> CreateChatClients()
        {
            if (string.IsNullOrWhiteSpace(_llmSettings.ApiKey) || _llmSettings.Models.Length.Equals(0))
            {
                throw new InvalidOperationException("LlmSettings:ApiKey or Models is missing.");
            }

            var client = new Client(apiKey: _llmSettings.ApiKey, httpOptions: new HttpOptions { BaseUrl = _llmSettings.BaseUrl });

            return [.. _llmSettings.Models.Select(model => client.AsIChatClient(model))];
        }


        // Every answer starts with the first model again, so a model that was busy for a moment is not left behind.
        private IChatClient CreateFallbackChatClient()
        {
            return new FallbackChatClient(_chatClients.Value)
                .AsBuilder()
                .UseFunctionInvocation(configure: functionInvokingChatClient => functionInvokingChatClient.MaximumIterationsPerRequest = MaxToolRounds)
                .Build();
        }
    }
}
