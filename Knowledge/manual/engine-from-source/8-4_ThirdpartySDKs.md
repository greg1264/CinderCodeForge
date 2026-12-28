# 8.4 Third-party SDKs
tags: third, party, sdks, engine-from-source, svfire, manual, cryengine
about: Libraries Crytek may not put in the repository. Sandbox needs them.
status: reference (svfire manual v48)
---

# 8.4 Third-party SDKs
Libraries Crytek may not put in the repository. Sandbox needs them.

> **Quick start**
> 1. On github.com, CRYENGINE_Source, **Releases**: download the SDKs zip for 5.7.
> 2. Extract so the folders sit directly in **<engine>\Code\SDKs**.


> **Tip**
> Download the zip once and keep a copy. A fresh clone then only needs an extract.


> **Common Mistake**
> Extracting to Code\SDKs\SDKs. One folder too deep, and CMake cannot find anything.


### It works if…
Code\SDKs holds many folders, such as Qt, DirectX and PhysX, with no extra SDKs folder in between.
*Every setting and step is on the next pages: "8.4 Third-party SDKs: in detail".*

## 8.4 Third-party SDKs: in detail
The engine links against outside libraries: Qt for Sandbox, audio middleware, physics and image libraries and more. Crytek ships them as one SDKs package next to the source.

### Where to get them

| Way | How |
| --- | --- |
| **Releases page** | On github.com, CRYENGINE_Source, Releases. Download the SDKs zip for 5.7 and extract it into Code\SDKs yourself. The way to use. |
| **cry_cmake.exe** | Its Download SDKs button does the same, but cry_cmake also generates its own solutions_cmake build. Only use it for the download, then close it (chapter 8.6). |


### Check before CMake
- Open <engine>\Code\SDKs. You see many library folders straight away.
- If you see one folder called SDKs inside it, move its contents up one level.
- Missing SDKs show up later as CMake errors naming Code/SDKs (chapter 8.11).


