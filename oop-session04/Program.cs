namespace oop_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            // Abstraction :
            // a) What is Abstraction in Object-Oriented Programming?
            // Abstraction is the process of hiding the implementation detalis and showing only the essential features to the outside world.

            // b) Why is abstraction considered one of the four pillars of OOP?
            // because it hides the implementation details and shows only the essential features to the
            // outside world (through abstract classes or interfaces)
            // This allows different parts of the system to depend on a general contract
            // instead of specific implementation details which reduces coupling between
            // classes and makes the system more flexible and easier to maintain
            // Without abstraction every class would need to know the internal details
            // of every other class it interacts with making the whole system harder
            // to extend or change.
            #endregion

            #region Q02
            // Abstract Classes vs. Interfaces

            // a) What is the difference between an Abstract Class and an Interface?
            // Abstract Class ==> provides a blue print with abstract and non-abstract members ==> we must have inheritance relaltionship.
            // Abstract Class is like a container for common code.
            // Abstract Class ==> we cannot create an object from it 
            // The Abstract Class represents a relationship between two classes (ex: Rectangle is a Shape).
            // We cannot inherit from more than one abstract class.

            // Interface ==> provides  a contract with only method signature
            // Interface represents a behavior ==> and whoever applies the interface must implement that behavior
            // we can implement more than one interface 

            // b) When would you choose an Interface instead of an Abstract Class?
            // if I want to have a code contarct or to unify the signature and have everything adhere to it
            // or if i need the class to implement more than one behavoir.

            // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            // No, a class cannot inherit from multiple abstract classes -- Yes, it can implement multiple interfaces.

            #endregion


        }
    }
}
