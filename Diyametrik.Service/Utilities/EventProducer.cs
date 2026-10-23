using System.Net.ServerSentEvents;
using System.Threading.Channels;

namespace Diyametrik.Service.Utilities
{
    /// <summary>
    /// Writes the events of a streamed answer, ending with one <c>done</c> event or one <c>error</c> event that carries
    /// an <c>ApiErrorDto</c>.
    /// </summary>
    /// <remarks>Keeps running after the visitor leaves.</remarks>
    public delegate Task EventProducer(ChannelWriter<SseItem<object>> channelWriter);
}
