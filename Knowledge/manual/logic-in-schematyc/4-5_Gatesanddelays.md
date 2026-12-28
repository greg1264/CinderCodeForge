# 4.5 Gates and delays
tags: gates, and, delays, logic-in-schematyc, svfire, manual, cryengine
about: Carry on only if something is true, or after a wait.
status: reference (svfire manual v48)
---

# 4.5 Gates and delays
Carry on only if something is true, or after a wait.

> **Quick start**
> 1. Add a **Signal Gate** component per thing you gate. Rename it, like **stamgate**.
> 2. One graph: **Signal Gate Input** with true or false.
> 3. Another graph: carry on from **Signal Gate Out**.
> 4. For a pause: **Input Delay**, then **Delay Finished**.


> **Tip**
> Renamed gates read as stamgate::Signal Gate Input. Three unnamed gates are unreadable a month later.


> **Common Mistake**
> Counting frames in Update for a delay. Input Delay does it for you and reads better.


### It works if…

**It works if…**
- The work only carries on when the gate says true.

*Every setting and node is on the next pages: "4.5 Gates and delays: in detail".*

## 4.5 Gates and delays: in detail
Schematyc has no "only carry on if" node built in, and a Branch runs one of two outputs the instant it is reached. A **Signal Gate** covers what is left: one graph decides whether the gate is open, another graph carries on from its output.

| Node | What it does |
| --- | --- |
| Signal Gate Input | Hand it a true or a false. Nothing else happens in this graph. |
| Signal Gate Out | The other side. Fires with the value it was given, so the work carries on from here. |
| Add the component once per thing being gated and rename it on the entity, so the nodes read as **stamgate::Signal Gate Input** and **mouse interupt::Signal Gate Out**. A graph with three unnamed gates in it is unreadable a month later. |  |

**Input Delay** is the timer that belongs with it. Start it from a graph and it sends **Delay Finished** when the time is up, which beats counting frames in an Update graph and is easier to read than a timer variable.

