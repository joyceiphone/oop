using System;
using System.Collections.Generic;
using System.Linq;

//1. Describe the problem generics address.
// Generics allows developers to design classes with any data without compromising type safety. It addresses code duplication
//and type safety.

//2. How would you create a list of strings, using the generic List class?
//List<T> 
List<string> strings = new List<string>();

//3. How many generic type parameters does the Dictionary class have?
// 2. Tkey and Tvalue

//4. True/False. When a generic class has multiple type parameters, they must all match.
// false

//5. What method is used to add items to a List object?
//Add()

//6. Name two methods that cause items to be removed from a List.
//Remove() and RemoveAt()

//7. How do you indicate that a class has a generic type parameter?
// by <> after class Name

//8. True/False. Generic classes can only have one generic type parameter.
// false

//9. True/False. Generic type constraints limit what can be used for the generic type.
//true

//10. True/False. Constraints let you use the methods of the thing you are constraining to.
//true

// Define a generic class called MyStack<T> with the following requirements:
// Use Stack<T> internally to store the data.
//Implement a Count() method that returns the number of elements in the stack.
//Implement a Pop() method that returns and removes the top element of the stack.
//Implement a Push(T obj) method that adds an element to the stack.


MyStack<int> st = new MyStack<int>();
st.Push(1);
st.Push(2);
Console.WriteLine(st.Count());


class MyStack<T>
{
    private List<T> _stack;

    public MyStack()
    {
        _stack = new List<T>();
    }

    public int Count()
    {
        return _stack.Count;
    }

    public void Push(T obj)
    {
        _stack.Add(obj);
    }

    public T Pop()
    {
        if (_stack.Count > 0)
        {
            T ele = _stack[_stack.Count - 1];
            _stack.RemoveAt(_stack.Count - 1);

            return ele;
        }

        throw new Exception("Stack cannot be empty");
    }

}


//2. Define a generic interface IGenericRepository<T> where T : class

public interface IGenericRepository<T> where T : class
{
    public void Add(T item);
    public void Remove(T item);
    public void Save();

    public IEnumerable<T> GetAll();
    T GetById(int id);
}

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private List<T> _data;

    public GenericRepository(List<T> data)
    {
        _data = data;
    }

    public void Add(T item)
    {
        _data.Add(item);
    }

    public void Remove(T item)
    {
        _data.Remove(item);
    }

    public void Save()
    {
        throw new NotImplementedException("No implementation");
    }

    public IEnumerable<T> GetAll()
    {
        return _data;
    }

    public T GetById(int id)
    {
        return _data.FirstOrDefault(item => (int)item.GetType().GetProperty("Id").GetValue(item) == id);
    }
}

//What are generics in C#? Why are they preferred over using object?
// Generics in c# are code templates allow you to define classes, methods, and data structure with placeholder types.
//What are generics? Can you give examples of how you have used generics in your projects? What do generic constraints do?
//Generic constraints enforce rules on which type you can use. Generic Repository Pattern
//What is the difference between generic and non-generic collections? What are the different collection classes available in C#?
//Generic collections enforce specific data type at compile time.
// Non generic collections store everything as loose object references.
// System.Collection.Generic List<T>, Dictionary<TKey, TValue>, Queue<T>, Stack<T>, HashSet<T>, LinkedList<T>, SortedList<TKey, TValue>
//What is the difference between value types and reference types in C#? Can you explain how boxing and unboxing work?
// value type stores data directly, reference type stores memory pointer that points to the actual data.
// boxing converts value type to reference type. unboxing converts reference type to value type.
//Why would you use an abstract class instead of an interface? Can you give examples of where you have used abstract classes and interfaces in your projects?
// use interfece if you need to have multiple inheritance. use abstract class if objects are closely related. 
//What are extension methods? When are they useful, and when should you avoid them?
// extension methods are special type of static method in c# that allow you to add new functionality to existing types
//without modifying original code
// extending types you don't own. enhacing interface. enabling method chaining. extending sealed classes
// avoid using extension method.  when they cause naming collisions or ambiguity. for state mutation
//What are extension methods? Can you give examples of built-in extension methods? Have you created any extension methods in your projects? If so, how?

