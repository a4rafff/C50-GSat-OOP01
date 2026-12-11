using Microsoft.VisualBasic;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OopSession1
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /*
             a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

            
             struct when copied, a new copy of the struct is created. If the copy is modified, it does not affect the original struct. Each variable holds its own separate copy of the data.
            

            b) What happens when a Customer variable is copied into another variable and one variable modifies the object
              class when  copied, a new reference to the same object is created. If one variable modifies the object, it affects the original object as well. Both variables point to the same instance of the object in memory. 
              
            */

            #endregion

            #region Q2


            /*
             a) a) Identify at least three problems with this design from an encapsulation perspective.
              
             1- Public fields: any part of the program can directly access and modify the fields,
             2- No data validation
             3- can change name of fields and this will break the code that uses those fields
             
            b) b) How can private fields and public properties improve this design?

            priavte filed s can be used to encapsulate the data and prevent direct access from outside the class. Public properties can be used to provide controlled access to the private fields, allowing for data validation and ensuring that the internal state of the object remains consistent. This improves encapsulation by hiding the implementation details and providing a clear interface for interacting with the object.

             */

            #endregion

            #region Q2
            //part 2

            /* Smart Delivery Management System
            User Story: You are building a simple Smart Delivery Management System for a delivery company.The system
            man - ages shipment data, delivery addresses, prices, and shipment searching.Build it as a Console Application that
            reads data from the user and prints shipment information.
            */


            // 1. Create a DeliveryAddress struct with:



            //DeliveryAddress address1 = new DeliveryAddress(123, "Elhlaly", "Egypt");

            //DeliveryAddress address2 = address1;

            //DeliveryAddress.GetFullAddress(address1);
            //DeliveryAddress.GetFullAddress(address2);



            #endregion

            #region q2 part 2 
            //2.Ceate a Shipment struct and full example


            // a. Create a DeliveryCenter
            //DeliveryCenter deliveryCenter = new DeliveryCenter();

            //// b. Read data for three shipments from the user
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Enter Shipment {i + 1} Details:");

            //    Console.Write("Tracking Code: ");
            //    string trackingCode = Console.ReadLine();

            //    Console.Write("Description: ");
            //    string description = Console.ReadLine();

            //    Console.Write("Weight: ");
            //    double weight = Convert.ToDouble(Console.ReadLine());

            //    Console.Write("Delivery Fee: ");
            //    decimal deliveryFee = Convert.ToDecimal(Console.ReadLine());

            //    Console.Write("Buliding Number: ");
            //    int number = Convert.ToInt32(Console.ReadLine());

            //    Console.Write("Street: ");
            //    string street = Console.ReadLine();

            //    Console.Write("City: ");
            //    string city = Console.ReadLine();

            //    DeliveryAddress address = new DeliveryAddress(number, street, city);

            //    Shipment shipment = new Shipment(
            //        trackingCode,
            //        description,
            //        weight,
            //        deliveryFee,
            //        address
            //    );

            //    bool result = deliveryCenter.AddShipment(shipment);


            //}

            //for (int i = 0; i < 3; i++)
            //{
            //    deliveryCenter[i].PrintShipment();

            //    Console.WriteLine("----------------------");
            //}

            //Console.Write("Enter Tracking Code: ");
            //string tracingCode = Console.ReadLine();

            //Shipment shipment1 = deliveryCenter[tracingCode];


            #region Demonstrate the DeliveryAddress struct copy behavior

            // h) Demonstrate the DeliveryAddress struct copy behavior

            DeliveryAddress deliveryAddress1 = new DeliveryAddress(2, "elhlaly", "Assuit");

            DeliveryAddress deliveryAddress2 = deliveryAddress1;

            deliveryAddress2 = new DeliveryAddress(20, "Nile Street", "Giza");

            DeliveryAddress.GetFullAddress(deliveryAddress1);
            DeliveryAddress.GetFullAddress(deliveryAddress2);

            #endregion



            #endregion
        }
    }
    
}
