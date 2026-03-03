using CommunityToolkit.Mvvm.Messaging.Messages;

namespace kCollectMobileClient.Messaging;

class DataUpdatedInClientMessage(List<Objects.Data> data) : ValueChangedMessage<List<Objects.Data>>(data) { }
