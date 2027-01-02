namespace ParcelJourney.Core.Detective;

// Without a parcel, the photo shows a card from the courier
public record DoorPhoto(string Color, string Number, bool HasParcel);
