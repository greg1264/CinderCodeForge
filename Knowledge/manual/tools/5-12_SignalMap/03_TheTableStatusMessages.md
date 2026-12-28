# 5.12 Signal Map: The table, Status messages
tags: signal, map, tools, svfire, manual, cryengine
about: The table, Status messages: Column, Signal, Name to type, What it's for, Sent by, Heard by, Status
status: reference (svfire manual v48)
---
### The table

| Column | Meaning |
| --- | --- |
| Signal | The receiver node's label, for example Raycast Signal. |
| Name to type | What a sender types into Name on Send Signal By Name (chapter 4.4). |
| What it's for | Your note. Type in the cell, or in Note for this signal at the bottom. |
| Sent by | Every entity / graph that sends it. |
| Heard by | Every entity / graph with its receiver. |
| Status | OK, or what looks wrong. Orange rows need a look. |


### Status messages

| Status | What to check |
| --- | --- |
| OK | Sent somewhere and heard somewhere. |
| Sent, but nothing listens | Add the receiver where it should be heard, or remove the send. |
| <entity / graph> reads Entity, but no sender fills it in | That receiver uses a pin the senders leave empty. Fill it in on the send node. |
| Senders fill in different values - check they mean the same thing | Two senders use the pins differently. Fine if the receiver tells them apart, for example with a Switch on Type. |
