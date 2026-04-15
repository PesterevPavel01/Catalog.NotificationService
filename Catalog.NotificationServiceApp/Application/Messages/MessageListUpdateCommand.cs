using Catalog.NotificationServiceApp.Models;
using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Catalog.NotificationServiceApp.Application.Messages;
public record NewMessageRecivedCommandArgs(IEnumerable<Message> Messages);

public class MessageListUpdateCommand : ValueChangedMessage<NewMessageRecivedCommandArgs>
{
    public MessageListUpdateCommand(NewMessageRecivedCommandArgs value) : base(value)
    {
    }
}
