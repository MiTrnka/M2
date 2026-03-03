using CommunityToolkit.Mvvm.Messaging.Messages;

namespace kCollectMobileClient.Messaging;

class DataDeletedInClientMessage(List<Guid> data) : ValueChangedMessage<List<Guid>>(data) { }