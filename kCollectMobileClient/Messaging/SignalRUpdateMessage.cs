using CommunityToolkit.Mvvm.Messaging.Messages;

namespace kCollectMobileClient.Messaging;

class SignalRUpdateMessage(string msg) : ValueChangedMessage<string>(msg) { }
