using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Service.Utilities;
using Diyametrik.Web.Utilities;

namespace Diyametrik.Web.Results
{
    /// <summary>
    /// Sends the events of an <see cref="EventProducer" /> as Server-Sent Events.
    /// </summary>
    /// <remarks>The request ends when the producer ends, also when the visitor has left before.</remarks>
    public sealed class EventStreamResult : IResult
    {
        private static readonly TimeSpan PingInterval = TimeSpan.FromSeconds(15);

        private readonly EventProducer _eventProducer;


        public EventStreamResult(EventProducer eventProducer)
        {
            _eventProducer = eventProducer;
        }


        /// <inheritdoc />
        public async Task ExecuteAsync(HttpContext httpContext)
        {
            var channel = Channel.CreateUnbounded<SseItem<object>>();
            var producerTask = ProduceAsync(channel.Writer);

            try
            {
                var sseItems = ReadAsync(channel.Reader, httpContext.GetTraceId(), httpContext.RequestAborted);
                await TypedResults.ServerSentEvents(sseItems).ExecuteAsync(httpContext);

                await httpContext.Response.CompleteAsync();
            }
            catch (OperationCanceledException) when (httpContext.RequestAborted.IsCancellationRequested)
            {
                // The visitor left; the producer keeps running below.
            }
            finally
            {
                await producerTask;
            }
        }


        private async Task ProduceAsync(ChannelWriter<SseItem<object>> channelWriter)
        {
            using var pingSource = new CancellationTokenSource();
            var pingTask = PingAsync(channelWriter, pingSource.Token);

            try
            {
                await _eventProducer(channelWriter);
            }
            finally
            {
                await pingSource.CancelAsync();
                await pingTask;
                channelWriter.TryComplete();
            }
        }


        private static async Task PingAsync(ChannelWriter<SseItem<object>> channelWriter, CancellationToken ct)
        {
            using var periodicTimer = new PeriodicTimer(PingInterval);

            try
            {
                while (await periodicTimer.WaitForNextTickAsync(ct))
                {
                    channelWriter.TryWrite(new SseItem<object>(new object(), StreamEvents.Ping));
                }
            }
            catch (OperationCanceledException)
            {
                // The answer is complete.
            }
        }


        private static async IAsyncEnumerable<SseItem<object>> ReadAsync(
            ChannelReader<SseItem<object>> channelReader,
            string traceId,
            [EnumeratorCancellation] CancellationToken ct)
        {
            await foreach (var sseItem in channelReader.ReadAllAsync(ct))
            {
                yield return sseItem.EventType switch
                {
                    StreamEvents.Done  => new SseItem<object>(ApiResponseDto<object>.Success(sseItem.Data, traceId), sseItem.EventType),
                    StreamEvents.Error => new SseItem<object>(ApiResponseDto<object>.Fail((ApiErrorDto)sseItem.Data, traceId), sseItem.EventType),
                    _                  => sseItem
                };
            }
        }
    }
}
