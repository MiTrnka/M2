using CommunityToolkit.Mvvm.Messaging.Messages;

namespace kCollectMobileClient.Messaging;

class ProcessDeleteMessage(Guid id) : ValueChangedMessage<Guid>(id) { }