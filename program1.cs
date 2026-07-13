using System;

//1.What are the six combinations of access modifier keywords and what do they do?
// public, protected, internal, protected internal, private protected, private

//2. What is the difference between the static, const, and readonly keywords when applied to a type member?
//static is runtime initialization, mutable, and allows any type
// const is compile-time evaluation, immutable, and allows primititve types, enums, strings, null
//readonly is runtime evaluation, immutable, allows any type

//3. What does a constructor do?
// a constructor in c# is a special method within class or struct that is automatically
//executed when an instance of the type is created
//it initializes the state of the object, assign initial values to fields or properties.

//4. Why is the partial keyword useful?
// the partial keywords allows you to split a signle class, sturcture or interace across
//multiple files. It protects generated code and keeps code organized.

//5. What is a tuple?
// it is a lightweight data structure that provides a concise syntax to group multiple data
//elements of different types.

//6. What does the C# record keyword do?
// it defines a data-centric reference or value type that provides value-based equality, immutability
// and concise formatting.

//7. What does overloading and overriding mean?
// overloading allows a class to have multiple method with the same name, but
//different inputs. overrrideing means a child class replaces a method that is 
// inherited from a parent class.

//8. What is the difference between a field and a property?
// fields are variables that store data within a class, wheras properties are
// specialized wrapper methods (getters and setters) that control how the data is accessed and modified.

//9. How do you make a method parameter optional?
// assign a default value to the parameter.

//10. What is an interface and how is it different from an abstract class?
// 1. interface can implement multiple interfaces. for abstract class, a class can extend only one abstract class
// 2. interface cannot hold instance fields; abstract class can hold instance variables and maintain mutable states
// 3. interface cannot have constructors; abstract class can have constructors to initialize base states.
// 4. members of interface are public by default. members of abstract class can use any modifier.

//11. What accessibility level are members of an interface by default?
// public

//12. True/False: Polymorphism allows derived classes to provide different implementations of the same method.
//true

//13.True / False: The override keyword is used to indicate that a method in a derived class is providing its own implementation.
// true

//14. True/False: The new keyword is used to indicate that a method in a derived class is providing its own implementation.
//false

//15. True/False: Abstract methods can be used in a normal (non-abstract) class.
//false

//16. True/False: Normal (non-abstract) methods can be used in an abstract class.
//true

//17. True/False: Derived classes can override methods that were virtual in the base class.
// true

//18. True/False: Derived classes can override methods that were abstract in the base class.
// true

//19. True/False: Derived classes must override the abstract methods from the base class.
// true

//20. True/False: In a derived class, you can override a method that was neither virtual nor abstract in the base class.
//false

//21. True/False: A class that implements an interface does not have to provide an implementation for all of the members of the interface.
//false

//22. True/False: A class that implements an interface is allowed to have other members in addition to the interface members.
//true

//23. True/False: A class can inherit from more than one base class.
// false

//24. True/False: A class can implement more than one interface
//true

//2. Coding
//a. Person Class

public abstract class Person
{
    int Id { get; set; }
    DateTime DateOfBirth { get; set; }

    List<string> Address { get; set; } = new List<string>();

    private double _salary;

    public double Salary
    {
        get => _salary;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Value cannot be negative.");
            }
            _salary = value;
        }
    }
}

// 2. Instructor class

public class Instructor : Person
{
    int DepartmentId { get; set; }
}

// 3. Student Class

public class Course
{
    int CourseId { get; set; }
    int CourseName { get; set;  }
}

public class Student : Person
{
    List<Course> SelectedCourses { get; set; } = new List<Course>();
}

//1. What are the four OOP principles in C#? Can you give examples of how you have applied them in a real project?
// abstraction, inheritance, polymorphism, encapsulation
//2. What are virtual, abstract, and override methods? How do they work together?
// It is a keyword that allows the child class to change its method.
// Abstract methods are empty methods that child classes have to fill out.
// override is the keyword that lets the child class overwrite.
// 3. What is polymorphism? Can you explain compile-time polymorphism and runtime polymorphism with examples?
//Polymorphism is an oop concept that allows methods to perform multiple tasks. It simplifies code and makes it reusable.
//Compile Time Polymorphism: Statically typed polymorphism or Early Binding. Through a method called overloading
//Runtime polymorphism : Dynamic Polymorphism or Late Binding. Through a method called overriding.
// 3. What is encapsulation, and how does it help make code easier to maintain?
//Encapsulation bundles data and methods into a single class and restricts direct access to the data.
//It helps you protect the data and lets you change internal code without breaking other programs.
// 4. What is inheritance? When would you avoid inheritance and use composition instead?
//Inheritance allows you to access the code and behaviors of its parent class. 
// Avoid inheritance if you need loosely coupled code.
// 5. What are access modifiers in C#? How do public, private, protected, internal, protected internal, and private protected differ?
//Access modifiers are the keywords that define accessibility of a class. 
// 6. What is the difference between fields, properties, and auto-properties?
//field is a variable that stores data directly. 
// property uses specialized get and set methods to safely wrap a field.
// auto-properties is a compiler short-hand that creates a property and its hidden backing field automatically.
//7. What is the difference between static, sealed, and abstract? When would you use each keyword?
//Abstract means you need to fill out the details of the methods in the abstract class. 
// Static means you don’t have to create an object to use it. 
// Sealed prevents any class from inheriting it. It is a complete blueprint. 
//8. What C# coding practices do you follow to write clean, maintainable, and testable code?
// apply solid principles. write self-documented code. isolated unit tests. using dependency injection. 
// 9. What is the difference between class, a struct, and a record? When would you use each?
// class is reference type, struct is value type, record is reference type,  immutable object.
// class support full inheritance, struct is interface
