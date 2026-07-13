using System;
//1. What type would you choose for
//the following "numbers"?

// A person's telephone number
// string

// A person's height
// double

// A person's age
// int

// A person's gender (Male, Female, Prefer Not to Answer)
// string

// A person's salary
//double

//A book's ISBN
//string

// A book's shipping weight
// double

// A country's poplulation
// long

// The number of starts in the universe
// long

// The number of employees in each of the samll
//medium business in the United Kingdom (up to about 50,000 employees per business)
//int 

// 2. What are the differences between value type and reference type variables?
//What is boxing and unboxing?
//Value types hold their data directly and live on the stack.
// Reference types hold a memory address pointing to data 
// that lives on the heap.
//Unboxing extracts the value type from the object.
// Boxing convers a value type to a reference type

//3. What is meant by the terms managed resource and unmanaged resource in .NET?
// Managed resources are memory objects managed by runtime's Garbage Collector
// Unmanged resources are evternal operating system objects that the garbage collector cannot see.

//4. What is the purpose of the Garbage Collector in .NET?
// Garbage collector is like a memory manageer. It allocates memory for 
//program's objects when they are created, tracks how they are used, and 
// automatically frees up the memory when the objects are no longer needed.


// Controlling Flow and Converting Types – Questions
//1. What happens when you divide an int variable by 0?
// The program will throw a DivideByZeroException at runtime.

//2. What happens when you divide a double variable by 0?
// A positive number divided by 0.0. The result is Infinity
// A negative number divided by 0.0. The result is -Infinity
// 0.0 divided by 0.0. The result is NaN.

//3. What happens when you overflow an int variable (assign a value beyond its range)?
// If we assign a value exceeding int.MaxValue, it will wrap around to int.MinValue
// If we assign a value below int.MinValue, it will wrap around int.MaxValue

//4. What is the difference between x = y++; and x = ++y;?
// y++ is postfix increment, returns y, but increments by 1 afterwards
// ++y is prefix increment, returns y + 1, and increments by 1 first

//5. What is the difference between break, continue, and return when used inside a loop statement?
// break skips the rest of the loop, and takes the program to the next line of code after loop. Scope: enclosing loop
// continue skips current iteration and moves to the next item of the loop Scope: Current loop
// return skips the rest of the loop and back to the line that originally called the function.Scope: Entire function

// 6. What are the three parts of a for statement and which of them are required?
// initialization: int i = 0;
// condition: when i < 100;
// iterator: i++
// the only required elements are two semicolons.

// 7. What is the difference between the = and == operators?
// The = operator assigns a value to a variable.
// The == operator compares two things to see if they are the same

// 8. Does the following statement compile? for ( ; true; ) ;
// Yes. It compiles and it is an infinite loop

// 9. What interface must an object implement to be enumerated by the foreach statement?
// IEnumerator Interface

// Coding
// 1. How can we find the minimum and maximum values, as well as the number of bytes,
// for the following data types: sbyte, byte, short, ushort, int, uint, long, ulong, float, double, and decimal?


//var o = new FindMinAndMax();
//o.Run();

//var o1 = new FizzBuzz();
//o1.getNum(15);

//var o2 = new TwoSum();
//int[] nums = { 1, 2, 3, 3 };
//int target = 4;
//o2.solve(nums, target);
public class FindMinAndMax
{
    public void Run()
    {
        getDetails<sbyte>("sbyte", sbyte.MinValue, sbyte.MaxValue, sizeof(sbyte));
        getDetails<byte>("byte", byte.MinValue, byte.MaxValue, sizeof(byte));
        getDetails<short>("short", short.MinValue, short.MaxValue, sizeof(short));
        getDetails<ushort>("ushort", ushort.MinValue, ushort.MaxValue, sizeof(ushort));
        getDetails<int>("int", int.MinValue, int.MaxValue, sizeof(int));
        getDetails<uint>("uint", uint.MinValue, uint.MaxValue, sizeof(uint));
        getDetails<long>("long", long.MinValue, long.MaxValue, sizeof(long));
        getDetails<ulong>("ulong", ulong.MinValue, ulong.MaxValue, sizeof(ulong));
        getDetails<float>("float", float.MinValue, float.MaxValue, sizeof(float));
        getDetails<double>("double", double.MinValue, double.MaxValue, sizeof(double));
        getDetails<decimal>("decimal", decimal.MinValue, decimal.MaxValue, sizeof(decimal));
    }
    public void getDetails<T>(string type, T min, T max, int size)
    {
        Console.WriteLine($"Type: {type}, Min: {min}, Max: {max}, Bytes: {size}");
    }
}

//2. Write a method in C# called FizzBuzz that takes an integer num and prints numbers from 1 up to num, but:
//Print Fizz if the number is divisible by 3.
//Print Buzz if the number is divisible by 5.
//Print FizzBuzz if the number is divisible by both 3 and 5.
//Otherwise, print the number itself.

public class FizzBuzz
{
    public void getNum(int num)
    {
        for(int i = 1; i <= num; i++)
        {
            if(i % 3 == 0 && i % 5 == 0)
            {
                Console.WriteLine("FizzBuzz");
            } else if (i % 3 == 0)
            {
                Console.WriteLine("Fizz");
            } else if(i % 5 == 0)
            {
                Console.WriteLine("Buzz");
            } else
            {
                Console.WriteLine(i);
            }
        }
    }
}

//3. What will happen if this code executes?
//int max = 500;
//for (byte i = 0; i < max; i++)
//{
    //Console.WriteLine(i);
//}

//this is an infinite loop because maximum value of byte is 255 and it will keeps running as overflow will wrap the i around byte.MinValue


// 4. Two Sum

public class TwoSum
{
    public void solve(int[] nums, int target)
    {
        var m = new Dictionary<int, int>();
        bool found = false;

        for(int i = 0; i < nums.Length; i++)
        {
            if (m.ContainsKey(target - nums[i]))
            {
                Console.WriteLine($"{m[target - nums[i]]}, {i}");
                found = true;
                return;
            }
            if (!m.ContainsKey(nums[i]))
            {
                m.Add(nums[i], i);
            }
        }

        if (!found)
        {
            Console.WriteLine("Cannot find indices");
        }

    }
}
// interview questions
//1. What is the purpose of the params keyword? Can you give a practical example?
//The params keyword allows to accept a number of argument of the same type.

public class ParamsExample
{
    public double GetTotal(double[] prices)
    {
        double total = 0;
        foreach(var price in prices)
        {
            total += price;
        }
        return total;
    }
}

//2. What is the difference between value types and reference types in C#? Can you explain how boxing and unboxing work?
//Value types hold their data directly and live on the stack.
// Reference types hold a memory address pointing to data 
// that lives on the heap.
//Unboxing extracts the value type from the object.
// Boxing convers a value type to a reference type

//3. What is the difference between nullable value types and nullable reference types?
//What is the difference between.NET Framework and.NET Core or modern .NET?
//.NET framework is a legacy, windows-only platform. mordern .NET is open source cross platform.
//What is the difference between string and StringBuilder? When would you choose one over the other?
//string is immutable, whereras StringBuilder is mutable. 
// string: 1. working with fixed string length context; 2. performing infrequent text modifications; 3. sharing data across multi-threads
// StringBuidlder: 1. Executing frequent string modifcations. 2. minimize memory allocation overhead.
//How do the different GC generations work, and why do they exist?
//genrational garbage collection divides memory into segments called generations to optimize performance.
//By frequently cleaning new objects and rarely cleaning old ones, systems save massive amount of cpu time.
//What is the difference between var, dynamic, and explicitly typed variables?
//explicitly typed and var are statically typed (resolved at compile time)
// dynamic are dynamically typed (resolved at running time)
//What is the difference between ref, out, and in parameters? When would you use each?
//ref passes a variable by reference for reading and writing. 
//out passes a variable for output; it does not need prior initialization; the method must assign a value.
//in passes a variable by reference and is readonly. 
//What is the IDisposable interface and its Dispose() method? Does it depend on the Garbage Collector? Where would you use IDisposable?
//IDisposable is a standard way to release unwanted resources. Dispose is a method to explicitly clean up resources like files, network socket, 
//or databse connections. It does not depend on Garbage Collector. 
//How does the using statement work with IDisposable objects?
//using statement is a syntatic shortcut that calls Dispose on a object implementing IDisposable once control leaves its designated scope.
//What is the difference between the using statement and the using directive in C#?
//using statement that defines a scope for automatically disposing of resources that implements IDisposable
//using directive imports namespace to avoid typing type names
//What are access modifiers in C#? How do public, private, protected, internal, protected internal, and private protected differ?
// access modifiers are the keywords used to specify acessibility of a type, or type member.
//public: completely unrestricted
// private: is invisible inside the class or struct where it is defined