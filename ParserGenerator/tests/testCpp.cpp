////import std.core;
#include <vector>
#include <map>
//import <iterator>;
//import <algorithm>;
#include <memory>
#include <iostream>
#include <span>
#include <queue>
#include <ranges>
#include <type_traits>
#include <iterator>
#include <stack>


using namespace std;


int data[5] = { 1,2,3,4,20 };
void main()
{
    std::binary_search()
}




class P1 {
public:
    P1(int b)
    {
        a = b;
    }
    int a ;
};

class CS
{
public:
    inline const static int arr[2][2]{ {1,2},{3,7} };


    inline static const P1 Ps[2]{ P1(0),P1(2) };

    inline static const P1* P1Add[2]{ &Ps[0],&Ps[1] };
};


class Person {
public:
    int age;
    float salary;
};

inline const std::vector<std::map<int, Person>> m1{ {std::pair<int,Person>{1,Person()}} };

void main6()
{
    for (auto& e : m1)
    {
        for(auto& var : e)
        {
            cout << var.first;
        }
        
    }

    
}


class DClass {
public:
    typedef int (*fptr)(int x);

    int xy;

    static int f1(int y)
    {
        return 5;
    }

    void f2(fptr fp)
    {
        fp(5);
    }
};

void main5()
{
    DClass dc;

    auto aptr = &dc.xy;
    auto fptr = DClass::f1;
    //DClass::fptr fp= dc.f1;


}







typedef std::map<int, Person> MapType;

//typedef std::ranges::elements_view<std::ranges:: MapType, 1> ValueView;

template<typename T, typename ContainerType>
concept EnumT = std::ranges::input_range<ContainerType>
&& std::is_same<T, std::ranges::range_value_t<ContainerType>>::value;



template<typename T,std::ranges::input_range ContainerType>
requires EnumT<T,ContainerType>
//requires  requires(ContainerType& cont) {
 //   typename std::ranges::iterator_t<ContainerType>;
//    std::is_same < T, decltype(*(cont.begin())) > ::value;
//}
class IEnumerable {
public:
    //typedef ContainerType::iterator IteratorType;
    using IteratorType = std::ranges::iterator_t<ContainerType>;
    using ValueType = IteratorType::value_type;

    
    IEnumerable(ContainerType& container) :
        _container(container)
    {
        std::is_same<T, std::ranges::iterator_t<ContainerType>::value_type >::value;
    }

    IteratorType begin()
    {
        return _container.begin();
    }
    IteratorType end()
    {
        return _container.end();
    }
private:
    ContainerType& _container;

};


class PersonList
{
public:
    PersonList()
    {
        persons[0] = Person();
        persons[1] = Person();

    }
    map<int,Person> persons;

    typedef decltype(std::views::values(persons)) RangeType;

    typedef std::ranges::iterator_t<RangeType>::value_type V;

    typedef IEnumerable<Person, RangeType> K;
    
    IEnumerable<Person,RangeType> GetPersons()
    {

        auto keys = std::views::values(persons);
        
        return keys;
    }
};

class A {
public:
    A() {
        a = 9;
    }
    int a;
};

class B {
public:
    B()
    {

    }
    A A1;

    void f1() {
        int g = 8;
    }
};

void main4()
{
    B B1;
    B1.f1();
    int cc = 1;
}



void main3()
{
    std::map<int, Person> m1;
    m1[0] = Person();
}



void main2()
{
    
    auto pl = PersonList();
    pl.persons[1] = Person();

    auto values = pl.GetPersons();


    for (auto q : values)
    {
        cout << q.age;
    }

    //auto ls = pl.GetPersons<Person>();

    /*map<int, Person> pmap;
    pmap[0] = Person();
    pmap[1] = Person();

    
    

    auto values=std::views::values(pmap);*/

    //
    //auto v1 = std::vector<int>();
    //auto s1 = std::span<int>(v1.begin(),v1.end());
    ////std::ranges::values_view<map<int, Person>> vv = std::ranges::views::values(pmap);
    //for (auto& k : keys)
    //{
    //    cout << k.age<< endl;
    //}

}


//int main1()
//{
//    vector<unique_ptr<Person>> persons;
//    persons.push_back(make_unique<Person>());
//    persons[0]->salary = 34;
//    persons[0]->age = 34;
//
//    auto pl = *new PersonList();
//
//    for (auto& p : pl.GetPersons())
//    {
//        std::cout << (p.age) << endl;
//    }
//    return 0;
//}
