# Common Visual Studio compiler and linker errors explained
tags: compiler error, linker error, LNK2019, LNK2001, LNK2005, C2065, C2039, C2248, C2664, C2440, C2662, C4430, C2027, C2512, C2280, unresolved external, undeclared identifier, is not a member, cannot access private, incomplete type, no default constructor, deleted function
about: What the usual MSVC error codes mean and the usual fix.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- C2065 undeclared identifier: missing #include, typo, or used before declared. Also missing namespace (`std::`).
- C2039 'x' is not a member of 'Y': wrong name/case, or the member is in another class / a newer engine version.
- C2248 cannot access private member: call a public function, or the member/AddMember is in the wrong section/class.
- C2664 / C2440 cannot convert argument / type: wrong parameter type. Check const, pointer vs reference, int vs float, `const char*` vs `std::string` (`.c_str()`).
- C2662 cannot convert 'this' pointer from 'const X': calling a non-const function on a const object: mark the function `const`.
- C2027 / C2079 use of undefined type: only a forward declaration was seen: #include the real header in the .cpp.
- C2512 no appropriate default constructor: the class has a constructor with arguments, add `X() = default;` or pass arguments.
- C2280 attempting to reference a deleted function: you copied something move-only (unique_ptr, a class holding one). Use std::move or a reference.
- C4430 missing type specifier: usually a missing #include so the type name means nothing.
- LNK2019 / LNK2001 unresolved external symbol: declared, never defined, OR the .cpp isn't in the build (CMakeLists!), OR a template body in a .cpp, OR a missing library.
- LNK2005 already defined: a function body in a header without `inline`, included by two .cpp files.

Read the FIRST error in the Output window, not the Error List's last line: later errors are often caused by the first.

```cpp
// Each fix below matches one error code from the list above.
#include <cstdio>
#include <memory>
#include <string>
#include <vector>

class Widget
{
public:
    Widget() = default;                          // C2512 fix: default constructor exists
    explicit Widget(int id) : m_id(id) {}
    int Id() const { return m_id; }              // C2662 fix: const getter
private:
    int m_id = 0;
};

inline int Helper() { return 1; }                // LNK2005 fix: inline when the body is in a header

void Show(const std::string& name) { std::printf("%s\n", name.c_str()); }
void PrintC(const char* text) { std::printf("%s\n", text); }

int main()
{
    const Widget w(5);
    std::printf("%d\n", w.Id());                 // OK on a const object because Id() is const

    std::string s = "text";
    PrintC(s.c_str());                           // C2664 fix: std::string -> const char*
    Show("literal");                             // const char* -> std::string converts by itself

    std::vector<std::unique_ptr<Widget>> list;
    auto p = std::make_unique<Widget>(7);
    list.push_back(std::move(p));                // C2280 fix: move, don't copy
    std::printf("%d %d\n", list[0]->Id(), Helper());

    std::vector<Widget> plain(2);                // needs the default constructor
    std::printf("%zu\n", plain.size());
    return 0;
}
```
