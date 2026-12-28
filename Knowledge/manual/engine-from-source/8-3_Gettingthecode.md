# 8.3 Getting the code
tags: getting, the, code, engine-from-source, svfire, manual, cryengine
about: Clone CRYENGINE_Source to your own drive.
status: reference (svfire manual v48)
---

# 8.3 Getting the code
Clone CRYENGINE_Source to your own drive.

> **Quick start**
> 1. Install **GitHub Desktop** and sign in with the connected GitHub account.
> 2. **File**, **Clone repository**, pick **CRYTEK/CRYENGINE_Source**.
> 3. Local path: an **SSD**, short, no spaces, for example D:\CRYENGINE_Source-5.7.1.
> 4. Click **Clone** and wait. Stay on the default branch for 5.7.1.


> **Tip**
> Keep the engine folder outside the svfire project folder. The project only needs to know where it is.


> **Common Mistake**
> A long path with spaces, such as Documents\My Engines\... Some build steps choke on long paths.


### It works if…
The folder has **Code**, **Tools**, **Engine** and the file **cryengine.cryengine**.
*Every setting and step is on the next pages: "8.3 Getting the code: in detail".*

## 8.3 Getting the code: in detail
GitHub Desktop is the easy way: it signs in for you and shows every change you make to the engine (chapter 8.10). Git on the command line works the same if you know it.

### Steps in GitHub Desktop

| Step | Do this |
| --- | --- |
| 1 | Download GitHub Desktop from desktop.github.com and install it. |
| 2 | **File**, **Options**, **Accounts**: sign in with the GitHub account that has the Crytek invite. |
| 3 | **File**, **Clone repository**. On the GitHub.com tab, find **CRYTEK/CRYENGINE_Source**. |
| 4 | **Local path**: a folder on an SSD with a short name, for example D:\CRYENGINE_Source-5.7.1. |
| 5 | Click **Clone**. The download is several GB. |
| 6 | When done, **Repository**, **Show in Explorer** opens the engine folder. |


### The same with git

```cpp
cd /d D:\
git clone https://github.com/CRYTEK/CRYENGINE_Source.git CRYENGINE_Source-5.7.1
```

### Disk space
- The clone and the SDKs: several GB each.
- A full Profile build adds a lot more (object files and PDBs). Plan for at least 50 GB free on that drive.
- An SSD matters: the build reads and writes tens of thousands of files.


