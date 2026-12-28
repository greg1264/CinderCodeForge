# std::function, callbacks and events (listeners)
tags: std::function, callback, event, listener, observer, delegate, subscribe, signal, notify, function pointer, handler
about: Let other code react when something happens (an event system in a few lines).
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::function<void(int)>` holds anything callable with that signature: lambda, free function, bound member.
- Keep a list of them to make a simple event: everyone who subscribed gets called.
- Give subscribers an id/handle so they can unsubscribe. A callback into an object that was deleted = crash.
- Copy the list before calling if handlers may subscribe/unsubscribe during the call.

```cpp
#include <cstdio>
#include <functional>
#include <string>
#include <unordered_map>

class HealthEvent
{
public:
    using Handler = std::function<void(int newHealth)>;

    int Subscribe(Handler h) { int id = m_nextId++; m_handlers[id] = std::move(h); return id; }
    void Unsubscribe(int id) { m_handlers.erase(id); }
    void Raise(int health)
    {
        auto copy = m_handlers;                          // safe if handlers change the list
        for (auto& [id, h] : copy) h(health);
    }

private:
    std::unordered_map<int, Handler> m_handlers;
    int m_nextId = 1;
};

void LogHealth(int hp) { std::printf("log: health %d\n", hp); }

int main()
{
    HealthEvent onHealth;
    int logId = onHealth.Subscribe(LogHealth);           // free function
    std::string hudText;
    onHealth.Subscribe([&hudText](int hp) { hudText = "HP " + std::to_string(hp); });

    onHealth.Raise(80);
    onHealth.Unsubscribe(logId);
    onHealth.Raise(55);
    std::printf("hud: %s\n", hudText.c_str());
    return 0;
}
```
