using CommunityToolkit.Mvvm.Messaging.Messages;
using kCollectMobileClient.Objects;

namespace kCollectMobileClient.Messaging;

class ProcessUpdateMessage(Process value) : ValueChangedMessage<Process>(value) { }