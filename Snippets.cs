// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>One entry in the helper dropdown.</summary>
    public class Snippet
    {
        public string Category;
        public string Name;
        public string Explain;   // plain-English description
        public string Syntax;    // the "shape" of it
        public string Example;   // inserted into the editor

        public Snippet(string category, string name, string explain, string syntax, string example)
        {
            Category = category; Name = name; Explain = explain; Syntax = syntax; Example = example;
        }

        public override string ToString() => Name;
    }

    /// <summary>
    /// The built-in library. Add new entries here — they show up in the dropdowns automatically.
    /// </summary>
    public static class SnippetLibrary
    {
        public static readonly List<Snippet> All = new()
        {
            // ---------------- Basic types ----------------
            new("Basic types", "int",
                "Whole number (no decimals). Usually 32-bit: about -2 billion to +2 billion.",
                "int name = value;",
                "int health = 100;\n"),
            new("Basic types", "unsigned int",
                "Whole number that can't be negative. Doubles the positive range of int.",
                "unsigned int name = value;",
                "unsigned int ammoCount = 30;\n"),
            new("Basic types", "long long",
                "Big whole number (64-bit). Use when int is too small (timestamps, big counters).",
                "long long name = value;",
                "long long totalFrames = 0;\n"),
            new("Basic types", "float",
                "Decimal number, ~7 digits of precision. Needs an 'f' on the end of the value. CRYENGINE uses float for positions/speeds.",
                "float name = 1.5f;",
                "float speed = 5.0f;\n"),
            new("Basic types", "double",
                "Decimal number, ~15 digits of precision. No 'f' needed. More exact than float, uses more memory.",
                "double name = 1.5;",
                "double distance = 1234.5678;\n"),
            new("Basic types", "bool",
                "true or false. Used for flags and on/off states.",
                "bool name = true;",
                "bool isAlive = true;\n"),
            new("Basic types", "char",
                "A single character in single quotes. 'A' not \"A\".",
                "char name = 'x';",
                "char grade = 'A';\n"),
            new("Basic types", "auto",
                "Let the compiler figure out the type from the value on the right. Saves typing long type names.",
                "auto name = value;",
                "auto count = 10;          // int\nauto ratio = 0.5f;        // float\n"),
            new("Basic types", "void",
                "\"Nothing\". Used as a function return type when the function doesn't return a value.",
                "void FunctionName() { }",
                "void Reset()\n{\n    // no return value\n}\n"),
            new("Basic types", "const",
                "Put in front of a type to make it read-only. Changing it later is a compile error.",
                "const type name = value;",
                "const int MaxPlayers = 8;\n"),

            // ---------------- Strings & containers ----------------
            new("Strings & containers", "std::string",
                "Text. Needs #include <string>. Can be added together with +.",
                "std::string name = \"text\";",
                "#include <string>\n\nstd::string playerName = \"G\";\nstd::string greeting = \"Hello \" + playerName;\n"),
            new("Strings & containers", "std::vector<T>",
                "A list that grows/shrinks. T is the type inside it. Needs #include <vector>.",
                "std::vector<type> name;",
                "#include <vector>\n\nstd::vector<int> scores;\nscores.push_back(10);     // add to end\nscores.push_back(20);\nint first = scores[0];    // read by index\nsize_t count = scores.size();\n"),
            new("Strings & containers", "std::array<T, N>",
                "Fixed-size list. N is the size and never changes. Needs #include <array>.",
                "std::array<type, size> name;",
                "#include <array>\n\nstd::array<float, 3> position = { 0.0f, 0.0f, 0.0f };\nposition[2] = 10.0f;\n"),
            new("Strings & containers", "std::map<K, V>",
                "Look-up table: key -> value. Sorted by key. Needs #include <map>.",
                "std::map<keyType, valueType> name;",
                "#include <map>\n#include <string>\n\nstd::map<std::string, int> inventory;\ninventory[\"ammo\"] = 30;\nint ammo = inventory[\"ammo\"];\n"),
            new("Strings & containers", "std::unordered_map<K, V>",
                "Same as map but not sorted, usually faster. Needs #include <unordered_map>.",
                "std::unordered_map<keyType, valueType> name;",
                "#include <unordered_map>\n\nstd::unordered_map<int, float> damageById;\ndamageById[1] = 25.0f;\n"),

            // ---------------- Pointers & references ----------------
            new("Pointers & references", "pointer  T*",
                "Holds the ADDRESS of something, not the thing itself. * after a type = pointer. Use -> to reach members. Can be nullptr (points at nothing) — always check before using.",
                "type* name = &something;",
                "int value = 5;\nint* pValue = &value;   // & = \"address of\"\n*pValue = 10;           // * = \"the thing it points at\"\n\nif (pValue != nullptr)\n{\n    // safe to use\n}\n"),
            new("Pointers & references", "reference  T&",
                "Another name for an existing variable. Can't be null, can't be re-pointed. Changing it changes the original.",
                "type& name = existing;",
                "int health = 100;\nint& h = health;\nh = 50;   // health is now 50\n"),
            new("Pointers & references", "const reference  const T&",
                "Pass big things into a function without copying them, and promise not to change them. Very common.",
                "void Func(const type& name)",
                "void PrintName(const std::string& name)\n{\n    // name can be read, not changed\n}\n"),
            new("Pointers & references", "nullptr",
                "\"Points at nothing\". Use instead of NULL or 0 for pointers.",
                "type* name = nullptr;",
                "IEntity* pEntity = nullptr;\nif (!pEntity)\n{\n    return;\n}\n"),
            new("Pointers & references", "std::unique_ptr<T>",
                "Smart pointer that deletes the object for you when it goes out of scope. Only one owner. Needs #include <memory>.",
                "std::unique_ptr<type> name = std::make_unique<type>();",
                "#include <memory>\n\nstd::unique_ptr<int> pNumber = std::make_unique<int>(42);\nint n = *pNumber;\n// no delete needed\n"),
            new("Pointers & references", "std::shared_ptr<T>",
                "Smart pointer with shared ownership. Deleted when the last owner lets go. Needs #include <memory>.",
                "std::shared_ptr<type> name = std::make_shared<type>();",
                "#include <memory>\n\nauto pA = std::make_shared<int>(7);\nauto pB = pA;   // both own it now\n"),

            // ---------------- Functions ----------------
            new("Functions", "function",
                "Reusable block of code. Return type, name, (parameters), { body }.",
                "returnType Name(type param) { ... return value; }",
                "int Add(int a, int b)\n{\n    return a + b;\n}\n\nint result = Add(2, 3);   // 5\n"),
            new("Functions", "lambda",
                "A small function written inline, often stored in auto or passed to something. [] says what outside variables it can see.",
                "auto name = [capture](params) { body };",
                "int bonus = 5;\nauto addBonus = [bonus](int x) { return x + bonus; };\nint r = addBonus(10);   // 15\n"),

            // ---------------- Control flow ----------------
            new("Control flow", "if / else",
                "Run code only when a condition is true.",
                "if (condition) { } else if (other) { } else { }",
                "if (health <= 0)\n{\n    // dead\n}\nelse if (health < 25)\n{\n    // low health\n}\nelse\n{\n    // fine\n}\n"),
            new("Control flow", "for loop",
                "Repeat a fixed number of times. (start; keep-going-while; step).",
                "for (int i = 0; i < count; ++i) { }",
                "for (int i = 0; i < 10; ++i)\n{\n    // runs 10 times, i = 0..9\n}\n"),
            new("Control flow", "range-for",
                "Loop over every item in a container. Use const auto& to avoid copies.",
                "for (const auto& item : container) { }",
                "for (const auto& score : scores)\n{\n    // use score\n}\n"),
            new("Control flow", "while loop",
                "Repeat while a condition stays true. Make sure it eventually becomes false.",
                "while (condition) { }",
                "int tries = 0;\nwhile (tries < 3)\n{\n    ++tries;\n}\n"),
            new("Control flow", "switch",
                "Pick a branch based on a whole-number or enum value. Don't forget break.",
                "switch (value) { case X: ...; break; default: ...; }",
                "switch (weaponSlot)\n{\ncase 1:\n    // pistol\n    break;\ncase 2:\n    // rifle\n    break;\ndefault:\n    break;\n}\n"),

            // ---------------- Types you make ----------------
            new("Your own types", "struct",
                "Group variables together into one type. Members are public by default.",
                "struct Name { type member; };   // <- note the ;",
                "struct PlayerStats\n{\n    int health = 100;\n    float speed = 5.0f;\n};\n\nPlayerStats stats;\nstats.health = 80;\n"),
            new("Your own types", "class",
                "Like struct but members are private by default. Has public: / private: sections, constructor, methods.",
                "class Name { public: ... private: ... };",
                "class Weapon\n{\npublic:\n    Weapon(int ammo) : m_ammo(ammo) {}   // constructor\n\n    void Fire()\n    {\n        if (m_ammo > 0)\n            --m_ammo;\n    }\n\n    int GetAmmo() const { return m_ammo; }\n\nprivate:\n    int m_ammo = 0;\n};\n"),
            new("Your own types", "enum class",
                "A named set of choices. Use Name::Value to refer to them.",
                "enum class Name { A, B, C };",
                "enum class EState\n{\n    Idle,\n    Walking,\n    Running\n};\n\nEState state = EState::Idle;\n"),

            // ---------------- Basics / layout ----------------
            new("File layout", "#include",
                "Pull in another file's declarations. <...> for standard/library headers, \"...\" for your own files.",
                "#include <header>   or   #include \"MyFile.h\"",
                "#include <vector>\n#include \"StdAfx.h\"\n"),
            new("File layout", "#pragma once",
                "Put at the top of every .h file so it's only included once.",
                "#pragma once",
                "#pragma once\n"),
            new("File layout", "namespace",
                "A name box to stop name clashes. Use Name::Thing to reach inside.",
                "namespace Name { ... }",
                "namespace Game\n{\n    int Score = 0;\n}\n\nGame::Score = 10;\n"),
            new("File layout", "main()",
                "Where a normal console program starts.",
                "int main() { return 0; }",
                "#include <iostream>\n\nint main()\n{\n    std::cout << \"Hello\" << std::endl;\n    return 0;\n}\n"),
        };

        public static IEnumerable<string> Categories => All.Select(s => s.Category).Distinct();
        public static IEnumerable<Snippet> InCategory(string cat) => All.Where(s => s.Category == cat);

        public static Snippet ByName(string name) => All.FirstOrDefault(s => s.Name == name);

        // ---------------------------------------------------------------
        //  Word -> snippet lookup (used by "explain the word under the cursor"
        //  and as extra search words). Add more pairs here any time.
        // ---------------------------------------------------------------
        private static readonly Dictionary<string, string> WordToName = new(StringComparer.Ordinal)
        {
            ["int"] = "int", ["unsigned"] = "unsigned int", ["long"] = "long long",
            ["float"] = "float", ["double"] = "double", ["bool"] = "bool", ["char"] = "char",
            ["auto"] = "auto", ["void"] = "void", ["const"] = "const",

            ["string"] = "std::string", ["vector"] = "std::vector<T>", ["push_back"] = "std::vector<T>",
            ["array"] = "std::array<T, N>", ["map"] = "std::map<K, V>", ["unordered_map"] = "std::unordered_map<K, V>",

            ["nullptr"] = "nullptr", ["NULL"] = "nullptr",
            ["unique_ptr"] = "std::unique_ptr<T>", ["make_unique"] = "std::unique_ptr<T>",
            ["shared_ptr"] = "std::shared_ptr<T>", ["make_shared"] = "std::shared_ptr<T>",

            ["return"] = "function",
            ["if"] = "if / else", ["else"] = "if / else",
            ["for"] = "for loop", ["while"] = "while loop",
            ["switch"] = "switch", ["case"] = "switch", ["break"] = "switch", ["default"] = "switch",

            ["struct"] = "struct", ["class"] = "class", ["public"] = "class", ["private"] = "class",
            ["enum"] = "enum class",

            ["include"] = "#include", ["pragma"] = "#pragma once", ["once"] = "#pragma once",
            ["namespace"] = "namespace", ["main"] = "main()",
        };

        /// <summary>Find the snippet that explains a word from the editor. lineText helps tell for / range-for etc. apart.</summary>
        public static Snippet FindForWord(string word, string lineText)
        {
            if (string.IsNullOrEmpty(word)) return null;
            lineText ??= "";

            if (word == "for" && Regex.IsMatch(lineText, @"\bfor\s*\([^;]*[^:]:[^:]"))
                return ByName("range-for");
            if (word == "const" && Regex.IsMatch(lineText, @"\bconst\s+[\w:<>, ]+&"))
                return ByName("const reference  const T&");

            return WordToName.TryGetValue(word, out var name) ? ByName(name) : null;
        }

        /// <summary>Search every snippet. All typed words must appear somewhere; name matches come first.</summary>
        public static IEnumerable<Snippet> Search(string term)
        {
            var words = term.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) return Enumerable.Empty<Snippet>();

            return All
                .Select(s => (s, hay: Haystack(s)))
                .Where(x => words.All(w => x.hay.Contains(w)))
                .OrderBy(x => x.s.Name.ToLowerInvariant().Contains(words[0]) ? 0 : 1)
                .Select(x => x.s)
                .ToList();
        }

        private static string Haystack(Snippet s) =>
            (s.Name + " " + s.Category + " " + s.Explain + " " + s.Syntax + " " +
             string.Join(" ", WordToName.Where(kv => kv.Value == s.Name).Select(kv => kv.Key)))
            .ToLowerInvariant();
    }
}
