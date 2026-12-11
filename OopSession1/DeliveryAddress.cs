

namespace OopSession1;

internal struct DeliveryAddress
{

    public string city;
    public string street;

    public int number;


   public DeliveryAddress(int number, string street , string city)
    {
        this.city = city;
        this.street = street;
        this.number = number;
    }

    public static void GetFullAddress(DeliveryAddress address)
    {
        Console.WriteLine($"buliding Number :{address.number} street : {address.street}, city: {address.city}");
    }

}
