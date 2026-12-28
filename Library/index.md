# Code library index
Made by CppSnippetPad (AI > Code library > Rebuild index). Edit the entries, not this file.
163 entries.

## Cpp/Algorithms
- [Sorting and searching (sort, find_if, any_of, min/max)](Cpp/Algorithms/SortAndSearch.md) — Sort lists by any rule and find things without writing the loops yourself.
  tags: sort, find_if, any_of, all_of, none_of, count_if, min_element, max_element, binary search, lambda compare, sort by member, stable_sort, nth_element
- [Sum, transform, fill and other numeric helpers](Cpp/Algorithms/AccumulateTransform.md) — One-line versions of common loops: totals, converting a list, filling, removing duplicates.
  tags: accumulate, sum, total, average, transform, fill, iota, reverse, unique, copy, back_inserter, numeric

## Cpp/Basics
- [auto, using and type aliases](Cpp/Basics/AutoAndTypeAliases.md) — Let the compiler work out long types, and give long types short names.
  tags: auto, using, typedef, alias, decltype, type deduction, auto&, const auto&
- [Casting: static_cast and friends](Cpp/Basics/Casting.md) — Convert between types the safe and visible way.
  tags: cast, static_cast, dynamic_cast, reinterpret_cast, const_cast, convert, int to float, float to int, round, truncate, narrowing
- [const, constexpr and read-only values](Cpp/Basics/ConstAndConstexpr.md) — Make values and functions read-only so the compiler catches accidental changes.
  tags: const, constexpr, read only, constant, immutable, const reference, const member function, static constexpr
- [enum class and enum to text](Cpp/Basics/EnumClass.md) — Named choices (states, modes) that the compiler checks, plus turning them into text.
  tags: enum, enum class, enumeration, state, switch enum, enum to string, underlying type, flags
- [Functions: parameters, return values, overloads, default arguments](Cpp/Basics/Functions.md) — How to write functions, pass values in and get results out (including several results).
  tags: function, parameter, argument, return, overload, default argument, declaration, definition, prototype, multiple return values
- [if / else, switch and the ternary operator](Cpp/Basics/SwitchAndConditions.md) — Choosing between paths, and the classic switch mistakes.
  tags: if, else, else if, switch, case, break, fallthrough, ternary, ?:, condition, comparison, logical and or not, &&, ||
- [Loops: for, range-for, while, break, continue](Cpp/Basics/Loops.md) — All the loop forms and which one to use.
  tags: loop, for, while, do while, range for, foreach, break, continue, iterate, index, reverse loop, nested loop
- [Namespaces](Cpp/Basics/Namespaces.md) — Group names so they don't clash, and keep helper functions private to one .cpp.
  tags: namespace, using namespace, scope, ::, anonymous namespace, std::, name clash, nested namespace
- [Pointers (*), nullptr and ->](Cpp/Basics/Pointers.md) — A pointer holds an address. It can be empty (nullptr), so always check before using it.
  tags: pointer, *, ->, nullptr, null, address, &, dereference, raw pointer, null check, pointer to object
- [References (&)](Cpp/Basics/References.md) — A reference is a second name for an existing variable: change one, the other changes.
  tags: reference, &, alias, pass by reference, out parameter, const reference, dangling reference, ref
- [Splitting code into .h and .cpp files](Cpp/Basics/HeaderAndCpp.md) — What goes in the header, what goes in the .cpp, and why the linker complains.
  tags: header, .h, .cpp, include, pragma once, declaration, definition, split into files, forward declaration, inline, linker, lnk2019, lnk2005, multiple definition
- [Variables and basic types](Cpp/Basics/VariablesAndTypes.md) — Which number/text types to use, how to declare and initialize them, and the sizes you can count on.
  tags: variable, type, int, float, double, bool, char, auto, size_t, uint32_t, int64_t, declare, initialize

## Cpp/Classes
- [Classes: members, constructors, initializer lists](Cpp/Classes/ClassBasics.md) — The shape of a normal class and how to set it up correctly.
  tags: class, struct, constructor, initializer list, member, m_, public, private, this, explicit, default member initializer, getter, setter
- [Copying, moving and the rule of 0/3/5](Cpp/Classes/RuleOfZeroThreeFive.md) — When you need to write copy/move functions (almost never) and how to forbid copying.
  tags: copy constructor, copy assignment, move constructor, move assignment, rule of three, rule of five, rule of zero, = delete, = default, noncopyable, deep copy
- [Inheritance, virtual functions and override](Cpp/Classes/InheritanceVirtual.md) — Base classes, interfaces and overriding functions the safe way.
  tags: inheritance, virtual, override, base class, derived class, polymorphism, final, pure virtual, abstract, interface, virtual destructor, = 0
- [Operator overloading (+, ==, <, [])](Cpp/Classes/OperatorOverloading.md) — Make your own types work with + == < [] like built-in ones.
  tags: operator, overloading, operator+, operator==, operator<, operator[], vector math, compare, equality, sort by operator
- [static members, static functions and singletons](Cpp/Classes/StaticMembers.md) — Data and functions that belong to the class, not to one object.
  tags: static, static member, static function, class variable, counter, singleton, instance, global, static local, inline static

## Cpp/Containers
- [Removing items from a vector (and erasing while looping)](Cpp/Containers/EraseWhileLooping.md) — The safe ways to remove items, including while you loop over the list.
  tags: erase, remove, remove_if, erase remove idiom, delete from vector, remove while iterating, iterator invalidated, filter, erase_if, swap and pop
- [std::map and std::unordered_map (lookup by key)](Cpp/Containers/MapAndUnorderedMap.md) — Store values by a key (name, id) and find them fast.
  tags: map, unordered_map, dictionary, hash map, key value, lookup, find, insert, emplace, count, contains, erase, operator[], try_emplace
- [std::pair, std::tuple, structured bindings and std::optional](Cpp/Containers/PairTupleOptional.md) — Return 'two values' or 'maybe a value' cleanly.
  tags: pair, tuple, optional, structured bindings, auto [a, b], has_value, value_or, nullopt, maybe value, return two values
- [std::set, std::unordered_set and std::array](Cpp/Containers/SetAndArray.md) — Keep unique values, and fixed-size arrays that know their size.
  tags: set, unordered_set, unique, duplicates, std::array, fixed size array, contains, insert, membership
- [std::vector — the default list](Cpp/Containers/Vector.md) — Make a list that grows, add items, read them, and keep it fast.
  tags: vector, std::vector, list, array, dynamic array, push_back, emplace_back, size, resize, reserve, clear, back, front, insert, at, index, out of range

## Cpp/Errors
- [assert and static_assert](Cpp/Errors/AssertAndStaticAssert.md) — Catch programmer mistakes early in debug builds and at compile time.
  tags: assert, static_assert, debug check, cry_assert, sanity check, precondition, invariant, ndebug, compile time check
- [Common Visual Studio compiler and linker errors explained](Cpp/Errors/CommonCompilerErrors.md) — What the usual MSVC error codes mean and the usual fix.
  tags: compiler error, linker error, lnk2019, lnk2001, lnk2005, c2065, c2039, c2248, c2664, c2440, c2662, c4430, c2027, c2512, c2280, unresolved external, undeclared identifier, is not a member, cannot access private, incomplete type, no default constructor, deleted function
- [Errors: return codes, bool + out, exceptions](Cpp/Errors/ExceptionsAndErrorCodes.md) — Ways to report that something failed, and which to use where.
  tags: error, exception, try, catch, throw, error code, bool return, fail, error handling, noexcept, std::runtime_error, what

## Cpp/FilesAndTime
- [Measuring time with std::chrono](Cpp/FilesAndTime/TimingAndChrono.md) — Measure how long code takes, and make simple timers.
  tags: chrono, time, timer, timing, stopwatch, milliseconds, seconds, steady_clock, duration, delta time, benchmark, profile, sleep, frame time
- [Random numbers (std::mt19937)](Cpp/FilesAndTime/RandomNumbers.md) — Good random numbers: ranges, chances, shuffling, picking.
  tags: random, rand, random number, mt19937, uniform_int_distribution, uniform_real_distribution, seed, shuffle, random pick, dice, chance
- [Reading and writing text files (fstream)](Cpp/FilesAndTime/ReadWriteFiles.md) — Save and load text, line by line, with error checks.
  tags: file, read file, write file, fstream, ifstream, ofstream, getline, line by line, save, load, text file, append, binary file
- [std::filesystem: paths, folders, listing files](Cpp/FilesAndTime/Filesystem.md) — Work with paths and folders: list files, check, create, copy, delete.
  tags: filesystem, std::filesystem, path, directory, folder, list files, recursive, exists, create_directories, extension, filename, stem, parent_path, copy, remove, file size, error_code

## Cpp/Math
- [3D vector math: length, normalize, dot, cross, distance](Cpp/Math/Vectors3D.md) — The 3D math used in gameplay: directions, distances, facing checks.
  tags: vec3, vector math, 3d math, length, normalize, dot product, cross product, distance, direction, angle between, vec3, magnitude
- [Float comparison, clamp, lerp and common math](Cpp/Math/FloatCompareAndMath.md) — Everyday math helpers and the float traps.
  tags: float, compare float, epsilon, nearly equal, clamp, lerp, interpolate, min, max, abs, fabs, sqrt, pow, floor, ceil, round, fmod, modulo, pi, degrees, radians, integer division

## Cpp/Memory
- [Object lifetime: dangling pointers, references and iterators](Cpp/Memory/DanglingAndLifetime.md) — The most common crash causes in C++ and how to avoid them.
  tags: dangling, lifetime, crash, use after free, invalid pointer, iterator invalidation, scope, stack, heap, destroyed, access violation, 0xdddddddd, 0xcdcdcdcd
- [std::shared_ptr and std::weak_ptr](Cpp/Memory/SharedAndWeakPtr.md) — Shared ownership (rarely needed) and safe 'maybe still alive' pointers.
  tags: shared_ptr, weak_ptr, make_shared, reference count, use_count, lock, expired, shared ownership, circular reference, cycle, observer
- [std::unique_ptr (one owner, deleted automatically)](Cpp/Memory/UniquePtr.md) — Own an object on the heap without ever writing delete.
  tags: unique_ptr, make_unique, smart pointer, owner, ownership, new, delete, memory leak, move, reset, release, get, raii, heap

## Cpp/Modern
- [Lambdas and captures](Cpp/Modern/Lambdas.md) — Small inline functions for sorting, callbacks and button clicks, and how captures work.
  tags: lambda, [], capture, [this], [=], [&], closure, anonymous function, callback, mutable, inline function
- [Move semantics and std::move](Cpp/Modern/MoveSemantics.md) — Hand big objects over instead of copying them.
  tags: move, std::move, rvalue, &&, move constructor, steal, avoid copy, emplace, return by value, copy elision, nrvo
- [std::function, callbacks and events (listeners)](Cpp/Modern/StdFunctionCallbacks.md) — Let other code react when something happens (an event system in a few lines).
  tags: std::function, callback, event, listener, observer, delegate, subscribe, signal, notify, function pointer, handler
- [Templates (generic functions and classes)](Cpp/Modern/Templates.md) — Write a function or class once and use it with many types.
  tags: template, typename, generic, template function, template class, t, specialization, if constexpr, static_assert, type traits, header only

## Cpp/Project
- [C++ project file: CMakeLists.txt for a small program](Cpp/Project/CMakeSimple.md) — The CMake file that builds one C++ program from a .cpp.
  tags: cmakelists.txt, cmake, add_executable, project, c++, build
- [C++ project file: CMakeLists.txt with a library and an app](Cpp/Project/CMakeLibAndApp.md) — One CMake file that builds a library and a program that uses it.
  tags: cmakelists.txt, cmake, add_library, add_executable, target_link_libraries, project
- [C++ project file: Visual Studio .vcxproj (one program)](Cpp/Project/VcxprojSimple.md) — A minimal Visual Studio C++ project for one .cpp.
  tags: vcxproj, visual studio, project file, clcompile, msbuild, c++

## Cpp/Strings
- [Formatting text output (printf, ostringstream)](Cpp/Strings/FormattingOutput.md) — Build nicely formatted text: decimals, padding, hex, tables.
  tags: printf, format, ostringstream, stringstream, output, print, padding, decimals, hex, setw, setprecision, log
- [Numbers to text and text to numbers](Cpp/Strings/NumberTextConversion.md) — Turn numbers into text and parse text into numbers safely.
  tags: to_string, stoi, stof, atoi, convert, string to int, int to string, parse, number, sprintf, snprintf, format, from_chars
- [Split, join, trim and lower-case text](Cpp/Strings/SplitJoinTrim.md) — Everyday text helpers that the standard library doesn't have ready-made.
  tags: split, tokenize, join, trim, whitespace, lowercase, uppercase, tolower, toupper, case insensitive, delimiter, csv, starts with, ends with
- [std::string basics](Cpp/Strings/StringBasics.md) — Make, join, search, cut and compare text with std::string.
  tags: string, std::string, text, append, +=, substr, find text, replace, length, size, empty, compare strings, c_str, char array
- [std::string_view (read-only text without copying)](Cpp/Strings/StringView.md) — Pass and cut text without copying it.
  tags: string_view, std::string_view, view, no copy, substring, const char*, parse, read only text

## Cpp/Threads
- [Threads, mutex and atomic (basics)](Cpp/Threads/ThreadsAndMutex.md) — Run work in the background without corrupting shared data.
  tags: thread, std::thread, mutex, lock_guard, atomic, race condition, multithreading, join, background work, async, future

## Cryengine/Components
- [Component properties: every type (AddMember), dropdown enums, model/particle files](Cryengine/Components/PropertyTypes.md) — All the property types used in svfire and how to declare them so they show in the Properties panel.
  tags: property, properties, addmember, editor property, reflected property, enum, dropdown, addconstant, csharedstring, string property, geomfilename, model file, particleeffectname, particle, vec3 property, bool property, float property, color, colorf
- [Console variables (read/write settings), console commands, logging and warnings](Cryengine/Components/ConsoleVariablesAndLogging.md) — Read and change engine settings, run console commands, and log without spamming.
  tags: cvar, console variable, console, icvar, getcvar, setfromstring, settings, options menu, executestring, console command, r_vsync, sys_spec, crylog, crylogalways, crywarning, log, warning, print, debug message, warn once
- [Debug drawing (lines, shapes) and the editor memory trap](Cryengine/Components/DebugDraw.md) — Draw lines and shapes in the viewport for debugging, safely in the editor.
  tags: debug draw, draw line, drawline, aux geom, auxgeom, irenderauxgeom, getirenderauxgeom, draw sphere, draw box, visualize, gizmo, debug lines, colorb
- [Every-frame update and events (GetEventMask / ProcessEvent)](Cryengine/Components/EveryFrameUpdate.md) — How a component runs code every frame, gets the frame time, and counts down timers.
  tags: update, every frame, per frame, tick, frametime, frame time, delta time, geteventmask, processevent, eevent, eevent::update, events, timer, countdown, onshutdown
- [Game start, leaving game mode, editor vs game (Reset / GameplayStarted)](Cryengine/Components/GameModeStartReset.md) — React to the start and end of game mode, and make Set nodes not change the saved level.
  tags: game mode, gameplaystarted, gameplay started, reset, eevent::reset, start game, stop game, editor mode, isgameorsimulation, iseditor, isediting, restore properties, set node, play session, ctuningrestore, in game
- [Keyboard, mouse and gamepad input in a component (IInputEventListener)](Cryengine/Components/KeyboardMouseInput.md) — Listen to raw input in a component, with press/release, and respect a disabled action map.
  tags: input, keyboard, mouse, gamepad, key, keys, press, presses, pressed, key press, key pressed, mouse button, mouse wheel, iinputeventlistener, oninputevent, eki_, eis_pressed, eis_released, action map, iactionmap, controls, hold, toggle
- [Minimal component: one Schematyc function that drives another component](Cryengine/Components/MinimalComponent.md) — The smallest complete component: .h + .cpp, a node in Schematyc, using a built-in component.
  tags: component, entity component, ientitycomponent, minimal component, schematyc function, schematyc node, light, point light, getorcreatecomponent, reflecttype, register, cry_static_auto_register_function, new component
- [Physics: raycasts (with a skip list) and impulses](Cryengine/Components/PhysicsRaycastImpulse.md) — Cast a ray that ignores your own entity, and push physical objects.
  tags: physics, raycast, ray cast, raycastworldintersection, rayworldintersection, ray_hit, hit, line of sight, ground height, impulse, pe_action_impulse, push, force, ipphysicalentity, iphysicalentity, skip list, ent_all, ent_static, ent_terrain
- [Sample component (Rotator): Enabled + Set nodes, per-frame spin, Begin/End on game mode, a signal with a value](Cryengine/Components/SampleRotator.md) — A small complete component following every Components guide rule: Enabled first, every setting a property AND a node, undo on leaving game mode, per-frame code, signal.
  tags: sample component, component template, rotator, rotate, rotation, spin, turn, set node, property node, set enabled, enabled property, tuningrestore, tuning restore, signal, signal with value, processsignal, begin, end, reset, gameplaystarted, iseditorgamemode, isgameorsimulation, vec3 property, warn once, every frame, update event
- [Schematyc functions with input and output pins, and global nodes](Cryengine/Components/FunctionPins.md) — Expose member functions with inputs/outputs, and global nodes that take an entity pin.
  tags: schematyc function, bindinput, bindoutput, input pin, output pin, return value, node inputs, node outputs, parameters, global node, module, schematyc_make_env_module, explicitentityid, entity pin, function node
- [Sending signals to the Schematyc graph (with and without data)](Cryengine/Components/Signals.md) — Let the graph react to things the component detects (Door Opened, Door Raycast with data).
  tags: signal, signals, schematyc signal, processsignal, send signal, event to graph, scematyc_make_env_signal, schematyc_make_env_signal, getschematycobject, notify graph, callback to graph, signal with data
- [Spawning and removing entities from a component](Cryengine/Components/SpawnRemoveEntities.md) — Create helper entities (effects, parts), attach them, and remove them safely.
  tags: spawn, spawn entity, spawnentity, sentityspawnparams, remove entity, removeentity, delete entity, create entity, attach child, attachchild, loadparticleemitter, loadgeometry, entityid, getentity, temporary entity

## Cryengine/EditorPlugins
- [Sample editor plugin (DdsToTiff): all 7 files, the standard tool pane and a QProcess queue](Cryengine/EditorPlugins/SampleEditorPlugin.md) — A complete Sandbox tool that builds and works: 7 files, pick folder/files, one outside program run on each file through a QProcess queue, OK/SKIPPED/FAILED log.
  tags: editor plugin, sandbox plugin, basic editor plugin, sample editor plugin, plugin, tool, tool pane, pane, tools menu, cdockablewidget, register_viewpane_factory, register_plugin, iplugin, cryeditorplugin, qprocess, queue, qplaintextedit, qfiledialog, qdiriterator, texconv, dds, tiff, convert textures, editorsimple

## CSharp/Async
- [async and await basics](CSharp/Async/AsyncAwait.md) — How to write non-blocking methods that return a Task.
  tags: async, await, task, task<t>, async void, configureawait, deadlock, asynchronous

## CSharp/Basics
- [Methods: parameters, return values, overloads, default arguments](CSharp/Basics/Methods.md) — How to write methods, pass values in and get results out.
  tags: method, function, parameter, argument, return, overload, default argument, params, out, ref
- [Strings: interpolation, concatenation, and common methods](CSharp/Basics/Strings.md) — How to build and work with text.
  tags: string, interpolation, $, +, toupper, contains, split, join, stringbuilder
- [Variables and basic types](CSharp/Basics/VariablesAndTypes.md) — Which number/text types to use, how to declare and initialize them, and the sizes you can count on.
  tags: variable, type, int, float, double, bool, char, string, var, decimal, declare, initialize, null

## CSharp/Classes
- [Classes: properties, constructors, and members](CSharp/Classes/ClassBasics.md) — The normal shape of a C# class with properties and a constructor.
  tags: class, property, constructor, get, set, auto-property, this, public, private, readonly, init
- [Interfaces and implementing them](CSharp/Classes/Interfaces.md) — A list of methods a class promises to have.
  tags: interface, implements, idisposable, contract, multiple interfaces

## CSharp/Collections
- [LINQ deferred execution and materialization](CSharp/Collections/LinqDeferred.md) — Queries run only when you iterate them. Materialize when you need a stable result.
  tags: linq, deferred, lazy, tolist, toarray, tohashset, multiple enumeration, side effects
- [LINQ filtering and projection](CSharp/Collections/LinqFilterProject.md) — Filter items, transform them, and flatten nested collections.
  tags: linq, where, select, selectmany, oftype, cast, filter, project, map, flatten
- [LINQ grouping and aggregation](CSharp/Collections/LinqGroupAggregate.md) — Group items by a key and compute totals, averages, or custom reductions.
  tags: linq, groupby, aggregate, sum, average, count, min, max, grouping, reduce
- [LINQ joins and lookups](CSharp/Collections/LinqJoinLookup.md) — Combine two sequences by a key, or build fast lookups.
  tags: linq, join, groupjoin, tolookup, todictionary, left join, inner join
- [LINQ ordering, skipping, and taking](CSharp/Collections/LinqOrderPage.md) — Sort, then page or slice the results.
  tags: linq, orderby, thenby, orderbydescending, skip, take, skipwhile, takewhile, page, sort
- [LINQ set operations and distinct](CSharp/Collections/LinqSetOps.md) — Remove duplicates and combine sequences like sets.
  tags: linq, distinct, union, intersect, except, distinctby, set, unique
- [Lists, dictionaries, and LINQ basics](CSharp/Collections/ListsAndLinq.md) — The everyday collections and the one-line queries that replace loops.
  tags: list, dictionary, linq, where, select, firstordefault, add, count, foreach, collection

## CSharp/Errors
- [Exceptions: try, catch, finally, and when to throw](CSharp/Errors/Exceptions.md) — How to handle and raise errors the C# way.
  tags: exception, try, catch, finally, throw, argumentexception, invalidoperationexception, using

## CSharp/Modern
- [Nullability and the null-conditional operator](CSharp/Modern/Nullability.md) — How to handle "maybe no value" without crashing on null.
  tags: null, nullable, ?, ??, ?., null-conditional, null-coalescing, nullreferenceexception, string?
- [Records and init-only properties](CSharp/Modern/Records.md) — Lightweight immutable data types with value equality.
  tags: record, init, with, positional record, value equality, immutable

## CSharp/Project
- [C# project file: class library and a NuGet package](CSharp/Project/CsprojLibrary.md) — A library project, and how to add a NuGet package.
  tags: csproj, class library, packagereference, nuget, project file, library
- [C# project file: console app](CSharp/Project/CsprojConsole.md) — The smallest .csproj that builds a console program.
  tags: csproj, project file, sdk, console, outputtype, targetframework, dotnet new
- [C# project file: WinForms app](CSharp/Project/CsprojWinForms.md) — A .csproj that builds a Windows Forms app.
  tags: csproj, winforms, usewindowsforms, winexe, net10.0-windows, project file

## CSharp/WinForms
- [A tiny WinForms app: two buttons](CSharp/WinForms/HiApp.md) — A complete small Windows Forms app with a Close button and a Say HI button.
  tags: winforms, form, button, panel, messagebox, application.run, stathread, green button

## Errors
- [Reading Visual Studio errors: which one to fix first](Errors/ReadingErrors.md) — Where to find the real error, which one to fix first, and what the letters in the code mean.
  tags: errors, build errors, error list, output window, first error, fix first, which error, build failed, many errors, f1, error code, compiler error, linker error, warning, how to read errors

## Errors/Build
- [MSB3021: Unable to copy file 'X' to 'Y'. The process cannot access the file because it is being used by another process](Errors/Build/MSB3021.md) — The build can't overwrite an output file because a program still has it open.
  tags: msb3021, error msb3021, unable to copy file, being used by another process, file locked, msb3026, msb3027
- [MSB3073: The command 'X' exited with code N](Errors/Build/MSB3073.md) — A custom build step or post-build command failed.
  tags: msb3073, error msb3073, exited with code, custom build step, post-build event, pre-build event, command failed
- [MSB8020: The build tools for vXXX (Platform Toolset = 'vXXX') cannot be found](Errors/Build/MSB8020.md) — The project wants a compiler version (toolset) that isn't installed in this Visual Studio.
  tags: msb8020, error msb8020, build tools cannot be found, platform toolset, v142, v143, retarget, visual studio version
- [MSB8036: The Windows SDK version X was not found](Errors/Build/MSB8036.md) — The project asks for a Windows SDK version that isn't installed.
  tags: msb8036, error msb8036, windows sdk not found, windows sdk version, sdk

## Errors/Compiler
- [C1004: unexpected end-of-file found](Errors/Compiler/C1004.md) — The file ended while a { block } or class was still open.
  tags: c1004, fatal error c1004, unexpected end-of-file, unexpected end of file, missing brace, missing closing brace, unbalanced braces
- [C1010: unexpected end of file while looking for precompiled header. Did you forget to add '#include "StdAfx.h"' to your source?](Errors/Compiler/C1010.md) — A .cpp in a project with precompiled headers doesn't include StdAfx.h first.
  tags: c1010, fatal error c1010, precompiled header, stdafx, stdafx.h, pch, pch.h, unexpected end of file while looking for precompiled header
- [C1075: '{': no matching token found](Errors/Compiler/C1075.md) — An opening { has no closing }.
  tags: c1075, fatal error c1075, no matching token found, missing brace, unmatched brace, unbalanced braces
- [C1083: Cannot open include file: 'X': No such file or directory](Errors/Compiler/C1083.md) — An #include points at a file the compiler can't find.
  tags: c1083, fatal error c1083, cannot open include file, include not found, no such file or directory, missing header, include path
- [C2001: newline in constant](Errors/Compiler/C2001.md) — A text "string" or 'char' was not closed before the end of the line.
  tags: c2001, error c2001, newline in constant, unclosed string, missing quote, string not closed
- [C2011: 'X': 'class' type redefinition](Errors/Compiler/C2011.md) — The same class/struct is defined twice, usually because a header was included twice.
  tags: c2011, error c2011, type redefinition, class redefinition, struct redefinition, pragma once, include guard, included twice
- [C2027: use of undefined type 'X'](Errors/Compiler/C2027.md) — A class is only forward-declared (class X;) where its full definition is needed.
  tags: c2027, error c2027, use of undefined type, incomplete type, forward declaration, forward declared
- [C2039: 'X': is not a member of 'Y'](Errors/Compiler/C2039.md) — You used a function or variable name that the class (or namespace) doesn't have.
  tags: c2039, error c2039, is not a member of, not a member, no member named, wrong method name, wrong function name
- [C2059: syntax error: 'X'](Errors/Compiler/C2059.md) — The compiler hit a token where it doesn't fit the C++ grammar.
  tags: c2059, error c2059, syntax error, unexpected token
- [C2061: syntax error: identifier 'X'](Errors/Compiler/C2061.md) — A name is used as a type, but the compiler doesn't know that type yet.
  tags: c2061, error c2061, syntax error identifier, unknown type name, type not declared
- [C2065: 'X': undeclared identifier](Errors/Compiler/C2065.md) — A name is used that the compiler has never seen at that point.
  tags: c2065, error c2065, undeclared identifier, not declared, was not declared in this scope, unknown name, unknown variable
- [C2079: 'X' uses undefined class 'Y'](Errors/Compiler/C2079.md) — A variable of a class type is declared, but only a forward declaration of that class is visible.
  tags: c2079, error c2079, uses undefined class, incomplete type, forward declaration
- [C2084: function 'X' already has a body](Errors/Compiler/C2084.md) — The same function is written out twice.
  tags: c2084, error c2084, already has a body, function redefinition, defined twice, uber file
- [C2086: 'X': redefinition](Errors/Compiler/C2086.md) — A variable or constant is defined twice in the same scope.
  tags: c2086, error c2086, redefinition, defined twice, uber file, multiple definition
- [C2131: expression did not evaluate to a constant](Errors/Compiler/C2131.md) — Something that must be known at compile time (like an array size) uses a normal variable.
  tags: c2131, error c2131, did not evaluate to a constant, constant expression, array size, variable length array, constexpr
- [C2143: syntax error: missing ';' before 'X'](Errors/Compiler/C2143.md) — A semicolon is missing just before the spot shown, often after a class.
  tags: c2143, error c2143, missing ;, missing semicolon, missing ; before
- [C2220: the following warning is treated as an error](Errors/Compiler/C2220.md) — The project turns warnings into errors, so a warning stopped the build.
  tags: c2220, error c2220, warning treated as error, warnings as errors, wx, treat warnings as errors
- [C2227: left of '->X' must point to class/struct/union/generic type](Errors/Compiler/C2227.md) — `->` is used on something that isn't a pointer to a class.
  tags: c2227, error c2227, left of ->, must point to class, arrow on non pointer, -> on object
- [C2228: left of '.X' must have class/struct/union](Errors/Compiler/C2228.md) — `.` is used on a pointer (or something that isn't a class).
  tags: c2228, error c2228, left of ., must have class, dot on pointer, . on pointer
- [C2248: 'X': cannot access private/protected member declared in class 'Y'](Errors/Compiler/C2248.md) — Code outside a class uses something the class keeps private or protected.
  tags: c2248, error c2248, cannot access private member, cannot access protected member, private, protected, access
- [C2259: 'X': cannot instantiate abstract class](Errors/Compiler/C2259.md) — The class still has pure virtual (= 0) functions you didn't write, so you can't create it.
  tags: c2259, error c2259, cannot instantiate abstract class, abstract class, pure virtual, = 0, not implemented
- [C2280: attempting to reference a deleted function](Errors/Compiler/C2280.md) — Code tries to copy something that can't be copied.
  tags: c2280, error c2280, deleted function, copy constructor deleted, unique_ptr copy, cannot copy, = delete
- [C2360: initialization of 'X' is skipped by 'case' label](Errors/Compiler/C2360.md) — A variable declared inside one `case` is still in scope in the next case.
  tags: c2360, error c2360, skipped by case label, case label, switch variable, jump to case label
- [C2440: 'conversion': cannot convert from 'A' to 'B'](Errors/Compiler/C2440.md) — A value of one type is used where a different type is needed, and there is no automatic conversion.
  tags: c2440, error c2440, cannot convert, conversion, cast, no suitable conversion, type mismatch
- [C2511: 'X': overloaded member function not found in 'Y'](Errors/Compiler/C2511.md) — The .cpp defines a member function that doesn't match any declaration in the class.
  tags: c2511, error c2511, overloaded member function not found, definition does not match declaration, signature mismatch
- [C2512: 'X': no appropriate default constructor available](Errors/Compiler/C2512.md) — An object is created without arguments, but its class has no constructor without arguments.
  tags: c2512, error c2512, no default constructor, default constructor, constructor arguments
- [C2589: '(': illegal token on right side of '::'](Errors/Compiler/C2589.md) — Usually `std::min` / `std::max` broken by the Windows min/max macros.
  tags: c2589, error c2589, illegal token on right side of ::, std::min, std::max, windows.h, min max macro, nominmax
- [C2660: 'X': function does not take N arguments](Errors/Compiler/C2660.md) — A function is called with the wrong number of arguments.
  tags: c2660, error c2660, does not take arguments, wrong number of arguments, too many arguments, too few arguments
- [C2662: 'X': cannot convert 'this' pointer from 'const Y' to 'Y &'](Errors/Compiler/C2662.md) — A non-const member function is called on a const object (or from a const function).
  tags: c2662, error c2662, cannot convert this pointer, const member function, const object, calling non-const
- [C2664: 'X': cannot convert argument N from 'A' to 'B'](Errors/Compiler/C2664.md) — An argument passed to a function has the wrong type.
  tags: c2664, error c2664, cannot convert argument, argument type, wrong argument type, parameter type mismatch
- [C2672: 'X': no matching overloaded function found](Errors/Compiler/C2672.md) — None of the versions of a (usually template) function fits the arguments.
  tags: c2672, error c2672, no matching overloaded function, no matching function, template argument deduction failed
- [C2678: binary 'X': no operator found which takes a left-hand operand of type 'A'](Errors/Compiler/C2678.md) — An operator (==, <, +, <<) is used on a type that doesn't have it.
  tags: c2678, error c2678, no operator found, binary operator, operator==, operator<, comparison operator
- [C3646: 'X': unknown override specifier](Errors/Compiler/C3646.md) — A member declaration uses a type the compiler doesn't know, so it misreads the next word.
  tags: c3646, error c3646, unknown override specifier, missing type, unknown type
- [C3668: 'X': method with override specifier 'override' did not override any base class methods](Errors/Compiler/C3668.md) — A function marked `override` doesn't match any virtual function in the base class.
  tags: c3668, error c3668, did not override, override, signature mismatch, processevent, geteventmask, virtual
- [C3861: 'X': identifier not found](Errors/Compiler/C3861.md) — A function is called that the compiler hasn't seen declared at that point.
  tags: c3861, error c3861, identifier not found, function not found, not declared, undeclared function
- [C4430: missing type specifier - int assumed. Note: C++ does not support default-int](Errors/Compiler/C4430.md) — Error (despite the C4 number): a declaration's type isn't known, usually a missing include.
  tags: c4430, error c4430, missing type specifier, int assumed, default-int, unknown type

## Errors/CSharp
- [CS0029: Cannot implicitly convert type 'A' to 'B'](Errors/CSharp/CS0029.md) — A value is assigned to a variable of a different type with no automatic conversion.
  tags: cs0029, error cs0029, cannot implicitly convert, conversion, type mismatch
- [CS0103: The name 'X' does not exist in the current context](Errors/CSharp/CS0103.md) — A name is used where C# can't see it.
  tags: cs0103, error cs0103, does not exist in the current context, undeclared, unknown name
- [CS0120: An object reference is required for the non-static field, method, or property 'X'](Errors/CSharp/CS0120.md) — An instance member is used from a static method (or through the class name).
  tags: cs0120, error cs0120, object reference is required, non-static, static method, instance member
- [CS0161: 'X': not all code paths return a value](Errors/CSharp/CS0161.md) — A method with a return type can reach its end without `return`.
  tags: cs0161, error cs0161, not all code paths return a value, missing return
- [CS0165: Use of unassigned local variable 'X'](Errors/CSharp/CS0165.md) — A local variable may be read before it gets a value.
  tags: cs0165, error cs0165, unassigned local variable, not initialized
- [CS0234: The type or namespace name 'X' does not exist in the namespace 'Y'](Errors/CSharp/CS0234.md) — The namespace exists, but the part after it isn't found.
  tags: cs0234, error cs0234, does not exist in the namespace, missing reference, missing package
- [CS0246: The type or namespace name 'X' could not be found (are you missing a using directive or an assembly reference?)](Errors/CSharp/CS0246.md) — A type isn't known: missing `using` or a missing NuGet package/project reference.
  tags: cs0246, error cs0246, type or namespace could not be found, missing using, missing reference, missing package
- [CS0266: Cannot implicitly convert type 'A' to 'B'. An explicit conversion exists (are you missing a cast?)](Errors/CSharp/CS0266.md) — The conversion is possible but may lose data, so C# wants a cast.
  tags: cs0266, error cs0266, explicit conversion exists, missing cast, double to int, decimal
- [CS1002: ; expected](Errors/CSharp/CS1002.md) — A semicolon is missing.
  tags: cs1002, error cs1002, ; expected, missing semicolon
- [CS1061: 'A' does not contain a definition for 'X' and no accessible extension method 'X' accepting a first argument of type 'A' could be found](Errors/CSharp/CS1061.md) — You used a method or property the type doesn't have.
  tags: cs1061, error cs1061, does not contain a definition, no extension method, wrong method name, missing linq
- [CS1503: Argument N: cannot convert from 'A' to 'B'](Errors/CSharp/CS1503.md) — An argument passed to a method has the wrong type.
  tags: cs1503, error cs1503, cannot convert from, argument type, wrong argument type
- [CS7036: There is no argument given that corresponds to the required parameter 'X' of 'Y'](Errors/CSharp/CS7036.md) — A method or constructor is called without a required argument.
  tags: cs7036, error cs7036, no argument given, required parameter, missing argument, constructor arguments

## Errors/Linker
- [LNK1104: cannot open file 'X'](Errors/Linker/LNK1104.md) — The linker can't open a file it needs: a missing .lib, or an output file that's locked.
  tags: lnk1104, fatal error lnk1104, cannot open file, lib not found, file locked, cannot open lib
- [LNK1112: module machine type 'x86' conflicts with target machine type 'x64'](Errors/Linker/LNK1112.md) — A 32-bit library is linked into a 64-bit build (or the reverse).
  tags: lnk1112, fatal error lnk1112, machine type conflicts, x86 x64, 32-bit 64-bit, platform mismatch
- [LNK1120: N unresolved externals](Errors/Linker/LNK1120.md) — Summary line: N symbols had no definition. The real errors are the LNK2019/LNK2001 lines above it.
  tags: lnk1120, fatal error lnk1120, unresolved externals, link failed
- [LNK1168: cannot open X.dll / X.exe for writing](Errors/Linker/LNK1168.md) — The file being built is still in use, so the linker can't replace it.
  tags: lnk1168, fatal error lnk1168, cannot open for writing, file in use, dll locked, sandbox open, game running
- [LNK1181: cannot open input file 'X'](Errors/Linker/LNK1181.md) — A .obj or .lib listed as linker input doesn't exist.
  tags: lnk1181, fatal error lnk1181, cannot open input file, missing obj, missing lib
- [LNK2001: unresolved external symbol 'X'](Errors/Linker/LNK2001.md) — Same as LNK2019, without the name of the function that uses it.
  tags: lnk2001, error lnk2001, unresolved external symbol, unresolved external, virtual function not defined, static member not defined
- [LNK2005: 'X' already defined in Y.obj](Errors/Linker/LNK2005.md) — The same function or global has a body in two .obj files.
  tags: lnk2005, error lnk2005, already defined, multiple definition, one definition rule, defined in header
- [LNK2019: unresolved external symbol 'X' referenced in function 'Y'](Errors/Linker/LNK2019.md) — Something is declared and used, but its code was never built or linked.
  tags: lnk2019, error lnk2019, unresolved external symbol, unresolved external, undefined reference, missing definition, not linked
- [LNK2038: mismatch detected for 'X': value 'A' doesn't match value 'B'](Errors/Linker/LNK2038.md) — Two parts were built with different settings (Debug vs Release, /MD vs /MT).
  tags: lnk2038, error lnk2038, mismatch detected, runtimelibrary, iterator debug level, debug release mismatch, md mt
- [LNK4098: defaultlib 'X' conflicts with use of other libs; use /NODEFAULTLIB:library](Errors/Linker/LNK4098.md) — Warning: libraries built with different C runtime settings are mixed.
  tags: lnk4098, warning lnk4098, defaultlib conflicts, nodefaultlib, msvcrt, libcmt

## Errors/Warnings
- [C4005: 'X': macro redefinition](Errors/Warnings/C4005.md) — The same #define is defined twice with different values.
  tags: c4005, warning c4005, macro redefinition, define twice, #define
- [C4018: '<': signed/unsigned mismatch](Errors/Warnings/C4018.md) — Comparing a signed int with an unsigned value (like size()).
  tags: c4018, warning c4018, signed unsigned mismatch, size_t, comparison, loop index
- [C4100: 'X': unreferenced formal parameter](Errors/Warnings/C4100.md) — A function parameter is never used.
  tags: c4100, warning c4100, unreferenced formal parameter, unused parameter
- [C4189: 'X': local variable is initialized but not referenced](Errors/Warnings/C4189.md) — A local variable gets a value but is never used.
  tags: c4189, warning c4189, local variable is initialized but not referenced, unused variable
- [C4244: 'conversion' conversion from 'A' to 'B', possible loss of data](Errors/Warnings/C4244.md) — A wider type is stored in a narrower one (double to float, float to int, int64 to int).
  tags: c4244, warning c4244, possible loss of data, conversion from double to float, float to int, narrowing
- [C4267: 'var': conversion from 'size_t' to 'type', possible loss of data](Errors/Warnings/C4267.md) — A size_t (64-bit, from size()/length()) is stored in an int.
  tags: c4267, warning c4267, conversion from size_t, size_t to int, possible loss of data, 64-bit
- [C4700: uninitialized local variable 'X' used](Errors/Warnings/C4700.md) — A local variable is read before it was given a value.
  tags: c4700, warning c4700, uninitialized local variable, uninitialized, garbage value
- [C4715: 'X': not all control paths return a value](Errors/Warnings/C4715.md) — A function that returns a value can reach its end without a `return`.
  tags: c4715, warning c4715, not all control paths return a value, missing return
- [C4834: discarding return value of function with 'nodiscard' attribute](Errors/Warnings/C4834.md) — A function's result is ignored, but the function says it shouldn't be.
  tags: c4834, warning c4834, nodiscard, discarding return value, ignored return value
- [C4996: 'X': This function or variable may be unsafe / was declared deprecated](Errors/Warnings/C4996.md) — You used a function Microsoft marks unsafe or deprecated.
  tags: c4996, warning c4996, deprecated, unsafe, crt secure no warnings, strcpy, sprintf, fopen

## Lua/Basics
- [Lua: a class (objects, methods, inheritance)](Lua/Basics/ClassesWithMetatables.md) — The usual way to make a class in Lua 5.1, with a constructor, methods and a child class.
  tags: lua, class, object, metatable, setmetatable, __index, self, colon, inheritance, constructor, new
- [Lua: tables, lists and loops](Lua/Basics/TablesAndLoops.md) — How Lua 5.1 lists and tables work: add, remove safely, sort, count, loop.
  tags: lua, table, list, array, pairs, ipairs, for, loop, insert, remove, sort, length, count
- [Lua: text, files and errors](Lua/Basics/StringsFilesErrors.md) — Split and format text, read and write a file safely, and catch errors in Lua 5.1.
  tags: lua, string, format, gsub, match, split, pattern, file, io.open, read, write, pcall, error, tonumber

## Lua/Cryengine
- [Lua entity script: sample (CRYENGINE)](Lua/Cryengine/SampleEntityScript.md) — A small CRYENGINE Lua entity: properties, start / reset, a timer and per-frame movement. Copy its structure.
  tags: lua, cryengine, entity script, entity, properties, oninit, onreset, onupdate, ontimer, settimer, gotostate, sample, door, entities.xml

## Mine/Cryengine
- [Gravity Lift Component](Mine/Cryengine/GravityLiftComponent.md) — Gravity Lift Component
  tags: gravity, lift, component, ientitycomponent, ienvregistrar, cgravityliftcomponent, schematyc::ctypedesc, cb5d9973cf59, eflags, eevent, sentityevent, iphysicalentity, ientity, schematyc::ienvregistrar, schematyc::cenvregistrationscope, schematyc_make_env_component
- [Screen Kiosk](Mine/Cryengine/ScreenKiosk.md) — Screen Kiosk
  tags: screen, kiosk, svogi, irenderer, ientity, ientitycomponent, imaterial, csimpleuimenucomponent, sresourcenameserializer, ctypedesc, escreenkiosksource, schematyc::ctypedesc, escreenkioskdisplay, escreenkioskuse, sscreenkioskfinishedsignal, cb2af1fe

## Web
- [JavaScript: page with a form, a list and saved data (one HTML file)](Web/PageWithListAndStorage.md) — A complete small web app in one file: add, tick, delete, filter, a total, and the data stays in localStorage. No library.
  tags: javascript, js, html, css, form, list, todo, table, localstorage, save, page, app, button, input, dark, events
- [JavaScript: three.js side scroller game (index.html + modules)](Web/ThreeJsGame.md) — A small complete three.js game in four files: page with HUD, input, player, main loop with enemies, levels, win, lose and restart. Copy its structure.
  tags: javascript, js, three.js, threejs, 3d, game, side scroller, platformer, melee, module, importmap, webgl, keyboard, mouse, enemy, level, html
