# 3.11 Driving the HUD and menus from code: Reacting to a button without a graph
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: The menu sends Menu Button Clicked as a Schematyc signal, so a component cannot simply subscribe to it.
status: reference (svfire manual v48)
---
### Reacting to a button without a graph
The menu sends **Menu Button Clicked** as a Schematyc signal, so a component cannot simply subscribe to it. Two ways round that, both used in this project:
• Give the button action **none** and let a small graph forward the click to a node on your own component. The
graph stays two nodes wide and the work stays in C++. • Give the button **command:** and act on the console command instead. This is what the options pages do, and it needs no graph at all.
