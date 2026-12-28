# std::filesystem: paths, folders, listing files
tags: filesystem, std::filesystem, path, directory, folder, list files, recursive, exists, create_directories, extension, filename, stem, parent_path, copy, remove, file size, error_code
about: Work with paths and folders: list files, check, create, copy, delete.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `namespace fs = std::filesystem;` (C++17, header <filesystem>).
- `fs::path` joins with `/`: `folder / "file.txt"`. Parts: `.filename()`, `.stem()` (name without extension), `.extension()`, `.parent_path()`.
- `fs::recursive_directory_iterator` walks sub folders.
- Most functions throw on errors. Pass a `std::error_code` as the last argument to get no exceptions.
- `.string()` gives a std::string (on Windows, `.u8string()` keeps non-English characters safe).

```cpp
#include <cstdio>
#include <filesystem>
#include <fstream>
#include <system_error>

namespace fs = std::filesystem;

int main()
{
    fs::path root = fs::temp_directory_path() / "lib_fs_demo";
    std::error_code ec;
    fs::remove_all(root, ec);
    fs::create_directories(root / "textures" / "rocks", ec);
    if (ec) { std::printf("create failed: %s\n", ec.message().c_str()); return 1; }

    std::ofstream(root / "textures" / "grass.dds") << "x";
    std::ofstream(root / "textures" / "rocks" / "rock.dds") << "xyz";
    std::ofstream(root / "readme.txt") << "hi";

    for (const auto& entry : fs::recursive_directory_iterator(root, ec))
    {
        if (!entry.is_regular_file() || entry.path().extension() != ".dds") continue;
        const fs::path& p = entry.path();
        std::printf("%s  stem=%s  size=%ju  in=%s\n",
                    p.filename().string().c_str(), p.stem().string().c_str(),
                    static_cast<uintmax_t>(entry.file_size()), p.parent_path().filename().string().c_str());
    }

    fs::path tif = root / "textures" / "grass.dds";
    tif.replace_extension(".tif");
    std::printf("would write %s, exists? %d\n", tif.filename().string().c_str(), fs::exists(tif));

    fs::copy_file(root / "readme.txt", root / "readme_copy.txt", fs::copy_options::overwrite_existing, ec);
    std::printf("copy ok? %d\n", !ec);
    fs::remove_all(root, ec);
    return 0;
}
```
