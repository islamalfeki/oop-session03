using oop_session03.DeliverySystem;

namespace oop_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            /*
             * Q1  Overloading, Overriding, and Binding 
             * 
             * a)  What is the difference between Method Overloading and Method Overriding?
             * 
             *   Method Overloading -> 1. One person - Many tasks  / same name - different parameters
             *                         2. Allow class to have multiple method with the same name and different behavior
             *                         3. Achieve Static Polymorphism
             * 
             *   Method Overriding  -> 1. Many People - Same Task  / same method - different implementation
             *                         2. Allow derived class to provide a specific method that already defined in base class
             *                         3. Achieve Dynamic Polymorphism
             *   
             * 
             * b)  What is the difference between Static Binding and Dynamic Binding? 
             * 
             *    Static Binding (Early Binding)      |    Dynamic Binding (Late Binding)
             *                                        
             *   -> at compile time (Compiler)         |       at run time (CLR)
             *   -> decided by reference               |       decided by the actual object 
             *   -> using new keyword (method hiding)  |       using virtual - override 
             *   -> used with Method overloadig and    |       used with Method overriding, Abstract Method and Interfaces
             *      Method Hiding                      |
             *         
             * 
             */

            #endregion

            #region Question02
            /*
             * Q2  Sealed Classes and Methods
             * a)  What is the purpose of the sealed keyword when applied to a class?
             * 
             *    sealed class is a class that cannot be inherited
             * 
             * b)  What is the difference between a sealed class and a sealed method?
             * 
             *    sealed class  -> class cannot be inherited
             *    sealed method -> sealed method inside derived class prevent overriding down the chain 
             *                     means overriding chain stops here
             * 
             * c)  Can a sealed method be overridden? Why?
             * 
             *     no it cannot be overridden because it prevent overriding (stops overriding chain)
             * 
             */
            #endregion

            #region Smart Delivery Management System (Polymorphism · Binding · Class Relationships · Sealed Classes & Methods)
            Console.WriteLine("=============================================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("=============================================================");

            // a) Create a Driver
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            // b) Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Main Center");

            // c) Assign the Driver to the DeliveryCenter (Aggregation)
            center.Driver = driver;
            Console.WriteLine($"\nDriver : {center.Driver.FullName}\n");

            //  d. Create one StandardShipment. 
            //  e.Create one ExpressShipment.
            //  f.Create one InternationalShipment.

            DeliveryAddress addr = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, addr);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr, 30);
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, addr, "Germany", 100);

            //  g. Add all shipments to the DeliveryCenter. 
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h. Print all shipments using PrintAllShipments(). 
            center.PrintAllShipments();


            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment. 
            Console.WriteLine("=============================================================");
            Console.WriteLine("Printing Using DeliveryHelper...\n");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("\nStandard Shipment Printed Successfully.\n");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("\nExpress Shipment Printed Successfully.\n");
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("\nInternational Shipment Printed Successfully.\n");

            // j. Demonstrate both versions of UpdateWeight().
            Console.WriteLine("=============================================================");
            Console.WriteLine("Updating Weight...\n");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");

            standard.UpdateWeight(5);                 
            Console.WriteLine($"\nUpdated Weight : {standard.Weight} KG");

            standard.UpdateWeight(5, 0.5m);           
            Console.WriteLine($"\nUpdated Weight After Packing : {standard.Weight} KG\n");

            // k. Build a Shipment[] holding mixed types and print all of them in a loop. 
            Console.WriteLine("=============================================================");
            Console.WriteLine("Printing Using Shipment[]...\n");
            Shipment[] shipments = { standard, express, international };
            foreach (Shipment s in shipments)
            {
                
                s.PrintShipment();                    
                Console.WriteLine();
            }

            // l. Demonstrate the sealed class and sealed method (comments or code).
            Console.WriteLine("=============================================================");
            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH004", "Documents", 1, 120, addr, "Germany", 40);
            priority.GenerateCustomsReport();
            #endregion
        }


    }
}
