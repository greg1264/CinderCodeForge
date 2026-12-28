// Tuning Restore: lets a component's Set nodes change its properties during
// play without the change outliving the play session.
//
// The first time a Set node changes a property, its value from the Properties
// panel is remembered; leaving game mode puts every remembered value back.
// Without this, a value changed in game mode would still be there afterwards,
// show in the Properties panel and could be saved into the level.
//
// Only for plain values: float, int, bool and enums.
#pragma once

#include <cstring>
#include <type_traits>
#include <vector>

class CTuningRestore
{
public:
	template<typename T>
	void Remember(T& member)
	{
		static_assert(std::is_trivially_copyable<T>::value, "Tuning Restore only handles plain values");
		static_assert(sizeof(T) <= kMaxBytes, "Tuning Restore value is too large");
		for (const SEntry& entry : m_entries)
		{
			if (entry.pMember == &member)
			{
				return;   // already holds the Properties value
			}
		}
		SEntry entry;
		entry.pMember = &member;
		entry.size = sizeof(T);
		std::memcpy(entry.bytes, &member, sizeof(T));
		m_entries.push_back(entry);
	}

	//! Puts every remembered value back, then forgets them.
	void Restore()
	{
		for (const SEntry& entry : m_entries)
		{
			std::memcpy(entry.pMember, entry.bytes, entry.size);
		}
		m_entries.clear();
	}

private:
	static const size_t kMaxBytes = 16;

	struct SEntry
	{
		void*         pMember = nullptr;
		size_t        size = 0;
		unsigned char bytes[kMaxBytes] = {};
	};

	std::vector<SEntry> m_entries;
};
