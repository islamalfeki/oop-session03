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
        }
    }
}
