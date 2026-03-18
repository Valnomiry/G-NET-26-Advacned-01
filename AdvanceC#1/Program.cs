namespace AdvanceC_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            /*
             Q1: What is a generic class? Why use generics?
             Answer: A generic class is a class that can work with any data type. It allows you to create a class that can be used with different types without the need for code duplication. Generics provide type safety, improve code reusability, and can lead to better performance by avoiding boxing and unboxing.

             Q2: Write a generic class Container<T> with Add and Get methods.
             Answer:
              public class Container<T>
{
    private readonly List<T> _items = new List<T>();

    // Adds an item to the container
    public void Add(T item)
    {
        _items.Add(item);
    }

    // Retrieves an item from the container by its index
    public T Get(int index)
    {
        if (index < 0 || index >= _items.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Index is out of bounds.");
        }
        
        return _items[index];
    }

  
}
             
             Q3:What are multiple type parameters? Write Pair<TKey, TValue>.
             Answer: Multiple type parameters allow a generic class or method to work with more than one type. This is useful when you want to create a class or method that can handle multiple related types without code duplication.
              public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}
             
             Q4: What is a generic method? Write Swap<T> method.
             Answer: A generic method is a method that can operate on any data type. It allows you to define a method with type parameters, which can be specified when the method is called. This provides flexibility and code reuse.
              public static void Swap<T>(ref T a, ref T b)
              {
                  T temp = a;
                  a = b;
                  b = temp;
              }
             
             Q5: Write a generic method FindMax<T> that finds maximum value
             Answer:
              public static T FindMax<T>(T[] array) where T : IComparable<T>
              {
                  if (array == null || array.Length == 0)
                  {
                      throw new ArgumentException("Array cannot be null or empty.");
                  }
                  T max = array[0];
                  foreach (T item in array)
                  {
                      if (item.CompareTo(max) > 0)
                      {
                          max = item;
                      }
                  }
                  return max;
              }
             
             Q6: What is a generic interface? Write IRepository<T>. 
            Answer: A generic interface is an interface that has type parameters. It allows you to define a contract that can be implemented by classes that work with different types. This promotes code reuse and flexibility.
                public interface IRepository<T>
                {
                    void Add(T item);
                    T Get(int id);
                    void Remove(T item);
                }
             
             Q7: What is the 'struct' constraint? Write an example.
            Answer: The 'struct' constraint specifies that the type argument must be a value type. This means that the type must be a struct, an enum, or a primitive type (like int, double, etc.). This constraint ensures that the type is stored on the stack and has value semantics.
              public class ValueContainer<T> where T : struct
              {
                  public T Value { get; set; }

                  public ValueContainer(T value)
                  {
                      Value = value;
                  }
              }
             
             Q8: What is the 'class' constraint? Write an example.
            Answer: The 'class' constraint specifies that the type argument must be a reference type. This means that the type must be a class, an interface, an array, or a delegate. This constraint ensures that the type is stored on the heap and has reference semantics.
              public class ReferenceContainer<T> where T : class
              {
                  public T Value { get; set; }
                  public ReferenceContainer(T value)
                  {
                      Value = value;
                  }
              }
             
             Q9: What is the 'new()' constraint? Write an example.
            Answer: The 'new()' constraint specifies that the type argument must have a public parameterless constructor. This allows you to create instances of the type using the 'new' keyword within the generic class or method.
              public class Factory<T> where T : new()
              {
                  public T CreateInstance()
                  {
                      return new T();
                  }
              }
             
             Q10:  What is the interface constraint? Write an example.
            Answer: The interface constraint specifies that the type argument must implement a specific interface. This allows you to ensure that the type has certain methods or properties defined by the interface.
              public class Repository<T> where T : IRepository<T>
              {
                  private readonly List<T> _items = new List<T>();
                  public void Add(T item)
                  {
                      _items.Add(item);
                  }
                  public T Get(int id)
                  {
                      return _items.FirstOrDefault(item => item.Id == id);
                  }
              }
             
             Q11: What is the base class constraint? Write an example.
            Answer: The base class constraint specifies that the type argument must be or derive from a specific base class. This allows you to ensure that the type has certain properties or methods defined by the base class.
              public class BaseClass
              {
                  public void BaseMethod()
                  {
                      Console.WriteLine("Base method called.");
                  }
              }
              public class DerivedClass : BaseClass
              {
                  public void DerivedMethod()
                  {
                      Console.WriteLine("Derived method called.");
                  }
              }
              public class GenericClass<T> where T : BaseClass
              {
                  public void CallBaseMethod(T instance)
                  {
                      instance.BaseMethod();
                  }
              }
             
             Q12: How do you apply multiple constraints? Write an example. 
            Answer: You can apply multiple constraints by separating them with commas in the where clause. This allows you to specify that the type argument must satisfy multiple conditions.
                public class MultiConstraintClass<T> where T : class, new()
                {
                    public T CreateInstance()
                    {
                        return new T();
                    }
                }
             
             
             Q13: What does the 'default' keyword do in generics?
            Answer: The 'default' keyword in generics is used to return the default value of a type. For reference types, the default value is null. For value types, the default value is typically zero or a struct with all fields set to their default values. This is useful when you want to return a default value for an invalid index or when you want to initialize a variable of a generic type without knowing its specific type.
             
             Q14: Write a SafeList<T> that returns default when the index is invalid.
            Answer:
                public class SafeList<T>
                {
                    private readonly List<T> _items = new List<T>();
    
                    public void Add(T item)
                    {
                        _items.Add(item);
                    }
    
                    public T Get(int index)
                    {
                        if (index < 0 || index >= _items.Count)
                        {
                            return default(T);
                        }
                        return _items[index];
                    }
                }
             
             Q15: What is covariance? Explain the 'out' keyword.
            Answer: Covariance allows you to use a more derived type than originally specified. The 'out' keyword is used in generic type parameters to indicate that the type parameter is covariant. This means that you can assign an instance of a more derived type to a variable of a less derived type. For example, if you have an interface IProducer<out T>, you can assign an IProducer<Derived> to an IProducer<Base> because Derived is a subclass of Base.
             
             Q16: What is contravariance? Explain the 'in' keyword.
            Answer: Contravariance allows you to use a less derived type than originally specified. The 'in' keyword is used in generic type parameters to indicate that the type parameter is contravariant. This means that you can assign an instance of a less derived type to a variable of a more derived type. For example, if you have an interface IConsumer<in T>, you can assign an IConsumer<Base> to an IConsumer<Derived> because Base is a superclass of Derived.
             
             Q17: What is the difference between covariance and contravariance?
            Answer: Covariance allows you to use a more derived type than originally specified, while contravariance allows you to use a less derived type than originally specified. Covariance is indicated with the 'out' keyword, and contravariance is indicated with the 'in' keyword. Covariance is typically used in producer scenarios (where you are returning values), while contravariance is used in consumer scenarios (where you are accepting values).
             
             Q18: How do static members work in generic types?
            Answer: Static members in generic types are shared across all instances of the generic type, regardless of the type parameter. This means that if you have a static member in a generic class, it will be the same for all type parameters. For example, if you have a static counter in a generic class, it will count the number of instances created for all type parameters combined, not separately for each type parameter.
            --Each closed generic type has its own copy of static fields. List<int> and List<string> have separate static data!
             
             Q19: How can you inherit from a generic class?
            Answer: You can inherit from a generic class by specifying the type parameter in the derived class. For example, if you have a generic class BaseClass<T>, you can create a derived class that inherits from it like this: public class DerivedClass : BaseClass<int>. This means that the DerivedClass will be a specific implementation of the BaseClass with the type parameter set to int.
             
             Q20: Complete Exercise - Create a generic Cache<TKey, TValue>with Add, Get, Remove, Contains, and expiration support. 
            Answer:
                public class Cache<TKey, TValue>
                {
                    private readonly Dictionary<TKey, (TValue Value, DateTime Expiration)> _cache = new Dictionary<TKey, (TValue, DateTime)>();
                    private readonly TimeSpan _defaultExpiration;
                    public Cache(TimeSpan defaultExpiration)
                    {
                        _defaultExpiration = defaultExpiration;
                    }
                    public void Add(TKey key, TValue value, TimeSpan? expiration = null)
                    {
                        var exp = expiration ?? _defaultExpiration;
                        _cache[key] = (value, DateTime.Now.Add(exp));
                    }
                    public TValue Get(TKey key)
                    {
                        if (_cache.TryGetValue(key, out var entry))
                        {
                            if (DateTime.Now < entry.Expiration)
                            {
                                return entry.Value;
                            }
                            else
                            {
                                _cache.Remove(key);
                            }
                        }
                        return default(TValue);
                    }
                    public void Remove(TKey key)
                    {
                        _cache.Remove(key);
                    }
                    public bool Contains(TKey key)
                    {
                        return _cache.ContainsKey(key) && DateTime.Now < _cache[key].Expiration;
             
             */
        }
    }
}
