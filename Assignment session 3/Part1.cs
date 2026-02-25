// Q1
/*
    a) Composition
    b) Association
    c) Inheritance
    d) Aggregation
    e) Dependency
*/



// Q2
/*
    a) yes, a child class can access the protected members of its parent class, but not in a different assembly,
        and it cannot be accessed through an instance of the parent class.
    b) Protected interenal => it can be accessed if the other class inherits from the parent class,
        OR it can be accessed within the same assembly.
       private protected => it can be accessed if the other class inherits from the parent class,
        AND it can be accessed within the same assembly only.
    c) Sealed class => it means it can inherit from another class , but it cannot be inherited by any other class.
       Sealed method => it means it cannot be overridden by any other class.
    d) Yes, a sealed class can be instantiated, but it cannot be inherited by any other class
*/