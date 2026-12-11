

namespace OopSession1;

internal struct DeliveryCenter
{
    private Shipment[] shipments;

    public DeliveryCenter()
    {
        shipments = new Shipment[10];
    }

    public Shipment this[int index]
    {
        get {
            if (index >= 0 && index < shipments.Length) { 
              return shipments[index];
            }

            return default;
        }
        set {

            if (index >= 0 && index < shipments.Length)
            {
                shipments[index] = value;
            }

        }
    
    }

    public Shipment this[string trackingcode]
    {
        get {
           foreach (Shipment shipment in shipments)
            {
                if (shipment.TrackingCode == trackingcode)
                {

                    Console.WriteLine("shipment found");
                    shipment.PrintShipment();
                    return shipment;
                }
            }

            Console.WriteLine("Shipment not found.");
            return default;
        }
       
    }

    public bool AddShipment(Shipment shipment) { 
    

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i].TrackingCode == null)
            {
                shipments[i] = shipment;
                return true;
            }

        }


        return false;


    }



}
