using CommunityToolkit.Mvvm.Messaging.Messages;
using kCollectMobileClient.Objects;

namespace kCollectMobileClient.Messaging;

class ProcessMetadataUpdateMessage(ProcessMetadata value) : ValueChangedMessage<ProcessMetadata>(value) { }