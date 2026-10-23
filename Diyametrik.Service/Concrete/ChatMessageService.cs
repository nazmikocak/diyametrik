using System.Net.ServerSentEvents;
using System.Text;
using AutoMapper;
using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Enums;
using Diyametrik.Entity.Models;
using Diyametrik.Infrastructure.Clients;
using Diyametrik.Repository.Abstract;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Exceptions;
using Diyametrik.Service.Exceptions.Types;
using Diyametrik.Service.Utilities;
using Microsoft.Data.SqlClient;

namespace Diyametrik.Service.Concrete
{
    public sealed class ChatMessageService : IChatMessageService
    {
        private const int DailyQuestionLimit = 15;
        private const int HistoryLimit = 6;

        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILlmClient _llmClient;
        private readonly IMapper _mapper;


        public ChatMessageService(IRepositoryManager repository, IUnitOfWork unitOfWork, ILlmClient llmClient, IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _llmClient = llmClient;
            _mapper = mapper;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<ChatMessageResponseDto>> GetAllAsync(ChatMessageFilterRequestDto request, CancellationToken ct = default)
        {
            var chatMessages = await _repository.ChatMessage.GetAllAsync(
                request.Search?.Trim(), request.Sort, request.Direction, (request.Page - 1) * request.PageSize, request.PageSize, ct)
                ?? [];
            var totalCount = await _repository.ChatMessage.GetCountAsync(request.Search?.Trim(), ct);

            return new PaginationResponseDto<ChatMessageResponseDto>
            {
                Items = _mapper.Map<IReadOnlyList<ChatMessageResponseDto>>(chatMessages),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<ChatChartResponseDto> GetChartAsync(Guid id, CancellationToken ct = default)
        {
            var chatMessage = await _repository.ChatMessage.GetByIdAsync(id, ct);

            return ChartSerializer.Deserialize(chatMessage?.Chart)
                ?? throw new NotFoundException("Bu grafik artık yok.", ErrorCodes.ChatMessageNotFound);
        }


        /// <inheritdoc />
        public async Task<EventProducer> CreateAsync(string visitorHash, CreateChatMessageRequestDto request, CancellationToken ct = default)
        {
            var today = TurkeyTimeConverter.FromUtc(DateTime.UtcNow).Date;
            var chatMessage = new ChatMessage
            {
                Id = Guid.NewGuid(),
                VisitorHash = visitorHash,
                ConversationId = request.ConversationId!.Value,
                Question = request.Question.Trim(),
                Status = ChatMessageStatus.Pending
            };

            var history = await _repository.ChatMessage.GetAllByConversationIdAsync(chatMessage.ConversationId, visitorHash, HistoryLimit, ct)
                ?? [];

            await _unitOfWork.BeginAsync(ct);
            try
            {
                chatMessage = await _repository.ChatMessage.CreateAsync(chatMessage, TurkeyTimeConverter.ToUtc(today), DailyQuestionLimit, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 51000 && ex.Message.Contains("usp_insert_chat_message_daily_limit"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new TooManyRequestsException($"Bugünkü {DailyQuestionLimit} soru hakkınızı kullandınız. Yarın yeniden sorabilirsiniz.", ErrorCodes.DailyQuestionLimitReached);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            // Takes no request token: the answer is saved even if the visitor leaves.
            return async channelWriter =>
            {
                try
                {
                    var answer = new StringBuilder();
                    ChatChartResponseDto? chart = null;
                    var isFinished = false;
                    var isSeparatorNeeded = false;

                    await foreach (var chunk in _llmClient.StreamAnswerAsync(history, chatMessage.Question))
                    {
                        chart = chunk.Chart ?? chart;
                        if (chunk.ToolName is not null)
                        {
                            channelWriter.TryWrite(new SseItem<object>(new ChatMessageToolResponseDto { Tool = chunk.ToolName }, StreamEvents.ToolStarted));
                        }

                        if (chunk.IsNewRound)
                        {
                            isFinished = false;
                            isSeparatorNeeded = answer.Length > 0;
                        }

                        if (chunk.Text.Length > 0)
                        {
                            var text = isSeparatorNeeded ? $"\n\n{chunk.Text}" : chunk.Text;
                            isSeparatorNeeded = false;
                            answer.Append(text);
                            channelWriter.TryWrite(new SseItem<object>(new ChatMessageDeltaResponseDto { Text = text }, StreamEvents.TextDelta));
                        }

                        isFinished = isFinished || chunk.IsFinal;
                    }

                    // The model can close the stream early without an error; such an answer is only half of one.
                    if (!isFinished || string.IsNullOrWhiteSpace(answer.ToString()))
                    {
                        throw new InvalidOperationException("The model returned an empty or unfinished answer.");
                    }

                    chatMessage.Answer = answer.ToString().Trim();
                    chatMessage.Chart = chart is null ? null : ChartSerializer.Serialize(chart);
                    chatMessage.Status = ChatMessageStatus.Completed;

                    await _unitOfWork.BeginAsync();
                    try
                    {
                        await _repository.ChatMessage.UpdateAsync(chatMessage, _unitOfWork);

                        await _unitOfWork.CommitAsync();
                    }
                    catch
                    {
                        await _unitOfWork.RollbackAsync();
                        throw;
                    }

                    if (chart is not null)
                    {
                        channelWriter.TryWrite(new SseItem<object>(chart, StreamEvents.Chart));
                    }

                    channelWriter.TryWrite(new SseItem<object>(new ChatMessageCompletedResponseDto { Id = chatMessage.Id }, StreamEvents.Done));
                }
                catch (Exception)
                {
                    chatMessage.Answer = null;
                    chatMessage.Chart = null;
                    chatMessage.Status = ChatMessageStatus.Failed;

                    try
                    {
                        await _unitOfWork.BeginAsync();
                        await _repository.ChatMessage.UpdateAsync(chatMessage, _unitOfWork);

                        await _unitOfWork.CommitAsync();
                    }
                    catch (Exception)
                    {
                        // The question stays pending and stops counting for the daily limit after five minutes.
                        await _unitOfWork.RollbackAsync();
                    }

                    var error = new ApiErrorDto { Code = ErrorCodes.ServiceUnavailable, Message = "Yapay zeka şu an yanıt veremiyor. Lütfen biraz sonra yeniden deneyin." };
                    channelWriter.TryWrite(new SseItem<object>(error, StreamEvents.Error));
                }
            };
        }
    }
}
