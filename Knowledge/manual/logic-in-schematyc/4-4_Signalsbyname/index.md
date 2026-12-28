# Index: manual/logic-in-schematyc/4-4_Signalsbyname
- manual/logic-in-schematyc/4-4_Signalsbyname/00_Overview - Talk between entities with named signals: Vehicle Signal, Raycast Signal, Player Action Signal.
- manual/logic-in-schematyc/4-4_Signalsbyname/01_SignalsByNameInDetail - A class signal cannot cross entities, and wiring entity IDs about to reach another graph gets fragile quickly.
- manual/logic-in-schematyc/4-4_Signalsbyname/02_WhoHearsItTiming - • Delivery is immediate, except to an entity whose graph is running right now: there it waits until that run ends.
- manual/logic-in-schematyc/4-4_Signalsbyname/03_AddingANameChannelsOnAComponentNamedSignalReceiver - The list is SIGNAL_BY_NAME_LIST in Components/NamedSignals.cpp.
- manual/logic-in-schematyc/4-4_Signalsbyname/04_WhyThePinsCannotBePickedPerNode44SignalsByNameTheNodes - A Schematyc signal made in the Script Browser lets you choose its inputs and their types.
